using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Item;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;
using Tree = Assets._ProjectGama.Scripts.Mono.Entities.Environment.Tree;

namespace Assets._ProjectGama.Scripts.Data.Ai.Activities
{
    /// <summary>
    /// Go and chop down a single tree. 
    /// Activity ends when the tree is destroyed. 
    /// </summary>
    public class BuildActivity : Activity
    {
        private readonly Guid guid;

        private List<ConstructionEntity> queue;
        private Vector3Int? lastPredefinedTileToBuildFrom; // optimization - we found the best tile to build from when we added target to build - so store it here

        public ConstructionEntity nextBuildTarget = null;
        public Vector3Int targetTile;

        private bool findingNextBuildTarget = false;

        public BuildActivity(Character character, ConstructionEntity entity, Vector3Int? tileToBuildFrom, Guid guid)
        {
            this.guid = guid;
            queue = new List<ConstructionEntity>();

            AddConstructionItem(character, entity, tileToBuildFrom);
        }

        /// <summary>
        /// sets the tree to be chop down
        /// </summary>
        public bool AddConstructionItem(Character character, ConstructionEntity entity, Vector3Int? tileToBuildFrom)
        {
            if (entity.isAborted || entity.isFinished)
            {
                return false;
            }

            //TODO nekdy se sekne, proc?

            entity.markedToBeConstructedBy = (Worker) character;
            queue.Add(entity);

            lastPredefinedTileToBuildFrom = tileToBuildFrom;

            return true;
        }

        public override bool OnStart(Character character)
        {
            //Debug.Log("FindConstructionEntity - onStart() " + guid + " result " + queue.Any());

            return queue.Any();
        }

        public override void OnRelease(Character character)
        {
            foreach (var entity in queue)
            {
                entity.markedToBeConstructedBy = null;
            }
        }

        public override bool CanUpdate(Character character)
        {
            return character.CanWork();
        }

        public override bool CanTerminate(Character character)
        {
            //TODO
            return false;
        }

        public override int Update(Character character)
        {
            //Debug.Log("FindConstructionEntity - update() " + guid);

            var worker = (Worker) character;
            var workerPosition = character.GetPosition();

            if (findingNextBuildTarget)
            {
                character.DebugState("BA", "findingNextBuildTarget -> wait 50", 1f, DebugConstants.progress);
                return 50;
            }

            if (!queue.Any())
            {
                character.DebugState("BA", "!queue.Any() -> terminate", 1f, DebugConstants.warning);
                return TERMINATE;
            }

            /*if (worker.carrying.Any())
            {
                return TERMINATE;
            }*/

            if (nextBuildTarget == null)
            {
                //Debug.Log("NextBuildTarget null at " + Time.time);

                findingNextBuildTarget = true;

                character.DebugState("BA", "nextBuildTarget == null", 1f, DebugConstants.info);

                queue = queue.Where(t => !t.isAborted && !t.isFinished).ToList();

                /*var targetPotentialPositions = queue.Select(t => t.GetPositionsFromWhichThisEntityCanBeBuiltByWorker());

                foreach (var targetPotentialPosition in targetPotentialPositions)
                {
                    foreach (var vector3 in targetPotentialPosition)
                    {
                        Debug.DrawLine(worker.GetPosition(), vector3, Color.red, 3f);
                    }
                }*/

                if (queue.Count == 1)
                {
                    var onlyItem = queue.First();
                    bool findBuildFromPosition = true;

                    if (lastPredefinedTileToBuildFrom.HasValue)
                    {
                        var targetTilePos = TilemapUtils.TileCenter(lastPredefinedTileToBuildFrom.Value, Gamesystem.Instance.StructuresTilemap);

                        if (Utils.PathExists(worker.GetPosition(), targetTilePos) && Utils.CanStepOn(targetTilePos))
                        {
                            targetTile = lastPredefinedTileToBuildFrom.Value;

                            nextBuildTarget = onlyItem;

                            findingNextBuildTarget = false;

                            findBuildFromPosition = false;
                        }

                        lastPredefinedTileToBuildFrom = null;
                    }

                    if (findBuildFromPosition)
                    {
                        var positions = onlyItem.GetPositionsFromWhichThisEntityCanBeBuiltByWorker(BuildDirectionType.All8Directions, 1).ToArray();

                        worker.StartCoroutine(Utils.FindTargetWithShortestPath(worker, worker.GetPosition(), positions, (index) =>
                        {
                            if (index > -1)
                            {
                                character.DebugState("BA", "targetFound", 1f, DebugConstants.info);

                                findingNextBuildTarget = false;
                                nextBuildTarget = onlyItem;

                                targetTile = Gamesystem.Instance.StructuresTilemap.WorldToCell(positions[index]);
                            }
                            else
                            {
                                character.DebugState("BA", "targetFound not found -> terminate", 1f, DebugConstants.info);
                                Terminate();
                            }
                        }));
                    }
                }
                else
                {
                    var targets = queue.Select(t => new Utils.ObjectWithPositions()
                    {
                        gameObject = t.gameObject,
                        positions = t.GetPositionsFromWhichThisEntityCanBeBuiltByWorker(BuildDirectionType.All8Directions, 1)
                    }).ToArray();

                    worker.StartCoroutine(Utils.FindGameObjectWithShortestPath(worker, worker.GetPosition(), targets, (boxes, position) =>
                    {
                        if (boxes != null)
                        {
                            character.DebugState("BA", "targetFound", 1f, DebugConstants.info);
                            findingNextBuildTarget = false;
                            nextBuildTarget = boxes[0].GetComponent<ConstructionEntity>();
                        }
                        else
                        {
                            character.DebugState("BA", "targetFound not found -> terminate", 1f, DebugConstants.info);
                            Terminate();
                        }
                    }));
                }

                character.DebugState("BA", "wait 50", 1f, DebugConstants.info);

                return 50;
            }
            else
            {
                character.DebugState("BA", "target not null", 1f, DebugConstants.info);

                if (nextBuildTarget.isAborted || nextBuildTarget.isFinished)
                {
                    character.DebugState("BA", "target aborted or finished -> 0", 1f, DebugConstants.info);

                    queue.Remove(nextBuildTarget);
                    nextBuildTarget = null;
                    return 0;
                }

                if (!IsTileFree(targetTile))
                {
                    character.DebugState("BA", "build tile unreachable -> 0", 1f, DebugConstants.info);

                    nextBuildTarget = null;
                    return 0;
                }

                var targetPos = TilemapUtils.TileCenter(targetTile, Gamesystem.Instance.StructuresTilemap);

                var dist = Utils.Dist1(workerPosition, nextBuildTarget.GetBoundsPosition(workerPosition));

                Debug.Log(dist);

                if (dist < worker.maxBuildDistance)
                {
                    float distancePenalty = dist <= 1 ? 1 : 2;

                    nextBuildTarget.AddBuildProgress(0.1f * worker.workerConstructionSpeed, distancePenalty, out var buildFinished);

                    if (buildFinished)
                    {
                        character.DebugState("BA", "build finished -> 0", 1f, DebugConstants.info);

                        nextBuildTarget.markedToBeConstructedBy = null;
                        queue.Remove(nextBuildTarget);
                        nextBuildTarget = null;
                        return 0;
                    }
                }

                var pathSet = character.SetMoveTarget(() => targetPos, false, null, () =>
                {
                    character.DebugState("BA", "path not possible", 1f, DebugConstants.warning);

                    Debug.LogWarning("pathNotAccessible");

                    if (nextBuildTarget != null)
                    {
                        nextBuildTarget.markedToBeConstructedBy = null;
                        queue.Remove(nextBuildTarget);
                    }

                    //TODO najdi nejblizsi tile ze kteryho to postav
                    
                    nextBuildTarget = null;
                }, false, true);

                if (!pathSet)
                {
                    character.DebugState("BA", "path not set", 1f, DebugConstants.warning);
                    Debug.LogWarning("pathNotAccessible");

                    if (nextBuildTarget != null)
                    {
                        //TODO najdi nejblizsi tile ze kteryho to postav
                        nextBuildTarget.markedToBeConstructedBy = null;
                        queue.Remove(nextBuildTarget);
                    }
                    nextBuildTarget = null;
                    return 0;
                }
                else
                {
                    character.DebugState("BA", "wait 100", 1f, DebugConstants.info);

                    return 100;
                }
            }

            return SUCCESS;
        }

        private bool IsTileFree(Vector3Int tile)
        {
            return Utils.CanStepOn(tile);
        }

        public override void SaveReferences(Character owner)
        {
            //TODO
        }

        public override void RestoreReferences(Character owner)
        {
            //TODO
        }

        public override ActivityType GetActivityType()
        {
            return ActivityType.Work;
        }
    }
}
