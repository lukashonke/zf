using System;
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
        public int totalMaxConcurrentJobs = 10;
        public int totalActiveCoroutines = 0;

        private float nextUpdate;

        // queue of coroutines to be run
        //private Queue<QueueJob> jobQueue = new Queue<QueueJob>();
        private Dictionary<AiJobId, Queue<QueueJob>> jobQueue = new Dictionary<AiJobId, Queue<QueueJob>>();
        private Dictionary<AiJobId, int> activeJobCounts = new Dictionary<AiJobId, int>();

        // which entities already have a queued job (used so we dont queue more than job for them)
        private HashSet<Entity> queuedJobsForEntities = new HashSet<Entity>();

        public WoodcutterOrchestrator woodcutterOrchestrator;
        public MinerOrchestrator minerOrchestrator;
        public TransportAndBuildOrchestrator transportAndBuildOrchestrator;
        public WorkshopWorkerOrchestrator workshopOrchestrator;
        public FoodGathererOrchestrator foodGathererOrchestrator;
        public CorpseExtractorOrchestrator monsterExtractorOrchestrator;


        public ActivityOrchestrator()
        {
            this.woodcutterOrchestrator = new WoodcutterOrchestrator();
            this.minerOrchestrator = new MinerOrchestrator();
            this.transportAndBuildOrchestrator = new TransportAndBuildOrchestrator();
            this.workshopOrchestrator = new WorkshopWorkerOrchestrator();
            this.foodGathererOrchestrator = new FoodGathererOrchestrator();
            this.monsterExtractorOrchestrator = new CorpseExtractorOrchestrator();

            
            foreach (AiJobId jobId in Enum.GetValues(typeof(AiJobId)))
            {
                jobQueue.Add(jobId, new Queue<QueueJob>());
                activeJobCounts.Add(jobId, 0);
            }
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

        class WorkerManualOrder
        {
            public Worker worker;
            public Func<bool> order;
        }

        private Dictionary<Worker, WorkerManualOrder> manualOrder = new Dictionary<Worker, WorkerManualOrder>();

        public void AddWorkerManualOrder(Worker worker, Func<bool> order)
        {
            // replace previous order if there is one
            if (manualOrder.ContainsKey(worker))
            {
                manualOrder.Remove(worker);
            }

            manualOrder.Add(worker, new WorkerManualOrder()
            {
                worker = worker,
                order = order
            });
        }

        private void RunWorkers()
        {
            var workers = GameobjectHolder.Instance.workers;

            foreach (Worker worker in workers)
            {
                if (queuedJobsForEntities.Contains(worker)) continue; // already queued a job for this worker

                if (manualOrder.ContainsKey(worker))
                {
                    var order = manualOrder[worker];
                    manualOrder.Remove(worker);

                    try
                    {
                        if (order.order())
                        {
                            continue;
                        }
                    }
                    catch (Exception e)
                    {
                        // TODO worker might be dead, null reference?
                        Debug.LogError(e.Message);
                    }
                }

                if (worker.HasWorkActivity()) continue; // worker already has an in progress work activity
                if (worker.orchestratorData.nextOrchestrationTime > Time.time) continue; // cant orchestrate work for the worker yet

                //Debug.Log("worker finding activity");

                worker.DebugState("AO", "Start orchestration");

                switch (worker.focus)
                {
                    case WorkerFocus.None:
                    {
                        if (worker.carrying.Count > 0)
                        {
                            transportAndBuildOrchestrator.CarryResourcesToStorage(worker);
                            continue;
                        }

                        // idle
                        break;
                    }
                    case WorkerFocus.Woodcutter:
                    {
                        if (worker.carrying.Count == 0)
                        {
                            EnqueueCoroutine(worker, worker, woodcutterOrchestrator.FindAndChopTree(worker), AiJobId.FindAndChopTree);
                            continue;
                        }
                        else
                        {
                            if (worker.carrying.Any(e => e is Zombie))
                            {
                                transportAndBuildOrchestrator.CarryResourcesToStorage(worker);
                                continue;
                            }
                            else
                            {
                                EnqueueCoroutine(worker, worker, woodcutterOrchestrator.FindClosestBoxToCarryResourcesTo(worker), AiJobId.FindClosestBoxToCarryResourcesTo);
                                continue;
                            }
                        }
                    }
                    case WorkerFocus.Miner:
                    {
                        if (worker.carrying.Count == 0)
                        {
                            EnqueueCoroutine(worker, worker, minerOrchestrator.FindRock(worker), AiJobId.FindRock);
                            continue;
                        }
                        else
                        {
                            if (worker.carrying.Any(e => e is Zombie))
                            {
                                transportAndBuildOrchestrator.CarryResourcesToStorage(worker);
                                continue;
                            }
                            else
                            {
                                EnqueueCoroutine(worker, worker, minerOrchestrator.FindClosestBoxToCarryResourcesTo(worker), AiJobId.FindClosestBoxToCarryResourcesTo);
                                continue;
                            }
                        }
                    }
                    case WorkerFocus.FoodGatherer:
                    {
                        if (worker.GetCarryingResourceAmount(GameResource.Food) > 0)
                        {
                            transportAndBuildOrchestrator.CarryResourcesToStorage(worker);
                            continue;
                        }
                        else
                        {
                            if (foodGathererOrchestrator.HasOrFindFarm(worker))
                            {
                                if (worker.orchestratorData.nextFarmWorkTime < Time.time)
                                {
                                    EnqueueCoroutine(worker, worker, foodGathererOrchestrator.WorkOnFarm(worker), AiJobId.WorkOnFarm);
                                    continue;
                                }
                                continue;
                            }
                            else
                            {
                                EnqueueCoroutine(worker, worker, foodGathererOrchestrator.FindFood(worker), AiJobId.FindFood);
                                continue;
                            }
                        }
                    }
                    case WorkerFocus.CarryCorpse:
                    {
                        if (worker.carrying.Count > 0)
                        {
                            transportAndBuildOrchestrator.CarryResourcesToStorage(worker);
                            continue;
                        }
                        else
                        {
                            if (worker.orchestratorData.nextZombieFindTime < Time.time)
                            {
                                if (worker.corpseCarryPolicy == CarryCorpsePolicy.CarryCollectedByTrap)
                                {
                                    EnqueueCoroutine(worker, worker, transportAndBuildOrchestrator.FindDeadZombiesInTrapsToCarry(worker, 50f), AiJobId.FindDeadZombiesToCarry);
                                }
                                else
                                {
                                    EnqueueCoroutine(worker, worker, transportAndBuildOrchestrator.FindDeadZombiesToCarry(worker, 20f), AiJobId.FindDeadZombiesToCarry);
                                }
                            }
                        }

                        break;
                    }
                    case WorkerFocus.MonsterExtractor:
                    {
                        if (worker.GetCarryingResourceAmount(GameResource.DemonEssence) > 0)
                        {
                            transportAndBuildOrchestrator.CarryResourcesToStorage(worker);
                            continue;
                        }
                        else
                        {
                            if (monsterExtractorOrchestrator.HasOrFindZombieExtractor(worker))
                            {
                                if (worker.orchestratorData.nextMonsterExtractTime < Time.time)
                                {
                                    EnqueueCoroutine(worker, worker, monsterExtractorOrchestrator.WorkOnExtractingZombies(worker), AiJobId.ExtractMonsters);
                                    continue;
                                }
                                continue;
                            }
                        }

                        break;
                    }
                    case WorkerFocus.TransportAndBuild:
                    {
                        if (worker.carrying.Count > 0)
                        {
                            transportAndBuildOrchestrator.CarryResourcesToStorage(worker);
                            continue;
                        }
                        else
                        {
                            switch (worker.carrierPolicy)
                            {
                                case CarrierPolicy.DoAll:
                                {
                                    //if (worker.orchestratorData.nextConstructionEntityFindTime < Time.time)
                                    if(!Gamesystem.Instance.MapEditor.automaticContinousConstruction && AnythingToBuild())
                                    {
                                        var guid = Guid.NewGuid();
                                        EnqueueCoroutine(worker, worker, transportAndBuildOrchestrator.FindConstructionEntity(worker, guid), AiJobId.FindConstructionEntity, guid);
                                    }
                                    else if (worker.orchestratorData.nextResourceToCarryFindTime < Time.time)
                                    {
                                        EnqueueCoroutine(worker, worker, transportAndBuildOrchestrator.FindResourcesToCarry(worker), AiJobId.FindResourcesToCarry);
                                    }

                                    break;
                                }
                                case CarrierPolicy.CarryResources:
                                {
                                    if (worker.orchestratorData.nextResourceToCarryFindTime < Time.time)
                                    {
                                        EnqueueCoroutine(worker, worker, transportAndBuildOrchestrator.FindResourcesToCarry(worker), AiJobId.FindResourcesToCarry);
                                    }
                                    break;
                                }
                                case CarrierPolicy.Build:
                                {
                                    if (!Gamesystem.Instance.MapEditor.automaticContinousConstruction && worker.orchestratorData.nextConstructionEntityFindTime < Time.time)
                                    {
                                        var guid = Guid.NewGuid();
                                        EnqueueCoroutine(worker, worker, transportAndBuildOrchestrator.FindConstructionEntity(worker, guid), AiJobId.FindConstructionEntity, guid);
                                    }
                                    break;
                                }
                            }
                        }

                        break;
                    }
                    case WorkerFocus.ReloadTraps:
                    {
                        if (worker.carrying.Count > 0)
                        {
                            transportAndBuildOrchestrator.CarryResourcesToStorage(worker);
                            continue;
                        }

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
                                transportAndBuildOrchestrator.CarryResourcesToStorage(worker);
                                continue;
                            }

                            // kdyz nema workshop room prirazenu, prirad mu ji
                            worker.workshopBench = workshopOrchestrator.GetWorkshopBenchToWorkAt();
                        }
                        
                        if (worker.workshopBench != null && worker.workshopBench.CanFunction())
                        {
                            worker.workshopBench.assignedWorker = worker;
                            worker.workshopBench.SetCurrentlyCraftedResource(worker.GetWorkshopCraftedResource());

                            EnqueueCoroutine(worker, worker, workshopOrchestrator.WorkerWorkshopCoroutine(worker), AiJobId.WorkerWorkshopCoroutine);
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
        public void EnqueueCoroutine(Entity entity, MonoBehaviour owner, IEnumerator coroutine, AiJobId jobId=AiJobId.Unknown, Guid guid=default)
        {
            var job = new QueueJob()
            {
                Coroutine = coroutine,
                CoroutineOwner = owner,
                Entity = entity,
                JobId = jobId,
                Guid = guid == default ? Guid.NewGuid() : guid
            };

            jobQueue[jobId].Enqueue(job);

            //Debug.Log("enqueued job " + job.Guid.ToString() + " - " + job.JobId);

            queuedJobsForEntities.Add(entity);
        }

        private int GetMaximumSimulatenousJobs(AiJobId job)
        {
            switch (job)
            {
                case AiJobId.Unknown:
                    return int.MaxValue;
                case AiJobId.FindConstructionEntity:
                case AiJobId.FindAndChopTree:
                    return 1;
                default:
                    //TODO possible configuration per job type here
                    return int.MaxValue;
            }
        }

        private bool CanJobRun(AiJobId job)
        {
            return activeJobCounts[job] < GetMaximumSimulatenousJobs(job);
        }

        /// <summary>
        /// only 'maxConcurrentJobs' number of coroutines can be run simultaneously.
        /// This method starts coroutines in queue if capacity allows it.
        /// </summary>
        private void RunJobs()
        {
            if (totalActiveCoroutines < totalMaxConcurrentJobs)
            {
                foreach (AiJobId jobId in Enum.GetValues(typeof(AiJobId)))
                {
                    if (jobQueue[jobId].Any())
                    {
                        if (CanJobRun(jobId))
                        {
                            var job = jobQueue[jobId].Dequeue();

                            //Debug.Log("running job " + job.Guid.ToString() + " " + job.JobId);

                            totalActiveCoroutines++;
                            activeJobCounts[jobId]++;

                            if (job.CoroutineOwner != null)
                            {
                                job.CoroutineOwner.StartCoroutine(Wrap(job));
                            }
                        }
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
                //Debug.Log("finished job " + job.Guid.ToString() + " - " + job.JobId);

                totalActiveCoroutines--;
                activeJobCounts[job.JobId]--;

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
            public AiJobId JobId { get; set; }
            public Guid Guid { get; set; }
        }
    }
}
