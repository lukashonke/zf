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

        public override bool CanFunction(bool forceRefresh = false)
        {
            //TODO pridat ze musi mit i pole

            var structures = GetStructuresInRoom(true);
            ovens = structures.OfType<Oven>().ToList();
            return ovens.Count > 0;
        }

        public override RoomType GetRoomType()
        {
            return RoomType.Farm;
        }

        public override Tile GetDefaultRoomFloorTile()
        {
            return Gamesystem.Instance.grassTile;
        }

        public override bool CheckAndUpdateRequirementsNotifications()
        {
            var baseCheck = base.CheckAndUpdateRequirementsNotifications();
            if (!baseCheck) return false;

            var structures = this.GetStructuresInRoom();

            bool hasCropField = structures.Any(s => s.prefabId == PrefabIds.CropField);
            bool hasOven = structures.Any(s => s.prefabId == PrefabIds.Oven);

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
    }
}
