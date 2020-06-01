using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Scenes.Scripts.Data.Ai.Modules;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using MEC;
using UnityEngine;

namespace Assets.Scenes.Scripts.Data.Ai
{
    [Serializable]
    public class BaseAi
    {
        public List<AiModule> Modules;
        public float aggressionReduceInterval;

        private bool coroutinesStarted = false;

        public Dictionary<Entity, int> AggressionPoints = new Dictionary<Entity, int>();

        public BaseAi(float aggressionReduceInterval)
        {
            this.aggressionReduceInterval = aggressionReduceInterval;
        }

        public void OnStart(Character character)
        {
            if (Modules == null) return;

            //Timing.RunCoroutine()
            if (aggressionReduceInterval > 0)
            {
                character.StartCoroutine(ReduceAggressionsCoroutine(character));
            }

            foreach (AiModule module in Modules)
            {
                module.OnStart(character, this);
            }
        }

        public void SetModuleActivated(Character character, BaseAi characterAi, Type t, bool activate)
        {
            bool any = false;
            foreach (AiModule module in Modules)
            {
                if (module.GetType() == t)
                {
                    module.Activate(character, characterAi, activate);
                    any = true;
                }
            }

            if (!any)
            {
                Debug.LogWarning("no module found to be activated of type " + t);
            }
        }

        private IEnumerator UpdateModuleCoroutine(AiModule module, float interval, Character character)
        {
            while (character.isAlive)
            {
                module.OnUpdate(character, this);

                yield return new WaitForSeconds(interval);
            }
        }

        public void OnUpdate(Character character)
        {
            if (!coroutinesStarted)
            {
                coroutinesStarted = true;

                foreach (AiModule module in Modules)
                {
                    character.StartCoroutine(UpdateModuleCoroutine(module, module.updateInterval, character));
                }
            }
        }

        public void OnDestinationReached(Character character)
        {
            foreach (var module in Modules)
            {
                module.OnDestinationReached(character);
            }
        }

        public void OnAttack(Character character, Entity target, int damage)
        {
            foreach (var module in Modules)
            {
                module.OnAttack(character, this, target, damage);
            }
        }

        public void AddAggression(Entity target, int points, int firstAdd, int? maxAggro=null)
        {
            if (maxAggro.HasValue)
            {
                if (!AggressionPoints.ContainsKey(target))
                {
                    AggressionPoints.Add(target, Math.Min(firstAdd, maxAggro.Value));
                }
                else
                {
                    AggressionPoints[target] += points;
                    if (AggressionPoints[target] > maxAggro)
                    {
                        AggressionPoints[target] = maxAggro.Value;
                    }
                }
            }
            else
            {
                if (!AggressionPoints.ContainsKey(target))
                {
                    AggressionPoints.Add(target, firstAdd);
                }
                else
                {
                    AggressionPoints[target] += points;
                }
            }
        }

        public AiModule GetModule<T>()
        {
            return Modules.FirstOrDefault(m => m is T);
        }

        public KeyValuePair<Entity, int> GetMostHatedEntity(int order=1)
        {
            if(order == 1)
                return AggressionPoints.OrderByDescending(t => t.Value).FirstOrDefault();

            return AggressionPoints.OrderByDescending(t => t.Value).Skip(order - 1).FirstOrDefault();
        }

        public void ResetAggression(Entity entity)
        {
            AggressionPoints.Remove(entity);
        }

        private void ReduceAggressions()
        {
            foreach (Entity entity in AggressionPoints.Keys.ToArray())
            {
                if (!entity.isAlive)
                {
                    AggressionPoints.Remove(entity);
                }
                else
                {
                    AggressionPoints[entity] -= 0;
                    if (AggressionPoints[entity] <= 0)
                    {
                        AggressionPoints.Remove(entity);
                    }
                }
            }
        }

        private IEnumerator ReduceAggressionsCoroutine(Character character)
        {
            while (character.isAlive)
            {
                ReduceAggressions();

                yield return new WaitForSeconds(aggressionReduceInterval);
            }
        }
    }
}
