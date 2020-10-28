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
    /// <summary>
    /// Go and pickup a single or multiple resources
    /// Activity ends when resources are picked up or the entity cannot carry anymore resources
    /// </summary>
    public class PickupResourceActivity : Activity
    {
        private bool findingResources = false;

        private List<Resource> targetDroppedResource;
        private Resource nextResourceToPickup;

        // pick up resources lying on the ground and carry them to main storage usually
        public PickupResourceActivity(Character character, List<Resource> preselectedDroppedResource)
        {
            targetDroppedResource = preselectedDroppedResource;

            foreach (var resource in targetDroppedResource)
            {
                resource.markedCarriedById = character.GetSavedEntityId();
            }
        }

        public bool AddResourceToPickup(Character character, Resource target)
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

        public override bool OnStart(Character character)
        {
            if (character is Worker worker)
            {
                if (worker.carrying.Count < worker.maximumCarry)
                {
                    return true;
                }
            }

            if (!targetDroppedResource.Any()) return false;

            return false;
        }

        public override void OnRelease(Character character)
        {
            // untarget any remaining resources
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
            return character.attackTarget == null;
        }

        public override bool CanTerminate(Character character)
        {
            if (findingResources) return false;

            if (character is Worker worker)
            {
                if (worker.carrying.Count < worker.maximumCarry)
                {
                    return false;
                }
            }

            if (!targetDroppedResource.Any()) return true;

            return true;
        }

        public override int Update(Character character)
        {
            if (findingResources)
            {
                return 100; // try again in 100ms
            }

            foreach (Resource resource in targetDroppedResource.ToArray())
            {
                // resource already carried or targeted by someone else
                if (resource.markedCarriedById != character.GetSavedEntityId() || resource.carriedById != character.GetSavedEntityId())
                {
                    targetDroppedResource.Remove(resource);
                }
            }

            var worker = (Worker) character;
            var workerPosition = character.GetPosition();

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
                    targetDroppedResource.Remove(nextResourceToPickup);
                    return 100;
                }
            }
            else
            {
                return TERMINATE;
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

            mp.pathsForAll = true;

            Utils.CopySeekerSettingsToPath(player, mp);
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
