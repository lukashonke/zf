using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters.Combat;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.AmmoEffects
{
    /// <summary>
    /// represents toggleable effect of ammo which user selects
    /// </summary>
    [Serializable]
    public abstract class BaseAmmoEffect
    {
        public BaseAmmoEffectClass effectClass;

        [Required]
        public string ammoName;

        [Required]
        public string ammoDescription;

        [AssetsOnly]//[AssetSelector(Filter = "l:Projectile")]
        public GameObject projectilePrefab;

        public BaseAmmoEffect()
        {
            this.ammoName = GetDefaultName();
            this.ammoDescription = GetDefaultDescription();
        }

        public BaseAmmoEffectClass GetBaseAmmoEffectClass() => effectClass;

        public abstract string GetDefaultName();
        public abstract string GetDefaultDescription();

        public virtual void CalculateDamage(ref int damage, bool isCritical, AttackType attackType, Entity receiver,
            Entity dealer)
        {

        }

        /// <summary>
        /// can be used to apply effects on hit 
        /// </summary>
        public virtual void OnProjectileHit(Projectile projectile, Entity targetEntity, bool isCritical)
        {
        }

        public virtual void OnMeleeHit(Entity sourceEntity, Entity targetEntity, bool isCritical)
        {
        }

        public virtual void ApplyProjectileProperties(Projectile projectile)
        {
        }
    }

    public enum BaseAmmoEffectClass
    {
        Default,
        Strong
    }
}
