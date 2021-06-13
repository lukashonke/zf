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
        [InfoBox("DAMAGE = DAMAGE * DAMAGE MODIFIER * (1 - (Def Strength Constant * Target Armor Strength) / (1 + Def Strength Constant * ABS(Target Armor Strength)))")]
        [Tooltip("Affects Armor strength formula")]
        public float defStrengthConstant = 0.06f;
        
        [Tooltip("More = more damage from hitting walls")]
        public float collisionDamageMultiplier = 2f;

        [TableList(AlwaysExpanded = true)]
        public List<DamageMul> damageMultipliers;
        
        /*[Button("Create Armor Modifier")]
        private void CreateDamageMultiplier(ArmorType armorType)
        {
            damageMultipliers = damageMultipliers.Where(d => d.armorType != armorType).ToList();

            var mul = new DamageMul()
            {
                armorType = armorType,
            };
            
            mul.Initialize();
            
            damageMultipliers.Add(mul);
        }*/

        private Dictionary<Tuple<AttackType, ArmorType>, float> damageMultipliersDict =
            new Dictionary<Tuple<AttackType, ArmorType>, float>();

        public void Initialize()
        {
            damageMultipliersDict = new Dictionary<Tuple<AttackType, ArmorType>, float>();

            foreach (var multiplier in damageMultipliers)
            {
                foreach (var attackTypeMultiplier in multiplier.attackTypeMuls)
                {
                    var tuple = new Tuple<AttackType, ArmorType>(attackTypeMultiplier.attackType, multiplier.armorType);
                    damageMultipliersDict[tuple] = attackTypeMultiplier.multiplier;    
                }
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
                
                if (val > 0.66f) return DamageMulType.LowResistance;
                if (val > 0.33f) return DamageMulType.MediumResistance;
                
                return DamageMulType.HighResistance;
            }

            return DamageMulType.Neutral;
        }
    }

    [Serializable]
    public class DamageMul
    {
        [VerticalGroup("Armor Type")]
        [TableColumnWidth(150, false)]
        [HideLabel]
        public ArmorType armorType;

        [VerticalGroup("Attack Type")]
        [TableList]
        public List<DamageMulValue> attackTypeMuls = new List<DamageMulValue>();

        [VerticalGroup("Action")]
        [Button("Refresh")]
        [TableColumnWidth(80, false)]
        public void Initialize()
        {
            foreach (AttackType type in Enum.GetValues(typeof(AttackType)))
            {
                if (attackTypeMuls.All(a => a.attackType != type))
                {
                    attackTypeMuls.Add(new DamageMulValue()
                    {
                        attackType = type,
                        multiplier = 1.0f
                    });
                }
            }

            attackTypeMuls = attackTypeMuls.OrderBy(a => a.attackType).ToList();
        }
    }

    [Serializable]
    public class DamageMulValue
    {
        public AttackType attackType;
        
        [Tooltip("1.0 = no change; 1.5 = damage +50%, 0.5 = damage -50%, etc.")]
        public float multiplier;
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
