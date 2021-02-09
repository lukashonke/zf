using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Data.Upgrades.GunTrap;
using Assets._ProjectGama.Scripts.Interfaces;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Text;
using Assets._ProjectGama.Scripts.Data.AmmoEffects;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Traps
{
    [JsonObject(MemberSerialization.OptIn)]
    public class GunTrap : ShootingTrap, ICanFire
    {
        public GunTrap()
        {
        }

        public override void Awake()
        {
            base.Awake();
        }
       
        public override void Update()
        {
            base.Update();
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
            // branch 1
            new GunTrapDualShotUpgrade(),
            new GunTrapFourProjectilesUpgrade(),

            // branch 2
            new GunTrapManualAimingUpgrade(),
            new GunTrapImprovedAimUpgrade(),
        };

        public override List<Upgrade> GetAvailableUpgrades()
        {
            return availableUpgrades;
        }

        public override string GetEntityUiTitle()
        {
            return $"Gun Trap";
        }

        public override string GetUiBriefDescription()
        {
            return "TODO.";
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
