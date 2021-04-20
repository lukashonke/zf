using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Data.Ai;
using Assets._ProjectGama.Scripts.Data.Ai.Activities;
using Assets._ProjectGama.Scripts.Data.Ai.Modules;
using Assets._ProjectGama.Scripts.Data.Ai.Modules.Other;
using Assets._ProjectGama.Scripts.Data.Upgrades.CorpsePullTrap;
using Assets._ProjectGama.Scripts.Data.Upgrades.GunTrap;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Interfaces;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Assets._ProjectGama.Scripts.Util;
using DarkTonic.MasterAudio;
using Newtonsoft.Json;
using PathologicalGames;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Traps
{
    [JsonObject(MemberSerialization.OptIn)]
    public class CorpsePullTrap : ShootingTrap, ICanFire, IStoreZombies
    {
        public Transform spitout;

        [JsonProperty]
        [FoldoutGroup("Storage")]
        public Dictionary<(PrefabIds, ZombieCorpseDamage), int> storedZombies = new Dictionary<(PrefabIds, ZombieCorpseDamage), int>();

        public int currentDeadBodies = 0;

        public int deadBodiesCapacity = 20;

        public bool teleportCorpsesToMainStorage = false;

        public long? markedToBeEmptiedBy = null;

        public CorpsePullTrap()
        {
        }

        public override void Awake()
        {
            base.Awake();

            if (storedZombies == null) storedZombies = new Dictionary<(PrefabIds, ZombieCorpseDamage), int>();

            storedZombies.Clear();

            spitout = transform.Find("Spitout");
        }
       
        public override void Update()
        {
            base.Update();
        }

        protected override void Initialize()
        {
            Ai = new BaseAi(this, 0f);
            Ai.Modules = new List<AiModule>();

            Ai.Modules.Add(new TrapTargetAttackClosest(0.2f, maxTriggerDistanceFromTrap, true, () => CanAutoAim() && !isFiring, originalRotation, CanAutoAttack, true, TrapTargetAttackClosest.TargetPriority.Custom, GetTargetFromCandidatesFunc));
        }

        private Entity GetTargetFromCandidatesFunc(List<Entity> candidates)
        {
            return candidates
                .OfType<Zombie>()
                .OrderByDescending(z =>
                z.linkedPathBlockId > 0
                    ? (((BlockedPath) Gamesystem.Instance.GetEntityById(z.linkedPathBlockId))?.corpsesCount ?? 0)
                    : 0).FirstOrDefault();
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

        public override bool CanAutoAim()
        {
            return base.CanAutoAim() && HasCapacity();
        }

        protected override bool CanAutoAttack(Entity target)
        {
            return target is Character character && (character.markedCarriedById == null || character.markedCarriedById == GetEntityId());
        }

        public bool HasCapacity()
        {
            return currentDeadBodies < deadBodiesCapacity;
        }

        public int CountZombies()
        {
            return currentDeadBodies;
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

        public override void Fire(Vector3 target)
        {
            if (attackTarget != null)
            {
                isFiring = true;
                StartCoroutine(FireCoroutine());

                ammo--;
            }
        }

        public Dictionary<(PrefabIds, ZombieCorpseDamage), int> GetStoredZombies() => storedZombies;

        static WaitForFixedUpdate fixedWaiter = new WaitForFixedUpdate();

        public float distanceToSuckIn = 0.5f;
        public float speedBackToNormalSize = 1f;
        public float suckInSpeed = 50f;

        private IEnumerator FireCoroutine()
        {
            var drawToPosition = GetMuzzlePosition();

            bool suckingIn = true;

            var distanceToSuckIn2 = distanceToSuckIn * distanceToSuckIn;

            float originalScale = attackTarget.GetVisualScale();
            float sizeRatio = originalScale;

            if (attackTarget != null)
            {
                attackTarget.markedCarriedById = GetEntityId();
            }

            while (attackTarget != null && attackTarget.markedCarriedById == GetEntityId())
            {
                attackTarget.SetDrawnBy(GetEntityId());

                if (suckingIn)
                {
                    var dist2 = Utils.Dist2(drawToPosition, attackTarget.GetPosition());
                    if (dist2 <= distanceToSuckIn2)
                    {
                        sizeRatio = dist2 / distanceToSuckIn2;
                        attackTarget.SetVisualScale(sizeRatio);

                        if (sizeRatio < 0.05f)
                        {
                            attackTarget.SetVisible(false);

                            drawToPosition = spitout.position;

                            suckingIn = false;
                        }
                    }

                    Vector3 direction = (attackTarget.GetPosition() - drawToPosition).normalized;
                    attackTarget.rb.AddForce(direction * -1 * suckInSpeed);
                }
                else // spitting out
                {
                    attackTarget.SetDrawnBy(null);
                    attackTarget.markedCarriedById = null;

                    if (attackTarget is Zombie zombie)
                    {
                        zombie.wasSuckedInByTrap = true;
                        StoreCorpse(zombie);
                    }

                    attackTarget = null;

                    /*Vector3 direction = (attackTarget.GetPosition() - drawToPosition).normalized;
                    attackTarget.rb.AddForce(direction * -1 * spitOutSpeed);

                    var dist2 = Utils.Dist2(drawToPosition, attackTarget.GetPosition());
                    if (dist2 <= distanceToSpitOut2)
                    {
                        sizeRatio += speedBackToNormalSize * Time.fixedDeltaTime;

                        if (sizeRatio >= originalScale)
                        {
                            sizeRatio = originalScale;
                            attackTarget.SetVisualScale(originalScale);

                            attackTarget.SetDrawnBy(null);
                            attackTarget.markedCarriedById = null;

                            if (attackTarget is Zombie zombie)
                            {
                                zombie.wasSuckedInByTrap = true;
                                StoreCorpse(zombie);
                            }

                            attackTarget = null;
                        }
                        else
                        {
                            attackTarget.SetVisualScale(originalScale);
                        }
                    }*/
                }

                yield return fixedWaiter;
            } 

            if (ammo < ammoConsumedOnShot)
            {
                SetUnloaded();
            }

            nextFireTime = Time.time + fireInterval;
            isFiring = false;
        }

        public void StoreCorpse(Zombie zombie)
        {
            bool stored = false;

            if (teleportCorpsesToMainStorage)
            {
                StorageBox storage = null;
                
                if (GameobjectHolder.Instance.structures.ContainsKey(typeof(StorageBox)))
                {
                    storage = (CorpseStorageBox) GameobjectHolder.Instance.structures[typeof(StorageBox)].FirstOrDefault(s => ((StorageBox)s).CanCollectResource(GameResource.Corpse));
                }
                
                /*if (GameobjectHolder.Instance.structures.ContainsKey(typeof(LargeCorpseStorageBox)))
                {
                    storage = (CorpseStorageBox) GameobjectHolder.Instance.structures[typeof(LargeCorpseStorageBox)].FirstOrDefault();
                }
                else if (GameobjectHolder.Instance.structures.ContainsKey(typeof(CorpseStorageBox)))
                {
                    storage = (CorpseStorageBox) GameobjectHolder.Instance.structures[typeof(CorpseStorageBox)].FirstOrDefault();
                }*/
                
                if (storage != null)
                {
                    storage.DropAndStoreEntity(zombie.SingleItemAsEnumerable());
                    stored = true;
                }
                
                //TODO co s temi co uz jsou uvnitr?
            }

            if(!stored)
            {
                if (!storedZombies.ContainsKey((zombie.prefabId, ZombieCorpseDamage.Undamaged)))
                {
                    storedZombies.Add((zombie.prefabId, ZombieCorpseDamage.Undamaged), 0);
                }
                
                storedZombies[(zombie.prefabId, ZombieCorpseDamage.Undamaged)]++;
                currentDeadBodies++;
                zombie.DeleteMe();
            }
        }

        public bool HasAnyZombie()
        {
            return storedZombies.Any(s => s.Value > 0);
        }

        public int GetAmount(PrefabIds zombieClass)
        {
            int amount = 0;

            foreach (ZombieCorpseDamage zombieCorpseDamage in Enum.GetValues(typeof(ZombieCorpseDamage)))
            {
                if (storedZombies.ContainsKey((zombieClass, ZombieCorpseDamage.Undamaged)))
                {
                    amount += storedZombies[(zombieClass, zombieCorpseDamage)];
                }
            }

            return amount;
        }

        public int RemoveAnyZombieCorpseFromStorage(int count)
        {
            int taken = 0;

            foreach (var kp in storedZombies)
            {
                if (count == 0) break;

                if (kp.Value > 0)
                {
                    if (kp.Value >= count)
                    {
                        storedZombies[kp.Key] -= count;

                        currentDeadBodies -= count;

                        taken += count;

                        return count;
                    }
                    else
                    {
                        var toRemove = kp.Value;

                        storedZombies[kp.Key] = 0;

                        currentDeadBodies -= toRemove;

                        taken += toRemove;

                        count -= toRemove;
                    }
                }
            }

            return taken;
        }

        public int RemoveZombieCorpseFromStorage(PrefabIds zombieId, ZombieCorpseDamage corpse, int count)
        {
            if (!storedZombies.ContainsKey((zombieId, corpse))) return 0;

            var countStored = storedZombies[(zombieId, corpse)];

            if (countStored >= count)
            {
                storedZombies[(zombieId, corpse)] -= count;

                currentDeadBodies -= count;

                //UpdatePermanentTextInfo();
                return count;
            }
            else
            {
                var toRemove = countStored;
                storedZombies[(zombieId, corpse)] = 0;

                currentDeadBodies -= toRemove;

                //UpdatePermanentTextInfo();
                return toRemove;
            }
        }

        public Vector3? GetCollectPosition()
        {
            return GetWorkerAccessPointWorldPos();
        }

        public void SetMarkedToBeEmptiedBy(long? entityId)
        {
            markedToBeEmptiedBy = entityId;
        }

        public override bool CanDoAnyCustomAiAction(Worker worker)
        {
            return !HasCapacity() && markedToBeEmptiedBy == null;
        }

        public override WorkerCustomActionResult DoAnyAiCustomAction(Worker worker)
        {
            SetMarkedToBeEmptiedBy(worker.GetEntityId());
            worker.SetMainWorkActivity(new RetrieveCorpseFromStorageActivity(worker, this, 100));

            return WorkerCustomActionResult.AbortReloadTrapsActivity;
        }

        public bool CountsToGlobalStorage()
        {
            return false;
        }

        public override string GetUiStatsDescription()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"Capacity: {currentDeadBodies} / {deadBodiesCapacity}");

            return sb.ToString();
        }

        public override GameResource GetDefaultAmmoType()
        {
            return GameResource.InfiniteAmmo;
        }

        private static readonly List<Upgrade> availableUpgrades = new List<Upgrade>()
        {
            new CorpsePullTrapCapacity1Upgrade(),
            new CorpsePullTrapCapacity2Upgrade(),
            //new CorpsePullTrapEmptingUpgrade(),
            
            new CorpsePullTrapSpeed1Upgrade(),
            new CorpsePullTrapSpeed2Upgrade(),
        };

        public override List<Upgrade> GetAvailableUpgrades()
        {
            return availableUpgrades;
        }

        public override string GetEntityUiTitle()
        {
            return $"Corpse Pull Trap";
        }

        public override string GetUiBriefDescription()
        {
            return "TODO.";
        }
    }
}
