using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Assets._ProjectGama.Scripts.Content
{
    /// <summary>
    /// Turns the asset paths written in content files ("_ProjectGama/Sprites/x.png#x_3") into assets and back.
    /// The editor resolves them through the AssetDatabase; a player build resolves them through the
    /// ContentAssetRegistry that ContentBuildStep fills with every path the content uses.
    /// </summary>
    public static class ContentAssets
    {
        private const string AssetsPrefix = "Assets/";

        public static UnityEngine.Object Load(string path, Type type)
        {
#if UNITY_EDITOR
            var asset = Candidates(path).FirstOrDefault(type.IsInstanceOfType);
#else
            var asset = ContentAssetRegistry.Find(path, type);
#endif
            if (asset == null)
                throw new Newtonsoft.Json.JsonSerializationException($"No {type.Name} at asset path \"{path}\" (relative to Assets/).");
            return asset;
        }

        public static string GetPath(UnityEngine.Object asset)
        {
#if UNITY_EDITOR
            var path = AssetDatabase.GetAssetPath(asset);
            if (string.IsNullOrEmpty(path) || !path.StartsWith(AssetsPrefix)) return null;
            path = path.Substring(AssetsPrefix.Length);
            return AssetDatabase.IsMainAsset(asset) ? path : $"{path}#{asset.name}";
#else
            throw new InvalidOperationException("Content can only be written in the editor.");
#endif
        }

#if UNITY_EDITOR
        /// <summary>
        /// Every asset a content path can mean, in the order Load tries them; Load takes the first of the asked type.
        /// ContentBuildStep stores the same list in the ContentAssetRegistry, so a player resolves paths alike.
        /// </summary>
        public static IEnumerable<UnityEngine.Object> Candidates(string path)
        {
            var hash = path.IndexOf('#');
            var file = AssetsPrefix + (hash < 0 ? path : path.Substring(0, hash));
            var all = AssetDatabase.LoadAllAssetsAtPath(file);
            if (hash >= 0)
            {
                var subName = path.Substring(hash + 1);
                return all.Where(a => a != null && a.name == subName);
            }
            // The main asset first; then sub-assets, for a texture imported as a single sprite (the sprite is a sub-asset with the texture's name).
            return new[] { AssetDatabase.LoadMainAssetAtPath(file) }.Concat(all).Where(a => a != null).Distinct();
        }
#endif
    }
}
