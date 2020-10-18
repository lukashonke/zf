using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Data;
using Assets.Scenes.Scripts.Data.Ai;
using Assets.Scenes.Scripts.Data.Ai.Modules;
using Assets.Scenes.Scripts.Data.Ai.Modules.Traps;
using Assets.Scenes.Scripts.Data.Upgrades.ArrowTraps;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Interfaces;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Projectiles;
using Assets.Scenes.Scripts.Util;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Tilemaps;
using Random = UnityEngine.Random;

namespace Assets.Scenes.Scripts.Mono.Entities.Traps
{
    [JsonObject(MemberSerialization.OptIn)]
    public class SpreadArrowTrap : ReloadingTrap, ICanFire
    {
        [JsonProperty]public float updateInterval = 0.5f;
        [JsonProperty]public float fireInterval = 1f;
        [JsonProperty]public float fireSpreadDegrees = 1;

        [JsonProperty]public int maxAmmo;
        [JsonProperty]public int ammo;

        [JsonProperty]public int arrowsShot = 8;

        [JsonProperty] public int arrowPierceChance = 0;
        [JsonProperty] public int arrowPierceMaxCount = 0;
        [JsonProperty] public int arrowPierceChanceDecreaseWhenPenetrated = 0;

        [JsonProperty] public int defaultColliderRange = 2;

        public float nextFireTime;

        [ES3NonSerializable][JsonIgnore] public GameObject arrow;

        public SpreadArrowTrap()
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
        }

        public override List<Vector3Int> GetDefaultTriggerTiles()
        {
            var tilemaps = new Tilemap[]
            {
                Gamesystem.Instance.StructuresTilemap, 
                Gamesystem.Instance.TerrainTilemap,
                //Gamesystem.Instance.TrapsTilemap
            };

            var tilePos = Gamesystem.Instance.StructuresTilemap.WorldToCell(GetPosition());

            var toCheck = TilemapUtils.GetTilesInRect(tilePos + new Vector3Int(-defaultColliderRange, -defaultColliderRange, 0),
                tilePos + new Vector3Int(defaultColliderRange, defaultColliderRange, 0), false);

            List<Vector3Int> finalResult = new List<Vector3Int>();

            foreach (var pos in toCheck)
            {
                bool add = true;
                foreach (var tilemap in tilemaps)
                {
                    var tile = tilemap.GetTile(pos);
                    if (tile != null)
                    {
                        add = false;
                        break;
                    }
                }

                if (add)
                {
                    finalResult.Add(pos);
                }
            }

            return finalResult;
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

            nextFireTime = Time.time + fireInterval;
        }

        private void FireOneArrow(Vector3 target, float angle)
        {
            var arrowInstance = Gamesystem.CreateObject(arrow, this.GetPosition(), this.transform.rotation, false);

            var heading = GetForwardVector(angle + Random.Range(-fireSpreadDegrees, fireSpreadDegrees));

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
            rb.SetRotation(angle);

            //TODO strili i na workera - doladit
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

        public override IEnumerable<ContextAction> GetContextActions()
        {
            return base.GetContextActions().Union(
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
                    },
                    new ContextAction
                    {
                        Label = "Change trigger",
                        Action = (e) =>
                        {
                            Gamesystem.Instance.MapEditor.StartSettingTrigger(this);
                        },
                        closeInfoWindowAfterClick = true,
                        IconPath = "Sprites/Icons/RotateRight"
                    }
                });
        }

        public override string GetInfoPanelTitle()
        {
            return $"Spread Crossbow Trap";
        }

        public override string GetInfoPanelBriefDescription()
        {
            return "Shoots arrows around itself.";
        }

        public override string GetInfoPanelStatsDescription()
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
