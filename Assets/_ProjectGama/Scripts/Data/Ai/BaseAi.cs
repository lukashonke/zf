using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Data.Ai.Modules;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Ai
{
    /// <summary>
    /// represents simple AI controlled by AiModules.
    /// </summary>
    public class BaseAi
    {
        /// <summary>
        /// list of Ai modules owned by this AI
        /// </summary>
        public List<AiModule> Modules;

        /// <summary>
        /// how often to decrease hated entities hatred amount
        /// </summary>
        public float aggressionReduceInterval;

        /// <summary>
        /// how many points to reduce every 'aggressionReduceInterval' from all hated entities
        /// </summary>
        public int aggressionReduceAmmount;

        /// <summary>
        /// it might be wanted to forget hated quicker when it's not possible to reach him
        /// </summary>
        public int aggressionReduceAmmountWhenNoMovementPathPossible;

        protected readonly Character owner;
        protected bool coroutinesStarted = false;

        public BaseAi(Character owner, float aggressionReduceInterval, int aggressionReduceAmmount = 1, int aggressionReduceAmmountWhenNoMovementPathPossible = 2)
        {
            this.owner = owner;
            this.aggressionReduceAmmount = aggressionReduceAmmount;
            this.aggressionReduceInterval = aggressionReduceInterval;
            this.aggressionReduceAmmountWhenNoMovementPathPossible = aggressionReduceAmmountWhenNoMovementPathPossible;
        }

        /// <summary>
        /// called from player's Start()
        /// </summary>
        /// <param name="character"></param>
        public virtual void OnStart(Character character)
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


        /// <summary>
        /// called from player's Update()
        /// </summary>
        public void OnUpdate(Character character)
        {
            if (!coroutinesStarted) //TODO start coroutines in a better place, not here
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

        /// <summary>
        /// starts update coroutine for a single AiModule
        /// </summary>
        private IEnumerator UpdateModuleCoroutine(AiModule module, float interval, Character character)
        {
            while (character.isAlive)
            {
                yield return new WaitForSeconds(interval);

                if (character.isAlive)
                {
                    if (module.CanUpdate(character, this))
                    {
                        module.OnUpdate(character, this);
                    }
                }
            }
        }

        /// <summary>
        /// starts update coroutine for multiple AiModule ran at the same interval
        /// </summary>
        private IEnumerator UpdateModuleCoroutine(List<AiModule> modules, float interval, Character character)
        {
            while (character.isAlive)
            {
                yield return new WaitForSeconds(interval);

                foreach (AiModule module in modules)
                {
                    if (module.CanUpdate(character, this))
                    {
                        module.OnUpdate(character, this);
                    }
                }
            }
        }

        /// <summary>
        /// called when character reaches its move target
        /// </summary>
        public void OnDestinationReached(Character character)
        {
            foreach (var module in Modules)
            {
                module.OnDestinationReached(character);
            }
        }

        /// <summary>
        /// called when character attacks an entity
        /// </summary>
        public void OnAttack(Character character, Entity target, int damage)
        {
            foreach (var module in Modules)
            {
                module.OnAttack(character, this, target, damage);
            }
        }

        /// <summary>
        /// called when character kills an entity
        /// </summary>
        public void OnKill(Character character, Entity target)
        {
            foreach (var module in Modules)
            {
                module.OnKill(character, this, target);
            }
        }

        /// <summary>
        /// add entity target as zombie rampage target
        /// </summary>
        public virtual void AddRampageAttackTarget(Entity target)
        {
        }

        /// <summary>
        /// reset aggression towards all zombie rampage targets
        /// </summary>
        public virtual void ForgetRampageAttackTargets()
        {
        }

        /// <summary>
        /// Add aggression of this AI towards 'target'
        /// </summary>
        /// <param name="target">towards who to add aggression</param>
        /// <param name="points">aggression points to add</param>
        /// <param name="firstAdd">if this AI doesnt have 'target' yet, this is the ammount of aggression that will be added</param>
        /// <param name="maxAggro">max number of aggression that can exist towards 'target'</param>
        /// <returns>0 = not added, 1 = added first aggro, 2 = added more aggro</returns>
        public int AddAggression(Entity target, int points, int firstAdd, int? maxAggro=null)
        {
            if (target.isBuildingPlaceholder) return 0; // no aggro added

            if (maxAggro.HasValue)
            {
                if (!owner.AggressionPoints.ContainsKey(target))
                {
                    owner.AggressionPoints.Add(target, Math.Min(firstAdd, maxAggro.Value));
                    return 1;
                }
                else
                {
                    owner.AggressionPoints[target] += points;
                    if (owner.AggressionPoints[target] > maxAggro)
                    {
                        owner.AggressionPoints[target] = maxAggro.Value;
                    }
                    return 2;
                }
            }
            else
            {
                if (!owner.AggressionPoints.ContainsKey(target))
                {
                    owner.AggressionPoints.Add(target, firstAdd);
                    return 1;
                }
                else
                {
                    owner.AggressionPoints[target] += points;
                    return 2;
                }
            }
        }

        public AiModule GetModule<T>()
        {
            return Modules.FirstOrDefault(m => m is T);
        }

        /// <summary>
        /// get entity with the most aggression points and its aggression points
        /// </summary>
        /// <param name="order">1 = get the first most hated, 2 = get the second most hated, etc</param>
        /// <returns></returns>
        public KeyValuePair<Entity, int> GetMostHatedEntity(int order=1)
        {
            if(order == 1)
                return owner.AggressionPoints.OrderByDescending(t => t.Value).FirstOrDefault();

            return owner.AggressionPoints.OrderByDescending(t => t.Value).Skip(order - 1).FirstOrDefault();
        }

        /// <summary>
        /// reset aggression towards an entity
        /// </summary>
        public void ResetAggression(Entity entity)
        {
            owner.AggressionPoints.Remove(entity);
        }

        /// <summary>
        /// starts coroutine to regularly reduce all stored aggressions (as if forgetting them)
        /// </summary>
        private IEnumerator ReduceAggressionsCoroutine(Character character)
        {
            while (character.isAlive)
            {
                ReduceAggressions(character);

                yield return new WaitForSeconds(aggressionReduceInterval);
            }
        }

        /// <summary>
        /// goes through all hated entities and reduces their aggression points slightly (as if forgetting)
        /// </summary>
        private void ReduceAggressions(Character character)
        {
            var node = Utils.GetNodeAtPos(character.GetPosition());

            foreach (Entity entity in owner.AggressionPoints.Keys.ToArray())
            {
                if (owner is Zombie zombie)
                {
                    if (zombie.rampageAttackTargets != null && zombie.rampageAttackTargets.Contains(entity))
                        continue;
                }

                if (entity == null || !entity.isAlive)
                {
                    owner.AggressionPoints.Remove(entity);
                }
                else
                {
                    if (Utils.PathExists(entity.GetPosition(), node))
                    {
                        owner.AggressionPoints[entity] -= aggressionReduceAmmount;
                    }
                    else
                    {
                        owner.AggressionPoints[entity] -= aggressionReduceAmmountWhenNoMovementPathPossible;
                    }
                    
                    if (owner.AggressionPoints[entity] <= 0)
                    {
                        owner.AggressionPoints.Remove(entity);
                    }
                }
            }
        }
    }
}
