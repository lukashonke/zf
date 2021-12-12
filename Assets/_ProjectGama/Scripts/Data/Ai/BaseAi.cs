using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Assets._ProjectGama.Scripts.Data.Ai.Modules;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Scriptable;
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
        /// owner of this AI
        /// </summary>
        protected readonly Character owner;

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

        protected bool isAiStopped = false;

        protected bool moduleCoroutinesStarted = false;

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
        public virtual void OnStart()
        {
            if (Modules == null) return;

            //Timing.RunCoroutine()
            if (aggressionReduceInterval > 0)
            {
                owner.StartCoroutine(ReduceAggressionsCoroutine());
            }

            foreach (AiModule module in Modules)
            {
                module.OnStart(owner);
            }

            if (!PerformanceSettings.throttleAi)
            {
                owner.StartCoroutine(StartCoroutinesCoroutine());
            }
        }

        public void OnAITick()
        {
            for (var index = 0; index < Modules.Count; index++)
            {
                AiModule module = Modules[index];
                if (Time.time > module.nextRunTime)
                {
                    if (!module.isPaused && module.CanUpdate(owner))
                    {
                        try
                        {
                            module.OnUpdate(owner);
                        }
                        catch (Exception e)
                        {
                            Debug.LogError(e);
                        }
                    }
                    
                    module.nextRunTime = Time.time + owner.GetAiModuleUpdateInterval(module);
                }
            }
        }

        private IEnumerator StartCoroutinesCoroutine()
        {
            yield return null; // wait one frame

            if (!moduleCoroutinesStarted) //TODO start coroutines in a better place, not here
            {
                moduleCoroutinesStarted = true;

                foreach (var kp in Modules.GroupBy(m => owner.GetAiModuleUpdateInterval(m)))
                {
                    var interval = kp.Key;

                    if (kp.Count() == 1)
                    {
                        owner.StartCoroutine(UpdateModuleCoroutine(kp.First(), interval));
                    }
                    else
                    {
                        owner.StartCoroutine(UpdateModuleCoroutine(kp.ToList(), interval));
                    }
                }
            }
        }

        /// <summary>
        /// called from player's Update()
        /// </summary>
        public void OnUpdate()
        {
            
        }

        /// <summary>
        /// starts update coroutine for a single AiModule
        /// </summary>
        private IEnumerator UpdateModuleCoroutine(AiModule module, float interval)
        {
            var waiter = new WaitForSeconds(interval);

            while (owner.isAlive)
            {
                yield return waiter;

                if (!module.isPaused && module.CanUpdate(owner))
                {
                    try
                    {
                        if (PerformanceSettings.useQueuesForAi)
                        {
                            QueueHub.AddJobToQueue((int) owner.GetAiQueue(), owner.gameObject, () => module.OnUpdate(owner));
                        }
                        else
                        {
                            module.OnUpdate(owner);
                        }
                    }
                    catch (Exception e)
                    {
                        Debug.LogError(e);
                    }
                }
            }
        }

        /// <summary>
        /// starts update coroutine for multiple AiModule ran at the same interval
        /// </summary>
        private IEnumerator UpdateModuleCoroutine(List<AiModule> modules, float interval)
        {
            var waiter = new WaitForSeconds(interval);

            while (owner.isAlive)
            {
                yield return waiter;

                foreach (AiModule module in modules)
                {
                    if (!module.isPaused && module.CanUpdate(owner))
                    {
                        try
                        {
                            if (PerformanceSettings.useQueuesForAi)
                            {
                                QueueHub.AddJobToQueue((int) owner.GetAiQueue(), owner.gameObject, () => module.OnUpdate(owner));
                            }
                            else
                            {
                                module.OnUpdate(owner);
                            }
                        }
                        catch (Exception e)
                        {
                            Debug.LogError(e);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// called when character reaches its move target
        /// </summary>
        public void OnDestinationReached()
        {
            foreach (var module in Modules)
            {
                if (!module.isPaused) continue;
                module.OnDestinationReached(owner);
            }
        }

        /// <summary>
        /// called when character attacks an entity
        /// </summary>
        public void OnAttack(Entity target, int damage)
        {
            foreach (var module in Modules)
            {
                if (!module.isPaused) continue;
                module.OnAttack(owner, target, damage);
            }
        }

        /// <summary>
        /// called when character kills an entity
        /// </summary>
        public void OnKill(Entity target)
        {
            foreach (var module in Modules)
            {
                if (!module.isPaused) continue;
                module.OnKill(owner, target);
            }
        }

        public virtual void OnDie(Entity killer)
        {
            if (PerformanceSettings.useQueuesForAi)
            {
                QueueHub.RemoveJobFromQueue((int) owner.GetAiQueue(), owner.gameObject);
            }
        }

        public virtual void OnAttackTargetDied(Entity attackTarget)
        {
            foreach (AiModule module in Modules)
            {
                if (!module.isPaused) continue;
                module.OnAttackTargetDied(owner, attackTarget);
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
        /// <param name="firstAddPoints">if this AI doesnt have 'target' yet, this is the ammount of aggression that will be added</param>
        /// <param name="maxAggro">max number of aggression that can exist towards 'target'</param>
        /// <returns>0 = not added, 1 = added first aggro, 2 = added more aggro</returns>
        public int AddAggression(Entity target, int points, int firstAddPoints, int? maxAggro=null)
        {
            if (target.isBuildingPlaceholder) return 0; // no aggro added
            if (owner.sedatedUntil > Time.time) return 0;

            if (maxAggro.HasValue)
            {
                if (!owner.AggressionPoints.ContainsKey(target))
                {
                    owner.AggressionPoints.Add(target, Math.Min(firstAddPoints, maxAggro.Value));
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
                    owner.AggressionPoints.Add(target, firstAddPoints);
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

        public void ResetAggression()
        {
            owner.AggressionPoints.Clear();
        }

        /// <summary>
        /// starts coroutine to regularly reduce all stored aggressions (as if forgetting them)
        /// </summary>
        private IEnumerator ReduceAggressionsCoroutine()
        {
            var waiter = new WaitForSeconds(aggressionReduceInterval);
            while (owner.isAlive)
            {
                ReduceAggressions();

                yield return waiter;
            }
        }

        /// <summary>
        /// goes through all hated entities and reduces their aggression points slightly (as if forgetting)
        /// </summary>
        private void ReduceAggressions()
        {
            var node = Utils.GetNodeAtPos(owner.GetPosition());

            foreach (Entity entity in owner.AggressionPoints.Keys.ToArray())
            {
                if (owner is Zombie zombie)
                {
                    // ignore rampage attack zombies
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
