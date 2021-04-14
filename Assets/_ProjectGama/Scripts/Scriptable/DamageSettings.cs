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
        
        public DamageMulType GetDamageMultiplierType(AttackType attackType, ArmorType armorType)
        {
            var tuple = new Tuple<AttackType, ArmorType>(attackType, armorType);
            
            if (damageMultipliersDict.ContainsKey(tuple))
            {
                var val = damageMultipliersDict[tuple];

                if (val > 2.01f) return DamageMulType.HighWeakness;
                if (val > 1.51f) return DamageMulType.MediumWeakness;
                if (val > 1.01f) return DamageMulType.LowWeakness;
                
                if (val > 0.99f) return DamageMulType.Neutral;
                
                if (val > 0.66f) return DamageMulType.LowWeakness;
                if (val > 0.33f) return DamageMulType.MediumWeakness;
                
                return DamageMulType.HighWeakness;
            }

            return DamageMulType.Neutral;
        }
    }

    [Serializable]
    public class DamageMul
    {
        public AttackType attackType;
        public ArmorType armorType;
        public float damageMultiplier;
    }

    public enum DamageMulType
    {
        Neutral, // 1
        HighResistance, // 0-0.25
        MediumResistance, // 0.26-0.75
        LowResistance, // 0.76-0.99
        
        HighWeakness, // 2.01+
        MediumWeakness, // 1.51-2
        LowWeakness // 1.01-1.5
    }
}
