using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Scenes.Scripts.Data.Ai.Modules;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Util;
using MEC;
using UnityEngine;

namespace Assets.Scenes.Scripts.Data.Ai
{
    [ES3Serializable]
    public class BaseAi
    {
        public List<AiModule> Modules;
        public float aggressionReduceInterval;
        public int aggressionReduceAmmount = 1;
        public int aggressionReduceAmmountWhenNoPath = 2;

        private bool coroutinesStarted = false;

        public Dictionary<Entity, int> AggressionPoints = new Dictionary<Entity, int>();
        public List<Entity> rampageAttackTargets;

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

        public void SetModuleActivated(Character character, Type t, bool activate)
        {
            bool any = false;
            foreach (AiModule module in Modules)
            {
                if (module.GetType() == t)
                {
                    module.Activate(character, this, activate);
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
                yield return new WaitForSeconds(interval);

                module.OnUpdate(character, this);
            }
        }

        private IEnumerator UpdateModuleCoroutine(List<AiModule> modules, float interval, Character character)
        {
            while (character.isAlive)
            {
                yield return new WaitForSeconds(interval);

                foreach (AiModule module in modules)
                {
                    module.OnUpdate(character, this);
                }
            }
        }

        public void OnUpdate(Character character)
        {
            if (!coroutinesStarted)
            {
                coroutinesStarted = true;

                foreach (var kp in Modules.GroupBy(m => m.updateInterval))
                {
                    var interval = kp.Key;

                    if (kp.Count() == 1)
                    {
                        character.StartCoroutine(UpdateModuleCoroutine(kp.First(), interval, character));
                    }
                    else
                    {
                        character.StartCoroutine(UpdateModuleCoroutine(kp.ToList(), interval, character));
                    }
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

        public void OnKill(Character character, Entity target)
        {
            foreach (var module in Modules)
            {
                module.OnKill(character, this, target);
            }
        }

        public void AddRampageAttackTarget(Entity target)
        {
            if (rampageAttackTargets == null)
            {
                rampageAttackTargets = new List<Entity>();
            }

            rampageAttackTargets.Add(target);
        }

        public void ForgetRampageAttackTargets()
        {
            if (rampageAttackTargets == null) return;

            foreach (Entity target in rampageAttackTargets)
            {
                ResetAggression(target);
            }
        }

        public void AddAggression(Entity target, int points, int firstAdd, int? maxAggro=null)
        {
            if (target.isPlaceholder) return;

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

        private void ReduceAggressions(Character character)
        {
            var node = Utils.GetNodeAtPos(character.GetPosition());

            foreach (Entity entity in AggressionPoints.Keys.ToArray())
            {
                if (rampageAttackTargets != null && rampageAttackTargets.Contains(entity))
                    continue;

                if (entity == null || !entity.isAlive)
                {
                    AggressionPoints.Remove(entity);
                }
                else
                {
                    if (Utils.PathExists(entity.GetPosition(), node))
                    {
                        AggressionPoints[entity] -= aggressionReduceAmmount;
                    }
                    else
                    {
                        AggressionPoints[entity] -= aggressionReduceAmmountWhenNoPath;
                    }
                    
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
                ReduceAggressions(character);

                yield return new WaitForSeconds(aggressionReduceInterval);
            }
        }
    }
}
