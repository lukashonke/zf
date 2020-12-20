using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data.Ai.Activities;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Assets._ProjectGama.Scripts.Scriptable;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Ai.Orchestrator
{
    /// <summary>
    /// used for instructing (mostly) workers what to do, based on their role
    /// Eg.: Woodcutters will find and cut wood, Transporters will carry stuff around, etc.
    /// </summary>
    public class ActivityOrchestrator : MonoBehaviour
    {
        public int maxConcurrentJobs = 10;
        public int activeCoroutines = 0;

        private float nextUpdate;

        // queue of coroutines to be run
        private Queue<QueueJob> jobQueue = new Queue<QueueJob>();

        // which entities already have a queued job (used so we dont queue more than job for them)
        private HashSet<Entity> queuedJobsForEntities = new HashSet<Entity>();

        private WoodcutterOrchestrator woodcutterOrchestrator;
        private MinerOrchestrator minerOrchestrator;
        private CarrierOrchestrator carrierOrchestrator;
        private WorkshopWorkerOrchestrator workshopOrchestrator;


        public ActivityOrchestrator()
        {
            this.woodcutterOrchestrator = new WoodcutterOrchestrator();
            this.minerOrchestrator = new MinerOrchestrator();
            this.carrierOrchestrator = new CarrierOrchestrator();
            this.workshopOrchestrator = new WorkshopWorkerOrchestrator();
        }

        public void Update()
        {
            if (nextUpdate < Time.time)
            {
                nextUpdate = Time.time + Constants.aiOrchestratorWaitInOneSecond;

                RunWorkers();

                RunJobs();
            }
        }

        private void RunWorkers()
        {
            var workers = GameobjectHolder.Instance.workers;

            foreach (Worker worker in workers)
            {
                if (queuedJobsForEntities.Contains(worker)) continue; // already queued a job for this worker
                if (worker.HasWorkActivity()) continue; // worker already has an in progress work activity
                if (worker.orchestratorData.nextOrchestrationTime > Time.time) continue; // cant orchestrate work for the worker yet

                worker.DebugState("AO", "Start orchestration");

                switch (worker.focus)
                {
                    case WorkerFocus.None:
                    {
                        if (worker.carrying.Count > 0)
                        {
                            carrierOrchestrator.CarryResourcesToStorage(worker);
                            continue;
                        }

                        // idle
                        break;
                    }
                    case WorkerFocus.Woodcutter:
                    {
                        if (worker.carrying.Count == 0)
                        {
                            EnqueueCoroutine(worker, worker, woodcutterOrchestrator.FindAndChopTree(worker));
                            continue;
                        }
                        else
                        {
                            if (worker.carrying.Any(e => e is Zombie))
                            {
                                carrierOrchestrator.CarryResourcesToStorage(worker);
                                continue;
                            }
                            else
                            {
                                EnqueueCoroutine(worker, worker, woodcutterOrchestrator.FindClosestBoxToCarryResourcesTo(worker));
                                continue;
                            }
                        }
                    }
                    case WorkerFocus.Miner:
                    {
                        if (worker.carrying.Count == 0)
                        {
                            EnqueueCoroutine(worker, worker, minerOrchestrator.FindRock(worker));
                            continue;
                        }
                        else
                        {
                            if (worker.carrying.Any(e => e is Zombie))
                            {
                                carrierOrchestrator.CarryResourcesToStorage(worker);
                                continue;
                            }
                            else
                            {
                                EnqueueCoroutine(worker, worker, minerOrchestrator.FindClosestBoxToCarryResourcesTo(worker));
                                continue;
                            }
                        }
                    }
                    case WorkerFocus.TransportResources:
                    {
                        if (worker.carrying.Count > 0)
                        {
                            carrierOrchestrator.CarryResourcesToStorage(worker);
                            continue;
                        }
                        else
                        {
                            switch (worker.carrierPolicy)
                            {
                                case CarrierPolicy.CarryAll:
                                {
                                    //if (worker.orchestratorData.nextConstructionEntityFindTime < Time.time)
                                    if(AnythingToBuild())
                                    {
                                        EnqueueCoroutine(worker, worker, carrierOrchestrator.FindConstructionEntity(worker));
                                    }

                                    //TODO properly prioritize

                                    if (worker.orchestratorData.nextZombieFindTime < Time.time)
                                    {
                                        EnqueueCoroutine(worker, worker, carrierOrchestrator.FindDeadZombiesToCarry(worker, 20f));
                                    }
                                    else if (worker.orchestratorData.nextResourceToCarryFindTime < Time.time)
                                    {
                                        EnqueueCoroutine(worker, worker, carrierOrchestrator.FindResourcesToCarry(worker));
                                    }

                                    break;
                                }
                                case CarrierPolicy.CarryZombies:
                                {
                                    if (worker.orchestratorData.nextZombieFindTime < Time.time)
                                    {
                                        EnqueueCoroutine(worker, worker, carrierOrchestrator.FindDeadZombiesToCarry(worker, 20f));
                                    }

                                    break;
                                }
                                case CarrierPolicy.CarryResources:
                                {
                                    if (worker.orchestratorData.nextResourceToCarryFindTime < Time.time)
                                    {
                                        EnqueueCoroutine(worker, worker, carrierOrchestrator.FindResourcesToCarry(worker));
                                    }
                                    break;
                                }
                                case CarrierPolicy.Build:
                                {
                                    if (worker.orchestratorData.nextConstructionEntityFindTime < Time.time)
                                    {
                                        EnqueueCoroutine(worker, worker, carrierOrchestrator.FindConstructionEntity(worker));
                                    }
                                    break;
                                }
                            }
                        }

                        break;
                    }
                    case WorkerFocus.ReloadTraps:
                    {
                        worker.SetMainWorkActivity(new ReloadTrapActivity(null));
                        break;
                    }
                    case WorkerFocus.WorkshopWorker:
                    {
                        if (worker.workshopBench == null)
                        {
                            // no workshop yet, but carrying something - bring it back before becoming a workshop worker
                            if (worker.carrying.Count > 0)
                            {
                                carrierOrchestrator.CarryResourcesToStorage(worker);
                                continue;
                            }

                            // kdyz nema workshop room prirazenu, prirad mu ji
                            worker.workshopBench = workshopOrchestrator.GetWorkshopBenchToWorkAt();
                        }
                        
                        if (worker.workshopBench != null && worker.workshopBench.CanFunction())
                        {
                            worker.workshopBench.assignedWorker = worker;
                            worker.workshopBench.SetCurrentlyCraftedResource(worker.GetWorkshopCraftedResource());

                            EnqueueCoroutine(worker, worker, workshopOrchestrator.WorkerWorkshopCoroutine(worker));
                        }

                        continue;
                    }
                }
            }
        }

        private bool AnythingToBuild()
        {
            return GameobjectHolder.Instance.constructionEntities.Any(c =>
                c.markedToBeConstructedBy == null && !c.isAborted && !c.isFinished && c.initialized);
        }

        /// <summary>
        /// enqueue Coroutine to be run in a safe way. 
        /// only 'maxConcurrentJobs' number of coroutines can be run simultaneously. 
        /// this ensures it. Too many coroutines at the same time can bring performance issues.
        /// </summary>
        public void EnqueueCoroutine(Entity entity, MonoBehaviour owner, IEnumerator coroutine)
        {
            jobQueue.Enqueue(new QueueJob()
            {
                Coroutine = coroutine,
                CoroutineOwner = owner,
                Entity = entity
            });

            queuedJobsForEntities.Add(entity);
        }

        /// <summary>
        /// only 'maxConcurrentJobs' number of coroutines can be run simultaneously.
        /// This method starts coroutines in queue if capacity allows it.
        /// </summary>
        private void RunJobs()
        {
            if (activeCoroutines < maxConcurrentJobs)
            {
                if (jobQueue.Any())
                {
                    var job = jobQueue.Dequeue();

                    activeCoroutines++;

                    if (job.CoroutineOwner != null)
                    {
                        job.CoroutineOwner.StartCoroutine(Wrap(job));
                    }
                }
            }
        }

        /// <summary>
        /// called when an Activity was released
        /// </summary>
        public void OnActivityRelease()
        {

        }

        /// <summary>
        /// wraps a QueueJob into a coroutine and yield waits for it
        /// </summary>
        private IEnumerator Wrap(QueueJob job)
        {
            try
            {
                yield return job.CoroutineOwner.StartCoroutine(job.Coroutine);

            }
            finally
            {
                activeCoroutines--;

                queuedJobsForEntities.Remove(job.Entity);
            }
        }

        /// <summary>
        /// a Coroutine that can be queued
        /// </summary>
        public class QueueJob
        {
            public Entity Entity { get; set; }
            public MonoBehaviour CoroutineOwner { get; set; }
            public IEnumerator Coroutine { get; set; }
        }
    }
}
