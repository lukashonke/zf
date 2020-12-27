using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Rooms
{
    //TODO when deleted, remove resources as well

    /// <summary>
    /// represents room that can contain Storage Box for storing resources
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public class StorageRoom : Room
    {
        public List<StorageBox> storageBoxes;

        public override RoomType GetRoomType()
        {
            return RoomType.Storage;
        }

        /*public Vector3 GetNextPositionForDrop(Entity droppedEntity)
        {
            return TilemapUtils.TileCenter(tiles[0], Gamesystem.Instance.StructuresTilemap);
        }*/

        public StorageBox GetBoxForDrop(BoxType typ)
        {
            var structures = this.GetStructuresInRoom();

            var box = structures.OfType<StorageBox>().Where(b => b.GetStorageBoxType() == typ).FirstOrDefault(s => s.IsFree());

            return box;
        }

        protected override bool CanFunctionInternal()
        {
            var structures = this.GetStructuresInRoom(true);

            storageBoxes = structures.OfType<StorageBox>().ToList();

            return storageBoxes.Any();
        }

        public override void CheckAndUpdateRequirementsNotifications()
        {
            base.CheckAndUpdateRequirementsNotifications();

            var structures = this.GetStructuresInRoom();

            if (!structures.OfType<StorageBox>().Any(b => b.GetStorageBoxType() == BoxType.Generic))
            {
                SetWarning("Build Storage Box");
                Invoke("DoRequirementsCheck", 1f);
            }
            else
            {
                SetWarning(null);
            }
        }
    }
}
