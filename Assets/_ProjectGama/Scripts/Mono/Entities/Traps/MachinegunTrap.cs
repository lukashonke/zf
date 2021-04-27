using System;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Data.Upgrades.GunTrap;
using Assets._ProjectGama.Scripts.Interfaces;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Text;
using Assets._ProjectGama.Scripts.Data.AmmoEffects;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Traps
{
    [JsonObject(MemberSerialization.OptIn)]
    public class MachinegunTrap : ShootingTrap, ICanFire
    {
        private Animator animator;

        public GameObject[] muzzles;
        public GameObject[] muzzlesForEffects;

        public MachinegunTrap()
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
                if(animator != null) this.animator.SetTrigger("reloading");
            }
        }

        private int lastMuzzle = 0;

        public override Vector3 GetMuzzleForProjectilePosition()
        {
            lastMuzzle++;
            if(lastMuzzle >= muzzles.Length) lastMuzzle = 0;
            return muzzles[lastMuzzle].transform.position;
        }
        
        public override Vector3 GetMuzzleForEffectPosition()
        {
            return muzzlesForEffects[lastMuzzle].transform.position;
        }

        public override void Fire(Vector3 target)
        {
            base.Fire(target);
            if(animator != null) this.animator.SetTrigger("shooting");
        }

        private static readonly List<BaseAmmoEffect> availableAmmoEffects = new List<BaseAmmoEffect>()
        {
            //new PierceAmmoEffect("Bullet Effect", GameResource.PiercingStoneBullet, 1, BaseAmmoEffectClass.Strong, 1, null),
            new NoAmmoEffect("Bullet Effect", GameResource.DefaultIronBullet, 0, BaseAmmoEffectClass.Default),
        };

        public override List<BaseAmmoEffect> GetAvailableAmmoEffects()
        {
            return availableAmmoEffects;
        }

        private static readonly List<Upgrade> availableUpgrades = new List<Upgrade>()
        {
            new MachinegunCadence1Upgrade(),
            new MachinegunMagazine1Upgrade()
        };

        public override List<Upgrade> GetAvailableUpgrades()
        {
            return availableUpgrades;
        }

        public override string GetEntityUiTitle()
        {
            return $"Machinegun Trap";
        }

        public override string GetUiBriefDescription()
        {
            return $"Shoots {1/fireInterval}/s iron bullets.";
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
            return GameResource.DefaultIronBullet;
        }
    }
}
