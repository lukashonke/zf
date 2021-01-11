using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Data.Ai;
using Assets._ProjectGama.Scripts.Data.Ai.Modules;
using Assets._ProjectGama.Scripts.Data.Upgrades.ArrowTraps;
using Assets._ProjectGama.Scripts.Data.Upgrades.GunTrap;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Interfaces;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using DarkTonic.MasterAudio;
using Newtonsoft.Json;
using PathologicalGames;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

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

        private static readonly List<Upgrade> availableUpgrades = new List<Upgrade>()
        {
            new GunTrapDualShotUpgrade(),
            new GunTrapFasterAimUpgrade(),
            new GunTrapFourProjectilesUpgrade(),
            new GunTrapManualAimingUpgrade(),
            new GunTrapPierceUpgrade(),
            new GunTrapReloadSpeedUpgrade(),
            new GunTrapSilencerUpgrade(),
            new GunTrapRangeUpgrade()
        };

        public override List<Upgrade> GetAvailableUpgrades()
        {
            return availableUpgrades;
        }

        public override GameResource GetProjectileResource()
        {
            return GameResource.StoneBullet;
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
    }
}
