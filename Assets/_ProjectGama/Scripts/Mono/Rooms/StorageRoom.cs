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
    /// <summary>
    /// represents room that can contain Storage Box for storing resources
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public class StorageRoom : Room
    {
        public List<CorpseStorageBox> corpseStorages;

        public override RoomType GetRoomType()
        {
            return RoomType.Storage;
        }

        public override void OnFoundStructuresInRoom(List<Structure> structures)
        {
            base.OnFoundStructuresInRoom(structures);

            corpseStorages = structures.OfType<CorpseStorageBox>().ToList();
        }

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

            if (structures.OfType<StorageBox>().Any(b => b.GetStorageBoxType() == BoxType.Generic) &&
                structures.OfType<StorageBox>().Any(b => b.GetStorageBoxType() == BoxType.Corpse))
            {
                SetWarning(null);
                return true;
            }
            else
            {
                SetWarning("Build Storage and Corpse Box");
                return false;
            }
        }

        public override string GetRoomName()
        {
            return "Storage";
        }
    }
}
