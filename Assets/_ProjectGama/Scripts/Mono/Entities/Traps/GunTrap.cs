using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Data.Upgrades.GunTrap;
using Assets._ProjectGama.Scripts.Interfaces;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Text;
using Assets._ProjectGama.Scripts.Data.AmmoEffects;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Traps
{
    [JsonObject(MemberSerialization.OptIn)]
    public class GunTrap : ShootingTrap, ICanFire
    {
        private Animator animator;
        
        public GunTrap()
        {
        }

        public override void Awake()
        {
            base.Awake();
            this.animator = GetComponent<Animator>();
        }
       
        public override void Update()
        {
            base.Update();
            if (isReloading)
            {
                this.animator.SetTrigger("reloading");
            }
        }

        public override void Fire(Vector3 target)
        {
            base.Fire(target);
            this.animator.SetTrigger("shooting");
        }

        private static readonly List<BaseAmmoEffect> availableAmmoEffects = new List<BaseAmmoEffect>()
        {
            new PierceAmmoEffect("Bullet Effect", GameResource.PiercingStoneBullet, 1, BaseAmmoEffectClass.Strong, 1, null),
            new NoAmmoEffect("Bullet Effect", GameResource.DefaultStoneBullet, 0, BaseAmmoEffectClass.Default),
        };

        public override List<BaseAmmoEffect> GetAvailableAmmoEffects()
        {
            return availableAmmoEffects;
        }

        private static readonly List<Upgrade> availableUpgrades = new List<Upgrade>()
        {
            new GunTrapProjectile1Upgrade(),
            new GunTrapProjectile2Upgrade(),
        };

        public override List<Upgrade> GetAvailableUpgrades()
        {
            return availableUpgrades;
        }

        public override string GetEntityUiTitle()
        {
            return $"Dual Gun Trap";
        }

        public override string GetUiBriefDescription()
        {
            return "Dual stone bullet shooting trap.";
        }

        public override string GetUiStatsDescription()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"HP: {hp} / {maxHp}");
            sb.AppendLine($"Ammo: {ammo} / {maxAmmo}");

            return sb.ToString();
        }

        public override GameResource GetDefaultAmmoType()
        {
            return GameResource.DefaultStoneBullet;
        }
    }
}
