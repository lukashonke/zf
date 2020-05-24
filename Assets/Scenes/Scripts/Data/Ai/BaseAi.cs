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
        public float aggressionReduceInterval = 2f;

        public Dictionary<Entity, int> AggressionPoints = new Dictionary<Entity, int>();

        public Entity AttackTarget;
        public Vector3? MoveTarget;

        public void OnStart(Character character)
        {
            if (Modules == null) return;

            //Timing.RunCoroutine()
            character.StartCoroutine(ReduceAggressionsCoroutine(character));

            foreach (AiModule module in Modules)
            {
                module.OnStart(character, this);

                character.StartCoroutine(UpdateModuleCoroutine(module, module.updateInterval, character));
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
            if (Modules == null) return;

            /*foreach (AiModule module in Modules)
            {
                if (module.CanUpdate())
                {
                    module.OnUpdate(character, this);
                }
            }*/
        }

        public void OnAttack(Character character, Entity target, int damage)
        {
            //TODO this is not called from firing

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
                AggressionPoints[entity] -= 1;
                if (AggressionPoints[entity] <= 0)
                {
                    AggressionPoints.Remove(entity);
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
