using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using Sirenix.OdinInspector.Editor.Validation;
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

        public IEnumerable<StorageBox> GetStorageBoxes()
        {
            return GetStructuresInRoom().OfType<StorageBox>().Where(b => b.isAlive);
        }

        public override bool CheckAndUpdateRequirementsNotifications()
        {
            var baseCheck = base.CheckAndUpdateRequirementsNotifications();
            if (!baseCheck) return false;

            var structures = this.GetStructuresInRoom();

            if (!structures.OfType<StorageBox>().Any(b => b.GetStorageBoxType() == BoxType.Generic))
            {
                SetWarning("Build Storage Box");
                return false;
            }
            else
            {
                SetWarning(null);
                return true;
            }
        }
    }
}
