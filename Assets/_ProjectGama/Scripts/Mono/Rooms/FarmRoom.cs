using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Newtonsoft.Json;
using UnityEngine.Tilemaps;

namespace Assets._ProjectGama.Scripts.Mono.Rooms
{
    [JsonObject(MemberSerialization.OptIn)]
    public class FarmRoom : Room
    {
        public List<Oven> ovens;

        public override RoomType GetRoomType()
        {
            return RoomType.Farm;
        }

        public override Tile GetDefaultRoomFloorTile()
        {
            return Gamesystem.References.grassTile;
        }

        public override void OnFoundStructuresInRoom(List<Structure> structures)
        {
            base.OnFoundStructuresInRoom(structures);

            ovens = structures.OfType<Oven>().ToList();
        }

        public override bool CheckAndUpdateRequirementsNotifications(bool inBuildingWizard)
        {
            var baseCheck = base.CheckAndUpdateRequirementsNotifications(inBuildingWizard);
            if (!baseCheck) return false;

            var structures = inBuildingWizard ? GetConstructionStructuresInRoom(true) : this.GetStructuresInRoom(true);

            bool hasCropField = structures.Any(s => s.prefabId == PrefabIds.CropField);
            bool hasOven = structures.Any(s => s.prefabId == PrefabIds.Oven || s.prefabId == PrefabIds.LargeOven);

            if (!hasCropField || !hasOven)
            {
                string message = null;
                if (!hasCropField && !hasOven)
                {
                    message = "Build Oven and Crop Fields";
                }
                else if (!hasCropField)
                {
                    message = "Build Crop Fields";
                }
                else if (!hasOven)
                {
                    message = "Build Oven";
                }

                SetWarning(message);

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
            return "Farm";
        }
    }
}
