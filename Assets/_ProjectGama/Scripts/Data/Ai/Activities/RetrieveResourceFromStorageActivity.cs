using System;
using System.Linq;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Util;

namespace Assets._ProjectGama.Scripts.Data.Ai.Activities
{
    /// <summary>
    /// Go and pickup resources from a specified storage box.
    /// Activity ends when resources are picked or no more can be carried.
    /// TODO add parameter to restrict what kind of resource will be retrieved. Now it retrieves all kinds of resources
    /// </summary>
    public class RetrieveResourceFromStorageActivity : Activity
    {
        /// <summary>
        /// storage box to retrieve a resource from
        /// </summary>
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
