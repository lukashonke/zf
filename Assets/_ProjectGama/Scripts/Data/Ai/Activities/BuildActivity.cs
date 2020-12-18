using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
        private List<ConstructionEntity> queue;

        public BuildActivity(Character character, ConstructionEntity entity)
        {
            queue = new List<ConstructionEntity>();

            AddConstructionItem(character, entity);
        }

        /// <summary>
        /// sets the tree to be chop down
        /// </summary>
        public bool AddConstructionItem(Character character, ConstructionEntity entity)
        {
            if (entity.isAborted || entity.isFinished)
            {
                return false;
            }

            entity.markedToBeConstructedBy = (Worker) character;
            queue.Add(entity);

            return true;
        }

        public override bool OnStart(Character character)
        {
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

        public ConstructionEntity nextBuildTarget = null;
        public Vector3Int targetTile;

        private bool findingNextBuildTarget = false;

        public override int Update(Character character)
        {
            var worker = (Worker) character;
            var workerPosition = character.GetPosition();

            //Debug.Log("Build activity update start at " + Time.time);

            if (findingNextBuildTarget)
            {
                //Debug.Log("Next target at " + Time.time);
                return 50;
            }

            if (!queue.Any())
            {
                //Debug.Log("Terminate at " + Time.time);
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
                    var positions = onlyItem.GetPositionsFromWhichThisEntityCanBeBuiltByWorker().ToArray();

                    worker.StartCoroutine(Utils.FindTargetWithShortestPath(worker, worker.GetPosition(), positions, (index) =>
                    {
                        if (index > -1)
                        {
                            findingNextBuildTarget = false;
                            nextBuildTarget = onlyItem;

                            targetTile = Gamesystem.Instance.StructuresTilemap.WorldToCell(positions[index]);
                        }
                        else
                        {
                            Terminate();
                        }
                    }));
                }
                else
                {
                    var targets = queue.Select(t => new Utils.ObjectWithPositions()
                    {
                        gameObject = t.gameObject,
                        positions = t.GetPositionsFromWhichThisEntityCanBeBuiltByWorker()
                    }).ToArray();

                    worker.StartCoroutine(Utils.FindGameObjectWithShortestPath(worker, worker.GetPosition(), targets, (boxes) =>
                    {
                        if (boxes != null)
                        {
                            findingNextBuildTarget = false;
                            nextBuildTarget = boxes[0].GetComponent<ConstructionEntity>();
                        }
                        else
                        {
                            Terminate();
                        }
                    }));
                }

                return 50;
            }
            else
            {
                //Debug.Log("NextBuildTarget NOT NULL at " + Time.time);

                if (nextBuildTarget.isAborted || nextBuildTarget.isFinished)
                {
                    queue.Remove(nextBuildTarget);
                    nextBuildTarget = null;
                    return 0;
                }

                if (!IsTileFree(targetTile))
                {
                    nextBuildTarget = null;
                    return 0;
                }

                var targetPos = TilemapUtils.TileCenter(targetTile, Gamesystem.Instance.StructuresTilemap);

                if (Utils.Dist2(workerPosition, nextBuildTarget.GetBoundsPosition(workerPosition)) < 1f)
                {
                    nextBuildTarget.AddBuildProgress(0.1f, out var buildFinished);

                    if (buildFinished)
                    {
                        queue.Remove(nextBuildTarget);
                        nextBuildTarget = null;
                        return 0;
                    }
                }

                var pathSet = character.SetMoveTarget(() => targetPos, false, null, () =>
                {
                    //TODO najdi nejblizsi tile ze kteryho to postav
                    Debug.LogWarning("pathNotAccessible");
                    queue.Remove(nextBuildTarget);
                    nextBuildTarget = null;
                }, false, true);

                if (!pathSet)
                {
                    //TODO najdi nejblizsi tile ze kteryho to postav
                    Debug.LogWarning("pathNotAccessible");
                    queue.Remove(nextBuildTarget);
                    nextBuildTarget = null;
                    return 0;
                }
                else
                {
                    return 100;
                }
            }

            return SUCCESS;
        }

        private bool IsTileFree(Vector3Int tile)
        {
            if (TilemapUtils.GetStructureGameobjectAtTile(Gamesystem.Instance.GridInformation, tile) == null &&
                TilemapUtils.GetConstructionGameobjectAtTile(Gamesystem.Instance.GridInformation, tile) == null)
            {
                return true;
            }

            return false;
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
