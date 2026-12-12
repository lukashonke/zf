using System;
using System.Collections.Generic;
using System.Linq;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common.Attributes;

namespace Assets._ProjectGama.Scripts.Content
{
    /// <summary>How player units level up: Content/progress.json.</summary>
    [Serializable]
    public class ProgressDef
    {
        /// <summary>Total experience a unit needs to reach each level, by level (index 0 and 1 are unused).</summary>
        public List<int> levelUpExperienceRequired = new List<int>();

        /// <summary>What each unit gets at which level; a prefab that is not listed only levels up.</summary>
        public List<ProgressInfo> progressInfo = new List<ProgressInfo>();

        [NonSerialized] private Dictionary<string, ProgressInfo> byPrefab;

        public ProgressInfo GetProgressInfo(string prefabId)
        {
            byPrefab = byPrefab ?? progressInfo.GroupBy(p => p.prefabId).ToDictionary(g => g.Key, g => g.First());
            return byPrefab.TryGetValue(prefabId, out var info) ? info : null;
        }
    }

    [Serializable]
    public class ProgressInfo
    {
        [PrefabId] public string prefabId;

        public List<SkillInfoUnlock> skillUnlocks = new List<SkillInfoUnlock>();

        public List<UpgradeUnlock> upgradeUnlocks = new List<UpgradeUnlock>();
    }

    [Serializable]
    public class SkillInfoUnlock
    {
        /// <summary>Id of the skill in Content/skills.</summary>
        public string skillId;

        public int levelRequired;

        public Hotkeys hotkey;

        /// <summary>Position in the unit's action grid: 0 to 3 is the top row, left to right, 8 to 11 the bottom row.</summary>
        public int slot;
    }

    [Serializable]
    public class UpgradeUnlock
    {
        /// <summary>Id of the entity upgrade (an EntityUpgradeDef) in Content/purchasables.</summary>
        public string upgradeId;

        public int levelRequired;
    }
}
