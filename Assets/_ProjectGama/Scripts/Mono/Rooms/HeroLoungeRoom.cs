using System.Linq;
using System.Text;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Newtonsoft.Json;
using UnityEngine.Tilemaps;
using UnityEngine.UIElements;

namespace Assets._ProjectGama.Scripts.Mono.Rooms
{
    [JsonObject(MemberSerialization.OptIn)]
    public class HeroLoungeRoom : Room
    {
        public override RoomType GetRoomType()
        {
            return RoomType.HeroLounge;
        }

        public override Tile GetDefaultRoomFloorTile()
        {
            return Gamesystem.References.woodenFloorTile;
        }

        public override bool CheckAndUpdateRequirementsNotifications(bool inBuildingWizard)
        {
            var baseCheck = base.CheckAndUpdateRequirementsNotifications(inBuildingWizard);
            if (!baseCheck) return false;

            var structures = inBuildingWizard ? GetConstructionStructuresInRoom(true) : this.GetStructuresInRoom(true);

            bool hasBed = structures.Any(s => s.prefabId == PrefabIds.Bed);

            if (!hasBed)
            {
                string message = null;
                if (!hasBed)
                {
                    message = "Build Bed(s)";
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
            return "Hero Lounge";
        }
    }
}
