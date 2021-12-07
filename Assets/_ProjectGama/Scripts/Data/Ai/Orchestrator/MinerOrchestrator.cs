using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data.Ai.Activities;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Environment;
using Assets._ProjectGama.Scripts.Mono.Entities.Item;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Util;
using Pathfinding;
using UnityEngine;
using Tree = Assets._ProjectGama.Scripts.Mono.Entities.Environment.Tree;

namespace Assets._ProjectGama.Scripts.Data.Ai.Orchestrator
{
    /// <summary>
    /// methods for worker of role Woodcutter
    /// </summary>
    public class MinerOrchestrator : WorkerOrchestrator
    {
        public IEnumerator FindRock(Worker worker)
        {
            if (Gamesystem.Instance.GameobjectHolder.genericObjects.TryGetValue(typeof(Rock), out var rocks))
            {
                var position = worker.GetPosition();

                var potentialRocks = rocks.Where(r => Gamestatus.Instance.CanMine(((Rock) r).resource));

                var potentialTargets = potentialRocks.Where(t => t.IsKnownToPlayer() && worker.CheckIfSafeToWorkAtPosition(t.GetPosition())).Select(ab => new {s = ab, pos = ab.GetPosition()}).ToList();

                if (potentialTargets.Count == 0)
                {
                    worker.orchestratorData.nextOrchestrationTime = Time.time + 1f;
                    yield break;
                }

                var mp = MultiTargetPath.Construct(position, potentialTargets.Select(pt => pt.pos).ToArray(), null,
                    null);
                mp.pathsForAll = true;

                Utils.CopySeekerSettingsToPath(worker, mp);

                AstarPath.StartPath(mp);
                yield return mp.WaitForPath();

                var closestPathIndex = mp.chosenTarget;

                if (closestPathIndex > -1)
                {
                    var rock = (Rock) potentialTargets[closestPathIndex].s;

                    worker.SetMainWorkActivity(new HarvestActivity(worker, rock));
                }
            }
        }
        
        private bool noResourceCollectorNotificationActive;
        private const string resourceCollectorNotificationId = "miner-resourcecollector";

        public IEnumerator FindClosestBoxToCarryResourcesTo(Worker worker)
        {
            var resource = worker.carrying.OfType<Resource>().FirstOrDefault()?.GetResourceType() ?? GameResource.Money;
            
            if (!Gamestatus.Instance.CanMine(resource))
            {
                Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Warning, resourceCollectorNotificationId.GetHashCode(), $"Build a Resource Collector.", "Your workers have no place to bring resources to.", float.MaxValue, resource.GetResourceIcon());
                noResourceCollectorNotificationActive = true;
                
                worker.orchestratorData.nextOrchestrationTime = Time.time + 1f;
                yield break;
            }

            if (noResourceCollectorNotificationActive)
            {
                Gamesystem.Instance.NotificationSystem.RemoveNotification(resourceCollectorNotificationId.GetHashCode());
            }
            
            if (Gamestatus.Instance.GetFreeCapacityForResource(resource) <= 0)
            {
                worker.orchestratorData.nextOrchestrationTime = Time.time + 1f;
                yield break;
            }
            
            List<StorageBox> allBoxes = new List<StorageBox>();
            

            if (Gamesystem.Instance.GameobjectHolder.structures.TryGetValue(typeof(StorageBox), out var smallBoxes))
            {
                allBoxes.AddRange(smallBoxes.Cast<StorageBox>());
            }

            /*if (Gamesystem.Instance.GameobjectHolder.structures.TryGetValue(typeof(LargeStorageBox),
                out var largeBoxes))
            {
                allBoxes.AddRange(largeBoxes.Cast<StorageBox>());
            }*/

            var carriedResource = worker.GetFirstCarriedResource();
            var position = worker.GetPosition();

            var freeBoxes = allBoxes.OfType<StorageBox>().Where(b => b.IsFree() && b.isAlive && (carriedResource == null || b.CanCollectResource(carriedResource.Value))).ToList();

            var potentialTargets = freeBoxes.Select(ab => new {s = ab, pos = ab.GetPosition()}).ToList();

            var mp = MultiTargetPath.Construct(position, potentialTargets.Select(pt => pt.pos).ToArray(), null, null);
            mp.pathsForAll = true;

            Utils.CopySeekerSettingsToPath(worker, mp);

            //mp.pathsForAll = true;
            AstarPath.StartPath(mp);
            yield return worker.StartCoroutine(mp.WaitForPath());

            var closestPathIndex = mp.chosenTarget;

            int boxNotificationId = ("worker_nofreestoragebox").GetHashCode();

            if (closestPathIndex > -1)
            {
                Gamesystem.Instance.NotificationSystem.RemoveNotification(boxNotificationId);
                var dropBox = (StorageBox) potentialTargets[closestPathIndex].s;
                worker.SetMainWorkActivity(new CarryResourceToStorageActivity(dropBox));
            }
            else
            {
                Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Warning, boxNotificationId, "No free storage capacity!", "One or more workers cannot work.", 10f, Gamesystem.References.genericIcon);
                //Gamesystem.Instance.GamespaceCanvas.AddMessage(worker.GetPosition(), "Cannot find any free storage box!", 1f);
                worker.orchestratorData.nextOrchestrationTime = Time.time + 1f;
            }
        }
    }
}
