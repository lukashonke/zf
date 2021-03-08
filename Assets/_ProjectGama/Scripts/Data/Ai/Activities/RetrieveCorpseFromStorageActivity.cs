using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Interfaces;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Item;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Assets._ProjectGama.Scripts.Mono.Scenarios;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Assets._ProjectGama.Scripts.Data.Ai.Activities
{
    /// <summary>
    /// Go and pickup resources from a specified storage box.
    /// Activity ends when resources are picked or no more can be carried.
    /// TODO add parameter to restrict what kind of resource will be retrieved. Now it retrieves all kinds of resources
    /// </summary>
    public class RetrieveCorpseFromStorageActivity : Activity
    {
        private readonly int delayBetweenRetrieves;

        /// <summary>
        /// storage box to retrieve a resource from
        /// </summary>
        private IStoreZombies storageFromSource;

        /// <summary>
        /// specify which resources are to be retrieved.
        /// If null, retrieves any resource
        /// </summary>
        public Dictionary<ZombieClass, int> preferredToRetrieve;

        // pick up resources from some storage and move them elsewhere - to main storage usually
        public RetrieveCorpseFromStorageActivity(Character character, IStoreZombies sourceStorageBox, int delayBetweenRetrieves=250)
        {
            this.delayBetweenRetrieves = delayBetweenRetrieves;

            SetBoxToCarryFrom(character, sourceStorageBox);
            preferredToRetrieve = null;
        }

        /*public RetrieveCorpseFromStorageActivity(Character character, CorpseStorageBox sourceStorageBox, Dictionary<ZombieClass, int> preferredToRetrieve)
        {
            SetBoxToCarryFrom(character, sourceStorageBox);
            this.preferredToRetrieve = preferredToRetrieve;
        }*/

        public bool SetBoxToCarryFrom(Character character, IStoreZombies box)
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
                if (!worker.CanStillCarry())
                {
                    return false;
                }
            }

            if (storageFromSource == null) return false;

            return true;
        }

        public override void OnRelease(Character character)
        {
            if (storageFromSource != null)
            {
                storageFromSource.SetMarkedToBeEmptiedBy(null);
            }
        }

        public override bool CanUpdate(Character character)
        {
            return character.attackTarget == null;
        }

        public override bool CanTerminate(Character character)
        {
            if (character is Worker worker)
            {
                if (!worker.CanStillCarry())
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

            var collectPosition = storageFromSource.GetCollectPosition() ?? ((Entity)storageFromSource).GetBoundsPosition(workerPosition);

            if (Utils.Dist2(workerPosition, collectPosition) > .5f)
            {
                character.SetMoveTarget(() => storageFromSource != null ? collectPosition : worker.GetPosition(), false, 1f);
            }
            else
            {
                if (preferredToRetrieve != null)
                {
                    //TODO program filtering
                    /*foreach (var kp in preferredToRetrieve.ToList())
                    {
                        var amount = storageFromSource.GetAmount(kp.Key);
                        if (amount > 0)
                        {
                            var retrieved = 0;

                            foreach (ZombieCorpseDamage zombieCorpseDamage in Enum.GetValues(typeof(ZombieCorpseDamage)))
                            {
                                retrieved = RemoveZombieCorpseFromStorage(kp.Key, 1);

                                if (retrieved >= count)
                                {
                                    break;
                                }
                            }

                            return retrieved;

                            var retrievedCorpses = storageFromSource.RemoveZombieCorpseFromStorage(kp.Key, 1);

                            if (retrievedCorpses > 0)
                            {

                            }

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
                    return TERMINATE;*/
                }
                else
                {
                    foreach (var kp in storageFromSource.GetStoredZombies().ToList().OrderByDescending(zs => Gamestatus.Instance.zombieCorpseMetadata[(zs.Key)].extractEssenceAmount))
                    {
                        if (kp.Value > 0)
                        {
                            var retrievedCount =
                                storageFromSource.RemoveZombieCorpseFromStorage(kp.Key.Item1, kp.Key.Item2, 1);

                            if (retrievedCount > 0)
                            {
                                if (storageFromSource.CountsToGlobalStorage())
                                {
                                    Gamestatus.Instance.RemoveZombieCorpse(kp.Key.Item1, kp.Key.Item2, retrievedCount);
                                }

                                var resourceGo = Object.Instantiate(GameResource.Corpse.GetResourceGameobject(), worker.GetPosition(), Quaternion.identity);
                                var resource = (CorpseResource)resourceGo.GetEntity();

                                resource.zombieClass = kp.Key.Item1;
                                resource.corpseDamage = kp.Key.Item2;

                                worker.Carry(resource);

                                worker.PlayPickupSound(GameResource.Corpse);

                                //TODO pickup animation
                                return delayBetweenRetrieves;
                            }
                        }
                    }
                }

                storageFromSource.SetMarkedToBeEmptiedBy(null);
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
