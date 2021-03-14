using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common.DamageModifiers;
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
        [FoldoutGroup("References")][Tooltip("Projectile fired by this trap.")]
        public Dictionary<GameResource, GameObject> projectiles;

        public Transform muzzle;

        public ParticleSystem shootingEffect;

        [SoundGroup] [FoldoutGroup("Sounds")] [Tooltip("TODO")]
        public string shotSound; 

        [SoundGroup] [FoldoutGroup("Sounds")] [Tooltip("TODO")]
        public string shotSoundSilenced;

        public bool hasSilencedSound = false;

        public bool canAutoAim = false;

        [JsonProperty][FoldoutGroup("Trap")][Tooltip("Max rate of fire of this trap (doesn't include reload duration).")]
        public float fireInterval = 1f;
        [JsonProperty][FoldoutGroup("Trap")][Tooltip("Random degree number that is added or subtracted from the aiming direction. Higher value means higher random spread of fired projectiles.")]
        public float fireSpreadDegrees = 1;

        [JsonProperty][FoldoutGroup("Trap")][Tooltip("Max number of projectiles loaded into this trap.")]
        public int maxAmmo = 1;
        [JsonProperty][FoldoutGroup("Trap")][Tooltip("Current number of projectiles loaded into this trap.")]
        public int ammo;

        public GameResource loadedAmmoType;
        public BaseAmmoEffect loadedAmmoEffect;

        [JsonProperty] [FoldoutGroup("Trap")] [Tooltip("How much ammo is consumed when shot.")]
        public int ammoConsumedOnShot = 1;

        [JsonProperty][FoldoutGroup("Trap")][Tooltip("Per shot, how many projectiles are fired.")]
        public int projectilesShot = 1;

        [JsonProperty] [FoldoutGroup("Trap")] [Tooltip("TODO")]
        public int projectileDamage = 30;

        [JsonProperty] [FoldoutGroup("Trap")] [Tooltip("If null = uses projectile's default")]
        public int? projectileVelocity = null;

        public int projectileVelocityAdd = 0;

        [JsonProperty] [FoldoutGroup("Trap")] [Tooltip("If null = uses projectile's default")]
        public int? projectileForceApply = null;

        [JsonProperty] [FoldoutGroup("Trap")] [Tooltip("TODO")]
        public int projectileCriticalRate = 300;

        public float chanceProjectileCollideWithDeadBodyMul = 1;

        public int shootEmitNoiseIntensity = 0;

        [JsonProperty][FoldoutGroup("Trap")][Tooltip("Chance that a projectile fired by this trap will pierce its target and continue.")]
        public int projectilePierceChance = 0;
        [JsonProperty][FoldoutGroup("Trap")][Tooltip("Max number of enemies that can be hit by this projectile.")]
        public int projectilePierceMaxCount = 1;
        [JsonProperty][FoldoutGroup("Trap")][Tooltip("When an enemy is pierced by this projectile, how much is the chance of piercing decreased if it hits another enemy.")]
        public int projectilePierceChanceDecreaseWhenPenetrated = 0;

        public float maxAngleToAutoFire = 3f;

        public float maxAngleToHelpAim = 3f;

        [FoldoutGroup("Trap")][ReadOnly][Tooltip("Next time when this trap will be able to shoot.")]
        public float nextFireTime;

        public float nextCanResetRotationTime;

        public ShootingTrap()
        {
            
        }

        public override void Awake()
        {
            base.Awake();

            Initialize();
            //Reload(false);

            muzzle = transform.Find("Muzzle");

            if (ammo < ammoConsumedOnShot)
            {
                SetUnloaded();
            }
        }

        protected virtual void Initialize()
        {
            Ai = new BaseAi(this, 0f);
            Ai.Modules = new List<AiModule>();

            Ai.Modules.Add(new TrapTargetAttackClosest(0.2f, maxTriggerDistanceFromTrap, true, () => CanAutoAim(), originalRotation, CanAutoAttack, false, TrapTargetAttackClosest.TargetPriority.ClosestFirst));
        }

        protected virtual bool CanAutoAttack(Entity target)
        {
            return true;
        }

        public override bool CanRotateToRotationTarget()
        {
            return CanAutoAim() && assignedWorkers.Count > 0;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();

            if (CanAutoAim())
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
            }

            if ((attackTarget == null || !CanAutoAim()) && Time.time > nextCanResetRotationTime)
            {
                Quaternion nextRotation;
                if (rb != null)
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
        
        public override void Update()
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
            }*/
        }

        public Vector3 GetFirstTargetToHit()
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
                    return closestTriggeredBy.GetPosition();
                }
            }

            return Vector3.zero;
        }

        public virtual bool CanAutoAim()
        {
            return canAutoAim; // && operatedBy != null;
        }

        public override bool CanReload()
        {
            return ammo < ammoConsumedOnShot;
        }

        //private bool shotingNoAmmoNotification;

        public override void Reload(bool sendMsg)
        {
            base.Reload(sendMsg);

            bool reloaded = false;

            if (selectedAmmoEffect != null)
            {
                var amount = selectedAmmoEffect.GetCostResourceAmount() * maxAmmo;
                var rounds = NeedsToBuyAmmo() ? Gamesystem.Instance.Status.GetAmmo(selectedAmmoEffect.GetCostResourceType(),
                    amount, amount,
                    out _) : maxAmmo;

                if (rounds > 0) // can afford special ammo effect?
                {
                    ammo = maxAmmo;
                    loadedAmmoType = selectedAmmoEffect.GetCostResourceType();
                    loadedAmmoEffect = selectedAmmoEffect;

                    reloaded = true;

                    //if (sendMsg) Gamesystem.Instance.GamespaceCanvas.AddMessage(GetPosition(), "Reloaded", 1f);
                }
                else
                {
                    ammo = maxAmmo;

                    loadedAmmoType = GetDefaultAmmoType();
                    loadedAmmoEffect = GetDefaultAmmoEffect();

                    reloaded = true;
                }
            }
            else
            {
                ammo = maxAmmo;

                loadedAmmoType = GetDefaultAmmoType();
                loadedAmmoEffect = GetDefaultAmmoEffect();

                reloaded = true;
            }

            if (!reloaded)
            {
                //if (sendMsg) Gamesystem.Instance.GamespaceCanvas.AddMessage(GetPosition(), "No ammo!", 1f);
            }
        }

        public virtual bool NeedsToBuyAmmo()
        {
            return true;
        }

        public override bool HasResourcesToReload(bool createNotification)
        {
            if (!NeedsToBuyAmmo()) return true;

            /*bool canReload = false;
            foreach (GameResource resource in GetProjectileResource())
            {
                var ammoType = resource.GetAmmo();

                if (ammoType.IsInfinite())
                {
                    canReload = true;
                }
                else
                {
                    canReload = Gamesystem.Instance.Status.HasAmmo(resource, maxAmmo);
                }

                if (canReload)
                {
                    break;
                }
            }

            int id = ("trap_outof" + GetProjectileResource()).GetHashCode();
            if (!canReload)
            {
                shotingNoAmmoNotification = true;
                var resource = GetProjectileResource().Last();
                Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Warning, id, $"Out of {resource.GetResourceUiName()}!", "One or more traps cannot operate.", 10f, resource.GetResourceIcon());
            }
            else if(shotingNoAmmoNotification)
            {
                Gamesystem.Instance.NotificationSystem.RemoveNotification(id);
                shotingNoAmmoNotification = false;
            }

            return canReload;*/

            return true;
        }

        public virtual Vector3 GetMuzzlePosition()
        {
            return muzzle != null ? muzzle.position : GetPosition();
        }

        /// <summary>
        /// fire this trap on the specified target
        /// </summary>
        public virtual void Fire(Vector3 target)
        {
            Debug.DrawLine(GetPosition(), target, Color.blue, 2f);

            var angle = -((fireSpreadDegrees * projectilesShot) / 2f - (fireSpreadDegrees / 2f));

            for (int i = 0; i < projectilesShot; i++)
            {
                if (ammo >= ammoConsumedOnShot)
                {
                    FireOneProjectile(target, angle);
                    ammo -= ammoConsumedOnShot;
                }

                angle += fireSpreadDegrees;
            }

            PlaySound(hasSilencedSound ? shotSoundSilenced : shotSound);

            if(shootingEffect != null)
            {
                shootingEffect.Play();
            }

            EmitSound(shootEmitNoiseIntensity, 20f);

            nextFireTime = Time.time + fireInterval;

            if (ammo < ammoConsumedOnShot)
            {
                SetUnloaded();
            }
        }

        public virtual void ApplyProjectileProperties(Projectile projectile)
        {

        }

        public virtual void OnProjectileHit(Entity targetEntity, bool isCritical, GameResource projectileProjectileType)
        {

        }

        private void FireOneProjectile(Vector3 target, float angle)
        {
            var projectilePrefab = this.projectiles[loadedAmmoType];

            var pos = this.GetPosition();

            var projectileInstance = PoolManager.Pools[Pools.Projectiles].Spawn(projectilePrefab, pos, this.transform.rotation, null).gameObject;

            var rb = projectileInstance.GetComponent<Rigidbody2D>();
            var arrowCollider = projectileInstance.GetComponent<Collider2D>();
            var projectile = projectileInstance.GetComponent<Projectile>();

            projectile.Initialize();

            projectile.team = this.team;
            projectile.owner = this;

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

            loadedAmmoEffect?.ApplyProjectileProperties(projectile);
            ApplyProjectileProperties(projectile);

            projectile.onHitAction = (targetEntity, isCritical) =>
            {
                OnProjectileHit(targetEntity, isCritical, projectile.projectileType);
            };
            
            projectile.ResetIgnoredColliders();

            projectile.IgnoreCollider(this.GetComponent<Collider2D>());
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

                rb.transform.rotation = newRotation;

                direction = (projectileRotation * (target - pos).normalized);
            }

            rb.transform.rotation *= projectileRotation;

            rb.velocity = direction * ((projectileVelocity ?? projectile.speed) + (projectileVelocityAdd));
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
                    Debug.Log($"Cannot fire! Angle {angleToAttackTarget}");
                    return false;
                }
            }

            return isAlive && ammo >= ammoConsumedOnShot && Time.time > nextFireTime;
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
            /*if (ammoConsumedOnShot > 1)
            {
                sb.AppendLine($"Consumes {ammoConsumedOnShot} ammo.");
            }*/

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

        public abstract GameResource GetDefaultAmmoType();

        public override Func<Vector3, Vector3, List<Action>> GetPlaceholderVisualiseShapesDraws()
        {
            return (placeholderPos, placeholderHeading) =>
            {
                if (canAutoAim)
                {
                    var heading = Utils.GetHeading(placeholderHeading, Utils.PingBetweenAngles(maxAngleToAutoFire, 20));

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
            //return GetDefaultTriggerTilesFunc();
        }

        protected override IEnumerator OnHoverSelectedTick()
        {
            //if (IsSelectedByPlayer || onEntityInfoOpened)
            {
                if (canAutoAim)
                {
                    var pos = this.gameObject.transform.position;

                    var headingLeft = pos + GetForwardVector(-45) * maxTriggerDistanceFromTrap;

                    var headingRight = pos + GetForwardVector(45) * maxTriggerDistanceFromTrap;

                    ShapesDrawer.Draw(() => Shapes.Draw.LineDashed(pos, headingLeft, Color.gray), 0.1f, this.gameObject, false, NotificationConstants.VisualiseTrapAim.ToString());
                    ShapesDrawer.Draw(() => Shapes.Draw.LineDashed(pos, headingRight, Color.gray), 0.1f, this.gameObject, false, NotificationConstants.VisualiseTrapAim2.ToString());
                }
            }

            return null;
        }

        protected override void OnHoverSelectedStop()
        {
            ShapesDrawer.Remove(NotificationConstants.VisualiseTrapAim.ToString(), false);
            ShapesDrawer.Remove(NotificationConstants.VisualiseTrapAim2.ToString(), false);
        }
    }
}
