using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Item;
using Assets.Scenes.Scripts.Mono.Entities.Structures;
using Assets.Scenes.Scripts.Mono.Rooms;
using Assets.Scenes.Scripts.Util;
using Newtonsoft.Json;
using Pathfinding;
using UnityEngine;
using Random = UnityEngine.Random;
using Tree = Assets.Scenes.Scripts.Mono.Entities.Environment.Tree;

namespace Assets.Scenes.Scripts.Data.Ai.Activities
{
    public class ChopDownTreeActivityOLD : Activity
    {
        [JsonProperty] public bool forceCarryHome;

        private Tree targetTree;
        private StorageBox targetDropBox;
        private bool findingTree = false;
        private bool findingBox = false;

        public ChopDownTreeActivityOLD()
        {

        }

        public ChopDownTreeActivityOLD(Character character, Tree target)
        {
            targetTree = target;
        }

        public bool ForceChopDownTree(Character character, Tree target)
        {
            if (character is Worker worker)
            {
                if (targetTree != null)
                {
                    targetTree = null;
                }

                targetTree = target;
                return true;
            }

            return false;
        }

        public bool ForceCarryTreeToBox(Character character)
        {
            forceCarryHome = true;

            return true;
        }

        public override bool OnStart(Character character)
        {
            return true;
        }

        public override void OnRelease(Character character)
        {
            var worker = (Worker) character;

            if (targetTree != null)
            {
                targetTree = null;
            }
        }

        public override bool CanUpdate(Character character)
        {
            return character.attackTarget == null && !findingTree;
        }

        public override bool CanTerminate(Character character)
        {
            //TODO
            return false;
        }

        public override int Update(Character character)
        {
            if (findingTree || findingBox)
            {
                return 100; // try again in 100ms
            }

            var worker = (Worker) character;
            var workerPosition = character.GetPosition();

            if (worker.carrying.OfType<Resource>().Any())
            {
                if (targetDropBox == null)
                {
                    worker.StartCoroutine(FindClosestBox(worker)); // TODO if no wood box found, use regular box
                    return 100;
                }
                else 
                {
                    if (Utils.Dist2(workerPosition, targetDropBox.GetPosition()) > 1f)
                    {
                        Func<Vector3> posFunc = () =>
                        {
                            return targetDropBox.GetPosition() != null ? targetDropBox.GetPosition() : worker.GetPosition();
                        };

                        character.SetMoveTarget(posFunc, false, Random.Range(0, 1f));

                        return 100;
                    }
                    else
                    {
                        var toDrop = worker.carrying.ToList();

                        foreach (Entity entity in toDrop)
                        {
                            worker.Drop(entity, targetDropBox.GetPosition(), null, true);
                        }

                        targetDropBox.AddDropped(toDrop);

                        return 100;
                    }
                }
            }

            if (targetTree == null || !targetTree.isAlive)
            {
                worker.StartCoroutine(FindClosestTree(worker));
            }
            else
            {
                var targetPos = targetTree.GetPosition();

                if (Utils.Dist2(workerPosition, targetTree.GetBoundsPosition(targetPos)) > 1f)
                {
                    character.SetMoveTarget(() => targetTree != null ? targetTree.GetPosition() : worker.GetPosition(), false, 1f);
                }
                else
                {
                    worker.SetHarvestTarget(targetTree);
                    return 100;
                }
            }

            return SUCCESS;
        }

        private IEnumerator FindClosestTree(Player player)
        {
            findingTree = true;

            if (Gamesystem.Instance.GameobjectSelector.genericObjects.TryGetValue(typeof(Tree), out var trees))
            {
                var position = player.GetPosition();

                var potentialTargets = trees.Select(ab => new { s = ab, pos = ab.GetPosition()}).ToList();

                var mp = MultiTargetPath.Construct(position, potentialTargets.Select(pt => pt.pos).ToArray(), null, null);

                mp.pathsForAll = true;

                Utils.CopySeekerSettingsToPath(player, mp);

                AstarPath.StartPath(mp);
                yield return player.StartCoroutine(mp.WaitForPath());

                var closestPathIndex = mp.chosenTarget;

                if (closestPathIndex > -1)
                {
                    this.targetTree = (Tree) potentialTargets[closestPathIndex].s;
                }
            }

            if(targetTree == null || !targetTree.isAlive)
            {
                Terminate();
            }

            findingTree = false;
        }

        private IEnumerator FindClosestBox(Worker player)
        {
            findingBox = true;
            if (player.woodcuttingPolicy == WoodcuttingPolicy.CarryToClosestStorageBox)
            {
                List<StorageBox> allBoxes = new List<StorageBox>();

                if (Gamesystem.Instance.GameobjectSelector.structures.TryGetValue(typeof(LargeWoodStorageBox),
                    out var woodBoxes))
                {
                    allBoxes.AddRange(woodBoxes.Cast<StorageBox>());
                }

                if(Gamesystem.Instance.GameobjectSelector.structures.TryGetValue(typeof(StorageBox), out var smallBoxes))
                {
                    allBoxes.AddRange(smallBoxes.Cast<StorageBox>());
                }

                if (Gamesystem.Instance.GameobjectSelector.structures.TryGetValue(typeof(LargeStorageBox),
                    out var largeBoxes))
                {
                    allBoxes.AddRange(largeBoxes.Cast<StorageBox>());
                }

                var position = player.GetPosition();

                var freeBoxes = allBoxes.OfType<StorageBox>().Where(b => b.IsFree() && b.isAlive).ToList();

                var potentialTargets = freeBoxes.Select(ab => new { s = ab, pos = ab.GetPosition()}).ToList();

                var mp = MultiTargetPath.Construct(position, potentialTargets.Select(pt => pt.pos).ToArray(), null, null);

                mp.pathsForAll = true;

                Utils.CopySeekerSettingsToPath(player, mp);

                AstarPath.StartPath(mp);
                yield return player.StartCoroutine(mp.WaitForPath());

                var closestPathIndex = mp.chosenTarget;

                if (closestPathIndex > -1)
                {
                    this.targetDropBox = (StorageBox) potentialTargets[closestPathIndex].s;
                }

                if(targetDropBox == null || !targetDropBox.isAlive)
                {
                    Gamesystem.Instance.GamespaceCanvas.AddMessage(player.GetPosition(), "Cannot find any free storage box!", 1f);

                    // no box found
                    Terminate();
                }
            }
            else
            {
                Gamesystem.Instance.GamespaceCanvas.AddMessage(player.GetPosition(), "Idk how to do that yet.", 1f);

                // no box found
                Terminate();
            }

            findingBox = false;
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
