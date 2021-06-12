using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters.Combat;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;

namespace Assets._ProjectGama.Scripts.Data.AmmoEffects
{
    /// <summary>
    /// represents toggleable effect of ammo which user selects
    /// </summary>
    [Serializable]
    public abstract class BaseAmmoEffect
    {
        public string uiAmmoTypeTitle;
        public GameResource requiredResource;
        //public int requiredResourceAmount;
        public BaseAmmoEffectClass effectClass;

        public string customName;
        public string customDescription;

        public Projectile projectilePrefab;

        public BaseAmmoEffect(string uiAmmoTypeTitle, GameResource requiredResource, int requiredResourceAmount, BaseAmmoEffectClass effectClass)
        {
            this.uiAmmoTypeTitle = uiAmmoTypeTitle;
            //this.requiredResource = requiredResource;
            //this.requiredResourceAmount = requiredResourceAmount;
            this.effectClass = effectClass;

            this.customName = null;
            this.customDescription = null;
        }

        public string GetTypeTitle() => uiAmmoTypeTitle;
        public GameResource GetCostResourceType() => requiredResource;
        //public int GetCostResourceAmount() => requiredResourceAmount;
        public string GetName() => customName ?? GetDefaultName();
        public string GetDescription() => customDescription ?? GetDefaultDescription();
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

        public BaseAmmoEffect SetCustomName(string name)
        {
            customName = name;
            return this;
        }

        public BaseAmmoEffect SetCustomDescription(string description)
        {
            customDescription = description;
            return this;
        }
    }

    public enum BaseAmmoEffectClass
    {
        Default,
        Strong
    }
}
