using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Data.Ai.Activities;
using Assets._ProjectGama.Scripts.Data.Ai.Modules;
using Assets._ProjectGama.Scripts.Data.Ai.Orchestrator;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Ai
{
    /// <summary>
    /// represents worker or soldier AI that can also use Activities
    /// </summary>
    public class PlayerAi : BaseAi
    {
        private bool activityCoroutineRunning = false;

        /// <summary>
        /// Activity orchestrator which controls this AI's activities
        /// </summary>
        private ActivityOrchestrator orchestrator;

        /// <summary>
        /// How often is Activity's Update() method can be called
        /// </summary>
        private readonly float defaultActivityUpdateInterval;

        public PlayerAi(Character owner, float aggressionReduceInterval, float defaultActivityUpdateInterval) : base(owner, aggressionReduceInterval)
        {
            this.defaultActivityUpdateInterval = defaultActivityUpdateInterval;
        }

        public override void OnStart(Character character)
        {
            base.OnStart(character);

            this.orchestrator = Gamesystem.Instance.ActivityOrchestrator;
        }

        public void OnLoad(Player p)
        {
            if (p.activities.Any() && !activityCoroutineRunning)
            {
                p.StartCoroutine(RunActivityUpdate(p));
            }
        }

        public void AddActivity(Player p, Activity a)
        {
            if (a.OnStart(p))
            {
                a.status = Status.InProgress;

                p.activities.Add(a);

                if (!activityCoroutineRunning)
                {
                    p.StartCoroutine(RunActivityUpdate(p));
                }
            }
            else
            {
                a.status = Status.Terminated;
            }
        }

        public IEnumerator RunActivityUpdate(Player p)
        {
            activityCoroutineRunning = true;

            yield return new WaitForSeconds(defaultActivityUpdateInterval);

            while (p.activities.Any())
            {
                float nextUpdateInterval = defaultActivityUpdateInterval;
                bool runWait = true;

                // TODO order by priority + support for always running activities by Priority?
                //TODO ted funguje dobre jen kdyz ma jen jednu aktivity
                //TODO pridat continous activity FIND work kdyz ma spravnej focus 

                if (!p.isPausingActivities)
                {
                    List<Activity> toRemove = null;
                    foreach (Activity activity in p.activities)
                    {
                        if (p.gameObject != null && !p.isAlive && !activity.CanUpdateWhenDead(p))
                        {
                            if (toRemove == null) toRemove = new List<Activity>();
                            toRemove.Add(activity);
                            continue;
                        }

                        if (activity.status == Status.Terminated || activity.CanTerminate(p))
                        {
                            if (toRemove == null) toRemove = new List<Activity>();
                            toRemove.Add(activity);
                        }
                        else if (activity.CanUpdate(p))
                        {
                            var result = activity.Update(p);

                            if (result == Activity.SUCCESS)
                            {
                                // activity ran - no more activity to run
                                break;
                            }
                            else if (result == Activity.NOT_RUN)
                            {
                                // continue with next activity
                                continue;
                            }
                            else if (result == Activity.TERMINATE)
                            {
                                // delete this activity
                                if (toRemove == null) toRemove = new List<Activity>();
                                toRemove.Add(activity);
                                continue;
                            }
                            else if (result > 0)
                            {
                                // set next update interval
                                nextUpdateInterval = result / 1000f; // create float of seconds
                            }
                            else if (result == 0)
                            {
                                // dont wait till next update - run immediatelly
                                runWait = false;
                            }
                        }
                    }

                    if (toRemove != null)
                    {
                        foreach (Activity activity in toRemove)
                        {
                            // release activity
                            activity.OnRelease(p);

                            orchestrator.OnActivityRelease();

                            p.activities.Remove(activity);
                        }
                    }
                }

                if (runWait)
                {
                    yield return new WaitForSeconds(nextUpdateInterval);
                }
            }

            activityCoroutineRunning = false;
        }
    }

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

        private readonly Character owner;
        private bool coroutinesStarted = false;

        public BaseAi(Character owner, float aggressionReduceInterval, int aggressionReduceAmmount = 1, int aggressionReduceAmmountWhenNoMovementPathPossible = 2)
        {
            this.owner = owner;
            this.aggressionReduceAmmount = aggressionReduceAmmount;
            this.aggressionReduceInterval = aggressionReduceInterval;
            this.aggressionReduceAmmountWhenNoMovementPathPossible = aggressionReduceAmmountWhenNoMovementPathPossible;
        }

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
            if (owner is Zombie zombie)
            {
                if (zombie.rampageAttackTargets == null)
                {
                    zombie.rampageAttackTargets = new List<Entity>();
                }

                zombie.rampageAttackTargets.Add(target);
            }
        }

        public void ForgetRampageAttackTargets()
        {
            if (owner is Zombie zombie)
            {
                if (zombie.rampageAttackTargets == null) return;

                foreach (Entity target in zombie.rampageAttackTargets)
                {
                    ResetAggression(target);
                }
            }
        }

        /// <summary>
        /// Add aggression of this AI towards 'target'
        /// </summary>
        /// <param name="target">who is being hated</param>
        /// <param name="points">aggression points to add</param>
        /// <param name="firstAdd">if this AI doesnt have 'target' yet, this is the ammount of aggression that will be added</param>
        /// <param name="maxAggro">max number of aggro that can be towards 'target'</param>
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

        public KeyValuePair<Entity, int> GetMostHatedEntity(int order=1)
        {
            if(order == 1)
                return owner.AggressionPoints.OrderByDescending(t => t.Value).FirstOrDefault();

            return owner.AggressionPoints.OrderByDescending(t => t.Value).Skip(order - 1).FirstOrDefault();
        }

        public void ResetAggression(Entity entity)
        {
            owner.AggressionPoints.Remove(entity);
        }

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
