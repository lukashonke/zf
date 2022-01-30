using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common.Attributes;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Data.Ai;
using Assets._ProjectGama.Scripts.Data.Ai.Modules;
using Assets._ProjectGama.Scripts.Data.Ai.Modules.Other;
using Assets._ProjectGama.Scripts.Data.Ai.Modules.Traps.Obsolete;
using Assets._ProjectGama.Scripts.Data.AmmoEffects;
using Assets._ProjectGama.Scripts.Data.Upgrades.ArrowTrap;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Interfaces;
using Assets._ProjectGama.Scripts.Mono.Actions;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Util;
using DarkTonic.MasterAudio;
using Newtonsoft.Json;
using Pathfinding;
using PathologicalGames;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Traps
{
    [JsonObject(MemberSerialization.OptIn)]
    public abstract class ShootingTrap : ReloadingTrap, ICanFire
    {
        public Transform muzzle;

        public ParticleSystem shootingEffect;

        [SoundGroup] [FoldoutGroup("Sounds")] [Tooltip("TODO")]
        public string shotSound; 

        [SoundGroup] [FoldoutGroup("Sounds")] [Tooltip("TODO")]
        public string shotSoundSilenced;

        public bool hasSilencedSound = false;

        [FoldoutGroup("Trap")]
        public bool canAutoAim = false;

        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("Max rate of fire of this trap (doesn't include reload duration).")]
        public float fireInterval = 1f;
        [Upgradable][JsonProperty][FoldoutGroup("Trap")][Tooltip("Random degree number that is added or subtracted from the aiming direction. Higher value means higher random spread of fired projectiles.")]
        public float fireSpreadDegrees = 1;

        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Tooltip("Max number of projectiles loaded into this trap.")][Upgradable]
        public int maxAmmo = 1;
        [JsonProperty][FoldoutGroup("Trap")][Tooltip("Current number of projectiles loaded into this trap.")][Upgradable]
        public int ammo;

        [FoldoutGroup("Trap")][ReadOnly]
        public BaseAmmoEffect loadedAmmoEffect;

        [JsonProperty] [FoldoutGroup("Trap")] [Tooltip("How much ammo is consumed when shot.")]
        public int ammoConsumedOnShot = 1;

        [JsonProperty][FoldoutGroup("Trap")][Tooltip("Per shot, how many projectiles are fired.")][Upgradable]
        public int projectilesShot = 1;

        [JsonProperty] [FoldoutGroup(Constants.balancePrefabTabName)] [Tooltip("TODO")][Upgradable]
        public int projectileDamage = 30;

        [JsonProperty] [FoldoutGroup("Trap")] [Tooltip("If null = uses projectile's default")]
        public int? projectileVelocity = null;

        public int projectileVelocityAdd = 0;

        [JsonProperty] [FoldoutGroup("Trap")] [Tooltip("If null = uses projectile's default")]
        public int? projectileForceApply = null;

        [JsonProperty] [FoldoutGroup(Constants.balancePrefabTabName)][Upgradable] [Tooltip("TODO")]
        public int projectileCriticalRate = 0;

        public float chanceProjectileCollideWithDeadBodyMul = 1;

        public int shootEmitNoiseIntensity = 0;

        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("Chance that a projectile fired by this trap will pierce its target and continue.")]
        public int projectilePierceChance = 0;
        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("Max number of enemies that can be hit by this projectile.")]
        public int projectilePierceMaxCount = 1;
        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("When an enemy is pierced by this projectile, how much is the chance of piercing decreased if it hits another enemy.")]
        public int projectilePierceChanceDecreaseWhenPenetrated = 0;

        public float maxAngleToAutoFire = 3f;

        public float maxAngleToHelpAim = 3f;

        [FoldoutGroup("Trap")][ReadOnly][Tooltip("Next time when this trap will be able to shoot.")]
        public float nextFireTime;

        public float nextCanResetRotationTime;
        
        public Entity playerForcedAttackTarget;
        
        public override void Awake()
        {
            base.Awake();
            Initialize();
            muzzle = transform.Find("Muzzle");

            if (ammo < ammoConsumedOnShot)
            {
                SetUnloaded();
            }

            if (loadedAmmoEffect == null)
            {
                loadedAmmoEffect = selectedAmmoEffect;
            }
        }

        protected virtual void Initialize()
        {
            Ai = new BaseAi(this, 0f);
            Ai.Modules = new List<AiModule>();

            Ai.Modules.Add(new TrapTargetAttackClosest(0.2f, maxTriggerDistanceFromTrap, true, () => CanAutoAim(), originalRotation, CanAutoAttack, false, GetTargetPriority()));
        }

        protected virtual TrapTargetAttackClosest.TargetPriority GetTargetPriority()
        {
            return TrapTargetAttackClosest.TargetPriority.ClosestFirst;
        }

        protected virtual bool CanAutoAttack(Entity target)
        {
            return true;
        }

        public override bool CanRotateToRotationTarget()
        {
            return CanAutoAim() && (Gamesystem.Instance.upgradableConstants.automaticTrapReload || assignedWorkers.Count > 0);
        }

        public override void DoFixedUpdate()
        {
            base.DoFixedUpdate();

            if (CanAutoAim())
            {
                if (attackTarget != null)
                {
                    if (CanFire(Vector3.zero))
                    {
                        Fire(attackTarget.GetPosition(), attackTarget);
                    }
                }
            }
            else if (IsTriggered && isAlive)
            {
                SetRotationTarget(null);
                if (CanFire(Vector3.zero))
                {
                    var firstTarget = GetFirstTargetToHit();
                    if (firstTarget != null)
                    {
                        Fire(firstTarget.GetPosition(), firstTarget);
                    }
                }
            }

            if ((attackTarget == null || !CanAutoAim()) && Time.time > nextCanResetRotationTime)
            {
                Quaternion nextRotation;
                if (hasRb)
                {
                    nextRotation = Quaternion.RotateTowards(this.rb.transform.rotation, originalRotation, rotationSpeed * Time.fixedDeltaTime);
                    SetRotation(nextRotation);
                }
                else
                {
                    nextRotation = Quaternion.RotateTowards(this.transform.rotation, originalRotation, rotationSpeed * Time.fixedDeltaTime);
                    SetTransformRotation(nextRotation);
                }
            }
        }
        
        /*public override void Update()
        {
            base.Update();

            /*if (CanAutoAim())
            {
                if (attackTarget != null)
                {
                    if (CanFire(Vector3.zero))
                    {
                        Fire(attackTarget.GetPosition());
                    }
                }
            }
            else if (IsTriggered && isAlive)
            {
                SetRotationTarget(null);
                if (CanFire(Vector3.zero))
                {
                    Fire(GetFirstTargetToHit());
                }
            }#1#
        }*/

        public Entity GetFirstTargetToHit()
        {
            if (triggeredBy.Count > 0)
            {
                var trapPos = GetPosition();
                float minDistance = float.MaxValue;
                Entity closestTriggeredBy = null;

                for (int i = 0; i < triggeredBy.Count; i++)
                {
                    var triggerer = triggeredBy[i];

                    var entity = triggerer.gameObject.GetEntity();

                    if (entity is Character character && !IsFriendly(character))
                    {
                        var dist2 = Utils.Dist2(trapPos, triggerer.gameObject.transform.position);
                        if (dist2 < minDistance)
                        {
                            minDistance = dist2;
                            closestTriggeredBy = entity;
                        }
                    }
                }

                if (closestTriggeredBy != null)
                {
                    return closestTriggeredBy;
                }
            }

            return null;
        }

        public virtual bool CanAutoAim()
        {
            return canAutoAim; // && operatedBy != null;
        }

        public override bool CanReload()
        {
            return ammo < ammoConsumedOnShot;
        }

        public bool IsReloaded = false;
        
        public override void Reload(bool sendMsg)
        {
            base.Reload(sendMsg);
            isReloading = true;
            var reloaded = false;

            if (selectedAmmoEffect != null)
            {
                ammo = maxAmmo;
                loadedAmmoEffect = selectedAmmoEffect;
                reloaded = true;
            }

            this.IsReloaded = reloaded;
        }

        public virtual bool NeedsToBuyAmmo()
        {
            return true;
        }

        public override bool HasResourcesToReload(bool createNotification)
        {
            if (!NeedsToBuyAmmo()) return true;
            return true;
        }

        public virtual Vector3 GetMuzzleForProjectilePosition(int index)
        {
            return muzzle != null ? muzzle.position : GetPosition();
        }
        
        public virtual Vector3 GetMuzzleForEffectPosition(int index)
        {
            return muzzle != null ? muzzle.position : GetPosition();
        }

        /// <summary>
        /// fire this trap on the specified target
        /// </summary>
        public virtual void Fire(Vector3 target, Entity targetEntity)
        {
            var angle = -((fireSpreadDegrees * projectilesShot) / 2f - (fireSpreadDegrees / 2f));
            
            for (int i = 0; i < projectilesShot; i++)
            {
                var muzzle = this.GetMuzzleForProjectilePosition(i);

                if (ammo >= ammoConsumedOnShot)
                {
                    //TODO pass target
                    FireOneProjectile(target, angle, muzzle, angle < 0.1f ? targetEntity : null);
                    ammo -= ammoConsumedOnShot;
                }
                
                Debug.Log("angle " + angle);

                angle += fireSpreadDegrees;
            }

            PlaySound(hasSilencedSound ? shotSoundSilenced : shotSound);

            PlayShootingEffect();

            EmitSound(shootEmitNoiseIntensity, 20f);
            nextFireTime = Time.time + fireInterval;

            if (ammo < ammoConsumedOnShot)
            {
                SetUnloaded();
            }
        }

        public virtual void PlayShootingEffect()
        {
            if(shootingEffect != null)
            {
                shootingEffect.transform.position = GetMuzzleForEffectPosition(0);
                shootingEffect.Play();
            }
        }

        public virtual void ApplyProjectileProperties(Projectile projectile)
        {

        }

        public virtual void OnProjectileHit(Entity targetEntity, bool isCritical, GameResource projectileProjectileType)
        {

        }

        private void FireOneProjectile(Vector3 target, float angle, Vector3 pos, Entity targetEntity=null)
        {
            var projectilePrefab = loadedAmmoEffect.projectilePrefab;
            var projectileInstance = PoolManager.Pools[Pools.Projectiles].Spawn(projectilePrefab, pos, this.transform.rotation, null).gameObject;
            var projectile = projectileInstance.GetComponent<Projectile>();

            projectile.Initialize();
            projectile.team = this.team;
            projectile.owner = this;
            projectile.attackType = attackType;
            projectile.damage = projectileDamage;
            projectile.critRate = projectileCriticalRate;
            projectile.pierceChance = this.projectilePierceChance;
            projectile.pierceMaxCount = this.projectilePierceMaxCount;
            projectile.pierceChanceDecreaseWhenPenetrated = this.projectilePierceChanceDecreaseWhenPenetrated;
            projectile.projectileAmmoEffect = this.loadedAmmoEffect;

            if (projectileForceApply.HasValue)
            {
                projectile.forceApply = projectileForceApply.Value;
            }

            loadedAmmoEffect.ApplyProjectileProperties(projectile);
            ApplyProjectileProperties(projectile);

            projectile.onHitAction = (targetEntity, isCritical) =>
            {
                OnProjectileHit(targetEntity, isCritical, projectile.projectileType);
            };
            
            projectile.ResetIgnoredColliders();
            
            projectile.IgnoreCollider(triggerCollider);
            if (parentEntity != null)
            {
                projectile.IgnoreCollider(parentEntity.GetComponent<Collider2D>());

                if (parentEntity.GetEntity() is Wall wall)
                {
                    foreach (Wall neighbourWall in wall.neighbourWalls)
                    {
                        if (IsNextToTrap(neighbourWall))
                        {
                            projectile.IgnoreCollider(neighbourWall.physicsCollider);
                        }
                    }
                }
            }

            Vector3 direction;
            var projectileRotation = Quaternion.Euler(new Vector3(0, 0, angle));

            if (target == Vector3.zero)
            {
                direction = GetForwardVector(angle);
            }
            else
            {
                Quaternion newRotation = Quaternion.LookRotation(pos - target, Vector3.forward);
                newRotation.x = 0;
                newRotation.y = 0;
                projectile.transform.rotation = newRotation;
                direction = (projectileRotation * (target - pos).normalized);
            }

            projectile.transform.rotation *= projectileRotation;

            var projectileSpeed = ((projectileVelocity ?? projectile.speed) + (projectileVelocityAdd));
            if (projectile.usePhysics)
            {
                projectile.ShootPhysics(direction * projectileSpeed);
            }
            else
            {
                projectile.ShootInterpolate(projectileSpeed, direction, targetEntity);
            }
        }

        private bool IsNextToTrap(Wall wall)
        {
            var angle = Math.Abs(Utils.AngleToTarget(originalRotation, this.GetPosition(), wall.GetPosition()));
            return angle <= 91 && angle >= 89;
        }

        public virtual bool CanFire(Vector3 target)
        {
            if (attackTarget != null)
            {
                var angleToAttackTarget = Math.Abs(Utils.AngleToTarget(this.transform.rotation, GetPosition(), attackTarget.GetPosition()));

                if (angleToAttackTarget > maxAngleToHelpAim)
                {
                    //Debug.Log($"Cannot fire! Angle {angleToAttackTarget}");
                    return false;
                }
            }

            return isAlive && ammo >= ammoConsumedOnShot && Time.time > nextFireTime;
        }
        
        public override bool OnRightClickWhileSelected()
        {
            var position = Utils.GetMousePosition();
            var objectsAt = Utils.GetObjectsAtPosition(position, 0.2f);
            foreach (Collider2D coll in objectsAt)
            {
                if (coll != null && coll.gameObject != null)
                {
                    var entity = coll.gameObject.GetEntity();
                    if (entity != null && entity.isAlive && !entity.IsFriendly(this))
                    {
                        playerForcedAttackTarget = entity;
                        //TODO better visualisation
                    }
                }
            }

            return true;
        }

        public override IEnumerable<ContextAction> GetContextMenuActions()
        {
            return base.GetContextMenuActions().Union(
                new List<ContextAction>()
                {
                    new ContextAction
                    {
                        Label = "Rotate left",
                        Action = (e) =>
                        {
                            transform.Rotate(0, 0, 90);
                            Refresh();
                        },
                        Icon = Gamesystem.References.rotateLeftIcon
                    },
                    new ContextAction
                    {
                        Label = "Rotate right",
                        Action = (e) =>
                        {
                            transform.Rotate(0, 0, 90);
                            Refresh();
                        },
                        Icon = Gamesystem.References.rotateRightIcon
                    },
                    new ContextAction
                    {
                        Label = "Change trigger",
                        Action = (e) =>
                        {
                            Gamesystem.Instance.MapEditor.StartSettingTrigger(this);
                        },
                        closeInfoWindowAfterClick = true,
                        Icon = Gamesystem.References.changeTriggerIcon
                    },
                    new ContextAction
                    {
                        Label = "Reset trigger",
                        Action = (e) =>
                        {
                            InitDefaultTrapTiles();
                        },
                        closeInfoWindowAfterClick = true,
                        Icon = Gamesystem.References.changeTriggerIcon
                    }
                });
        }
        public override string GetUiStatsDescription()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"HP: {hp} / {maxHp}");
            sb.AppendLine($"Ammo: {ammo} / {maxAmmo}");
            return sb.ToString();
        }

        public override Entity GetAttackThisEntity()
        {
            return this.parentEntity?.GetEntity() ?? this;
        }

        protected override YieldInstruction GetHoverSelectorLoopWaiter()
        {
            return null;
        }

        public override Func<Vector3, Vector3, List<Action>> GetPlaceholderVisualiseShapesDraws()
        {
            return (placeholderPos, placeholderHeading) =>
            {
                if (canAutoAim)
                {
                    var heading = Utils.GetHeading(placeholderHeading, Utils.PingBetweenAngles(maxAngleToAutoFire, 30));
                    var heading1 = Utils.GetHeading(placeholderHeading, maxAngleToAutoFire);
                    var heading2 = Utils.GetHeading(placeholderHeading, -maxAngleToAutoFire);

                    Action action1 = () => Shapes.Draw.LineDashed(placeholderPos, placeholderPos + heading1 * maxTriggerDistanceFromTrap);
                    Action action2 = () => Shapes.Draw.LineDashed(placeholderPos, placeholderPos + heading2 * maxTriggerDistanceFromTrap);
                    Action action3 = () => Shapes.Draw.Line(placeholderPos, placeholderPos + heading*maxTriggerDistanceFromTrap);

                    return new List<Action>() { action1, action2, action3 };
                }
                else
                {
                    var perpendicular = Utils.GetPerpendicularVector(placeholderHeading).normalized;
                    var borderFrom1 = placeholderPos - perpendicular * (physicalSize / 2f);
                    var borderFrom2 = placeholderPos + perpendicular * (physicalSize / 2f);
                    var angle = -((fireSpreadDegrees * projectilesShot) / 2f - (fireSpreadDegrees / 2f));

                    List<Action> actions = new List<Action>();

                    for (int i = 0; i < projectilesShot; i++)
                    {
                        var heading = Utils.GetHeading(placeholderHeading, angle);
                        actions.Add(() => Shapes.Draw.Line(placeholderPos, placeholderPos + heading * maxTriggerDistanceFromTrap));
                        angle += fireSpreadDegrees;
                    }

                    actions.Add(() => Shapes.Draw.LineDashed(borderFrom1, borderFrom1 + placeholderHeading*maxTriggerDistanceFromTrap));
                    actions.Add(() => Shapes.Draw.LineDashed(borderFrom2, borderFrom2 + placeholderHeading*maxTriggerDistanceFromTrap));

                    return actions;
                }
            };
        }

        public override Func<Vector3, Vector3, List<Vector3Int>> GetPlaceholderVisualiseTilesArea()
        {
            return null;
        }

        protected override IEnumerator OnHoverSelectedTick()
        {
            if (canAutoAim)
            {
                var pos = this.gameObject.transform.position;
                var headingLeft = pos + GetForwardVector(originalRotation, -maxAngleToAutoFire) * maxTriggerDistanceFromTrap;
                var headingRight = pos + GetForwardVector(originalRotation, maxAngleToAutoFire) * maxTriggerDistanceFromTrap;

                ShapesDrawer.Draw(() => Shapes.Draw.LineDashed(pos, headingLeft, Color.gray), 0.1f, this.gameObject, false, GetEntityId() + NotificationConstants.VisualiseTrapAim.ToString());
                ShapesDrawer.Draw(() => Shapes.Draw.LineDashed(pos, headingRight, Color.gray), 0.1f, this.gameObject, false, GetEntityId() + NotificationConstants.VisualiseTrapAim2.ToString());
            }
                
            return null;
        }

        protected override void OnHoverSelectedStop()
        {
            ShapesDrawer.Remove(GetEntityId() + NotificationConstants.VisualiseTrapAim.ToString(), false);
            ShapesDrawer.Remove(GetEntityId() + NotificationConstants.VisualiseTrapAim2.ToString(), false);
        }
    }
}
