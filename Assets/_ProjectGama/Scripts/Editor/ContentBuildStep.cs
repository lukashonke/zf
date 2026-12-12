using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Assets._ProjectGama.Scripts.Content;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace _ProjectGama.Scripts.Editor
{
    /// <summary>
    /// Puts Content/ into every player build (see docs/content.md):
    /// - Content/ goes into the player's StreamingAssets/Content through BuildPlayerContext.AddAdditionalPathToStreamingAssets,
    ///   which copies it into the build output only, so no copy ever lands in Assets/ and nothing needs cleaning up.
    /// - A player has no AssetDatabase, so the assets content names by path go into a ContentAssetRegistry in a temporary
    ///   Resources folder. Unity includes everything a Resources asset references, which pulls exactly the referenced assets
    ///   into the build; Addressables or a committed registry would need a package or a file to keep in sync by hand.
    ///   The folder is deleted after a successful build, on the next editor update after a failed one, and at editor start
    ///   if the editor quit first (a failed -quit batch build); .gitignore keeps it out of git in any case.
    /// - Every entity prefab (EntityPrefabs.Scan) and the build menu item ids go into the same registry, so a player builds
    ///   Gamesystem's prefab lookup and checks the prefab ids in content against the same lists as the editor.
    /// The build fails if the content does not load, a path-like string names no asset or EntityPrefabs.Validate reports a problem.
    /// </summary>
    public class ContentBuildStep : BuildPlayerProcessor, IPostprocessBuildWithReport
    {
        private const string TempFolder = "Assets/ContentBuild";
        private const string RegistryPath = TempFolder + "/Resources/" + ContentAssetRegistry.ResourceName + ".asset";

        // "dir/file.ext" with an optional "#sub-asset": a string value of that shape is an asset path. Ids, enum names and
        // stat fields ("Soldier.attackRange") have no '/'. A path to a file directly in Assets/ would be missed, and the
        // player would then fail to load it with the path in the message.
        private static readonly Regex AssetPathShape = new Regex(@"^[^#]*/[^/#]+\.[A-Za-z0-9]+(#.+)?$");

        public override int callbackOrder => 0;

        public override void PrepareForBuild(BuildPlayerContext context)
        {
            var root = Path.GetFullPath("Content");
            try
            {
                ContentDatabase.Reload();
            }
            catch (ContentException e)
            {
                throw new BuildFailedException(e.Message);
            }

            var entries = new List<ContentAssetRegistry.Entry>();
            var errors = new List<string>();
            foreach (var file in Directory.GetFiles(root, "*.json", SearchOption.AllDirectories).OrderBy(f => f, System.StringComparer.Ordinal))
            {
                var name = Path.GetRelativePath(root, file);
                JToken json;
                try
                {
                    json = JToken.Parse(File.ReadAllText(file));
                }
                catch (System.Exception e)
                {
                    errors.Add($"{name}: {e.Message}");
                    continue;
                }
                var strings = json is JContainer container ? container.DescendantsAndSelf() : new[] { json };
                foreach (var value in strings.OfType<JValue>().Where(v => v.Type == JTokenType.String).Select(v => (string) v.Value))
                {
                    if (!AssetPathShape.IsMatch(value) || entries.Any(e => e.path == value)) continue;
                    var assets = ContentAssets.Candidates(value).ToArray();
                    if (assets.Length == 0)
                        errors.Add($"{name}: \"{value}\" looks like an asset path but names no asset under Assets/.");
                    else
                        entries.Add(new ContentAssetRegistry.Entry { path = value, assets = assets });
                }
            }
            if (errors.Count > 0)
                throw new BuildFailedException($"Content in {root} has {errors.Count} error(s):\n" + string.Join("\n", errors));

            var prefabs = EntityPrefabs.Scan();
            var byId = EntityPrefabs.ById(prefabs);
            var prefabErrors = EntityPrefabs.Validate(prefabs, id => byId.TryGetValue(id, out var p) ? p : null);
            if (prefabErrors.Count > 0)
                throw new BuildFailedException($"Entity prefabs have {prefabErrors.Count} error(s):\n" + string.Join("\n", prefabErrors));

            DeleteTempFolder();
            AssetDatabase.CreateFolder("Assets", Path.GetFileName(TempFolder));
            AssetDatabase.CreateFolder(TempFolder, "Resources");
            var registry = ScriptableObject.CreateInstance<ContentAssetRegistry>();
            registry.entries = entries;
            registry.entityPrefabs = prefabs;
            registry.buildMenuItemIds = EntityPrefabs.BuildMenuItemIds().OrderBy(i => i, System.StringComparer.Ordinal).ToList();
            AssetDatabase.CreateAsset(registry, RegistryPath);
            AssetDatabase.SaveAssets();
            context.AddAdditionalPathToStreamingAssets(root, "Content");
            Debug.Log($"ContentBuildStep: added {root} to StreamingAssets/Content and {entries.Count} asset path(s) and {prefabs.Count} entity prefab(s) to {RegistryPath}.");

            // A failed build never calls OnPostprocessBuild.
            DeleteAfterBuild();
        }

        public void OnPostprocessBuild(BuildReport report) => DeleteTempFolder();

        [InitializeOnLoadMethod]
        private static void DeleteAfterBuild() => EditorApplication.delayCall += () =>
        {
            if (BuildPipeline.isBuildingPlayer) DeleteAfterBuild();
            else DeleteTempFolder();
        };

        private static void DeleteTempFolder()
        {
            if (AssetDatabase.IsValidFolder(TempFolder)) AssetDatabase.DeleteAsset(TempFolder);
            else if (Directory.Exists(TempFolder)) Directory.Delete(TempFolder, true);
            if (File.Exists(TempFolder + ".meta")) File.Delete(TempFolder + ".meta");
        }
    }
}
