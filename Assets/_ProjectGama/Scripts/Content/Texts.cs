using System;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common.Attributes;

namespace Assets._ProjectGama.Scripts.Content
{
    /// <summary>
    /// What the UI calls a prefab and how it describes it: one entry of Content/texts.json. Hover panels, the context
    /// menu and the build menu tooltip show these; a prefab without an entry has no title there.
    /// </summary>
    [Serializable]
    public class TextDef
    {
        [PrefabId] public string prefabId;

        public string name;

        /// <summary>The first lines of the description: the build menu tooltip shows only these.</summary>
        public string shortDescription;

        /// <summary>Shown below the short description in the context menu.</summary>
        public string additionalDescription;
    }
}
