using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Data.Ai;
using Assets._ProjectGama.Scripts.Data.Ai.Modules;
using Assets._ProjectGama.Scripts.Data.AmmoEffects;
using Assets._ProjectGama.Scripts.Data.Upgrades.StunTrap;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Interfaces;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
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
    public class StunTrap : ShootingTrap, ICanFire
    {
        public StunTrap()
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

        private static BaseAmmoEffect defaultStunEffect = new StunAmmoEffect("Bullet Effect", GameResource.DefaultStoneBullet, 0, BaseAmmoEffectClass.Default, 100, 10f);
        private static BaseAmmoEffect weakenEffect = new WeakenAmmoEffect("Bullet Effect", GameResource.PiercingStoneBullet, 1, BaseAmmoEffectClass.Strong, 100, 60f, 0.25f);

        private static readonly List<BaseAmmoEffect> availableAmmoEffects = new List<BaseAmmoEffect>()
        {
            new CombinedAmmoEffect("Bullet Effect", GameResource.PiercingStoneBullet, 1, BaseAmmoEffectClass.Strong, new List<BaseAmmoEffect>() { defaultStunEffect, weakenEffect })
                .SetCustomName("Stun + Weaken")
                .SetCustomDescription("Stunned enemies deal less damage"),
            defaultStunEffect,
        };

        public override List<BaseAmmoEffect> GetAvailableAmmoEffects()
        {
            return availableAmmoEffects;
        }

        public override BaseAmmoEffect GetDefaultAmmoEffect()
        {
            return availableAmmoEffects[0];
        }

        protected override bool CanAutoAttack(Entity target)
        {
            return target is Character character && !character.isStunned;
        }

        private static readonly List<Upgrade> availableUpgrades = new List<Upgrade>()
        {
            // branch 1
            new StunTrap3ShotUpgrade(),
            new StunTrap6ShotUpgrade(),

            // branch 2
            new StunTrapManualAimUpgrade(),
            new StunTrapImprovedAimUpgrade()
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
