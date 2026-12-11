using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Common;

namespace Assets._ProjectGama.Scripts.Content
{
    /// <summary>Display texts of prefabs: Content/texts.json, a list with one entry per prefab.</summary>
    public static partial class ContentDatabase
    {
        public const string TextsFile = "texts.json";

        private static Dictionary<PrefabIds, TextDef> texts;

        /// <summary>The name and descriptions of a prefab, or null when texts.json has no entry for it.</summary>
        public static TextDef GetText(PrefabIds id)
        {
            if (texts == null) Load();
            return texts.TryGetValue(id, out var text) ? text : null;
        }

        private static Dictionary<PrefabIds, TextDef> LoadTexts(List<string> errors)
        {
            var loaded = LoadFile<List<TextDef>>(TextsFile, errors);
            if (loaded == null) return null;
            var result = new Dictionary<PrefabIds, TextDef>();
            var firstIndex = new Dictionary<PrefabIds, int>();
            for (var i = 0; i < loaded.Count; i++)
            {
                if (loaded[i] == null)
                    errors.Add($"{TextsFile}: [{i}]: an entry is null.");
                else if (firstIndex.TryGetValue(loaded[i].prefabId, out var first))
                    errors.Add($"{TextsFile}: [{i}].prefabId: {loaded[i].prefabId} is already listed at [{first}].");
                else
                {
                    firstIndex.Add(loaded[i].prefabId, i);
                    result.Add(loaded[i].prefabId, loaded[i]);
                }
            }
            return result;
        }
    }
}
