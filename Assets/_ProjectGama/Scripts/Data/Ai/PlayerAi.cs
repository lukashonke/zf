using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using _ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data.Ai.Activities;
using Assets._ProjectGama.Scripts.Data.Ai.Orchestrator;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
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
        private float nextActivityUpdateInterval;

        private readonly WaitForSeconds nextUActivityUpdateWaiter = new WaitForSeconds(Constants.aiEntityWaitInOneSecond);
        private readonly WaitForSeconds nextEntityUpdateWaiter = new WaitForSeconds(Constants.aiEntityWaitInOneSecond);

        public PlayerAi(Character owner, float aggressionReduceInterval, float defaultActivityUpdateInterval) : base(owner, aggressionReduceInterval)
        {
            this.defaultActivityUpdateInterval = defaultActivityUpdateInterval;

            if(!(owner is Player)) throw new Exception("Player AI must be given to a player");
        }

        /// <summary>
        /// called in Player's Start()
        /// </summary>
        public override void OnStart()
        {
            base.OnStart();

            this.orchestrator = Gamesystem.Instance.ActivityOrchestrator;
        }

        /// <summary>
        /// called in Player's Load()
        /// </summary>
        public void LoadActivities(Player p)
        {
            if (p.activities.Any() && !activityCoroutineRunning)
            {
                p.StartCoroutine(RunActivityUpdate(p));
            }
        }

        public override void OnDie(Entity killer)
        {
            base.OnDie(killer);

            Player player = (Player) owner;

            foreach (var activity in player.activities)
            {
                activity.OnRelease(player);

                orchestrator.OnActivityRelease();
            }

            player.activities.Clear();
        }

        /// <summary>
        /// adds activity to player's AI and sets it as InProgress
        /// </summary>
        public void AddActivity(Player p, Activity a)
        {
            if (a.OnStart(p))
            {
                a.status = Status.InProgress;

                p.activities.Add(a);

                ForceUpdateActivitiesNow();

                if (!activityCoroutineRunning)
                {
                    p.DebugState("PAI", "started coroutines");

                    p.StartCoroutine(RunActivityUpdate(p));
                }
            }
            else
            {
                a.status = Status.Terminated;
            }
        }

        /// <summary>
        /// runs coroutine to update activities
        /// </summary>
        private IEnumerator RunActivityUpdate(Player p)
        {
            activityCoroutineRunning = true;

            p.DebugState("PAI", "RunActivityUpdate start");

            //TODO !! pridat moznost zrychlit

            while (Time.time < nextActivityUpdateInterval)
            {
                yield return nextUActivityUpdateWaiter;
            }

            p.DebugState("PAI", "RunActivityUpdate after wait - " + p.activities.Count + " act.");

            nextActivityUpdateInterval = Time.time + defaultActivityUpdateInterval;

            while (p.activities.Any())
            {
                float nextUpdateInterval = defaultActivityUpdateInterval;
                bool runWait = true;

                p.DebugState("PAI", "Activity Update");

                // TODO order by priority + support for always running activities by Priority?
                //TODO ted funguje dobre jen kdyz ma jen jednu aktivity

                if (!p.isPausingActivities)
                {
                    List<Activity> toRemove = null;
                    int activityCount = p.activities.Count;

                    for (var index = 0; index < activityCount; index++)
                    {
                        if (activityCount != p.activities.Count)
                        {
                            break;
                        }

                        Activity activity = p.activities[index];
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

                            //Debug.Log("Activity result: " + result + " at " + Time.time);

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
                    nextActivityUpdateInterval = Time.time + nextUpdateInterval;

                    while (Time.time < nextActivityUpdateInterval)
                    {
                        yield return nextEntityUpdateWaiter;
                    }

                    p.DebugState("PAI", "RunActivityUpdate after wait - " + p.activities.Count + " act.");
                }
            }

            activityCoroutineRunning = false;
        }

        public void ForceUpdateActivitiesNow()
        {
            nextActivityUpdateInterval = 0;
        }
    }
}