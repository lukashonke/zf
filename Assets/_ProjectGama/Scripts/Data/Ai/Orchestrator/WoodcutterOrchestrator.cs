using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data.Ai.Activities;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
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
    public class WoodcutterOrchestrator : WorkerOrchestrator
    {
        public IEnumerator FindAndChopTree(Worker worker)
        {
            /*if (!Gamestatus.Instance.CanMine(GameResource.Wood))
            {
                worker.orchestratorData.nextOrchestrationTime = Time.time + 1f;
                yield break;
            }*/
            
            if (Gamesystem.Instance.GameobjectHolder.genericObjects.TryGetValue(typeof(Tree), out var trees))
            {
                var position = worker.GetPosition();

                var potentialTargets = trees.Where(t => t.IsKnownToPlayer() && t.CanBeHarvested() && (((Tree)t).assignedWorkerId == null || ((Tree)t).assignedWorkerId == worker.GetEntityId()) && worker.CheckIfSafeToWorkAtPosition(t.GetPosition())).Select(ab => new { s = ab, pos = ab.GetPosition()}).ToList();
                
                if (potentialTargets.Count == 0)
                {
                    worker.orchestratorData.nextOrchestrationTime = Time.time + 1f;
                    yield break;
                }

                var mp = MultiTargetPath.Construct(position, potentialTargets.Select(pt => pt.pos).ToArray(), null, null);
                mp.pathsForAll = true;

                Utils.CopySeekerSettingsToPath(worker, mp);

                AstarPath.StartPath(mp);
                yield return mp.WaitForPath();

                var closestPathIndex = mp.chosenTarget;

                if (closestPathIndex > -1)
                {
                    var tree = (Tree) potentialTargets[closestPathIndex].s;

                    if (tree.assignedWorkerId == null || tree.assignedWorkerId == worker.GetEntityId())
                    {
                        worker.SetMainWorkActivity(new HarvestActivity(worker, tree));
                    }
                }
            }
        }

        private bool noResourceCollectorNotificationActive;
        private const string resourceCollectorNotificationId = "woodcutter-resourcecollector";

        public IEnumerator FindClosestBoxToCarryResourcesTo(Worker worker)
        {
            if (!Gamestatus.Instance.CanMine(GameResource.Wood))
            {
                Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Warning, resourceCollectorNotificationId.GetHashCode(), $"Build a Resource Collector.", "Your workers have no place to bring resources to.", float.MaxValue, Gamesystem.References.resourceWoodIcon);
                noResourceCollectorNotificationActive = true;
                
                worker.orchestratorData.nextOrchestrationTime = Time.time + 1f;
                yield break;
            }

            if (noResourceCollectorNotificationActive)
            {
                Gamesystem.Instance.NotificationSystem.RemoveNotification(resourceCollectorNotificationId.GetHashCode());
            }
            
            switch (worker.woodcuttingPolicy)
            {
                case WoodcuttingPolicy.CarryToClosestStorageBox:
                {
                    var resource = worker.carrying.OfType<Resource>().FirstOrDefault()?.GetResourceType() ?? GameResource.Money;
                    if (Gamestatus.Instance.GetFreeCapacityForResource(resource) <= 0)
                    {
                        worker.orchestratorData.nextOrchestrationTime = Time.time + 1f;
                        yield break;
                    }
                    
                    List<StorageBox> allBoxes = new List<StorageBox>();
                    

                    if(Gamesystem.Instance.GameobjectHolder.structures.TryGetValue(typeof(StorageBox), out var smallBoxes))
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

                    var potentialTargets = freeBoxes.Select(ab => new { s = ab, pos = ab.GetPosition()}).ToList();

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

                    break;
                }
                case WoodcuttingPolicy.DoNothingWhenClosestIsFull:
                {
                    throw new NotImplementedException();
                }
            }
        }
    }
}