using System;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using UnityEngine;

namespace _ProjectGama.Scripts.Data.Effects.BuffEffects
{
    [Serializable]
    public class BoostKillRewardEffect : DebuffEffect
    {
        [Tooltip("0 = no change, 1 = increases reward by 1%, -50 = decreases reward by 50%")]
        public float goldRewardPercentAdd = 0;
        
        [Tooltip("0 = no change, 1 = increases reward by 1%, -50 = decreases reward by 50%")]
        public float monsterEssenceRewardPercentAdd = 0;

        public override void Apply(Entity entity, EffectData effectData)
        {
            if (entity is Zombie zombie)
            {
                zombie.goldAwardedBoostPercent += goldRewardPercentAdd;
                zombie.essenceAwardedBoostPercent += monsterEssenceRewardPercentAdd;
            }
        }
    }
}