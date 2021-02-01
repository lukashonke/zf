using System;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Item;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Data.Ai.Activities
{
    /// <summary>
    /// Carries a resource to a storage box.
    /// </summary>
    public class CarryResourceToStorageActivity : Activity
    {
        /// <summary>
        /// storage box where the resource will be carried to
        /// </summary>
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

        /// <summary>
        /// sets storage box to carry resources to
        /// </summary>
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
            return character.CanWork();
        }

        public override bool CanTerminate(Character character)
        {
            if (character is Worker worker)
            {
                if (!worker.carrying.Any())
                {
                    return true;
                }

                /*if (targetStorageBox != null && !worker.CheckIfSafeToWorkAtPosition(targetStorageBox.GetPosition()))
                {
                    return true;
                }*/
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
            if (worker.carrying.Any(c => c is Zombie || c is CorpseResource))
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
                int roomNotificationId = ("worker_nofreestorageroom").GetHashCode();

                if (room == null)
                {
                    Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Warning, roomNotificationId, "No storage room!", "One or more workers cannot work.", 10f, Gamesystem.References.genericIcon);
                    //Gamesystem.Instance.GamespaceCanvas.AddMessage(worker.GetPosition(), "We do not have a storage room.", 1f);
                    return TERMINATE;
                }
                else
                {
                    Gamesystem.Instance.NotificationSystem.RemoveNotification(roomNotificationId);
                }

                int boxNotificationId;
                string boxNotificationMessage;

                switch (carryingType)
                {
                    case CarryingType.Zombie:
                    {
                        boxNotificationId = ("worker_nofreezombiecorpsebox").GetHashCode();
                        boxNotificationMessage = "No free corpse capacity!";

                        var storageRoom = (ZombieStorageRoom) room;
                        targetStorageBox = storageRoom.GetBoxForDrop(BoxType.Corpse);
                        break;
                    }
                    case CarryingType.Resource:
                    {
                        boxNotificationId = ("worker_nofreestoragebox").GetHashCode();
                        boxNotificationMessage = "No free storage capacity!";

                        var storageRoom = (StorageRoom) room;
                        targetStorageBox = storageRoom.GetBoxForDrop(BoxType.Generic);
                        break;
                    }
                    default: throw new NotImplementedException();
                }
                
                if (targetStorageBox == null)
                {
                    Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Warning, boxNotificationId, boxNotificationMessage, "One or more workers cannot work.", 10f, Gamesystem.References.genericIcon);
                    Gamesystem.Instance.GamespaceCanvas.AddMessage(worker.GetPosition(), "We do not have any free storage box.", 1f);
                    return TERMINATE;
                }
                else
                {
                    Gamesystem.Instance.NotificationSystem.RemoveNotification(boxNotificationId);
                }
            }

            if (carryingType == CarryingType.Zombie && !(targetStorageBox is CorpseStorageBox))
            {
                return TERMINATE;
            }

            if (carryingType == CarryingType.Resource && (targetStorageBox is CorpseStorageBox))
            {
                return TERMINATE;
            }

            if (Utils.Dist2(workerPosition, targetStorageBox.GetBoundsPosition(workerPosition)) > 1f)
            {
                Func<Vector3> posFunc = () =>
                {
                    if (targetStorageBox == null) return worker.GetPosition();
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

                worker.PlayDropSound();

                targetStorageBox.DropAndStoreEntity(toDrop);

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
