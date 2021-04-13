using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Scriptable
{
    [CreateAssetMenu(fileName = "Progress Settings", menuName = "Gama/Configuration/Progress Settings")]
    public class ProgressSettings : SerializedScriptableObject
    {
        public Dictionary<PrefabIds, SkillInfo> skillInfoUnlocks = new Dictionary<PrefabIds, SkillInfo>();

        public List<int> levelUpExperienceRequired = new List<int>();

        public SkillInfo GetSkillInfo(PrefabIds prefabId)
        {
            if (skillInfoUnlocks.ContainsKey(prefabId))
            {
                return skillInfoUnlocks[prefabId];
            }

            return null;
        }
        
    }

    [Serializable]
    public class SkillInfo
    {
        public List<SkillInfoUnlock> skillUnlocks = new List<SkillInfoUnlock>();
    }
    
    public class SkillInfoUnlock
    {
        public SkillTypeId skill;
        public int level;
        public int actionGridIndex;
    }
}
