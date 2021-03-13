using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data.Ai.Activities;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Environment;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Assets._ProjectGama.Scripts.Util;
using Pathfinding;
using UnityEngine;
using Random = UnityEngine.Random;
using Tree = Assets._ProjectGama.Scripts.Mono.Entities.Environment.Tree;

namespace Assets._ProjectGama.Scripts.Data.Ai.Orchestrator
{
    /// <summary>
    /// methods for worker of role Woodcutter
    /// </summary>
    public class FoodGathererOrchestrator : WorkerOrchestrator
    {
        public IEnumerator FindFood(Worker worker)
        {
            if (Gamesystem.Instance.GameobjectHolder.genericObjects.TryGetValue(typeof(FruitBush), out var bushes))
            {
                var position = worker.GetPosition();

                var potentialTargets = bushes.Where(t => t.IsKnownToPlayer() && ((FruitBush)t).CanBeHarvested() && worker.CheckIfSafeToWorkAtPosition(t.GetPosition())).Select(ab => new {s = (FruitBush) ab, pos = ab.GetPosition()}).ToList();

                var mp = MultiTargetPath.Construct(position, potentialTargets.Select(pt => pt.pos).ToArray(), null, null);
                mp.pathsForAll = true;

                Utils.CopySeekerSettingsToPath(worker, mp);

                AstarPath.StartPath(mp);
                yield return mp.WaitForPath();

                var closestPathIndex = mp.chosenTarget;

                if (closestPathIndex > -1)
                {
                    var bush = (FruitBush) potentialTargets[closestPathIndex].s;

                    worker.SetMainWorkActivity(new HarvestActivity(worker, bush));
                }
            }
        }

        public IEnumerator WorkOnFarm(Worker worker)
        {
            var oven = worker.assignedOven;

            if (worker.CarryingAnythingExceptResourceOfType(GameResource.Wheat, GameResource.Food))
            {
                Debug.LogError("What now?");
            }

            if (oven == null || !oven.IsFunctional())
            {
                worker.orchestratorData.nextFarmWorkTime = Time.time + 1f;
                yield break;
            }

            var farm = oven.parentStructure as Farm;
            if (farm == null)
            {
                worker.orchestratorData.nextFarmWorkTime = Time.time + 1f;
                yield break;
            }

            if (oven.GetResourcesAmount(GameResource.Wheat) > 0)
            {
                worker.Message($"baking bread!", 1f, Random.Range(0, 1));
                worker.SetMainWorkActivity(new CraftResourceActivity(worker, GameResource.Food, oven));
                yield break;
            }

            var fieldsQuery = farm.cropFields.Where(t => t.assignedWorker == null || t.assignedWorker == worker);

            var toSeed = fieldsQuery.Where(f => f.CanBeSeeded()).ToArray();

            if (toSeed.Any())
            {
                CropField targetToSeed = null;

                yield return Utils.FindEntityWithShortestPath(worker, worker.GetPosition(), toSeed, (targets) =>
                {
                    if (targets != null && worker != null && worker.isAlive)
                    {
                        var targetField = (CropField) targets;
                        if (targetField.CanBeSeeded() && (targetField.assignedWorker == null || targetField.assignedWorker == worker))
                        {
                            targetToSeed = targetField;
                        }
                    }
                });

                if (targetToSeed != null)
                {
                    worker.SetMainWorkActivity(new SeedActivity(worker, targetToSeed));
                    yield break;
                }
            }

            if (worker.CanStillCarry())
            {
                var toHarvest = fieldsQuery.Where(f => f.CanBeHarvested()).ToArray();

                if (toHarvest.Any())
                {
                    CropField targetToHarvest = null;

                    yield return Utils.FindEntityWithShortestPath(worker, worker.GetPosition(), toHarvest, (targets) =>
                    {
                        if (targets != null && worker != null && worker.isAlive)
                        {
                            var targetField = (CropField)targets;
                            if (targetField.CanBeHarvested() && (targetField.assignedWorker == null || targetField.assignedWorker == worker))
                            {
                                targetToHarvest = targetField;
                            }
                        }
                    });

                    if (targetToHarvest != null)
                    {
                        worker.SetMainWorkActivity(new HarvestActivity(worker, targetToHarvest));
                        yield break;
                    }
                }
            }

            if (worker.GetCarryingResourceAmount(GameResource.Wheat) > 0)
            {
                worker.SetMainWorkActivity(new CarryResourceToEntityActivity(oven));
                yield break;
            }
        }

        public Oven GetFreeOven(Oven preferenceOven=null)
        {
            if (GameobjectHolder.Instance.structures.ContainsKey(typeof(Farm)))
            {
                foreach (var structure in GameobjectHolder.Instance.structures[typeof(Farm)])
                {
                    var farm = (Farm) structure;
                    
                    foreach (Oven oven in farm.ovens)
                    {
                        if ((preferenceOven == null || oven == preferenceOven) && oven.assignedWorker == null)
                        {
                            return oven;
                        }
                    }
                }
            }

            return null;
        }

        public bool HasOrFindFarm(Worker worker, Oven preferenceOven=null)
        {
            if (worker.assignedOven == null)
            {
                var freeOven = GetFreeOven();

                if (freeOven != null)
                {
                    worker.SetAssignedOven(freeOven);
                }
            }

            return worker.assignedOven != null;
        }
    }
}
