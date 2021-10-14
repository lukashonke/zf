using System;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;

namespace _ProjectGama.Scripts.Data.Effects.DebuffEffects
{
    [Serializable]
    public class DamageOnceEffect : BuffEffect
    {
        [Tooltip("How much damage is given per interval")]
        public int damage;

        public AttackType damageAttackType;

        public override void Apply(Entity entity, EffectData effectData)
        {
            int damage = this.damage;
                
            Utils.CalculateFinalDamage(ref damage, false, damageAttackType, entity, null);
                
            entity.ReceiveDamage(damage, null, false, entity.GetPosition(), damageAttackType);
        }
    }
}