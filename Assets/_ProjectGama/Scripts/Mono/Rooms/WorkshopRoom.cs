using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Newtonsoft.Json;
using UnityEngine.Tilemaps;

namespace Assets._ProjectGama.Scripts.Mono.Rooms
{
    [JsonObject(MemberSerialization.OptIn)]
    public class WorkshopRoom : Room
    {
        public List<WorkshopBench> workshopBenches;

        public override RoomType GetRoomType()
        {
            return RoomType.Workshop;
        }

        public override Tile GetDefaultRoomFloorTile()
        {
            return Gamesystem.References.woodenFloorTile;
        }

        public override void OnFoundStructuresInRoom(List<Structure> structures)
        {
            base.OnFoundStructuresInRoom(structures);

            workshopBenches = structures.OfType<WorkshopBench>().ToList();
        }

        public override bool CheckAndUpdateRequirementsNotifications(bool inBuildingWizard)
        {
            var baseCheck = base.CheckAndUpdateRequirementsNotifications(inBuildingWizard);
            if (!baseCheck) return false;

            var structures = inBuildingWizard ? GetConstructionStructuresInRoom(true) : this.GetStructuresInRoom(true);

            if (!structures.OfType<WorkshopBench>().Any())
            {
                SetWarning("Build Workshop Bench");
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
            return "Workshop";
        }
    }
}
