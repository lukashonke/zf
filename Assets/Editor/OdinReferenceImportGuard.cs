using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Sirenix.Serialization;
using UnityEditor;
using UnityEngine;

// While Unity imports an asset, Odin deserializes its data and serializes it again.
// A reference to an asset that is not imported yet cannot be resolved at that moment,
// so Odin drops it from the imported copy (the file on disk stays correct). On a fresh
// Library the gunman and the hero lost their projectile prefab that way.
// After every import this compares the Odin references of the imported asset with the
// ones in its file and imports the asset once more when some are missing: by then the
// referenced assets exist.
public class OdinReferenceImportGuard : AssetPostprocessor
{
    static readonly Regex DocumentHeader = new Regex(@"^--- !u!\d+ &(-?\d+)", RegexOptions.Multiline);
    static readonly Regex ReferenceList = new Regex(@"^\s*ReferencedUnityObjects:\s*\n((?:\s*- \{[^}]*\}\s*\n)+)", RegexOptions.Multiline);
    static readonly Regex Guid = new Regex(@"guid: ([0-9a-f]{32})");
    static readonly HashSet<string> Retried = new HashSet<string>();

    static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
    {
        var broken = imported
            .Where(path => (path.EndsWith(".prefab") || path.EndsWith(".asset")) && !Retried.Contains(path))
            .Where(LostReferences)
            .ToArray();
        if (broken.Length == 0) return;

        foreach (var path in broken) Retried.Add(path);
        Debug.Log("Importing again to restore Odin references dropped during import:\n" + string.Join("\n", broken));
        foreach (var path in broken) AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
    }

    static bool LostReferences(string path)
    {
        var expected = ReferencesInFile(path);
        if (expected.Count == 0) return false;

        foreach (var obj in AssetDatabase.LoadAllAssetsAtPath(path))
        {
            if (obj == null || !AssetDatabase.TryGetGUIDAndLocalFileIdentifier(obj, out _, out long localId)) continue;
            if (!expected.TryGetValue(localId, out var guids)) continue;

            var data = OdinData(obj);
            if (data == null) continue;

            var present = new HashSet<string>();
            foreach (var reference in data.Value.ReferencedUnityObjects ?? new List<Object>())
            {
                if (reference != null && AssetDatabase.TryGetGUIDAndLocalFileIdentifier(reference, out var guid, out long _)) present.Add(guid);
            }

            // A reference to an asset that no longer exists is missing in the file too: nothing to restore.
            if (guids.Any(guid => !present.Contains(guid) && File.Exists(AssetDatabase.GUIDToAssetPath(guid)))) return true;
        }

        return false;
    }

    // Local file id of each object in the YAML file -> guids of the assets its Odin data refers to.
    static Dictionary<long, HashSet<string>> ReferencesInFile(string path)
    {
        var result = new Dictionary<long, HashSet<string>>();
        string text;
        try
        {
            // Binary assets can be huge; only text assets carry readable Odin data.
            using (var reader = new StreamReader(path))
            {
                var head = new char[5];
                if (reader.Read(head, 0, 5) < 5 || new string(head) != "%YAML") return result;
                text = reader.ReadToEnd();
            }
        }
        catch (IOException)
        {
            return result;
        }

        if (!text.Contains("ReferencedUnityObjects:")) return result;

        var headers = DocumentHeader.Matches(text);
        for (var i = 0; i < headers.Count; i++)
        {
            var start = headers[i].Index;
            var end = i + 1 < headers.Count ? headers[i + 1].Index : text.Length;
            var list = ReferenceList.Match(text, start, end - start);
            if (!list.Success) continue;

            var guids = new HashSet<string>(Guid.Matches(list.Groups[1].Value).Cast<Match>().Select(m => m.Groups[1].Value));
            if (guids.Count > 0) result[long.Parse(headers[i].Groups[1].Value)] = guids;
        }

        return result;
    }

    static SerializationData? OdinData(Object obj)
    {
        for (var type = obj.GetType(); type != null; type = type.BaseType)
        {
            var field = type.GetField("serializationData", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
            if (field != null && field.FieldType == typeof(SerializationData)) return (SerializationData)field.GetValue(obj);
        }

        return null;
    }
}
