using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Data.Ai;
using Assets._ProjectGama.Scripts.Data.Ai.Modules;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Interfaces;
using Assets._ProjectGama.Scripts.Mono.Actions;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Util;
using DarkTonic.MasterAudio;
using Newtonsoft.Json;
using PathologicalGames;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Tilemaps;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Traps
{
    [JsonObject(MemberSerialization.OptIn)]
    public class SpreadArrowTrap : ReloadingTrap, ICanFire
    {
        [FoldoutGroup("References")][Tooltip("Projectile fired by this trap.")]
        public GameObject arrow;

        [SoundGroup] [FoldoutGroup("Sounds")] [Tooltip("TODO")] public string shotSound;

        [JsonProperty][FoldoutGroup("Trap")][Tooltip("Max rate of fire of this trap (doesn't include reload duration).")]
        public float fireInterval = 1f;
        [JsonProperty][FoldoutGroup("Trap")][Tooltip("Random degree number that is added or subtracted from the aiming direction. Higher value means higher random spread of fired projectiles.")]
        public float fireSpreadDegrees = 1;

        [JsonProperty] [FoldoutGroup("Trap")] [Tooltip("Max number of projectiles loaded into this trap.")]
        public int maxAmmo;
        [JsonProperty][FoldoutGroup("Trap")][Tooltip("Current number of projectiles loaded into this trap.")]
        public int ammo;

        [JsonProperty][FoldoutGroup("Trap")][Tooltip("Per shot, how many projectiles are fired.")]
        public int arrowsShot = 8;

        [JsonProperty][FoldoutGroup("Trap")][Tooltip("Chance that a projectile fired by this trap will pierce its target and continue.")]
        public int arrowPierceChance = 0;
        [JsonProperty][FoldoutGroup("Trap")][Tooltip("Max number of enemies that can be hit by this projectile.")]
        public int arrowPierceMaxCount = 0;
        [JsonProperty][FoldoutGroup("Trap")][Tooltip("When an enemy is pierced by this projectile, how much is the chance of piercing decreased if it hits another enemy.")]
        public int arrowPierceChanceDecreaseWhenPenetrated = 0;

        [FoldoutGroup("Trap")][ReadOnly][Tooltip("Next time when this trap will be able to shoot.")]
        public float nextFireTime;

        [JsonProperty][FoldoutGroup("Trap")][Tooltip("Tiles in this distance from the trap will be triggers of this trap, by default when the trap is built.")]
        public int defaultColliderRange = 2;

        public SpreadArrowTrap()
        {
            
        }

        public override void Awake()
        {
            base.Awake();

            Initialize();
            //Reload(false);
        }

        private void Initialize()
        {
            Ai = new BaseAi(this, 0f);
            Ai.Modules = new List<AiModule>();
        }

        public override Func<Vector3, Vector3, List<Vector3Int>> GetDefaultTriggerTilesFunc()
        {
            int defaultColliderRange = this.defaultColliderRange;

            return (trapPosition, heading) =>
            {
                var tilemap = Gamesystem.Instance.StructuresTilemap;

                var trapPos = tilemap.WorldToCell(trapPosition);

                var toCheck = TilemapUtils.GetTilePositionsInRect(trapPos + new Vector3Int(-defaultColliderRange, -defaultColliderRange, 0),
                    trapPos + new Vector3Int(defaultColliderRange, defaultColliderRange, 0), false);

                List<Vector3Int> finalResult = new List<Vector3Int>();

                foreach (var pos in toCheck)
                {
                    if (Utils.CanBuildTrapTrigger(pos, trapPos, -1))
                    {
                        finalResult.Add(pos);
                    }
                }

                return finalResult;
            };
        }

        public override void Reload(bool sendMsg)
        {
            base.Reload(sendMsg);

            var boughtRounds = Gamesystem.Instance.Status.GetAmmo(GameResource.PiercingArrow, maxAmmo, maxAmmo, out int price);

            if (boughtRounds > 0)
            {
                ammo = boughtRounds;

                //if (sendMsg) Gamesystem.Instance.GamespaceCanvas.AddMessage(GetPosition(), "Reloaded", 1f);
            }
            else
            {
                //if (sendMsg) Gamesystem.Instance.GamespaceCanvas.AddMessage(GetPosition(), "No ammo!", 1f);                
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

        public void Fire(Vector3 target)
        {
            int anglePerShot = 360 / arrowsShot;

            for (int i = 0; i < arrowsShot; i++)
            {
                if (ammo > 0)
                {
                    FireOneArrow(target, i * anglePerShot);
                    ammo--;
                }
            }

            PlaySound(shotSound);

            nextFireTime = Time.time + fireInterval;
        }

        private void FireOneArrow(Vector3 target, float angle)
        {
            var arrowInstance = PoolManager.Pools[Pools.Projectiles].Spawn(arrow, this.GetPosition(), this.transform.rotation, null).gameObject;

            var heading = GetForwardVector(angle + Random.Range(-fireSpreadDegrees, fireSpreadDegrees));

            var rb = arrowInstance.GetComponent<Rigidbody2D>();
            var arrowCollider = arrowInstance.GetComponent<Collider2D>();
            var projectile = arrowInstance.GetComponent<Projectile>();

            projectile.Initialize();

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
            rb.SetRotation(angle);
        }

        public bool CanFire(Vector3 target)
        {
            return isAlive && ammo > 0 && Time.time > nextFireTime;
        }

        private static readonly List<Upgrade> availableUpgrades = new List<Upgrade>()
        {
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
                    /*new ContextAction
                    {
                        Label = "Rotate left",
                        Action = (e) =>
                        {
                            transform.Rotate(0, 0, 90);
                            Refresh();
                        },
                        IconPath = "Sprites/Icons/RotateLeft"
                    },
                    new ContextAction
                    {
                        Label = "Rotate right",
                        Action = (e) =>
                        {
                            transform.Rotate(0, 0, 90);
                            Refresh();
                        },
                        IconPath = "Sprites/Icons/RotateRight"
                    },*/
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

        public override string GetEntityUiTitle()
        {
            return $"Spread Crossbow Trap";
        }

        public override string GetUiBriefDescription()
        {
            return "Shoots arrows around itself.";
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
