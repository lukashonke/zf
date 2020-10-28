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
    /// Carries a resource to a storage box.
    /// </summary>
    public class CarryResourceToStorageActivity : Activity
    {
        private StorageBox targetStorageBox;

        /// <summary>
        /// Target storage box will be auto selected
        /// </summary>
        public CarryResourceToStorageActivity()
        {
            this.targetStorageBox = null;
        }

        public CarryResourceToStorageActivity(StorageBox target)
        {
            this.SetTargetStorageBox(target);
        }

        public bool SetTargetStorageBox(StorageBox storageBox)
        {
            targetStorageBox = storageBox;
            return true;
        }

        public override bool OnStart(Character character)
        {
            if (character is Worker worker)
            {
                if (worker.carrying.Any())
                {
                    return true;
                }
            }
            return false;
        }

        public override void OnRelease(Character character)
        {
            /*var worker = (Worker) character;
            if (worker.carrying.Any())
            {
                foreach (Entity entity in worker.carrying.ToArray())
                {
                    if (entity is Resource resource)
                    {
                        worker.Drop(resource, Utils.GenerateRandomPositionAround(worker.GetPosition(), 0.25f, 0.15f), null, false);
                    }
                }
            }*/
        }

        public override bool CanUpdate(Character character)
        {
            return character.attackTarget == null;
        }

        public override bool CanTerminate(Character character)
        {
            if (character is Worker worker)
            {
                if (!worker.carrying.Any())
                {
                    return true;
                }
            }
            return false;
        }

        enum CarryingType
        {
            Zombie,
            Resource
        }

        public override int Update(Character character)
        {
            var worker = (Worker) character;
            var workerPosition = character.GetPosition();

            CarryingType carryingType = CarryingType.Resource;
            if (worker.carrying.Any(c => c is Zombie))
            {
                carryingType = CarryingType.Zombie;
            }

            Room room;
            switch (carryingType)
            {
                case CarryingType.Zombie:
                {
                    room = RoomUtils.GetNearestRoom(RoomType.ZombieStorage, character.GetPosition());
                    break;
                }
                case CarryingType.Resource:
                {
                    room = RoomUtils.GetNearestRoom(RoomType.Storage, character.GetPosition());
                    break;
                }
                default: throw new NotImplementedException();
            }

            if (targetStorageBox == null)
            {
                if (room == null)
                {
                    Gamesystem.Instance.GamespaceCanvas.AddMessage(worker.GetPosition(), "We do not have a storage room.", 1f);
                    return TERMINATE;
                }

                switch (carryingType)
                {
                    case CarryingType.Zombie:
                    {
                        var storageRoom = (ZombieStorageRoom) room;
                        targetStorageBox = storageRoom.GetBoxForDrop(BoxType.Corpse);
                        break;
                    }
                    case CarryingType.Resource:
                    {
                        var storageRoom = (StorageRoom) room;
                        targetStorageBox = storageRoom.GetBoxForDrop(BoxType.Generic);
                        break;
                    }
                    default: throw new NotImplementedException();
                }
                
                if (targetStorageBox == null)
                {
                    Gamesystem.Instance.GamespaceCanvas.AddMessage(worker.GetPosition(), "We do not have any free storage box.", 1f);
                    return TERMINATE;
                }
            }

            if (carryingType == CarryingType.Zombie && !(targetStorageBox is LargeCorpseStorageBox))
            {
                return TERMINATE;
            }

            if (carryingType == CarryingType.Resource && (targetStorageBox is LargeCorpseStorageBox))
            {
                return TERMINATE;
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
