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
    [JsonObject(MemberSerialization.OptIn)]
    public class ArrowTrap : ShootingTrap, ICanFire
    {
        private Animator animator;

        public GameObject[] muzzles;
        
        public ArrowTrap()
        {
            
        }

        private int lastMuzzle = 0;
        
        public override Vector3 GetMuzzleForProjectilePosition()
        {
            if (muzzles == null || muzzles.Length == 0) return base.GetMuzzleForProjectilePosition();

            lastMuzzle++;
            if(lastMuzzle >= muzzles.Length) lastMuzzle = 0;
            return muzzles[lastMuzzle].transform.position;
        }

        public override void Awake()
        {
            base.Awake();
            this.animator = GetComponent<Animator>();
            
            /*availableAmmoEffects = new List<BaseAmmoEffect>()
            {
                new NoAmmoEffect("Arrow Effect", GameResource.DefaultArrow, 0, BaseAmmoEffectClass.Default),
                new PushbackAmmoEffect("Arrow Effect", GameResource.PiercingArrow, 1, BaseAmmoEffectClass.Strong, pushbackForceApply),
                new BleedAmmoEffect("Arrow Effect", GameResource.PiercingArrow, 1, BaseAmmoEffectClass.Strong, 100, 1f, 5, 10),
            };*/
        }

        public override void Fire(Vector3 target)
        {
            base.Fire(target);

            if (animator != null)
            {
                this.animator.SetTrigger("shooting");
            }
        }

        public override void Update()
        {
            base.Update();
            if (isReloading)
            {
                if (animator != null)
                {
                    this.animator.SetTrigger("reloading");
                }
            }
        }
        
        private static readonly List<Upgrade> availableUpgrades = new List<Upgrade>()
        {
            new ArrowTrapProjectiles1Upgrade(),
            new ArrowTrapProjectiles2Upgrade(),
        };

        public override List<Upgrade> GetAvailableUpgrades()
        {
            //TODO predelat na scriptable upgrades
            return availableUpgrades;
        }

        public override string GetEntityUiTitle()
        {
            return $"Dual Crossbow Trap";
        }

        public override string GetUiBriefDescription()
        {
            return "Deals damage to nearby enemies. Automatically reloads after some time.";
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
