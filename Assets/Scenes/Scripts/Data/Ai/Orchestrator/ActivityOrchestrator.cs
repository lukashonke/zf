using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Data.Ai.Activities;
using Assets.Scenes.Scripts.Mono;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Item;
using UnityEngine;

namespace Assets.Scenes.Scripts.Data.Ai.Orchestrator
{
    /// <summary>
    /// used for instructing (mostly) workers what to do, based on their role
    /// Woodcutters will find and cut wood, Transporters will carry stuff around, etc.
    /// </summary>
    public class ActivityOrchestrator : MonoBehaviour
    {
        private float nextUpdate;
        public float updateInterval = 0.1f;

        private Queue<QueueJob> jobQueue = new Queue<QueueJob>();

        private HashSet<Entity> queuedJobsForEntities = new HashSet<Entity>();
        private Dictionary<Entity, QueueJob> finishedJobs = new Dictionary<Entity, QueueJob>();

        private WoodcutterOrchestrator woodcutterOrchestrator;
        private CarrierOrchestrator carrierOrchestrator;

        public int maxConcurrentJobs = 10;
        public int activeCoroutines = 0;

        public ActivityOrchestrator()
        {
            this.woodcutterOrchestrator = new WoodcutterOrchestrator();
            this.carrierOrchestrator = new CarrierOrchestrator();
        }

        public void Update()
        {
            if (nextUpdate < Time.time)
            {
                nextUpdate = Time.time + updateInterval;

                RunWorkers();

                RunJobs();
            }
        }

        public void RunJobs()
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

        public void RunWorkers()
        {
            var workers = GameobjectHolder.Instance.players.OfType<Worker>().ToList(); //TODO optimize

            foreach (Worker worker in workers)
            {
                if (queuedJobsForEntities.Contains(worker)) continue; // already queued job for this worker
                if (worker.HasWorkActivity()) continue;
                if (worker.orchestratorData.nextOrchestrationTime > Time.time) continue;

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
                            EnqueueCoroutine(worker, worker, woodcutterOrchestrator.FindClosestBoxToCarryResourcesTo(worker));
                            continue;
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
                            }
                        }

                        break;
                    }
                    case WorkerFocus.ReloadTraps:
                    {
                        worker.SetMainActivity(new ReloadTrapActivity(null));
                        break;
                    }
                }
            }
        }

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

        public class QueueJob
        {


            public Entity Entity { get; set; }
            public MonoBehaviour CoroutineOwner { get; set; }
            public IEnumerator Coroutine { get; set; }
        }

        public void OnActivityRelease()
        {

        }
    }
}
