using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data.Ai.Activities;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Mono.Scenarios;
using Assets._ProjectGama.Scripts.Util;
using Pathfinding;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Ai.Orchestrator
{
    /// <summary>
    /// methods for worker of role Carrier
    /// </summary>
    public class TransportAndBuildOrchestrator : WorkerOrchestrator
    {
        public void CarryResourcesToStorage(Worker worker)
        {
            worker.SetMainWorkActivity(new CarryResourceToStorageActivity());
        }

        public IEnumerator FindConstructionEntity(Worker worker, Guid jobId)
        {
            //Debug.Log("FindConstructionEntity - " + jobId);

            worker.DebugState("CO", "FindConstructionEntity start");

            IEnumerable<ConstructionEntity> toConstructEnumerable = GameobjectHolder.Instance.constructionEntities.Where(tc => tc.initialized && tc.markedToBeConstructedBy == null && !tc.isAborted && !tc.isFinished);
            var toConstruct = toConstructEnumerable.ToArray();
            if (!toConstruct.Any())
            {
                //Debug.Log("FindConstructionEntity BREAK " + jobId);
                worker.orchestratorData.nextConstructionEntityFindTime = Time.time + 1f;
                yield break;
            }

            Func<GameObject, bool> canStillBuildFunc = t =>
            {
                if (t == null) return false;

                var cEntity = t.GetComponent<ConstructionEntity>();
                if (cEntity == null || (cEntity.markedToBeConstructedBy != null && cEntity.markedToBeConstructedBy != worker) || cEntity.isAborted || cEntity.isFinished)
                    return false;

                return true;
            };

            Func<GameObject, float> distanceFunc = t =>
            {
                if (!canStillBuildFunc(t)) return float.MaxValue;

                return Utils.Dist2(t.transform.position, worker.GetPosition());
            };

            var toConstructArrayBestDirections = toConstruct.Select(tc => new Utils.ObjectWithPositions()
            {
                gameObject = tc.gameObject,
                positions = tc.GetPositionsFromWhichThisEntityCanBeBuiltByWorker(BuildDirectionType.UpDownLeftRight, 1)
            }).ToArray();

            Vector3 bestTileFromClose = default;
            GameObject bestConstructionEntityFromClose = null;
            bool closeFound = false;

            yield return Utils.FindGameObjectWithShortestPath(worker, worker.GetPosition(), toConstructArrayBestDirections, (targets, position) =>
            {
                if (targets != null && worker != null)
                {
                    var target = targets.OrderBy(t => distanceFunc(t)).First();

                    if (canStillBuildFunc(target))
                    {
                        ShapesDrawer.Draw(() => Shapes.Draw.LineDashed(worker.GetPosition(), target.transform.position, new Color(153 / 255f, 255 / 255f, 153 / 255f, 0.5f)), .5f, worker.gameObject, false);

                        bestConstructionEntityFromClose = target;
                        bestTileFromClose = position.Value;
                        closeFound = true;
                    }
                }
            });

            var toConstructArrayDiagonalDirections = toConstructEnumerable.Select(tc => new Utils.ObjectWithPositions()
            {
                gameObject = tc.gameObject,
                positions = tc.GetPositionsFromWhichThisEntityCanBeBuiltByWorker(BuildDirectionType.Diagonal4Directions, 1)
            }).ToArray();

            Vector3 bestTileFromDiagonal = default;
            GameObject bestConstructionEntityFromDiagonal = null;
            bool diagonalFound = false;

            yield return Utils.FindGameObjectWithShortestPath(worker, worker.GetPosition(), toConstructArrayDiagonalDirections, (targets, position) =>
            {
                if (targets != null && worker != null)
                {
                    var target = targets.OrderBy(t => distanceFunc(t)).First();

                    if (canStillBuildFunc(target))
                    {
                        ShapesDrawer.Draw(() => Shapes.Draw.LineDashed(worker.GetPosition(), target.transform.position, new Color(1, 1, 153 / 255f, 0.5f)), .5f, worker.gameObject, false);

                        bestConstructionEntityFromDiagonal = target;
                        bestTileFromDiagonal = position.Value;
                        diagonalFound = true;
                    }
                }
            });

            var toConstructArrayFromFar = toConstructEnumerable.Select(tc => new Utils.ObjectWithPositions()
            {
                gameObject = tc.gameObject,
                positions = tc.GetPositionsFromWhichThisEntityCanBeBuiltByWorker(BuildDirectionType.All8Directions, 2)
            }).ToArray();

            Vector3 bestTileFromLongDistance = default;
            GameObject bestConstructionEntityFromLongDistance = null;
            bool longDistanceFound = false;

            yield return Utils.FindGameObjectWithShortestPath(worker, worker.GetPosition(), toConstructArrayFromFar, (targets, position) =>
            {
                if (targets != null)
                {
                    var target = targets.OrderBy(t => distanceFunc(t)).First();

                    if (canStillBuildFunc(target))
                    {
                        ShapesDrawer.Draw(() => Shapes.Draw.LineDashed(worker.GetPosition(), target.transform.position, new Color(1, 153 / 255f, 153 / 255f, 0.5f)), .5f, worker.gameObject, false);

                        bestConstructionEntityFromLongDistance = target;
                        bestTileFromLongDistance = position.Value;
                        longDistanceFound = true;
                    }
                }
            });

            ABPath pathToFromClose = null;
            ABPath pathToFromDiagonal = null;
            ABPath pathToFromLongDistance = null;

            if (closeFound)
            {
                yield return Utils.FindPath(worker, worker.GetPosition(), bestTileFromClose, path =>
                {
                    if (canStillBuildFunc(bestConstructionEntityFromClose))
                    {
                        pathToFromClose = path;
                    }
                });
            }

            if (diagonalFound)
            {
                yield return Utils.FindPath(worker, worker.GetPosition(), bestTileFromDiagonal, path =>
                {
                    if (canStillBuildFunc(bestConstructionEntityFromDiagonal))
                    {
                        pathToFromDiagonal = path;
                    }
                });
            }

            if (longDistanceFound)
            {
                yield return Utils.FindPath(worker, worker.GetPosition(), bestTileFromLongDistance, path =>
                {
                    if (canStillBuildFunc(bestConstructionEntityFromLongDistance))
                    { 
                        pathToFromLongDistance = path;
                    }
                });
            }

            Vector3 selectedTileToBuild = default;
            GameObject selectedConstructionEntityToBuild = null;
            float currentPathLength = -1;

            if (pathToFromClose != null && bestConstructionEntityFromClose != null)
            {
                float lengthToClose = pathToFromClose.GetTotalLength();
                //Debug.Log("close: " + lengthToClose);

                currentPathLength = lengthToClose;

                selectedTileToBuild = bestTileFromClose;
                selectedConstructionEntityToBuild = bestConstructionEntityFromClose;
            }

            if (pathToFromDiagonal != null && bestConstructionEntityFromDiagonal != null)
            {
                float lengthToDiagonal = pathToFromDiagonal.GetTotalLength();
                //Debug.Log("diag: " + lengthToDiagonal);

                if (currentPathLength < 0 || lengthToDiagonal + Constants.buildDiagonalPenalty < currentPathLength)
                {
                    currentPathLength = lengthToDiagonal;
                    selectedTileToBuild = bestTileFromDiagonal;
                    selectedConstructionEntityToBuild = bestConstructionEntityFromDiagonal;
                }
            }

            if (pathToFromLongDistance != null && bestConstructionEntityFromLongDistance != null)
            {
                float lengthToLongDistance = pathToFromLongDistance.GetTotalLength();
                //Debug.Log("longdist: " + lengthToLongDistance);

                if (currentPathLength < 0 || lengthToLongDistance + Constants.buildDistance2Penalty < currentPathLength)
                {
                    currentPathLength = lengthToLongDistance;
                    selectedTileToBuild = bestTileFromLongDistance;
                    selectedConstructionEntityToBuild = bestConstructionEntityFromLongDistance;
                }
            }

            //TODO DOLADIT STAVENI

            if (selectedConstructionEntityToBuild != null)
            {
                //Debug.Log("FindConstructionEntity set " + jobId);

                var positionInt = Gamesystem.Instance.StructuresTilemap.WorldToCell(selectedTileToBuild);

                ShapesDrawer.Draw(() => Shapes.Draw.Line(worker.GetPosition(), selectedTileToBuild, new Color(0, 0, 1, 1f)), 1f, worker.gameObject, false);

                worker.DebugState("CO", "FoundGOToBuild");

                worker.SetMainWorkActivity(new BuildActivity(worker, selectedConstructionEntityToBuild.GetComponent<ConstructionEntity>(), positionInt, jobId));
            }
            else
            {
                //Debug.Log("FindConstructionEntity else " + jobId);

                worker.orchestratorData.nextConstructionEntityFindTime = Time.time + 1f;
                yield break;
            }
        }

        public IEnumerator FindResourcesToCarry(Worker worker)
        {
            var storageBoxesToMove = new List<StorageBox>();

            if (Gamesystem.Instance.GameobjectHolder.structures.TryGetValue(typeof(LargeWoodStorageBox), out var woodBoxes))
            {
                storageBoxesToMove.AddRange(woodBoxes.Cast<StorageBox>());
            }

            storageBoxesToMove = storageBoxesToMove.Where(b => b.GetTakenCapacity() > 0).ToList();

            yield return Utils.FindTargetWithShortestPath(worker, worker.GetPosition(), storageBoxesToMove.Select(dz => dz.GetPosition()).ToArray(), (index) =>
            {
                if (index > -1)
                {
                    var foundStorageBox = storageBoxesToMove[index];

                    if (foundStorageBox != null && foundStorageBox.GetTakenCapacity() > 0)
                    {
                        worker.SetMainWorkActivity(new RetrieveResourceFromStorageActivity(worker, foundStorageBox));
                    }
                }
            });
        }

        public IEnumerator FindDeadZombiesInTrapsToCarry(Worker worker, float maxDistance)
        {
            var fromPosition = worker.GetPosition();

            var maxDistSqr = maxDistance * maxDistance;

            var traps = Gamesystem.Instance.GameobjectHolder.traps.OfType<CorpsePullTrap>()
                .Where(t => t.isAlive && t.CountZombies() > 0 && (t.markedToBeEmptiedBy == null || t.markedToBeEmptiedBy == worker.GetEntityId()));

            var trapsFiltered = traps.Select(dz => new { trap = dz, dist = Utils.Dist2(fromPosition, dz.GetPosition()) }).Where(dz => dz.dist < maxDistSqr).OrderBy(dz => dz.trap.CountZombies()).ToArray();

            if (!trapsFiltered.Any())
            {
                worker.orchestratorData.nextZombieFindTime = Time.time + 1f;
                yield break;
            }

            var toEmpty = trapsFiltered.First().trap;

            toEmpty.markedToBeEmptiedBy = worker.GetEntityId();

            worker.SetMainWorkActivity(new RetrieveCorpseFromStorageActivity(worker, toEmpty));

            /*var targets = trapsFiltered.Select(dz => dz.zomb.GetPosition()).ToArray();

            yield return Utils.FindTargetWithShortestPath(worker, fromPosition, targets, (index) =>
            {
                if (index > -1)
                {
                    var foundTrap = trapsFiltered[index].zomb;

                    if (foundTrap != null && !foundTrap.isAlive && foundTrap.carriedBy == null && foundTrap.markedCarriedById == null)
                    {
                        worker.SetMainWorkActivity(new PickupZombieActivity(worker, new List<Zombie>() { foundTrap }, true));
                    }
                }
            });*/
        }

        public IEnumerator FindDeadZombiesToCarry(Worker worker, float maxDistance)
        {
            var fromPosition = worker.GetPosition();

            var maxDistSqr = maxDistance * maxDistance;

            var deadZombies = Gamesystem.Instance.GameobjectHolder.zombies
                .Where(z => !z.isAlive && z.IsVisibleInFogOfWar() && z.carriedBy == null && z.markedCarriedById == null && !z.isInZombieStorage && Utils.CanCarry(z, worker) && worker.CheckIfSafeToWorkAtPosition(z.GetPosition()));

            var deadZombiesFiltered = deadZombies.Select(dz => new {zomb = dz, dist = Utils.Dist2(fromPosition, dz.GetPosition())}).Where(dz => dz.dist < maxDistSqr).OrderBy(dz => dz.dist).ToArray();

            if (!deadZombiesFiltered.Any())
            {
                worker.orchestratorData.nextZombieFindTime = Time.time + 1f;
                yield break;
            }

            var targets = deadZombiesFiltered.Select(dz => dz.zomb.GetPosition()).ToArray();

            yield return Utils.FindTargetWithShortestPath(worker, fromPosition, targets, (index) =>
            {
                if (index > -1)
                {
                    var foundZombie = deadZombiesFiltered[index].zomb;

                    if (foundZombie != null && !foundZombie.isAlive && foundZombie.carriedBy == null &&
                        foundZombie.markedCarriedById == null && !foundZombie.isInZombieStorage && Utils.CanCarry(foundZombie, worker))
                    {
                        worker.SetMainWorkActivity(new PickupZombieActivity(worker, new List<Zombie>() { foundZombie }, true));
                    }
                }
            });
        }
    }
}
