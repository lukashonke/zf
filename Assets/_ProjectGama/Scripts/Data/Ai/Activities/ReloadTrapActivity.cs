using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using Pathfinding;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Ai.Activities
{
    /// <summary>
    /// Go and reload trap(s)
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public class ReloadTrapActivity : Activity
    {
        /// <summary>
        /// list of traps this activity is assigned to reload
        /// </summary>
        public List<Trap> assignedTraps;
        [JsonProperty] public List<long> assignedTrapIds;

        /// <summary>
        /// if true, worker is currently looking for a trap to reload
        /// </summary>
        private bool isLookingForTrap = false;

        /// <summary>
        /// if true, worker is currently reloading a trap now
        /// </summary>
        private bool isReloading = false;

        /// <summary>
        /// current trap to be reloaded
        /// </summary>
        private Trap currentLoadingTrap;

        /// <summary>
        /// list of traps that were already reloaded in the 'round robin' style.
        /// When all traps to be reloaded are in this list, this list will clear and the round will restart
        /// </summary>
        private List<Trap> roundLoadedTraps = new List<Trap>();

        public HashSet<ConstructionEntity> toReloadQueue;

        public ReloadTrapActivity(Trap t)
        {
            this.assignedTraps = new List<Trap>();
            if (t != null && t.isAlive)
            {
                this.assignedTraps.Add(t);
            }
        }
        
        public ReloadTrapActivity(ConstructionEntity t, Character character)
        {
            this.assignedTraps = new List<Trap>();
            if (t != null && !t.isFinished && !t.isAborted)
            {
                AddOrRemoveTrapBeingConstructed(t, character, true);
            }
        }

        /// <summary>
        /// adds trap to the list of reloaded traps
        /// </summary>
        public bool AddOrRemoveTrap(Trap t, Character character, bool makeOnlyTrap)
        {
            if (t != null && t.isAlive)
            {
                if (makeOnlyTrap)
                {
                    foreach (Trap trap in assignedTraps)
                    {
                        trap.assignedWorkers.Remove(character);
                    }
                    assignedTraps.Clear();
                    assignedTraps.Add(t);

                    foreach (Trap assignedTrap in assignedTraps)
                    {
                        if (!assignedTrap.assignedWorkers.Contains(character))
                        {
                            assignedTrap.assignedWorkers.Add(character);
                        }
                    }
                }
                else
                {
                    if (!assignedTraps.Contains(t))
                    {
                        assignedTraps.Add(t);

                        foreach (Trap assignedTrap in assignedTraps)
                        {
                            if (!assignedTrap.assignedWorkers.Contains(character))
                            {
                                assignedTrap.assignedWorkers.Add(character);
                            }
                        }
                    }
                    else
                    {
                        t.assignedWorkers.Remove(character);
                        assignedTraps.Remove(t);
                    }
                }

                return true;
            }

            return false;
        }

        public bool AddOrRemoveTrapBeingConstructed(ConstructionEntity t, Character character, bool makeOnlyTrap)
        {
            if (t != null && !t.isFinished && !t.isAborted)
            {
                if (toReloadQueue == null)
                {
                    toReloadQueue = new HashSet<ConstructionEntity>();
                }

                t.onAbortCallback += entity =>
                {
                    if (toReloadQueue != null)
                    {
                        toReloadQueue.Remove(entity);
                    }
                };

                t.onFinishCallback += (entity, go) =>
                {
                    if (go != null)
                    {
                        var trap = go.GetEntity() as Trap;
                        if (trap != null)
                        {
                            AddOrRemoveTrap(trap, character, makeOnlyTrap);
                        }
                    }
                    
                    if (toReloadQueue != null)
                    {
                        toReloadQueue.Remove(entity);
                    }
                };
                
                toReloadQueue.Add(t);
                
                return true;
            }

            return false;
        }

        public override bool OnStart(Character character)
        {
            if (Gamesystem.Instance.upgradableConstants.automaticTrapReload)
            {
                return false;
            }
            
            if (assignedTraps != null)
            {
                foreach (Trap trap in assignedTraps)
                {
                    trap.assignedWorkers.Add(character);
                }
            }

            return true;
        }

        public override void OnRelease(Character character)
        {
            ((Worker) character).SetOperatingTrap(null);

            if (assignedTraps != null)
            {
                foreach (Trap trap in assignedTraps)
                {
                    trap.assignedWorkers.Remove(character);
                }

                assignedTraps = null;
            }
        }

        public override bool CanTerminate(Character character)
        {
            if (Gamesystem.Instance.upgradableConstants.automaticTrapReload)
            {
                return true;
            }
            
            if (assignedTraps == null) return true;

            return false;
        }

        public override bool CanUpdate(Character character)
        {
            return character.CanWork();
        }

        private void FindTrap(Worker worker)
        {
            if (isLookingForTrap) return;

            isLookingForTrap = true;

            worker.StartCoroutine(FindTrapCoroutine(worker));
        }

        private IEnumerator FindTrapCoroutine(Worker worker)
        {
            var availableTraps = GameobjectHolder.Instance.traps;

            Trap foundTrap = null;

            var traps = availableTraps.Where(t => t.isAlive && t.assignedWorkers.Count == 0).GroupBy(t => t.assignedWorkers.Count).ToList();

            var position = worker.GetPosition();

            foreach (var groupedTraps in traps.OrderBy(t => t.Key))
            {
                var possibleTraps = groupedTraps.Select(t => new
                {
                    Trap = t,
                    Path = t.GetWorkerAccessPointWorldPos()
                }).Where(t => t.Path.HasValue).Where(t => Utils.PathExists(position, t.Path.Value)).ToArray();

                if (possibleTraps.Length == 0)
                {
                    continue;
                }

                Vector3[] possibleTrapPositions = possibleTraps.Select(pt => pt.Path.Value).ToArray();

                // create path
                var mp = MultiTargetPath.Construct(position, possibleTrapPositions, null, null);

                mp.pathsForAll = true;

                Utils.CopySeekerSettingsToPath(worker, mp);

                AstarPath.StartPath(mp);
                yield return worker.StartCoroutine(mp.WaitForPath());

                var closestPathIndex = mp.chosenTarget;

                if (closestPathIndex > -1)
                {
                    var selectedTrap = possibleTraps[closestPathIndex].Trap;
                    foundTrap = selectedTrap;
                    break;
                }
            }

            if (foundTrap != null)
            {
                assignedTraps.Add(foundTrap);
                foundTrap.assignedWorkers.Add(worker);
            }

            isLookingForTrap = false;
        }

        private bool HasAnyTrap(Character character)
        {
            return assignedTraps.Any();
        }

        public override int Update(Character character)
        {
            if (isReloading)
            {
                return SUCCESS;
            }

            var worker = (Worker) character;
            if (!HasAnyTrap(worker))
            {
                if (toReloadQueue != null && toReloadQueue.Any())
                {
                    //TODO go there in the meantime
                    
                    var closest = toReloadQueue.Where(tr => tr != null)
                        .Select(t =>
                        {
                            var trap = t.prefab.GetEntity() as Trap;
                            if (trap != null)
                            {
                                var rotation = t.transform.rotation;
                                var position = t.GetTilePosition(Gamesystem.Instance.StructuresTilemap);

                                var posInt = Trap.GetWorkerAccessPoint(rotation, position);

                                if (posInt == null) return null;
                                
                                return new {trap = t, pos = TilemapUtils.TileCenter(posInt.Value, Gamesystem.Instance.StructuresTilemap)};
                            }

                            return null;
                            
                        })
                        .Where(t => t != null)
                        .Where(t => Utils.PathExists(worker.GetPosition(), t.pos))
                        .OrderBy(t => Utils.Dist2(worker.GetPosition(), t.pos))
                        .ToArray();

                    if (closest.Any())
                    {
                        var closestTrap = closest.First();

                        if (Utils.Dist1(worker.GetPosition(), closestTrap.trap.GetBoundsPosition(worker.GetPosition())) < worker.workDistance)
                        {
                            return 200;
                        }
                        else
                        {
                            worker.SetMoveTarget(() => (closestTrap != null) ? closestTrap.pos : worker.GetPosition(), false, null, () => PathNotAccessibleAction(character), true, false, false, () => new IdleRotationTarget()
                            {
                                target = closestTrap.pos,
                                resetOnceRotated = false
                            });
                        }
                    }
                    
                    // waiting for a trap to be built
                    return 200;
                }
                else
                {
                    worker.SetOperatingTrap(null);
                    FindTrap(worker);
                    return SUCCESS;
                }
            }

            if (worker.currentOperatingTrap != null && !worker.currentOperatingTrap.isAlive)
            {
                worker.SetOperatingTrap(null);
            }

            if (currentLoadingTrap != null && (!currentLoadingTrap.isAlive || !assignedTraps.Contains(currentLoadingTrap)))
            {
                currentLoadingTrap.assignedWorkers.Remove(character);
                currentLoadingTrap = null;
            }

            if (assignedTraps.Any(t => t == null))
            {
                this.assignedTraps = this.assignedTraps.Where(t => t != null).ToList();
            }

            // remove dead traps
            foreach (Trap trap in this.assignedTraps.Where(t => !t.isAlive).ToArray())
            {
                trap.assignedWorkers.Remove(character);
                this.assignedTraps.Remove(trap);
            }

            foreach (Trap trap in this.assignedTraps.Where(t => t.isAlive && t.CanDoAnyCustomAiAction(worker)))
            {
                var result = trap.DoAnyAiCustomAction(worker);
                if (result == Trap.WorkerCustomActionResult.AbortReloadTrapsActivity)
                {
                    return TERMINATE;
                }
            }

            // if no trap needs loading - wait for next update
            if (this.assignedTraps.Where(t => t.isAlive).All(t => !t.CanReload()))
            {
                var closest = this.assignedTraps.Where(t => t.isAlive)
                    .Select(t => new { trap = t, pos = t.GetWorkerAccessPointWorldPos() })
                    .Where(t => t.pos.HasValue)
                    .Where(t => Utils.PathExists(worker.GetPosition(), t.pos.Value))
                    .OrderBy(t => Utils.Dist2(worker.GetPosition(), t.pos.Value))
                    .ToArray();

                if (closest.Any())
                {
                    var closestTrap = closest.First();

                    if (Utils.Dist1(worker.GetPosition(), closestTrap.trap.GetBoundsPosition(worker.GetPosition())) < worker.workDistance)
                    {
                        if (assignedTraps.Count == 1)
                        {
                            worker.SetOperatingTrap(closestTrap.trap);
                        }
                    }
                    else
                    {
                        worker.SetMoveTarget(() => (closestTrap != null && closestTrap.pos != null) ? closestTrap.pos.Value : worker.GetPosition(), false, null, () => PathNotAccessibleAction(character), true, false, false, () => new IdleRotationTarget()
                        {
                            target = closestTrap.trap?.GetPosition(),
                            resetOnceRotated = false
                        });

                        worker.SetOperatingTrap(null);

                        currentLoadingTrap = null;
                    }
                }

                return SUCCESS;
            }

            if (currentLoadingTrap == null)
            {
                worker.SetOperatingTrap(null);

                currentLoadingTrap = this.assignedTraps.Where(t => t.isAlive && t.CanReload()).Where(t => !roundLoadedTraps.Contains(t)).OrderBy(t => Utils.Dist2(t.GetPosition(), worker.GetPosition()))
                    .FirstOrDefault();

                if (currentLoadingTrap == null)
                {
                    if (!roundLoadedTraps.Any()) // zadny pasti k nabiti - prerusit aktivitu
                    {
                        return TERMINATE;
                    }
                    else
                    {
                        roundLoadedTraps.Clear();
                        return 0; // restart immediatelly
                    }
                }
                else
                {
                    roundLoadedTraps.Add(currentLoadingTrap);   
                }
            }

            var trapReloadPosition = currentLoadingTrap.GetWorkerAccessPointWorldPos() ?? currentLoadingTrap.GetBoundsPosition(worker.GetPosition());

            if (Utils.Dist1(worker.GetPosition(), trapReloadPosition) < worker.workDistance)
            {
                if (currentLoadingTrap.CanReload() && currentLoadingTrap.HasResourcesToReload(true))
                {
                    worker.StartCoroutine(Reload(worker, currentLoadingTrap));
                }

                if (assignedTraps.Count == 1)
                {
                    worker.SetOperatingTrap(currentLoadingTrap);
                }
            }
            else // go closer
            {
                worker.SetOperatingTrap(null);

                if (!character.HasMoveTarget())
                {
                    if (Utils.PathExists(worker.GetPosition(), trapReloadPosition))
                    {
                        worker.SetMoveTarget(() => trapReloadPosition, false, null, () => PathNotAccessibleAction(character), true, false, false, () => new IdleRotationTarget()
                        {
                            target = currentLoadingTrap?.GetPosition(),
                            resetOnceRotated = false
                        });

                        return 1000; // next update in 1 sec
                    }
                    else
                    {
                        Debug.LogWarning("no access point to assigned trap. Refresh");
                        
                        return TERMINATE;
                    }
                }
            }

            return SUCCESS;
        }

        private void PathNotAccessibleAction(Character character)
        {
            this.Terminate();
        }

        public override void SaveReferences(Character owner)
        {
            if (assignedTraps != null)
            {
                assignedTrapIds = assignedTraps.Select(t => t.GetEntityId()).ToList();
            }
        }

        public override void RestoreReferences(Character owner)
        {
            if (assignedTrapIds != null)
            {
                assignedTraps = assignedTrapIds.Select(id => (Trap) Gamesystem.Instance.GetEntityById(id)).ToList();
            }
        }

        public override ActivityType GetActivityType()
        {
            return ActivityType.Work;
        }

        private IEnumerator Reload(Worker worker, Trap trap)
        {
            isReloading = true;

            //Gamesystem.Instance.GamespaceCanvas.AddMessage(worker.GetPosition(), "reloading", 1f);

            trap.StartReloading(trap.GetTrapReloadSpeed() * worker.reloadTrapSpeedMul);

            yield return new WaitForSeconds(trap.GetTrapReloadSpeed() * worker.reloadTrapSpeedMul);

            if (CanUpdate(worker) && !CanTerminate(worker))
            {
                var trapReloadPosition = trap.GetWorkerAccessPointWorldPos() ?? trap.GetBoundsPosition(worker.GetPosition());

                if (Utils.Dist1(worker.GetPosition(), trapReloadPosition) < worker.workDistance)
                {
                    trap.StopReloading();
                    trap.Reload(true);
                }
                else
                {
                    trap.StopReloading();
                }
            }
            else
            {
                trap.StopReloading();
            }

            this.currentLoadingTrap = null;

            isReloading = false;
        }
        
        struct QueuedTrapUnderConstruction
        {
            public ConstructionEntity entity;
            public bool makeOnlyTrap;
        }
    }
}
