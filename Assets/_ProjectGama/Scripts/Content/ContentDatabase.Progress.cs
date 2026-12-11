using System.Collections.Generic;
using System.Linq;

namespace Assets._ProjectGama.Scripts.Content
{
    /// <summary>Unit progression: Content/progress.json.</summary>
    public static partial class ContentDatabase
    {
        public const string ProgressFile = "progress.json";

        private static ProgressDef progress;

        public static ProgressDef Progress
        {
            get
            {
                if (progress == null) Load();
                return progress;
            }
        }

        /// <summary>Loads the progression and checks its prefabs, skill ids and upgrade ids.</summary>
        private static ProgressDef LoadProgress(Dictionary<string, PurchasableDef> purchasables, Dictionary<string, Skills.SkillDef> skills, List<string> errors)
        {
            var loaded = LoadFile<ProgressDef>(ProgressFile, errors);
            if (loaded == null) return null;
            foreach (var group in loaded.progressInfo.GroupBy(p => p.prefabId).Where(g => g.Count() > 1))
                errors.Add($"{ProgressFile}: prefab {group.Key} is listed {group.Count()} times.");
            foreach (var info in loaded.progressInfo)
            {
                foreach (var unlock in info.skillUnlocks)
                    if (!skills.ContainsKey(unlock.skillId))
                        errors.Add($"{ProgressFile}: {info.prefabId} unlocks skill \"{unlock.skillId}\", which does not exist.");
                foreach (var unlock in info.upgradeUnlocks)
                    if (!purchasables.TryGetValue(unlock.upgradeId, out var def) || !(def is EntityUpgradeDef))
                        errors.Add($"{ProgressFile}: {info.prefabId} unlocks upgrade \"{unlock.upgradeId}\", which is not an EntityUpgradeDef in {PurchasablesFolder}.");
            }
            return loaded;
        }
    }
}
