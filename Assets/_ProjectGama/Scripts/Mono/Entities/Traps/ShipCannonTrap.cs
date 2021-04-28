using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Data.Ai;
using Assets._ProjectGama.Scripts.Data.Ai.Modules;
using Assets._ProjectGama.Scripts.Data.AmmoEffects;
using Assets._ProjectGama.Scripts.Data.Upgrades.ArrowTrap;
using Assets._ProjectGama.Scripts.Data.Upgrades.GunTrap;
using Assets._ProjectGama.Scripts.Data.Upgrades.ShipCannonTrap;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Interfaces;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Util;
using DarkTonic.MasterAudio;
using Newtonsoft.Json;
using PathologicalGames;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Traps
{
    [JsonObject(MemberSerialization.OptIn)]
    public class ShipCannonTrap : ShootingTrap, ICanFire
    {
        [SoundGroup] [FoldoutGroup("Sounds")] public string kaboomShotSound;

        private ParticleSystem reloadedFireEffect;
        private ParticleSystem kaboomShotEffect;

        public ShipCannonTrap()
        {
        }

        public override void Awake()
        {
            base.Awake();
            var effects = GetComponentsInChildren<ParticleSystem>();

            foreach (var ef in effects)
            {
                if (ef.name == "MuzzleFlash") this.kaboomShotEffect = ef;
                if (ef.name == "FireEffect") this.reloadedFireEffect = ef;
            }
        }
       
        public override void Update()
        {
            base.Update();

            if (this.CanFire(Vector3.zero))
            {
                this.reloadedFireEffect.Play(true);
            }
            else
            {
                this.reloadedFireEffect.Stop(true);
            }
        }

        private static readonly List<BaseAmmoEffect> availableAmmoEffects = new List<BaseAmmoEffect>()
        {
            new NoAmmoEffect("Hit Effect", GameResource.PiercingStoneBullet, 10, BaseAmmoEffectClass.Strong).SetCustomName("Increased Damage").SetCustomDescription("Deals more damage"),
            new NoAmmoEffect("Hit Effect", GameResource.DefaultStoneBullet, 0, BaseAmmoEffectClass.Default),
        };

        public override List<BaseAmmoEffect> GetAvailableAmmoEffects()
        {
            return availableAmmoEffects;
        }

        public override void Fire(Vector3 target)
        {
            base.Fire(target);

            this.kaboomShotEffect.Play(true);
            SoundManager.PlaySoundAtTransform(this.kaboomShotSound, this.transform);
        }

        private static readonly List<Upgrade> availableUpgrades = new List<Upgrade>()
        {
            new ShipCannonPowerUpgrade(),
            new ShipCannonProjectileUpgrade(),
            new ShipCannonTrapReloadSpeed1Upgrade(),
            new ShipCannonTrapReloadSpeed2Upgrade(),
        };

        public override List<Upgrade> GetAvailableUpgrades()
        {
            return availableUpgrades;
        }

        public override string GetEntityUiTitle()
        {
            return $"Cannon Trap";
        }

        public override string GetUiBriefDescription()
        {
            return "Shoots huge ball which wrecks crowds of monsters.";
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
