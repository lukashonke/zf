using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Rooms
{
    /// <summary>
    /// represents room which can contain zombie storage boxes to store zombie corpses
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public class ZombieStorageRoom : Room
    {
        public List<MonsterExtractor> monsterExtractors;
        public List<CorpseStorageBox> storages;

        public override RoomType GetRoomType()
        {
            return RoomType.ZombieStorage;
        }

        public override void OnFoundStructuresInRoom(List<Structure> structures)
        {
            base.OnFoundStructuresInRoom(structures);

            monsterExtractors = structures.OfType<MonsterExtractor>().ToList();
            storages = structures.OfType<CorpseStorageBox>().ToList();
        }

        public StorageBox GetBoxForDrop(BoxType typ)
        {
            var structures = this.GetStructuresInRoom();

            var box = structures.OfType<StorageBox>().Where(b => b.GetStorageBoxType() == typ).FirstOrDefault(s => s.IsFree());

            return box;
        }

        public override bool CheckAndUpdateRequirementsNotifications(bool inBuildingWizard)
        {
            var baseCheck = base.CheckAndUpdateRequirementsNotifications(inBuildingWizard);
            if (!baseCheck) return false;

            var structures = inBuildingWizard ? GetConstructionStructuresInRoom(true) : this.GetStructuresInRoom(true);

            //TODO add requirement for corpse extractor?

            if (!structures.OfType<StorageBox>().Any(b => b.GetStorageBoxType() == BoxType.Corpse))
            {
                SetWarning("Build Corpse Storage Box");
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
            return "Morgue";
        }
    }
}
