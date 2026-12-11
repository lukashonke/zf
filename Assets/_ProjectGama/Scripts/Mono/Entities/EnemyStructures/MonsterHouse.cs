using System.Collections.Generic;
using System.Linq;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common.Attributes;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Scenarios;
using Assets._ProjectGama.Scripts.Util;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Entities.EnemyStructures
{
    public class MonsterHouse : Structure
    {
        [FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("TODO")]
        public Dictionary<GameResource, int> resourcesReceivedWhenKilled = new Dictionary<GameResource, int>();

        // Odin migration twin: holds a native copy of the Odin field above until Odin is removed.
        [HideInInspector] public Assets._ProjectGama.Scripts.Util.SerializableDictionary<GameResource, int> resourcesReceivedWhenKilledNative = new Assets._ProjectGama.Scripts.Util.SerializableDictionary<GameResource, int>();

        [FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("TODO")]
        public List<AttackSpawnGroup> spawnEntitySettings = new List<AttackSpawnGroup>();
        
        [FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("TODO")]
        public int instantAggressionForSpawnedZombiesDuringAttack = 5;

        private List<AttackSpawnGroup> spawnEntitySettingsInternal;
        private List<AttackSpawnGroup> spawnEntitySettingsInternalRepeated;

        public MonsterHouse()
        {
            //width = 2;
        }

        public override void Awake()
        {
            base.Awake();

            spawnEntitySettingsInternal = spawnEntitySettings.Where(s => !s.spawnAtHpPercentIsRepeated).OrderBy(s => s.spawnAtHpPercent).ToList();
            spawnEntitySettingsInternalRepeated = spawnEntitySettings.Where(s => s.spawnAtHpPercentIsRepeated).ToList();

            var hpPercent = GetHpPercent();
            foreach (AttackSpawnGroup spawnGroup in spawnEntitySettingsInternalRepeated)
            {
                spawnGroup.nextSpawnHpPercentAt = hpPercent - spawnGroup.spawnAtHpPercent;
            }
        }

        private float GetHpPercent()
        {
            return hp / (float)maxHp * 100f;
        }

        public override void OnDie(Entity killer)
        {
            base.OnDie(killer);

            if (resourcesReceivedWhenKilled != null)
            {
                foreach (var kp in resourcesReceivedWhenKilled)
                {
                    Gamestatus.Instance.AddResource(kp.Value, kp.Key, true, true);
                }
            }
        }

        public override ReceiveDamageResult ReceiveDamage(int damage, Entity dealer, bool isCritical, Vector3 damageLocation,
            AttackType attackType)
        {
            var retValue = base.ReceiveDamage(damage, dealer, isCritical, damageLocation, attackType);

            float currentHpPercent = GetHpPercent();

            if (spawnEntitySettingsInternal.Count > 0)
            {
                for (var index = spawnEntitySettingsInternal.Count - 1; index >= 0; index--)
                {
                    var attackSpawnGroup = spawnEntitySettingsInternal[index];
                    if (currentHpPercent <= attackSpawnGroup.spawnAtHpPercent)
                    {
                        break;
                    }

                    SpawnGroup(dealer, attackSpawnGroup);
                    
                    spawnEntitySettingsInternal.RemoveAt(index);
                }
            }

            if (spawnEntitySettingsInternalRepeated.Count > 0)
            {
                foreach (var attackSpawnGroup in spawnEntitySettingsInternalRepeated)
                {
                    if (currentHpPercent <= attackSpawnGroup.nextSpawnHpPercentAt)
                    {
                        SpawnGroup(dealer, attackSpawnGroup);
                        attackSpawnGroup.nextSpawnHpPercentAt = currentHpPercent - attackSpawnGroup.spawnAtHpPercent;
                    }
                }
            }
            
            return retValue;
        }
        
        public override bool IsPlayersStructure()
        {
            return false;
        }

        private void SpawnGroup(Entity dealer, AttackSpawnGroup attackSpawnGroup)
        {
            foreach (AttackWaveGroupEntity entity in attackSpawnGroup.entitiesToSpawn)
            {
                //var pos = Utils.GenerateRandomPositionWithinBounds(triggerCollider.bounds);
                var pos = Utils.GenerateRandomPositionAround(spawnUnitPosition.transform.position, 0.1f, 0.5f);

                if (dealer != null)
                {
                    if (instantAggressionForSpawnedZombiesDuringAttack > 0)
                    {
                        entity.SpawnEntity(pos, null, 0,
                            zombie =>
                            {
                                zombie.SetAttackTarget(dealer);
                                
                                zombie.AddAggression(dealer, instantAggressionForSpawnedZombiesDuringAttack,
                                    instantAggressionForSpawnedZombiesDuringAttack,
                                    instantAggressionForSpawnedZombiesDuringAttack);
                            });
                    }
                }
            }
        }
    }
}