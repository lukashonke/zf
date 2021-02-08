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
using Assets._ProjectGama.Scripts.Data.Upgrades.ArrowTraps;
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

        public GameResource loadedAmmo;

        [JsonProperty] [FoldoutGroup("Trap")] [Tooltip("How much ammo is consumed when shot.")]
        public int ammoConsumedOnShot = 1;

        [JsonProperty][FoldoutGroup("Trap")][Tooltip("Per shot, how many projectiles are fired.")]
        public int projectilesShot = 1;

        [JsonProperty] [FoldoutGroup("Trap")] [Tooltip("TODO")]
        public int projectileDamage = 30;

        [JsonProperty] [FoldoutGroup("Trap")] [Tooltip("If null = uses projectile's default")]
        public int? projectileVelocity = null;

        [JsonProperty] [FoldoutGroup("Trap")] [Tooltip("If null = uses projectile's default")]
        public int? projectileForceApply = null;

        [JsonProperty] [FoldoutGroup("Trap")] [Tooltip("TODO")]
        public int projectileCriticalRate = 300;

        public float autoshootAngle = 60f;

        public int projectileApplyBleedChance;
        public int projectileApplyBleedDamagePerTick;
        public float projectileBleedIntervalSec;
        public float projectileBleedDuration;

        public float chanceProjectileCollideWithDeadBodyMul = 1;

        public int shootEmitNoiseIntensity = 0;

        [JsonProperty][FoldoutGroup("Trap")][Tooltip("Chance that a projectile fired by this trap will pierce its target and continue.")]
        public int projectilePierceChance = 0;
        [JsonProperty][FoldoutGroup("Trap")][Tooltip("Max number of enemies that can be hit by this projectile.")]
        public int projectilePierceMaxCount = 1;
        [JsonProperty][FoldoutGroup("Trap")][Tooltip("When an enemy is pierced by this projectile, how much is the chance of piercing decreased if it hits another enemy.")]
        public int projectilePierceChanceDecreaseWhenPenetrated = 0;

        public float maxAngleToAutoFire = 3f;

        [FoldoutGroup("Trap")][ReadOnly][Tooltip("Next time when this trap will be able to shoot.")]
        public float nextFireTime;

        // TODO Tooltips
        [FoldoutGroup("Trap")] [Tooltip("Chance to apply stun")] public int stunChance = 0;
        [FoldoutGroup("Trap")] public float stunDuration = 10f;

        [FoldoutGroup("Trap")] [Tooltip("0.1f = 10% weakness to damage")] public float applyDamageWeaknessStrength = 0;
        [FoldoutGroup("Trap")] [Tooltip("Chance to apply damage weakness")] public int applyDamageWeaknessChance = 0;
        [FoldoutGroup("Trap")] [Tooltip("In seconds")] public float applyDamageWeaknessDuration = 0;

        protected List<GameResource> ammoTypes = new List<GameResource>();

        public ShootingTrap()
        {
            
        }

        public override void Awake()
        {
            base.Awake();

            Initialize();
            Reload(false);

            muzzle = transform.Find("Muzzle");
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

        public override void Reload(bool sendMsg)
        {
            base.Reload(sendMsg);

            bool reloaded = false;

            foreach (GameResource type in GetProjectileResource())
            {
                var ammoType = type.GetAmmo();

                var boughtRounds = NeedsToBuyAmmo() && !ammoType.IsInfinite() ? Gamesystem.Instance.Status.GetAmmo(type, maxAmmo, maxAmmo, out int price) : maxAmmo;
                if (boughtRounds > 0)
                {
                    ammo = boughtRounds;
                    loadedAmmo = type;
                    if (sendMsg) Gamesystem.Instance.GamespaceCanvas.AddMessage(GetPosition(), "Reloaded", 1f);

                    reloaded = true;

                    break;
                }
            }

            if (!reloaded)
            {
                if (sendMsg) Gamesystem.Instance.GamespaceCanvas.AddMessage(GetPosition(), "No ammo!", 1f);
            }
        }

        public virtual bool NeedsToBuyAmmo()
        {
            return true;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();

            if (attackTarget == null || !CanAutoAim())
            {
                Quaternion nextRotation;
                if (rb != null)
                {
                    nextRotation = Quaternion.RotateTowards(this.rb.transform.rotation, originalRotation, rotationSpeed * Time.deltaTime);
                    SetRotation(nextRotation);
                }
                else
                {
                    nextRotation = Quaternion.RotateTowards(this.transform.rotation, originalRotation, rotationSpeed * Time.deltaTime);
                    SetTransformRotation(nextRotation);
                }
            }
        }

        /// <summary>
        /// 1st is the main priority ammo
        /// </summary>
        /// <returns></returns>
        public List<GameResource> GetProjectileResource()
        {
            return ammoTypes;
        }

        public override void Update()
        {
            base.Update();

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

        private bool shotingNoAmmoNotification;

        public override bool HasResourcesToReload(bool createNotification)
        {
            if (!NeedsToBuyAmmo()) return true;

            bool canReload = false;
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

            return canReload;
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
        }

        public virtual void ApplyProjectileProperties(Projectile projectile)
        {

        }

        public virtual void OnProjectileHit(Entity targetEntity, bool isCritical, GameResource projectileProjectileType)
        {
            if (targetEntity is Character character)
            {
                var ammo = projectileProjectileType.GetAmmo();
                
                if (Utils.ChanceCheck(stunChance))
                {
                    var duration = this.stunDuration;

                    ammo?.GetDuration(DebuffType.Stun, duration);

                    character.ReceiveStun(duration);

                    if (Utils.ChanceCheck(applyDamageWeaknessChance))
                    {
                        character.AddDamageModifier(new DamageResistance(Time.time + applyDamageWeaknessDuration, -applyDamageWeaknessStrength));
                    }
                }

                if (Utils.ChanceCheck(projectileApplyBleedChance))
                {
                    var duration = projectileBleedDuration;

                    ammo?.GetDuration(DebuffType.Bleed, duration);

                    character.SetBleeding(true, Time.time + duration, projectileApplyBleedDamagePerTick, projectileBleedIntervalSec);
                }
            }
        }

        private void FireOneProjectile(Vector3 target, float angle)
        {
            var projectilePrefab = this.projectiles[loadedAmmo];

            var pos = this.GetPosition();

            var projectileInstance = PoolManager.Pools[Pools.Projectiles].Spawn(projectilePrefab, pos, this.transform.rotation, null).gameObject;

            var rb = projectileInstance.GetComponent<Rigidbody2D>();
            var arrowCollider = projectileInstance.GetComponent<Collider2D>();
            var projectile = projectileInstance.GetComponent<Projectile>();


            projectile.team = this.team;
            projectile.owner = this;

            projectile.damage = projectileDamage;
            projectile.critRate = projectileCriticalRate;

            projectile.pierceChance = this.projectilePierceChance;
            projectile.pierceMaxCount = this.projectilePierceMaxCount;
            projectile.pierceChanceDecreaseWhenPenetrated = this.projectilePierceChanceDecreaseWhenPenetrated;

            ApplyProjectileProperties(projectile);

            projectile.onHitAction = (targetEntity, isCritical) =>
            {
                OnProjectileHit(targetEntity, isCritical, projectile.projectileType);
            };

            if (projectileForceApply.HasValue)
            {
                projectile.forceApply = projectileForceApply.Value;
            }

            Physics2D.IgnoreCollision(arrowCollider, this.GetComponent<Collider2D>());
            if (parentEntity != null)
            {
                Physics2D.IgnoreCollision(arrowCollider, this.parentEntity.GetComponent<Collider2D>());

                if (parentEntity.GetEntity() is Wall wall)
                {
                    foreach (Wall neighbourWall in wall.neighbourWalls)
                    {
                        if (IsNextToTrap(neighbourWall))
                        {
                            Physics2D.IgnoreCollision(arrowCollider, neighbourWall.physicsCollider);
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

            rb.velocity = direction * (projectileVelocity ?? projectile.speed);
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

                if (angleToAttackTarget > maxAngleToAutoFire)
                {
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
