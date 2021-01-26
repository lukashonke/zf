using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;
using Pathfinding;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Ai.Activities
{
    /// <summary>
    /// Go and pickup zombie(s)
    /// Activity ends when zombies were picked or no more can be carried
    /// </summary>
    public class PickupZombieActivity : Activity
    {
        /// <summary>
        /// if true, worker is now finding nearest zombies
        /// </summary>
        private bool findingZombies = false;

        /// <summary>
        /// if true, then after picking up the target zombie, worker will also look for other nearby zombies to pick up
        /// (if he has capacity to pick them up)
        /// </summary>
        private bool searchForAdditionalCorpsesNearby;

        /// <summary>
        /// if true and 'searchForAdditionalCorpsesNearby' is true, worker searched for nearby zombies and found none 
        /// </summary>
        private bool noMoreAdditionalCorpsesNearby;

        /// <summary>
        /// list of zombies to pickup
        /// </summary>
        private List<Zombie> targetDeadZombies;

        /// <summary>
        /// next zombie from 'targetDeadZombies' to be picked up
        /// </summary>
        private Zombie nextZombieToPickup;

        public PickupZombieActivity(Character character, List<Zombie> preselectedDeadBody, bool searchForAdditionalCorpsesNearby)
        {
            this.searchForAdditionalCorpsesNearby = searchForAdditionalCorpsesNearby;
            this.noMoreAdditionalCorpsesNearby = false;

            this.targetDeadZombies = new List<Zombie>();

            foreach (Zombie zombie in preselectedDeadBody)
            {
                AddZombieToCarry(character, zombie, false, false);
            }
        }

        /// <summary>
        /// adds a zombie to the list of zombies to be picked up in this activity
        /// </summary>
        /// <param name="character">owner of this activity</param>
        /// <param name="target">zombie to pickup</param>
        /// <param name="overrideExistingOrders">if true, other zombies already targeted for pickup in this activity will be removed and onl this zombie will be targeted</param>
        /// <returns></returns>
        public bool AddZombieToCarry(Character character, Zombie target, bool overrideExistingOrders, bool playerOrder)
        {
            if (target == null) return false;

            if (character is Worker worker)
            {
                if (worker.CanStillCarry())
                {
                    if (worker.CheckIfSafeToWorkAtPosition(target.GetPosition()))
                    {
                        if (overrideExistingOrders)
                        {
                            foreach (Zombie zombie in targetDeadZombies)
                            {
                                if (zombie == null) continue;
                                zombie.markedCarriedById = null;
                            }
                            targetDeadZombies.Clear();
                        }

                        targetDeadZombies.Add(target);
                        target.markedCarriedById = worker.GetEntityId();
                        return true;
                    }
                    else
                    {
                        character.Message("That's not safe!");
                        return false;
                    }
                }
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

            if (!targetDeadZombies.Any()) return false;

            return true;
        }

        public override void OnRelease(Character character)
        {
            foreach (Zombie zombie in targetDeadZombies)
            {
                if (zombie == null) continue;
                zombie.markedCarriedById = null;
            }
            targetDeadZombies.Clear();
        }

        public override bool CanUpdate(Character character)
        {
            return character.CanWork() && !findingZombies;
        }

        public override bool CanTerminate(Character character)
        {
            if (findingZombies) return false;

            if (character is Worker worker)
            {
                if (!worker.CanStillCarry())
                {
                    return true;
                }
            }

            if (searchForAdditionalCorpsesNearby && !noMoreAdditionalCorpsesNearby) return false;

            if (!targetDeadZombies.Any()) return true;

            return false;
        }

        public override int Update(Character character)
        {
            if (findingZombies)
            {
                return 100; // try again in 100ms
            }

            var worker = (Worker) character;

            foreach (Zombie zombie in targetDeadZombies.ToArray())
            {
                // resource already carried or targeted by someone else
                if (zombie.markedCarriedById != character.GetEntityId() || (zombie.carriedBy != null && zombie.carriedById != character.GetEntityId()) || !worker.CheckIfSafeToWorkAtPosition(zombie.GetPosition()))
                {
                    targetDeadZombies.Remove(zombie);
                }
            }

            var workerPosition = character.GetPosition();

            if (nextZombieToPickup == null)
            {
                if (targetDeadZombies.Any())
                {
                    worker.StartCoroutine(FindClosestZombieToPickup(worker));
                    return 100;
                }
                else
                {
                    // check if can carry more
                    if (searchForAdditionalCorpsesNearby && !noMoreAdditionalCorpsesNearby && worker.CanStillCarry())
                    {
                        if (!StartFindingAdditionalZombiesToCarry(worker, workerPosition, true, 10))
                        {
                            // no more zombies to carry
                            return TERMINATE;
                        }
                        else
                        {
                            return 100;
                        }
                    }
                    else
                    {
                        // no more to carry
                        return TERMINATE;
                    }
                }
            }
            else
            {
                var dist = Utils.Dist2(workerPosition, nextZombieToPickup.GetPosition());
                if (dist > worker.drawNearDistance * worker.drawNearDistance)
                {
                    character.SetMoveTarget(() => nextZombieToPickup != null ? nextZombieToPickup.GetPosition() : worker.GetPosition(), false, 1f);
                }
                else if(nextZombieToPickup.carriedBy != null)
                {
                    targetDeadZombies.Remove(nextZombieToPickup);
                    nextZombieToPickup = null;
                    return 100;
                }
            }

            return SUCCESS;
        }

        private IEnumerator FindClosestZombieToPickup(Worker worker)
        {
            findingZombies = true;

            var position = worker.GetPosition();

            var potentialTargets = targetDeadZombies
                .Where(z => !z.isAlive && z.carriedBy == null && (z.markedCarriedById == null || z.markedCarriedById == worker.GetEntityId()) && !z.isInZombieStorage && Utils.CanCarry(z, worker) && worker.CheckIfSafeToWorkAtPosition(z.GetPosition()))
                .Select(ab => new { s = ab, pos = ab.GetPosition()}).ToList();

            var mp = MultiTargetPath.Construct(position, potentialTargets.Select(pt => pt.pos).ToArray(), null, null);
            mp.pathsForAll = true;

            Utils.CopySeekerSettingsToPath(worker, mp);

            //mp.pathsForAll = true;
            AstarPath.StartPath(mp);
            yield return worker.StartCoroutine(mp.WaitForPath());

            var closestPathIndex = mp.chosenTarget;

            if (closestPathIndex > -1)
            {
                this.nextZombieToPickup = (Zombie) potentialTargets[closestPathIndex].s;
                worker.SetMainDrawNearTarget(nextZombieToPickup);
            }

            if (nextZombieToPickup == null)
            {
                Terminate();
            }

            findingZombies = false;
        }

        private bool StartFindingAdditionalZombiesToCarry(Worker worker, Vector3 fromPosition, bool mark, float maxDistance)
        {
            var maxDistSqr = maxDistance * maxDistance;

            var deadZombies = Gamesystem.Instance.GameobjectHolder.zombies
                .Where(z => !z.isAlive && z.IsVisibleInFogOfWar() && z.carriedBy == null && z.markedCarriedById == null && !z.isInZombieStorage && Utils.CanCarry(z, worker) && worker.CheckIfSafeToWorkAtPosition(z.GetPosition()));

            var deadZombiesFiltered = deadZombies.Select(dz => new {zomb = dz, dist = Utils.Dist2(fromPosition, dz.GetPosition())}).Where(dz => dz.dist < maxDistSqr).OrderBy(dz => dz.dist).ToArray();

            if (!deadZombiesFiltered.Any())
            {
                return false;
            }

            var targets = deadZombiesFiltered.Select(dz => dz.zomb.GetPosition()).ToArray();

            findingZombies = true;

            worker.StartCoroutine(Utils.FindTargetWithShortestPath(worker, fromPosition, targets, (index) =>
            {
                findingZombies = false;

                if (index > -1)
                {
                    var foundZombie = deadZombiesFiltered[index].zomb;

                    if (mark && foundZombie != null && !foundZombie.isAlive && foundZombie.carriedBy == null && foundZombie.markedCarriedById == null && !foundZombie.isInZombieStorage && Utils.CanCarry(foundZombie, worker) && worker.CheckIfSafeToWorkAtPosition(foundZombie.GetPosition()))
                    {
                        foundZombie.markedCarriedById = worker.GetEntityId();

                        targetDeadZombies.Add(foundZombie);
                    }
                }
                else
                {
                    noMoreAdditionalCorpsesNearby = true;
                }
            }));

            return true;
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
