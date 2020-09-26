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
    public class PickupZombieActivity : Activity
    {
        private List<Zombie> targetDeadZombie;
        private bool findingZombies = false;
        private Vector3? roomTarget = null;

        public PickupZombieActivity(Character character, List<Zombie> preselectedDeadBody)
        {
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
            if (character is Worker worker)
            {
                if (worker.carrying.Count >= worker.maximumCarry)
                {
                    return true;
                }
            }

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
                if (zombie.markedCarriedById != character.GetSavedEntityId() || zombie.carriedById != character.GetSavedEntityId())
                {
                    targetDeadZombie.Remove(zombie);
                }
            }

            var worker = (Worker) character;
            var workerPosition = character.GetPosition();

            var room = RoomUtils.GetNearestRoom(RoomType.ZombieStorage, character.GetPosition());
            if (room == null)
            {
                Gamesystem.Instance.GamespaceCanvas.AddMessage(worker.GetPosition(), "Cannot find zombie storage!", 1f);
                return TERMINATE;
            }

            var storageRoom = (ZombieStorageRoom) room;

            var roomCenter = RoomUtils.GetRoomCenter(room);

            if (worker.carrying.Any() && targetDeadZombie == null)
            {
                bool moreZombiesToLookFor = false;

                // check if can carry more
                if (!forceCarryHome && worker.carrying.Count < worker.maximumCarry)
                {
                    moreZombiesToLookFor = StartFindingZombiesToCarry(worker, workerPosition, true, 10);
                }

                if(!moreZombiesToLookFor && targetDeadZombie == null) // no more to pick up
                {
                    // go back to storage

                    if (!roomTarget.HasValue)
                    {
                        roomTarget = storageRoom.GetNextPositionForDrop(worker.carrying.First());
                    }

                    if (Utils.Dist(workerPosition, roomTarget.Value) > 1f)
                    {
                        Func<Vector3> posFunc = () =>
                        {
                            if (roomTarget.HasValue)
                                return roomTarget.Value;
                            return roomCenter;
                        };

                        character.SetMoveTarget(posFunc, false, Random.Range(0, 1f));
                    }
                    else
                    {
                        storageRoom.AddDropped(worker.carrying);

                        foreach (Entity entity in worker.carrying.ToArray())
                        {
                            if (entity is Zombie zombie)
                            {
                                worker.Drop(entity, roomTarget.Value, room, true);
                                zombie.isInZombieStorage = true;
                            }
                        }

                        roomTarget = null;
                    }
                }
            }
            else
            {
                if (targetDeadZombie == null)
                {
                    if (!StartFindingZombiesToCarry(worker, worker.GetPosition(), true, 100))
                    {
                        // carrying 0 zombie and no zombie available
                        return 1000; // next update in 1s
                    }
                    else
                    {
                        // started finding zombies to carry
                        // try again in 100 ms
                        return 100;
                    }
                }

                if (targetDeadZombie != null)
                {
                    var targetPos = targetDeadZombie.GetPosition();

                    if (Utils.Dist(workerPosition, targetPos) > .5f)
                    {
                        character.SetMoveTarget(() => targetDeadZombie != null ? targetDeadZombie.GetPosition() : worker.GetPosition(), false, 1f);
                    }
                    else
                    {
                        worker.Carry(targetDeadZombie);
                        targetDeadZombie = null;
                        return 100;
                    }
                }
            }

            return SUCCESS;
        }

        private bool StartFindingZombiesToCarry(Worker worker, Vector3 fromPosition, bool mark, float maxDistance)
        {
            var maxDistSqr = maxDistance * maxDistance;

            var deadZombies = Gamesystem.Instance.GameobjectSelector.zombies
                .Where(z => !z.isAlive && z.carriedBy == null && z.markedCarriedById == null && !z.isInZombieStorage);

            var deadZombiesFiltered = deadZombies.Select(dz => new {zomb = dz, dist = Utils.Dist(fromPosition, dz.GetPosition())}).Where(dz => dz.dist < maxDistSqr).OrderBy(dz => dz.dist).ToArray();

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

                        targetDeadZombie = foundZombie;
                    }
                }
            }));

            return true;
        }

        private void OnSelectedZombieIndex()
        {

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
