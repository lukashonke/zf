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
    public class HealOverTimeBuffEffect : BuffEffect
    {
        public bool firstIntervalIsImmediate = true;

        [Tooltip("How long are the heal intervals (in seconds)")]
        public float healIntervalDuration;

        [Tooltip("How much heal is given per interval")]
        public int healPerInterval;

        [Tooltip("How many times heal is given")]
        public int healIntervals;        

        public override void Apply(Entity entity, EffectData effectData)
        {
            var data = (HealOverTimeDebuffEffectData)effectData;

            if (firstIntervalIsImmediate)
            {
                data.nextHealTime = 0;
            }
            else
            {
                data.nextHealTime = Time.time + healIntervalDuration;
            }

            data.healIntervalsLeft = healIntervals;
        }

        public override void OnTick(Entity entity, EffectData effectData)
        {
            var data = (HealOverTimeDebuffEffectData)effectData;

            if (data.nextHealTime <= Time.time)
            {
                int heal = healPerInterval;                

                entity.ReceiveHeal(heal, null, false, entity.GetPosition());
                data.healIntervalsLeft--;

                if (data.healIntervalsLeft <= 0)
                {
                    data.markToBeRemoved = true;
                    return;
                }

                data.nextHealTime = Time.time + healIntervalDuration;
            }
        }

        public override EffectData CreateEffectData(Entity entity, Entity source)
        {
            return new HealOverTimeDebuffEffectData(this, Time.time + duration);
        }
    }

    public class HealOverTimeDebuffEffectData : EffectData
    {
        public float nextHealTime;
        public int healIntervalsLeft;

        public HealOverTimeDebuffEffectData(Effect effect, float validUntil) : base(effect, validUntil)
        {
        }
    }
}
