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
using Assets.Scenes.Scripts.Mono.Rooms;
using Assets.Scenes.Scripts.Util;
using Newtonsoft.Json;
using Pathfinding;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Scenes.Scripts.Data.Ai.Activities
{
    /// <summary>
    /// Go and pickup zombie(s)
    /// Activity ends when zombies were picked or no more can be carried
    /// </summary>
    public class PickupZombieActivity : Activity
    {
        private bool findingZombies = false;

        private bool searchForAdditionalCorpsesNearby;
        private bool noMoreAdditionalCorpsesNearby;

        private List<Zombie> targetDeadZombie;
        private Zombie nextZombieToPickup;

        public PickupZombieActivity(Character character, List<Zombie> preselectedDeadBody, bool searchForAdditionalCorpsesNearby)
        {
            this.searchForAdditionalCorpsesNearby = searchForAdditionalCorpsesNearby;
            this.noMoreAdditionalCorpsesNearby = false;

            this.targetDeadZombie = new List<Zombie>();

            foreach (Zombie zombie in preselectedDeadBody)
            {
                AddZombieToCarry(character, zombie, false);
            }
        }

        public bool AddZombieToCarry(Character character, Zombie target, bool overrideExistingOrders)
        {
            if (target == null) return false;

            if (character is Worker worker)
            {
                if (worker.carrying.Count < worker.maximumCarry)
                {
                    if (overrideExistingOrders)
                    {
                        foreach (Zombie zombie in targetDeadZombie)
                        {
                            if (zombie == null) continue;
                            zombie.markedCarriedById = null;    
                        }
                        targetDeadZombie.Clear();
                    }

                    targetDeadZombie.Add(target);
                    target.markedCarriedById = worker.GetSavedEntityId();
                    return true;
                }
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

            if (!targetDeadZombie.Any()) return false;

            return true;
        }

        public override void OnRelease(Character character)
        {
            foreach (Zombie zombie in targetDeadZombie)
            {
                if (zombie == null) continue;
                zombie.markedCarriedById = null;
            }
            targetDeadZombie.Clear();
        }

        public override bool CanUpdate(Character character)
        {
            return character.attackTarget == null && !findingZombies;
        }

        public override bool CanTerminate(Character character)
        {
            if (findingZombies) return false;

            if (character is Worker worker)
            {
                if (worker.carrying.Count >= worker.maximumCarry)
                {
                    return true;
                }
            }

            if (searchForAdditionalCorpsesNearby && !noMoreAdditionalCorpsesNearby) return false;

            if (!targetDeadZombie.Any()) return true;

            return false;
        }

        public override int Update(Character character)
        {
            if (findingZombies)
            {
                return 100; // try again in 100ms
            }

            foreach (Zombie zombie in targetDeadZombie.ToArray())
            {
                // resource already carried or targeted by someone else
                if (zombie.markedCarriedById != character.GetSavedEntityId() || (zombie.carriedBy != null && zombie.carriedById != character.GetSavedEntityId()))
                {
                    targetDeadZombie.Remove(zombie);
                }
            }

            var worker = (Worker) character;
            var workerPosition = character.GetPosition();

            if (nextZombieToPickup == null)
            {
                if (targetDeadZombie.Any())
                {
                    worker.StartCoroutine(FindClosestZombieToPickup(worker));
                    return 100;
                }
                else
                {
                    // check if can carry more
                    if (searchForAdditionalCorpsesNearby && !noMoreAdditionalCorpsesNearby && worker.carrying.Count < worker.maximumCarry)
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
                if (Utils.Dist2(workerPosition, nextZombieToPickup.GetPosition()) > .5f)
                {
                    character.SetMoveTarget(() => nextZombieToPickup != null ? nextZombieToPickup.GetPosition() : worker.GetPosition(), false, 1f);
                }
                else
                {
                    worker.Carry(nextZombieToPickup);
                    targetDeadZombie.Remove(nextZombieToPickup);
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

            var potentialTargets = targetDeadZombie
                .Where(z => !z.isAlive && z.carriedBy == null && (z.markedCarriedById == null || z.markedCarriedById == worker.GetSavedEntityId()) && !z.isInZombieStorage)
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
                .Where(z => !z.isAlive && z.IsFogOfWarVisible() && z.carriedBy == null && z.markedCarriedById == null && !z.isInZombieStorage);

            var deadZombiesFiltered = deadZombies.Select(dz => new {zomb = dz, dist = Utils.Dist2(fromPosition, dz.GetPosition())}).Where(dz => dz.dist < maxDistSqr).OrderBy(dz => dz.dist).ToArray();

            if (!deadZombiesFiltered.Any())
            {
                return false;
            }

            var targets = deadZombiesFiltered.Select(dz => dz.zomb.GetPosition()).ToArray();

            findingZombies = true;

            worker.StartCoroutine(Utils.ClosestPath(worker, fromPosition, targets, (index) =>
            {
                findingZombies = false;

                if (index > -1)
                {
                    var foundZombie = deadZombiesFiltered[index].zomb;

                    if (mark && foundZombie != null && !foundZombie.isAlive && foundZombie.carriedBy == null && foundZombie.markedCarriedById == null && !foundZombie.isInZombieStorage)
                    {
                        foundZombie.markedCarriedById = worker.GetSavedEntityId();

                        targetDeadZombie.Add(foundZombie);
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
