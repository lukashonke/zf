using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using _ProjectGama.Scripts.Data.Effects.ContinuousMonoEffects;
using Assets._ProjectGama.Scripts.Mono.Entities;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets._ProjectGama.Scripts.Data
{
    [Serializable]
    public class EntityEffects
    {
        /// <summary>
        /// these effects are represented by a gameobject which triggers more complicated actions, visual effects, etc
        /// they are not managed by this class, they are independent
        /// </summary>
        public HashSet<ContinuousEffectType> activeContinuousEffectTypes;

        /// <summary>
        /// these effects are represented by c# class
        /// </summary>
        public List<EffectData> effects;
        public HashSet<string> effectStackIds;
        public HashSet<Effect> effectTypes;

        private bool effectCoroutineRunning;

        public EntityEffects()
        {
        }

        private WaitForSeconds waiter = new WaitForSeconds(0.05f);

        protected void StartEffectLoop(Entity entity)
        {
            if (effectCoroutineRunning) return;

            entity.StartCoroutine(EffectLoop(entity));
        }

        protected IEnumerator EffectLoop(Entity entity)
        {
            effectCoroutineRunning = true;
            
            while (effects.Any() && entity != null && entity.isAlive)
            {
                for (var index = effects.Count - 1; index >= 0; index--)
                {
                    EffectData effectData = effects[index];
                    if (!effectData.effect.IsValid(entity, effectData))
                    {
                        effectData.effect.Remove(entity, effectData);
                        effects.RemoveAt(index);
                        
                        if (effectData.stackId != null)
                        {
                            effectStackIds.Remove(effectData.stackId);
                        }
                        
                        if (effectData.effect.onlyOneEffectOfThisTypeOnEntity)
                        {
                            effectTypes.Remove(effectData.effect);
                        }
                        
                        continue;
                    }
                    
                    effectData.effect.OnTick(entity, effectData);
                }

                yield return waiter;
            }

            effectCoroutineRunning = false;
        }

        public void AddEffect(Entity entity, Effect effect, string effectStackId=null, Entity source=null, float? forceDuration=null)
        {
            if (effects == null)
            {
                effects = new List<EffectData>();
                effectStackIds = new HashSet<string>();
            }

            if (effect.onlyOneEffectOfThisTypeOnEntity)
            {
                if (effectTypes == null) effectTypes = new HashSet<Effect>();
                
                if (effectTypes.Contains(effect))
                {
                    return;
                }
            }

            if (effectStackId != null && effectStackIds.Contains(effectStackId))
            {
                // eg. if stunned when already stunned, do not create a new effect but increase duration of the previously landed effect
                if (effect.refreshWhenEffectAdded)
                {
                    var currentData = effects.First(d => d.stackId == effectStackId);
                    currentData.effect.Refresh(entity, currentData);
                }
            
                // already has this effect
                return;
            }

            var data = effect.CreateEffectData(entity, source);
            if (forceDuration.HasValue)
            {
                data.SetDuration(Time.time + forceDuration.Value);
            }
            else
            {
                effect.CalculateDuration(entity, source);
            }

            if (effectStackId != null)
            {
                data.stackId = effectStackId;
                effectStackIds.Add(effectStackId);
            }

            if (effect.onlyOneEffectOfThisTypeOnEntity)
            {
                effectTypes.Add(effect);
            }
            
            effects.Add(data);
            effect.Apply(entity, data);
            
            StartEffectLoop(entity);
        }
        
        public void RemoveEffect(string effectStackId)
        {
            if (effects == null) return;

            var effectData = effects.FirstOrDefault(e => e.stackId == effectStackId);
            if (effectData != null)
            {
                effectData.markToBeRemoved = true;
            }
        }
        
        public void RemoveEffects(Effect effect)
        {
            if (effects == null) return;

            foreach (var effectData in effects.Where(e => e.effect == effect))
            {
                effectData.markToBeRemoved = true;
            }
        }
    }
}