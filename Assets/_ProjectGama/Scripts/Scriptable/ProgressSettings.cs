using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Scriptable.Upgrade;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;

namespace Assets._ProjectGama.Scripts.Scriptable
{
    [CreateAssetMenu(fileName = "Progress Settings", menuName = "Gama/Configuration/Progress Settings")]
    public class ProgressSettings : SerializedScriptableObject
    {
        [HideInInspector] public Dictionary<PrefabIds, ProgressInfo> progressInfoById { get; private set; }

        [TableList]
        public List<ProgressInfo> progressInfo = new List<ProgressInfo>();

        [Title("How much EXP is required to level up per level.")]
        [ListDrawerSettings(ShowIndexLabels = true)]
        public List<int> levelUpExperienceRequired = new List<int>();

        public ProgressInfo GetProgressInfo(PrefabIds prefabId)
        {
            if (progressInfoById.ContainsKey(prefabId))
            {
                return progressInfoById[prefabId];
            }

            return null;
        }

        public void Initialize()
        {
            progressInfoById = progressInfo.ToDictionary(p => p.prefabId, p => p);
        }
    }

    [Serializable]
    public class ProgressInfo
    {
        [PreviewField(ObjectFieldAlignment.Left)]
        [TableColumnWidth(80, Resizable = false)]
        [ReadOnly]
        public Sprite preview;
        
        [TableColumnWidth(200, Resizable = false)]
        [OnValueChanged("PrefabIdChange")]
        public PrefabIds prefabId;
        
        [TableList(AlwaysExpanded = true)]
        public List<SkillInfoUnlock> skillUnlocks = new List<SkillInfoUnlock>();
        
        [TableList(AlwaysExpanded = true)]
        public List<UpgradeUnlock> upgradeUnlocks = new List<UpgradeUnlock>();

        private void PrefabIdChange()
        {
            preview = Gamesystem.Instance.visualSettings.GetPrefabIcon(prefabId);
        }
    }
    
    [Serializable]
    public class SkillInfoUnlock
    {
        /// <summary>Id of the skill in Content/skills.</summary>
        public string skillId;
        
        [TableColumnWidth(100, Resizable = false)]
        public int levelRequired;
        
        [TableColumnWidth(100, Resizable = false)]
        public Hotkeys hotkey;
        
        [FormerlySerializedAs("actionGridIndex")]
        [Tooltip("Index (position) in the player grid where this skill will be.")]
        [ValueDropdown("actionGridValue")]
        [TableColumnWidth(130, Resizable = false)]
        public int slot;

        private static IEnumerable actionGridValue = new ValueDropdownList<int>()
        {
            {"0 (top left)", 0},
            {"1", 1},
            {"2", 2},
            {"3 (top right)", 3},
            {"4", 4},
            {"5", 5},
            {"6", 6},
            {"7", 7},
            {"8 (bottom left)", 8},
            {"9", 9},
            {"10", 10},
            {"11 (buttom right)", 11},
        };
    }

    [Serializable]
    public class UpgradeUnlock
    {
        /// <summary>Id of the entity upgrade in Content/purchasables.</summary>
        public string upgradeId;
        
        [TableColumnWidth(100, Resizable = false)]
        public int levelRequired;
    }
}
