using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common.Attributes;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Data.Ai;
using Assets._ProjectGama.Scripts.Data.Ai.Modules;
using Assets._ProjectGama.Scripts.Data.Ai.Modules.Other;
using Assets._ProjectGama.Scripts.Data.Upgrades.CorpsePullTrap;
using Assets._ProjectGama.Scripts.Interfaces;
using Assets._ProjectGama.Scripts.Mono.Actions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using PathologicalGames;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Traps
{
    public enum CorpseDestroyPolicy
    {
        PreferCorpses,
        OnlyExtracted,
        PreferLivingMonsters
    }
    
    [JsonObject(MemberSerialization.OptIn)]
    public class SolarBurnerTrap : ShootingTrap, ICanFire
    {
        [UpgradableReference]
        public GameObject laserEffect;
        
        [FoldoutGroup(Constants.balancePrefabTabName)][Upgradable]
        public float burnSpeed = 1f;
        
        [FoldoutGroup(Constants.balancePrefabTabName)][Upgradable]
        public float damageInterval = 0.5f;
        
        [FoldoutGroup(Constants.balancePrefabTabName)][Upgradable]
        public int damagePerInterval = 5;

        public float hitEffectInterval = .5f;
        public float hitEffectLifetime = 1f;

        [Upgradable]public float burnAwardMul = 1.0f;

        [UpgradableReference]
        public GameObject hitEffectTemplate;

        public CorpseDestroyPolicy corpseDestroyPolicy = CorpseDestroyPolicy.PreferCorpses;

        public SolarBurnerTrap()
        {
        }

        public override void Awake()
        {
            base.Awake();
        }
       
        protected override void Initialize()
        {
            Ai = new BaseAi(this, 0f);
            Ai.Modules = new List<AiModule>();

            Ai.Modules.Add(new TrapTargetAttackClosest(0.2f, maxTriggerDistanceFromTrap, true, () => CanAutoAim(), originalRotation, CanAutoAttack, null, TrapTargetAttackClosest.TargetPriority.Custom, GetTargetFromCandidatesFunc));
        }

        private Entity GetTargetFromCandidatesFunc(List<Entity> candidates)
        {
            return candidates
                .OfType<Zombie>()
                .OrderByDescending(z => GetPriority(z)
                ).FirstOrDefault(p => GetPriority(p) >= 0);
        }

        private long GetPriority(Zombie z)
        {
            long priority = 0;
            
            if (corpseDestroyPolicy == CorpseDestroyPolicy.PreferLivingMonsters)
            {
                if (z.isAlive)
                {
                    priority = 1000;
                }
                else
                {
                    priority = 1;
                    
                    if (z.linkedPathBlockId > 0)
                    {
                        priority += ((BlockedPath) Gamesystem.Instance.GetEntityById(z.linkedPathBlockId))?.corpsesCount ?? 0;
                    }
                
                    if (z.hasDrainedSoul)
                    {
                        priority *= 2;
                    }
                }
                
                if (attackTarget == z) // already selected target - finish him
                {
                    priority *= 2;
                }
            }
            else if (corpseDestroyPolicy == CorpseDestroyPolicy.PreferCorpses)
            {
                if (z.isAlive)
                {
                    priority = 1;
                }
                else
                {
                    priority = 10;
                    
                    if (z.linkedPathBlockId > 0)
                    {
                        priority += ((BlockedPath) Gamesystem.Instance.GetEntityById(z.linkedPathBlockId))?.corpsesCount ?? 0;
                    }
                
                    if (z.hasDrainedSoul)
                    {
                        priority *= 2;
                    }
                }
                
                if (attackTarget == z) // already selected target - less likely to change target
                {
                    priority *= 10;
                }
            }

            /*if (!z.isAlive)
            {
                if (corpseDestroyPolicy == CorpseDestroyPolicy.PreferLivingMonsters)
                {
                    return -1;
                }

                priority = 100;

                if (attackTarget == z)
                {
                    priority *= 50000;
                }

                if (z.linkedPathBlockId > 0)
                {
                    priority += ((BlockedPath) Gamesystem.Instance.GetEntityById(z.linkedPathBlockId))?.corpsesCount ?? 0;
                }
                
                if (z.hasDrainedSoul)
                {
                    priority *= 10000;
                }
                else
                {
                    if (corpseDestroyPolicy == CorpseDestroyPolicy.OnlyExtracted)
                    {
                        priority = -1;
                    }
                }
            }
            else
            {
                priority = 0;
                
                if (corpseDestroyPolicy == CorpseDestroyPolicy.PreferLivingMonsters)
                {
                    
                }
                else
                {
                    if (attackTarget == z)
                    {
                        priority = 5;
                    }
                }
            }*/

            return priority;
        }

        public override void SetAttackTarget(Entity target, bool force = false)
        {
            if (target != attackTarget && attackTarget != null)
            {
                if (attackTarget.markedCarriedById == GetEntityId())
                {
                    attackTarget.markedCarriedById = null;
                }
            }

            base.SetAttackTarget(target, force);

            if (target != null)
            {
                target.markedCarriedById = GetEntityId();
            }
        }

        protected override bool CanAutoAttack(Entity target)
        {
            if (target is Zombie zombie)
            {
                if (!zombie.isAlive)
                {
                    return zombie.markedCarriedById == null || zombie.markedCarriedById == GetEntityId();
                }
                else
                {
                    return true;
                }
            }

            return false;
        }

        public override bool HasResourcesToReload(bool createNotification)
        {
            return true;
        }

        public override bool NeedsToBuyAmmo()
        {
            return false;
        }

        private bool isFiring = false;

        public override bool CanFire(Vector3 target)
        {
            var baseValue = base.CanFire(target);

            return baseValue && !isFiring;
        }

        public override void Fire(Vector3 target, Entity targetEntity)
        {
            if (attackTarget != null)
            {
                isFiring = true;
                StartCoroutine(FireCoroutine());

                //ammo--;
            }
        }

        static WaitForFixedUpdate fixedWaiter = new WaitForFixedUpdate();
        private GameObject laserEffectGo;

        private IEnumerator FireCoroutine()
        {
            var zombieAttackTarget = attackTarget as Zombie;
            if (zombieAttackTarget == null) yield break;

            bool targetDead = !zombieAttackTarget.isAlive;
            
            //TODO marked carried by jen kdyz je mrtvej
            
            if (targetDead && attackTarget != null)
            {
                attackTarget.markedCarriedById = GetEntityId();
            }

            float burnProgress = 0;
            float hitEffectProgress = 0;
            
            float burnDuration = zombieAttackTarget.burnDuration;

            float nextBurnDamage = damageInterval;
            
            var laserGo = Instantiate(laserEffect.gameObject, GetMuzzleForProjectilePosition(0), this.transform.rotation);
            var laser = laserGo.GetComponent<ILaser>();
            laser.Target = attackTarget.gameObject;
            laser.TargetPos = attackTarget.GetPosition();
            laserEffectGo = laserGo;
            
            while (attackTarget != null && zombieAttackTarget.GetEntityId() == attackTarget.GetEntityId() && (!targetDead || attackTarget.markedCarriedById == GetEntityId()))
            {
                //attackTarget.SetDrawnBy(GetEntityId());
                burnProgress += Time.fixedDeltaTime * burnSpeed;
                hitEffectProgress += Time.fixedDeltaTime * burnSpeed;
                
                SetRotationTarget(attackTarget.GetPosition());

                if (hitEffectProgress >= hitEffectInterval && hitEffectTemplate != null)
                {
                    var spawned = PoolManager.Pools[Pools.Effects].Spawn(hitEffectTemplate, zombieAttackTarget.GetPosition(), Utils.RandomRotation());
                    PoolManager.Pools[Pools.Effects].Despawn(spawned, hitEffectLifetime);

                    hitEffectProgress = 0;
                }

                if (attackTarget.isAlive)
                {
                    if (burnProgress >= nextBurnDamage)
                    {
                        int finalDamage = damagePerInterval;
                        Utils.CalculateFinalDamage(ref finalDamage, false, attackType, zombieAttackTarget, this);
                        zombieAttackTarget.ReceiveDamage(finalDamage, this, false, zombieAttackTarget.GetPosition(), attackType);

                        burnProgress = 0;
                    }
                }
                else
                {
                    if (burnProgress >= burnDuration)
                    {
                        zombieAttackTarget.markedCarriedById = null;

                        if (zombieAttackTarget.burnGoldAwarded > 0)
                        {
                            Gamestatus.Instance.AddResource((int) (zombieAttackTarget.burnGoldAwarded * burnAwardMul), GameResource.Money, true, true);
                        }
                        
                        zombieAttackTarget.Burn();
                    
                        attackTarget = null;
                    }
                }

                yield return fixedWaiter;
            }
            
            laser.DisablePrepare();
            Destroy(laserGo, 1f);

            ammo--;
            
            if (ammo < ammoConsumedOnShot)
            {
                SetUnloaded();
            }

            nextFireTime = Time.time + fireInterval;
            isFiring = false;
        }

        public Vector3? GetCollectPosition()
        {
            return GetWorkerAccessPointWorldPos();
        }

        public override bool CanDoAnyCustomAiAction(Worker worker)
        {
            return false;
        }

        public bool CountsToGlobalStorage()
        {
            return false;
        }

        public override string GetUiStatsDescription()
        {
            StringBuilder sb = new StringBuilder();

            return sb.ToString();
        }

        public override string GetContextMenuDropdownLabel(int dropdownIndex)
        {
            switch (dropdownIndex)
            {
                case 1:
                {
                    return "Targetting:";
                }
            }

            return "";
        }
        
        public override IEnumerable<DropdownItem> GetContextMenuDropdownItems(int dropdownIndex)
        {
            switch (dropdownIndex)
            {
                case 1:
                {
                    return new[]
                    {
                        new DropdownItem
                        {
                            name = "Prefer Burning Corpses",
                            value = CorpseDestroyPolicy.PreferCorpses,
                            selected = this.corpseDestroyPolicy == CorpseDestroyPolicy.PreferCorpses
                        }, 
                        new DropdownItem
                        {
                            name = "Prefer Alive Monsters",
                            value = CorpseDestroyPolicy.PreferLivingMonsters,
                            selected = this.corpseDestroyPolicy == CorpseDestroyPolicy.PreferLivingMonsters
                        }, 
                        /*new DropdownItem
                        {
                            name = "Burn Extracted corpses",
                            value = CorpseDestroyPolicy.OnlyExtracted,
                            selected = this.corpseDestroyPolicy == CorpseDestroyPolicy.OnlyExtracted
                        },*/
                    };
                }
            }

            return null;
        }
        
        public override void OnContextMenuDropdownChange(int dropdownIndex, DropdownItem item)
        {
            switch (dropdownIndex)
            {
                case 1:
                {
                    this.corpseDestroyPolicy = ((CorpseDestroyPolicy) item.value);
                    break;
                }
            }
        }

        public override void DeleteMe()
        {
            base.DeleteMe();

            if (laserEffectGo != null)
            {
                Destroy(laserEffectGo);
            }
        }
    }
}
