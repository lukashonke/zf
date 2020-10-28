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
    /// Go and pickup resources from a specified storage box.
    /// Activity ends when resources are picked or no more can be carried.
    /// </summary>
    public class RetrieveResourceFromStorageActivity : Activity
    {
        private StorageBox storageFromSource;

        // pick up resources from some storage and move them elsewhere - to main storage usually
        public RetrieveResourceFromStorageActivity(Character character, StorageBox sourceStorageBox)
        {
            SetBoxToCarryFrom(character, sourceStorageBox);
        }

        public bool SetBoxToCarryFrom(Character character, StorageBox box)
        {
            if (character is Worker)
            {
                storageFromSource = box;
                return true;
            }

            return false;
        }

        public override bool OnStart(Character character)
        {
            if (character is Worker worker)
            {
                if (worker.carrying.Count >= worker.maximumCarry)
                {
                    return false;
                }
            }

            if (storageFromSource == null) return false;

            return true;
        }

        public override void OnRelease(Character character)
        {
        }

        public override bool CanUpdate(Character character)
        {
            return character.attackTarget == null;
        }

        public override bool CanTerminate(Character character)
        {
            if (character is Worker worker)
            {
                if (worker.carrying.Count >= worker.maximumCarry)
                {
                    return true;
                }
            }

            if (storageFromSource == null) return true;

            return false;
        }

        public override int Update(Character character)
        {
            var worker = (Worker) character;
            var workerPosition = character.GetPosition();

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

        public override ActivityType GetActivityType()
        {
            return ActivityType.Work;
        }
    }
}
