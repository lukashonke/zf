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
    /// ContentAssetRegistry that the build step fills with every path the content uses.
    /// </summary>
    public static class ContentAssets
    {
        private const string AssetsPrefix = "Assets/";

        public static UnityEngine.Object Load(string path, Type type)
        {
            var hash = path.IndexOf('#');
            var file = hash < 0 ? path : path.Substring(0, hash);
            var subName = hash < 0 ? null : path.Substring(hash + 1);
            var asset = LoadAsset(file, subName, type);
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

        private static UnityEngine.Object LoadAsset(string file, string subName, Type type)
        {
#if UNITY_EDITOR
            var all = AssetDatabase.LoadAllAssetsAtPath(AssetsPrefix + file);
            if (subName == null)
            {
                var main = AssetDatabase.LoadMainAssetAtPath(AssetsPrefix + file);
                if (main != null && type.IsInstanceOfType(main)) return main;
                // A texture imported as a single sprite: the sprite is a sub-asset with the texture's name.
                return all.FirstOrDefault(type.IsInstanceOfType);
            }
            return all.FirstOrDefault(a => a.name == subName && type.IsInstanceOfType(a));
#else
            return ContentAssetRegistry.Find(subName == null ? file : $"{file}#{subName}", type);
#endif
        }
    }
}
