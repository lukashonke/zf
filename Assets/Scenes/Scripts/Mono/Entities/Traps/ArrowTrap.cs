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
    public class ArrowTrap : Trap, ICanFire
    {
        protected StatusbarData aimBar;
        protected StatusbarData reloadBar;

        [JsonProperty]public float updateInterval = 0.5f;
        [JsonProperty]public float fireInterval = 1f;
        [JsonProperty]public float fireSpreadDegrees = 1;

        [JsonProperty]public int maxAmmo = 1;
        [JsonProperty]public int ammo;

        [JsonProperty]public int arrowsShot = 1;

        [JsonProperty] public int ammoRoundPrice = 1;

        [JsonProperty] public int arrowPierceChance = 0;
        [JsonProperty] public int arrowPierceMaxCount = 0;
        [JsonProperty] public int arrowPierceChanceDecreaseWhenPenetrated = 0;

        public float nextFireTime;

        [ES3NonSerializable][JsonIgnore] public GameObject arrow;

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

        public override void StartReloading(float workerReloadTrapSpeedMul)
        {
            base.StartReloading(workerReloadTrapSpeedMul);

            reloadBar.show = true;
            reloadBar.maxValue = (int) (workerReloadTrapSpeedMul * 1000);
            reloadBar.value = 0;
        }

        public override void Reload(bool sendMsg)
        {
            base.Reload(sendMsg);

            var boughtRounds = Gamesystem.Instance.Status.BuyAmmo(GameResource.Arrow, maxAmmo, out int price);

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

            if (isReloading)
            {
                reloadBar.value += (int) (Time.deltaTime * 1000);

                statusbar.Recalculate(reloadBar);
            }
            else if (reloadBar.shown)
            {
                reloadBar.show = false;
                statusbar.Recalculate(reloadBar);
            }

            if (IsTriggered && isAlive)
            {
                if (CanFire(Vector3.zero))
                {
                    Fire(Vector3.zero);
                }


                //isAlive && ammo > 0 && Time.time > nextFireTime;

                //reloadBar.maxValue = (int) (reloadDuration*1000); // as milliseconds
                //reloadBar.value = 0;
            }
            else
            {
                if (aimBar.shown)
                {
                    aimBar.show = false;
                    statusbar.Recalculate(aimBar);
                }
            }
        }

        public override bool CanReload()
        {
            return ammo == 0;
        }

        public override void Start()
        {
            base.Start();

            if (statusbar != null)
            {
                aimBar = statusbar.LoadBar(StatusbarTypes.Aimbar, false);
                reloadBar = statusbar.LoadBar(StatusbarTypes.Reloadbar, false);
            }
        }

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

            /*aimBar.show = true;
            aimBar.maxValue = (int) (fireInterval*1000);
            aimBar.value = 0;
            statusbar.Recalculate(aimBar);*/

            nextFireTime = Time.time + fireInterval;
        }

        private void FireOneArrow(Vector3 target)
        {
            var arrowInstance = Gamesystem.CreateObject(arrow, this.GetPosition(), this.transform.rotation, false);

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
                    }
                });
        }

        public override string GetInfoPanelTitle()
        {
            return $"Arrow Trap";
        }

        public override string GetInfoPanelBriefDescription()
        {
            return "Shoots arrows in one direction.";
        }

        public override string GetInfoPanelStatsDescription()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"HP: {hp} / {maxHp}");
            sb.AppendLine($"Ammo: {ammo} / {maxAmmo}");
            sb.AppendLine($"Ammo price: ${ammoRoundPrice}/1");

            return sb.ToString();
        }

        public override Entity GetAttackThisEntity()
        {
            return this.parentEntity?.GetEntity() ?? this;
        }
    }
}
