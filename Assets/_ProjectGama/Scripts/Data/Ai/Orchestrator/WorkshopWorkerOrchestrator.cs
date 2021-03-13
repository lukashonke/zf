using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data.Ai.Activities;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Item;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Assets._ProjectGama.Scripts.Scriptable;
using Assets._ProjectGama.Scripts.Util;
using Pathfinding;
using UnityEngine;
using GameobjectHolder = Assets._ProjectGama.Scripts.Mono.GameobjectHolder;
using Random = UnityEngine.Random;
using Tree = Assets._ProjectGama.Scripts.Mono.Entities.Environment.Tree;

namespace Assets._ProjectGama.Scripts.Data.Ai.Orchestrator
{
    /// <summary>
    /// methods for worker of role Workshop worker
    /// </summary>
    public class WorkshopWorkerOrchestrator : WorkerOrchestrator
    {
        public WorkshopBench GetWorkshopBenchToWorkAt(WorkshopBench preference=null)
        {
            if (GameobjectHolder.Instance.structures.ContainsKey(typeof(WorkshopBench)))
            {
                foreach (var structure in GameobjectHolder.Instance.structures[typeof(WorkshopBench)])
                {
                    var bench = (WorkshopBench) structure;
                    if ((preference == null || preference == bench) && bench.assignedWorker == null && bench.CanFunction())
                    {
                        return bench;
                    }
                }
            }
            
            return null;
        }

        public IEnumerator WorkerWorkshopCoroutine(Worker worker)
        {
            var bench = worker.workshopBench;
            var craftedResource = worker.workshopBench.craftedResource;
            var craftedResourceMetadata = Gamestatus.Instance.resourceMetadata[craftedResource];
            
            if (Gamestatus.Instance.GetFreeCapacityForResource(craftedResource) <= 0)
            {
                worker.orchestratorData.nextOrchestrationTime = Time.time + 1f;
                yield break;
            }

            var requiredResources = craftedResourceMetadata.tradeSettings.costToCraft;

            bool bringResourcesToCentralStorage = false;
            foreach (Entity carrying in worker.carrying)
            {
                if (carrying is Zombie)
                {
                    bringResourcesToCentralStorage = true;
                    break;
                }
                else if(carrying is Resource res)
                {
                    if (requiredResources.All(rr => rr.resource != res.GetResourceType()))
                    {
                        bringResourcesToCentralStorage = true;
                        break;
                    }
                }
            }

            if (bringResourcesToCentralStorage)
            {
                worker.SetMainWorkActivity(new CarryResourceToStorageActivity());
                yield break;
            }

            var resourcesToFetch = new Dictionary<GameResource, int>();
            foreach (CraftCost cost in requiredResources)
            {
                if (worker.GetCarryingResourceAmount(cost.resource) > 0)
                {
                    worker.SetMainWorkActivity(new CarryResourceToEntityActivity(bench));
                    yield break;
                }
                else
                {
                    var storedAmmount = bench.GetResourcesAmount(cost.resource);
                    if (storedAmmount < cost.ammount)
                    {
                        resourcesToFetch.Add(cost.resource, cost.ammount - storedAmmount);
                    }
                }
            }

            //TODO kdyz jsou v benchi jiny suroviny, tak se musej odnest do hlavního skladiste

            if (resourcesToFetch.Any())
            {
                // kdyz nema material, jde do storage pro material

                foreach (KeyValuePair<GameResource, int> kp in resourcesToFetch)
                {
                    Dictionary<StorageBox, int> boxesWithAmounts = new Dictionary<StorageBox, int>();

                    if (GameobjectHolder.Instance.structures.ContainsKey(typeof(LargeStorageBox)))
                    {
                        foreach (var structure in GameobjectHolder.Instance.structures[typeof(LargeStorageBox)].Where(sb => ((LargeStorageBox)sb).GetStorageBoxType() == BoxType.Generic))
                        {
                            var box = (StorageBox) structure;
                            var amount = box.GetResourcesAmount(kp.Key);
                            if (amount > 0)
                            {
                                boxesWithAmounts.Add(box, amount);
                            }
                        }
                    }

                    if (boxesWithAmounts.Count == 0)
                    {
                        Func<Vector3> posFunc = () =>
                        {
                            if (worker == null || worker.workshopBench == null) return worker.GetPosition();

                            var accessPos = worker.workshopBench.GetAccessPointWorldPos();
                            return accessPos != null ? accessPos.Value : worker.workshopBench.GetPosition();
                        };

                        worker.SetMoveTarget(posFunc, false, Random.Range(0, 1f));

                        var resource = resourcesToFetch.First();

                        foreach (var res in resourcesToFetch)
                        {
                            int id = ("outof" + res.Key).GetHashCode();

                            Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Warning, id, "Out of " + resourcesToFetch.First().Key.GetResourceUiName() + "!", "One or more workshops cannot operate.", 5f, kp.Key.GetResourceIcon());
                        }

                        worker.Message("damnit we have no " + resource, 1f, Random.Range(0, 1));

                        worker.orchestratorData.nextOrchestrationTime = Time.time + 2f;

                        yield break;
                    }

                    Entity[] targetBoxes = boxesWithAmounts.OrderByDescending(b => b.Value).Select(b => b.Key).ToArray();

                    worker.StartCoroutine(Utils.FindEntityWithShortestPath(worker, worker.GetPosition(), targetBoxes, (box) =>
                    {
                        if (box != null)
                        {
                            worker.SetMainWorkActivity(new RetrieveResourceFromStorageActivity(worker, (StorageBox) box, resourcesToFetch));
                        }
                    }));

                    yield break;
                }
            }
            else
            {
                worker.Message($"crafting {worker.workshopBench.craftedResource}!", 1f, Random.Range(0, 1));

                worker.SetMainWorkActivity(new CraftResourceActivity(worker, craftedResource, bench));

                /// kdyz ma material u table, vyrobi novou vec
                /// kdyz ma novou vec, donese ji do skladiste
            }
        }
    }
}
