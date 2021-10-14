using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Other
{
    /// <summary>
    /// from the AggressionPoints collection, attack the one that is closest
    /// </summary>
    public class RandomSoundModule : AiModule
    {
        public float nextRandomSound;

        public float randomSoundIntervalMin;
        public float randomSoundIntervalMax;

        public RandomSoundModule(float updateInterval, float randomSoundIntervalMin, float randomSoundIntervalMax) : base(updateInterval)
        {
            this.randomSoundIntervalMin = randomSoundIntervalMin;
            this.randomSoundIntervalMax = randomSoundIntervalMax;

            nextRandomSound = Random.Range(randomSoundIntervalMin, randomSoundIntervalMax);
        }
        
        public override bool CanUpdate(Character character)
        {
            return base.CanUpdate(character) && character.IsDefaultAiState();
        }

        public override void OnStart(Character character)
        {
        }

        public override void OnUpdate(Character character)
        {
            if (character.isAlive)
            {
                if (nextRandomSound > Time.time)
                {
                    nextRandomSound = Random.Range(randomSoundIntervalMin, randomSoundIntervalMax);
                    character.PlayRandomSound();
                }
            }
        }
    }
}
