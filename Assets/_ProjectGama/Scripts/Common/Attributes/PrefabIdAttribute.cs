using System;

namespace Assets._ProjectGama.Scripts.Common.Attributes
{
    /// <summary>
    /// The string field, or each string in the list or set, is a prefab id. Content loading (ContentJson) rejects an id
    /// that no entity prefab and no build menu item has, naming the file and the JSON path.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field)]
    public class PrefabIdAttribute : Attribute
    {
    }
}
