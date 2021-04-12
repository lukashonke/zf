using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _ProjectGama.Scripts.Common;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Scriptable
{
    [CreateAssetMenu(fileName = "Damage Settings", menuName = "Gama/Configuration/Damage Settings")]
    public class DamageSettings : SerializedScriptableObject
    {
        public float defStrengthConstant = 0.06f;

        [TableList]
        public List<DamageMul> damageMultipliers;
        
        
        [Button]
        private void CreateDamageMultiplier(AttackType attackType, ArmorType armorType, float damageMultiplier=1f)
        {
            damageMultipliers = damageMultipliers.Where(d => d.attackType != attackType && d.armorType != armorType).ToList();
            
            damageMultipliers.Add(new DamageMul()
            {
                armorType = armorType,
                attackType = attackType,
                damageMultiplier = damageMultiplier
            });
        }

        private Dictionary<Tuple<AttackType, ArmorType>, float> damageMultipliersDict =
            new Dictionary<Tuple<AttackType, ArmorType>, float>();

        public void Initialize()
        {
            damageMultipliersDict = new Dictionary<Tuple<AttackType, ArmorType>, float>();

            foreach (var multiplier in damageMultipliers)
            {
                var tuple = new Tuple<AttackType, ArmorType>(multiplier.attackType, multiplier.armorType);
                
                damageMultipliersDict[tuple] = multiplier.damageMultiplier;
            }
        }

        public float GetDamageMultiplier(AttackType attackType, ArmorType armorType)
        {
            var tuple = new Tuple<AttackType, ArmorType>(attackType, armorType);
            if (damageMultipliersDict.ContainsKey(tuple))
            {
                return damageMultipliersDict[tuple];
            }

            return 1f;
        }
    }

    [Serializable]
    public class DamageMul
    {
        public AttackType attackType;
        public ArmorType armorType;
        public float damageMultiplier;
    }
}
