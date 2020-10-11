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

namespace Assets.Scenes.Scripts.Data.Ai.Activities
{
    public class CarryResourceToStorageActivityOLD : Activity
    {
        [JsonProperty] public bool forceCarryHome;

        private List<Resource> targetDroppedResource;
        private bool findingResources = false;
        private StorageBox targetStorageBox = null;

        private StorageBox storageFromSource;

        private Resource nextResourceToPickup;

        // pick up resources lying on the ground and carry them to main storage usually
        public CarryResourceToStorageActivityOLD(Character character, List<Resource> preselectedDroppedResource)
        {
            targetDroppedResource = preselectedDroppedResource;

            foreach (var resource in targetDroppedResource)
            {
                resource.markedCarriedById = character.GetSavedEntityId();
            }
        }

        // pick up resources from some storage and move them elsewhere - to main storage usually
        public CarryResourceToStorageActivityOLD(Character character, StorageBox fromSource)
        {
            this.storageFromSource = fromSource;

            targetDroppedResource = new List<Resource>();
        }

        public bool ForceSetResourceToCarry(Character character, Resource target)
        {
            if (character is Worker worker)
            {
                if (worker.carrying.Count < worker.maximumCarry)
                {
                    target.markedCarriedById = worker.GetSavedEntityId();
                    targetDroppedResource.Add(target);
                    return true;
                }
            }

            return false;
        }

        public bool ForceSetBoxToCarryFrom(Character character, StorageBox box)
        {
            if (character is Worker worker)
            {
                storageFromSource = box;
                return true;
            }

            return false;
        }

        public bool ForceBringResourcesBack(Character character)
        {
            if (character is Worker worker)
            {
                if (worker.carrying.Any())
                {
                    forceCarryHome = true;

                    return true;
                }
            }

            return false;
        }

        public override bool OnStart(Character character)
        {
            return true;
        }

        public override void OnRelease(Character character)
        {
            var worker = (Worker) character;
            if (worker.carrying.Any())
            {
                foreach (Entity entity in worker.carrying.ToArray())
                {
                    if (entity is Resource resource)
                    {
                        worker.Drop(resource, Utils.GenerateRandomPositionAround(worker.GetPosition(), 0.25f, 0.15f), null, false);
                    }
                }
            }

            if (targetDroppedResource.Any())
            {
                foreach (var resource in targetDroppedResource)
                {
                    resource.markedCarriedById = null;
                }
                targetDroppedResource.Clear();
            }
        }

        public override bool CanUpdate(Character character)
        {
            return character.attackTarget == null && !findingResources;
        }

        public override bool CanTerminate(Character character)
        {
            //TODO
            return false;
        }

        public override int Update(Character character)
        {
            if (findingResources)
            {
                return 100; // try again in 100ms
            }

            foreach (Resource resource in targetDroppedResource.ToArray())
            {
                if (resource.markedCarriedById != character.GetSavedEntityId())
                {
                    targetDroppedResource.Remove(resource);
                }
            }

            var worker = (Worker) character;
            var workerPosition = character.GetPosition();

            var room = RoomUtils.GetNearestRoom(RoomType.Storage, character.GetPosition());
            if (room == null)
            {
                Gamesystem.Instance.GamespaceCanvas.AddMessage(worker.GetPosition(), "Cannot find storage!", 1f);
                return TERMINATE;
            }

            if (storageFromSource != null)
            {
                if (Utils.Dist2(workerPosition, storageFromSource.GetBoundsPosition(workerPosition)) > .5f)
                {
                    character.SetMoveTarget(() => storageFromSource != null ? storageFromSource.GetPosition() : worker.GetPosition(), false, 1f);
                }
                else
                {
                    int limit = worker.maximumCarry;
                    var toTake = limit - worker.carrying.Count;

                    foreach (var kp in storageFromSource.resources.ToList())
                    {
                        var retrieved = storageFromSource.Retrieve(kp.Key, Math.Min(toTake, kp.Value), true);

                        if (retrieved != null)
                        {
                            foreach (var resource in retrieved)
                            {
                                worker.Carry(resource);
                            }
                        }

                        toTake = limit - worker.carrying.Count;

                        if (toTake <= 0)
                        {
                            break;
                        }
                    }
                    
                    storageFromSource = null;
                    return 100;
                }
            }
            else
            {
                if (!targetDroppedResource.Any() && !worker.carrying.Any())
                {
                    // nothing to carry and nothing carried - terminate activity
                    return TERMINATE;
                }
            }

            var storageRoom = (StorageRoom) room;

            bool carryingWantedResources = targetDroppedResource.All(tr => worker.carrying.Contains(tr));
            bool workerIsFull = worker.carrying.Count >= worker.maximumCarry;

            if (workerIsFull || carryingWantedResources || forceCarryHome)
            {
                // go back to storage

                if (targetStorageBox == null)
                {
                    targetStorageBox = storageRoom.GetBoxForDrop(BoxType.Generic);
                    if (targetStorageBox == null)
                    {
                        Gamesystem.Instance.GamespaceCanvas.AddMessage(worker.GetPosition(), "Cannot find any free storage box!", 1f);
                        return TERMINATE;
                    }
                }

                if (Utils.Dist2(workerPosition, targetStorageBox.GetBoundsPosition(workerPosition)) > 1f)
                {
                    Func<Vector3> posFunc = () =>
                    {
                        return targetStorageBox.GetPosition();
                    };

                    character.SetMoveTarget(posFunc, false, Random.Range(0, 1f));
                }
                else
                {
                    var toDrop = worker.carrying.ToList();

                    foreach (Entity entity in toDrop)
                    {
                        worker.Drop(entity, targetStorageBox.GetPosition(), room, true);
                    }

                    targetStorageBox.AddDropped(toDrop);

                    return TERMINATE; // finish this activity
                }
            }
            else
            {
                if (targetDroppedResource.Any())
                {
                    if (nextResourceToPickup == null)
                    {
                        worker.StartCoroutine(FindClosestResourceToPickup(worker));
                        return 100;
                    }

                    var targetPos = nextResourceToPickup.GetPosition();

                    if (Utils.Dist2(workerPosition, targetPos) > .5f)
                    {
                        character.SetMoveTarget(() => nextResourceToPickup != null ? nextResourceToPickup.GetPosition() : worker.GetPosition(), false, 1f);
                    }
                    else
                    {
                        worker.Carry(nextResourceToPickup);
                        nextResourceToPickup = null;
                        return 100;
                    }
                }
                else
                {
                    return TERMINATE;
                }
            }

            return SUCCESS;
        }

        public override void SaveReferences(Character owner)
        {
            //TODO
        }

        public override void RestoreReferences(Character owner)
        {
            //TODO
        }

        private IEnumerator FindClosestResourceToPickup(Player player)
        {
            findingResources = true;

            var position = player.GetPosition();

            var potentialTargets = targetDroppedResource.Where(tr => tr.carriedBy == null).Select(ab => new { s = ab, pos = ab.GetPosition()}).ToList();

            var mp = MultiTargetPath.Construct(position, potentialTargets.Select(pt => pt.pos).ToArray(), null, null);

            Utils.CopySeekerSettingsToPath(player, mp);

            mp.pathsForAll = true;
            AstarPath.StartPath(mp);
            yield return player.StartCoroutine(mp.WaitForPath());

            var closestPathIndex = mp.chosenTarget;

            if (closestPathIndex > -1)
            {
                this.nextResourceToPickup = (Resource) potentialTargets[closestPathIndex].s;
            }

            if (nextResourceToPickup == null)
            {
                Terminate();
            }

            findingResources = false;
        }

        public override ActivityType GetActivityType()
        {
            return ActivityType.Work;
        }
    }
}
