using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Data.Ai;
using Assets._ProjectGama.Scripts.Data.Ai.Modules;
using Assets._ProjectGama.Scripts.Data.Upgrades.ArrowTraps;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Interfaces;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Newtonsoft.Json;
using PathologicalGames;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Traps
{
    [JsonObject(MemberSerialization.OptIn)]
    public class ArrowTrap : ReloadingTrap, ICanFire
    {
        [FoldoutGroup("References")][PropertyTooltip("Projectile fired by this trap.")]
        public GameObject arrow;

        [JsonProperty][FoldoutGroup("Trap")][PropertyTooltip("Max rate of fire of this trap (doesn't include reload duration).")]
        public float fireInterval = 1f;
        [JsonProperty][FoldoutGroup("Trap")][PropertyTooltip("Random degree number that is added or subtracted from the aiming direction. Higher value means higher random spread of fired projectiles.")]
        public float fireSpreadDegrees = 1;

        [JsonProperty][FoldoutGroup("Trap")][PropertyTooltip("Max number of projectiles loaded into this trap.")]
        public int maxAmmo = 1;
        [JsonProperty][FoldoutGroup("Trap")][PropertyTooltip("Current number of projectiles loaded into this trap.")]
        public int ammo;

        [JsonProperty][FoldoutGroup("Trap")][PropertyTooltip("Per shot, how many projectiles are fired.")]
        public int arrowsShot = 1;

        [JsonProperty][FoldoutGroup("Trap")][PropertyTooltip("Chance that a projectile fired by this trap will pierce its target and continue.")]
        public int arrowPierceChance = 0;
        [JsonProperty][FoldoutGroup("Trap")][PropertyTooltip("Max number of enemies that can be hit by this projectile.")]
        public int arrowPierceMaxCount = 0;
        [JsonProperty][FoldoutGroup("Trap")][PropertyTooltip("When an enemy is pierced by this projectile, how much is the chance of piercing decreased if it hits another enemy.")]
        public int arrowPierceChanceDecreaseWhenPenetrated = 0;

        [FoldoutGroup("Trap")][ReadOnly][PropertyTooltip("Next time when this trap will be able to shoot.")]
        public float nextFireTime;

        public ArrowTrap()
        {
            
        }

        public override void Awake()
        {
            base.Awake();

            Initialize();
            Reload(false);
        }

        private void Initialize()
        {
            Ai = new BaseAi(this, 0f);
            Ai.Modules = new List<AiModule>();
            //Ai.Modules.Add(new FireInIntervalModule(updateInterval));
            //Ai.Modules.Add(new TriggerResetModule(updateInterval));
        }

        public override void Reload(bool sendMsg)
        {
            base.Reload(sendMsg);

            var boughtRounds = Gamesystem.Instance.Status.GetOrBuyAmmo(GameResource.Arrow, maxAmmo, out int price);

            if (boughtRounds > 0)
            {
                ammo = boughtRounds;

                if (sendMsg) Gamesystem.Instance.GamespaceCanvas.AddMessage(GetPosition(), "Reloaded", 1f);
            }
            else
            {
                if (sendMsg) Gamesystem.Instance.GamespaceCanvas.AddMessage(GetPosition(), "No ammo!", 1f);                
            }
        }

        public override void Update()
        {
            base.Update();

            if (IsTriggered && isAlive)
            {
                if (CanFire(Vector3.zero))
                {
                    Fire(Vector3.zero);
                }
            }
        }

        public override bool CanReload()
        {
            return ammo == 0;
        }

        /// <summary>
        /// fire this trap on the specified target
        /// </summary>
        public void Fire(Vector3 target)
        {
            for (int i = 0; i < arrowsShot; i++)
            {
                if (ammo > 0)
                {
                    FireOneArrow(target);
                    ammo--;
                }
            }

            nextFireTime = Time.time + fireInterval;
        }

        private void FireOneArrow(Vector3 target)
        {
            var arrowInstance = PoolManager.Pools[Pools.Projectiles].Spawn(arrow, this.GetPosition(), this.transform.rotation, null).gameObject;

            var heading = GetForwardVector(Random.Range(-fireSpreadDegrees, fireSpreadDegrees));

            var rb = arrowInstance.GetComponent<Rigidbody2D>();
            var arrowCollider = arrowInstance.GetComponent<Collider2D>();
            var projectile = arrowInstance.GetComponent<Projectile>();

            projectile.team = this.team;
            projectile.owner = this;

            projectile.pierceChance = this.arrowPierceChance;
            projectile.pierceMaxCount = this.arrowPierceMaxCount;
            projectile.pierceChanceDecreaseWhenPenetrated = this.arrowPierceChanceDecreaseWhenPenetrated;

            Physics2D.IgnoreCollision(arrowCollider, this.GetComponent<Collider2D>());
            if (parentEntity != null)
            {
                Physics2D.IgnoreCollision(arrowCollider, this.parentEntity.GetComponent<Collider2D>());
            }

            rb.velocity = heading * projectile.speed;
        }

        public void Fire(GameObject target)
        {
            throw new NotImplementedException();
        }

        public bool CanFire(Vector3 target)
        {
            return isAlive && ammo > 0 && Time.time > nextFireTime;
        }

        public bool CanFire(GameObject target)
        {
            throw new NotImplementedException();
        }

        private static readonly List<Upgrade> availableUpgrades = new List<Upgrade>()
        {
            new AmmoMagazineUpgrade(), 
            new LargeAmmoMagazineUpgrade(), 
            new HugeAmmoMagazineUpgrade(), 
            new HeightStabilisatorUpgrade(), 
            new FasterFireUpgrade(),
            new ReloadSpeedUpgrade(),
            new DualshotUpgrade(),
            //new PiercingArrowsUpgrade()
        };

        public override List<Upgrade> GetAvailableUpgrades()
        {
            return availableUpgrades;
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
                        Icon = Gamesystem.Instance.rotateLeftIcon
                    },
                    new ContextAction
                    {
                        Label = "Rotate right",
                        Action = (e) =>
                        {
                            transform.Rotate(0, 0, 90);
                            Refresh();
                        },
                        Icon = Gamesystem.Instance.rotateRightIcon
                    },
                    new ContextAction
                    {
                        Label = "Change trigger",
                        Action = (e) =>
                        {
                            Gamesystem.Instance.MapEditor.StartSettingTrigger(this);
                        },
                        closeInfoWindowAfterClick = true,
                        Icon = Gamesystem.Instance.changeTriggerIcon
                    }
                });
        }

        public override string GetEntityUiTitle()
        {
            return $"Crossbow Trap";
        }

        public override string GetUiBriefDescription()
        {
            return "Shoots arrows in one direction.";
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
    }
}
