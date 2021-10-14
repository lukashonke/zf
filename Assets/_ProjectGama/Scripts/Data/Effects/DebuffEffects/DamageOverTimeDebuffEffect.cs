using System;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;

namespace _ProjectGama.Scripts.Data.Effects.BuffEffects
{
    [Serializable]
    public class DamageOverTimeDebuffEffect : BuffEffect
    {
        public bool firstIntervalIsImmediate = true;
        
        [Tooltip("How long are the damage intervals (in seconds)")]
        public float damageIntervalDuration;

        [Tooltip("How much damage is given per interval")]
        public int damagePerInterval;

        [Tooltip("How many times damage is given")]
        public int damageIntervals;

        public AttackType damageAttackType;

        public override void Apply(Entity entity, EffectData effectData)
        {
            var data = (DamageOverTimeDebuffEffectData)effectData;
            
            if (firstIntervalIsImmediate)
            {
                data.nextDamageTime = 0;
            }
            else
            {
                data.nextDamageTime = Time.time + damageIntervalDuration;   
            }

            data.damageIntervalsLeft = damageIntervals;
        }

        public override void OnTick(Entity entity, EffectData effectData)
        {
            var data = (DamageOverTimeDebuffEffectData) effectData;

            if (data.nextDamageTime <= Time.time)
            {
                int damage = damagePerInterval;
                
                Utils.CalculateFinalDamage(ref damage, false, damageAttackType, entity, null);
                
                entity.ReceiveDamage(damage, null, false, entity.GetPosition(), damageAttackType);
                data.damageIntervalsLeft--;

                if (data.damageIntervalsLeft <= 0)
                {
                    data.markToBeRemoved = true;
                    return;
                }
                
                data.nextDamageTime = Time.time + damageIntervalDuration;
            }
        }

        public override EffectData CreateEffectData(Entity entity, Entity source)
        {
            return new DamageOverTimeDebuffEffectData(this, Time.time + duration);
        }
    }
    
    public class DamageOverTimeDebuffEffectData : EffectData
    {
        public float nextDamageTime;
        public int damageIntervalsLeft;
        
        public DamageOverTimeDebuffEffectData(Effect effect, float validUntil) : base(effect, validUntil)
        {
        }
    }
}