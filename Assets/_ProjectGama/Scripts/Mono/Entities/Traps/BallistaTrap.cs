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
using Assets._ProjectGama.Scripts.Data.Upgrades.StunTrap;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Interfaces;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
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
    //TODO parent entity je jen jeden tile
    //TODO musi vyzadovat dva tile pod sebou
    
    [JsonObject(MemberSerialization.OptIn)]
    public class BallistaTrap : ShootingTrap, ICanFire
    {
        public BallistaTrap()
        {
            
        }

        public override void Awake()
        {
            base.Awake();
        }

        public override void Fire(Vector3 target)
        {
            base.Fire(target);
        }

        public override void Update()
        {
            base.Update();
        }

        private static readonly List<BaseAmmoEffect> availableAmmoEffects = new List<BaseAmmoEffect>()
        {
            new NoAmmoEffect("Arrow Effect", GameResource.DefaultArrow, 0, BaseAmmoEffectClass.Default),
        };

        public override List<BaseAmmoEffect> GetAvailableAmmoEffects()
        {
            return availableAmmoEffects;
        }

        private static readonly List<Upgrade> availableUpgrades = new List<Upgrade>()
        {
            //new ArrowTrapProjectiles1Upgrade(),
            //new ArrowTrapProjectiles2Upgrade(),
        };

        public override List<Upgrade> GetAvailableUpgrades()
        {
            return availableUpgrades;
        }

        public override string GetEntityUiTitle()
        {
            return $"Ballista Trap";
        }

        public override string GetUiBriefDescription()
        {
            return "Shoots huge arrow in one direction.";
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
            return GameResource.DefaultArrow;
        }
    }
}
