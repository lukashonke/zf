using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

#if UNITY_EDITOR
using Sirenix.OdinInspector.Editor;
#endif

using UnityEditor;

namespace Assets._ProjectGama.Scripts.Util
{
#if UNITY_EDITOR
    public static class OdinUtils
    {
        public static IEnumerable<OdinMenuItem> AddAllAssetsAtPathSorted(
              this OdinMenuTree tree,
              string menuPath,
              string assetFolderPath,
              System.Type type,
              bool includeSubDirectories = false,
              bool flattenSubDirectories = false)
            {
              assetFolderPath = (assetFolderPath ?? "").TrimEnd('/') + "/";
              if (!assetFolderPath.ToLower().StartsWith("assets/"))
                assetFolderPath = "Assets/" + assetFolderPath;
              assetFolderPath = assetFolderPath.TrimEnd('/') + "/";
              IEnumerable<string> strings = ((IEnumerable<string>) AssetDatabase.GetAllAssetPaths()).Where<string>((Func<string, bool>) (x =>
              {
                if (includeSubDirectories)
                  return x.StartsWith(assetFolderPath, StringComparison.InvariantCultureIgnoreCase);
                return string.Compare(GetDirectoryName(x).Trim('/'), assetFolderPath.Trim('/'), true) == 0;
              }));
              menuPath = menuPath ?? "";
              menuPath = menuPath.TrimStart('/');
              HashSet<OdinMenuItem> odinMenuItemSet = new HashSet<OdinMenuItem>();
              foreach (string str1 in strings)
              {
                UnityEngine.Object @object = AssetDatabase.LoadAssetAtPath(str1, type);
                if (!(@object == (UnityEngine.Object) null))
                {
                  string withoutExtension = Path.GetFileNameWithoutExtension(str1);
                  string path = menuPath;
                  if (!flattenSubDirectories)
                  {
                    string str2 = (GetDirectoryName(str1).TrimEnd('/') + "/").Substring(assetFolderPath.Length);
                    if (str2.Length != 0)
                      path = path.Trim('/') + "/" + str2;
                  }
                  path = path.Trim('/') + "/" + withoutExtension;
                  string name;
                  SplitMenuPath(path, out path, out name);
                  var menuItem = new OdinMenuItem(tree, name, (object) @object);
                  //menuItem.AddThumbnailIcon(true);
                  tree.AddMenuItemAtPath((ICollection<OdinMenuItem>) odinMenuItemSet, path, menuItem);
                }
              }
              return (IEnumerable<OdinMenuItem>) odinMenuItemSet;
            }
        
        public static string GetDirectoryName(string x) => x == null ? (string) null : Path.GetDirectoryName(x).Replace("\\", "/");
        
        private static void SplitMenuPath(string menuPath, out string path, out string name)
        {
          menuPath = menuPath.Trim('/');
          int length = menuPath.LastIndexOf('/');
          if (length == -1)
          {
            path = "";
            name = menuPath;
          }
          else
          {
            path = menuPath.Substring(0, length);
            name = menuPath.Substring(length + 1);
          }
        }
    }
#endif
}