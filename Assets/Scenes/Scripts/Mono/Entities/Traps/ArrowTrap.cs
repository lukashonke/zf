using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Data;
using Assets.Scenes.Scripts.Data.Ai;
using Assets.Scenes.Scripts.Data.Ai.Modules;
using Assets.Scenes.Scripts.Data.Ai.Modules.Trap;
using Assets.Scenes.Scripts.Interfaces;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Projectiles;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Tilemaps;
using Random = UnityEngine.Random;

namespace Assets.Scenes.Scripts.Mono.Entities.Traps
{
    [JsonObject(MemberSerialization.OptIn)]
    public class ArrowTrap : Trap, ICanFire
    {
        [JsonProperty]public float updateInterval = 0.25f;
        [JsonProperty]public float fireInterval = 1f;
        [JsonProperty]public int fireSpreadDegrees = 1;

        [JsonProperty]public int maxAmmo = 1;
        [JsonProperty]public int ammo;

        [JsonProperty] public int ammoRoundPrice = 1;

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
            Ai.Modules.Add(new FireInIntervalModule(fireInterval));
        }

        public override void Reload(bool sendMsg)
        {
            var boughtRounds = Gamesystem.Instance.Status.BuyRounds(ammoRoundPrice, maxAmmo, out int price);

            if (boughtRounds > 0)
            {
                ammo = boughtRounds;

                if (sendMsg) Gamesystem.Instance.GamespaceCanvas.AddMessage(GetPosition(), "Reloaded", 1f);
            }
            else
            {
                if (sendMsg) Gamesystem.Instance.GamespaceCanvas.AddMessage(GetPosition(), "No money ", 1f);                
            }
        }

        public override bool CanReload()
        {
            return ammo < maxAmmo;
        }

        public override void Start()
        {
            base.Start();
        }

        public void Fire(Vector3 target)
        {
            var arrowInstance = Gamesystem.CreateObject(arrow, this.GetPosition(), this.transform.rotation, false);

            var heading = GetForwardVector(Random.Range(-fireSpreadDegrees, fireSpreadDegrees));

            var rb = arrowInstance.GetComponent<Rigidbody2D>();
            var arrowCollider = arrowInstance.GetComponent<Collider2D>();
            var projectile = arrowInstance.GetComponent<Projectile>();

            projectile.team = this.team;
            projectile.owner = this;

            Physics2D.IgnoreCollision(arrowCollider, this.GetComponent<Collider2D>());
            if (parentEntity != null)
            {
                Physics2D.IgnoreCollision(arrowCollider, this.parentEntity.GetComponent<Collider2D>());
            }

            rb.velocity = heading * projectile.speed;

            ammo--;
        }

        public bool CanFire(Vector3 target)
        {
            return IsTriggered && ammo > 0;
        }

        public override void DrawContextMenuActions()
        {
            base.DrawContextMenuActions();

            if (GUILayout.Button("Rotate right"))
            {
                this.transform.Rotate(0, 0, -90);
                Refresh();
                OnContextMenuAction();
            }

            if (GUILayout.Button("Rotate left"))
            {
                this.transform.Rotate(0, 0, 90);
                Refresh();
                OnContextMenuAction();
            }

            foreach (Upgrade upgrade in availableUpgrades.Where(au => !upgrades.Any(u => u.GetType() == au.GetType())))
            {
                if (GUILayout.Button($"Upgrade: {upgrade.GetName()} ${upgrade.GetCost()}"))
                {
                    ApplyUpgrade(upgrade);
                    OnContextMenuAction();
                }
            }

            GUILayout.TextField($"Ammo: {ammo} / {maxAmmo}");
        }

        private static readonly List<Upgrade> availableUpgrades = new List<Upgrade>()
        {
            new AmmoUpgrade(),
        };

        public override string GetInfoPanelTitle()
        {
            return $"Arrow Trap";
        }

        public override string GetInfoPanelDescription()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"HP: {hp} / {maxHp}");
            sb.AppendLine($"Ammo: {ammo} / {maxAmmo}");
            sb.AppendLine($"Ammo price: ${ammoRoundPrice}/1");

            return sb.ToString();
        }
    }

    public class AmmoUpgrade : Upgrade
    {
        public override string GetName()
        {
            return "Add ammo magazine";
        }

        public override string GetDescription()
        {
            return "3 shots before needing to reload.";
        }

        public override void Apply(Character ch)
        {
            var trap = (ArrowTrap) ch;

            trap.maxAmmo = 3; // store previous val
        }

        public override void Revert(Character ch)
        {
            
        }

        public override Upgrade Clone()
        {
            return new AmmoUpgrade();
        }

        public override int GetCost()
        {
            return 1000;
        }
    }
}
