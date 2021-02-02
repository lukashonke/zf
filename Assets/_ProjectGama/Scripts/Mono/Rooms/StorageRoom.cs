using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Tilemaps;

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

        public override bool CheckAndUpdateRequirementsNotifications(bool inBuildingWizard)
        {
            var baseCheck = base.CheckAndUpdateRequirementsNotifications(inBuildingWizard);
            if (!baseCheck) return false;

            var structures = inBuildingWizard ? GetConstructionStructuresInRoom(true) : this.GetStructuresInRoom(true);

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

        public override string GetRoomName()
        {
            return "Storage";
        }
    }
}
