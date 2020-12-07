using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Rooms;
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

        /// <summary>
        /// specify which resources are to be retrieved.
        /// If null, retrieves any resource
        /// </summary>
        public Dictionary<GameResource, int> preferredToRetrieve;

        // pick up resources from some storage and move them elsewhere - to main storage usually
        public RetrieveResourceFromStorageActivity(Character character, StorageBox sourceStorageBox)
        {
            SetBoxToCarryFrom(character, sourceStorageBox);
            preferredToRetrieve = null;
        }

        public RetrieveResourceFromStorageActivity(Character character, StorageBox sourceStorageBox, Dictionary<GameResource, int> preferredToRetrieve)
        {
            SetBoxToCarryFrom(character, sourceStorageBox);
            this.preferredToRetrieve = preferredToRetrieve;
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
                if (preferredToRetrieve != null)
                {
                    foreach (var kp in preferredToRetrieve.ToList())
                    {
                        var amount = storageFromSource.GetResourcesAmount(kp.Key);
                        if (amount > 0)
                        {
                            var retrieved = storageFromSource.Retrieve(kp.Key, 1, true);
                            if (retrieved != null)
                            {
                                //TODO animation
                                foreach (var resource in retrieved)
                                    worker.Carry(resource);

                                preferredToRetrieve[kp.Key] -= 1;
                                if (preferredToRetrieve[kp.Key] <= 0)
                                {
                                    preferredToRetrieve.Remove(kp.Key);
                                }

                                try
                                {
                                    worker.PlayPickupSound(retrieved.First().GetResourceType());
                                }
                                catch (Exception e)
                                {
                                    Console.WriteLine(e);
                                    throw;
                                }
                                

                                return 500;
                            }
                        }
                    }

                    // no more to pick up from here
                    storageFromSource = null;
                    return TERMINATE;
                }
                else
                {
                    foreach (var kp in storageFromSource.resources.ToList())
                    {
                        if (kp.Value > 0)
                        {
                            var retrieved = storageFromSource.Retrieve(kp.Key, 1, true);

                            if (retrieved != null)
                            {
                                foreach (var resource in retrieved)
                                {
                                    worker.Carry(resource);
                                }

                                worker.PlayPickupSound(retrieved.First().GetResourceType());

                                //TODO pickup animation
                                return 500;
                            }
                        }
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
