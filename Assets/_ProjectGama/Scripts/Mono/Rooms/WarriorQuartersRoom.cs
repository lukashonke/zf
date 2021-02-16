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
    public class WarriorQuartersRoom : Room
    {
        public override RoomType GetRoomType()
        {
            return RoomType.WarriorQuarters;
        }

        public override Tile GetDefaultRoomFloorTile()
        {
            return Gamesystem.References.stoneBricksFloorTile;
        }

        public override bool CheckAndUpdateRequirementsNotifications(bool inBuildingWizard)
        {
            var baseCheck = base.CheckAndUpdateRequirementsNotifications(inBuildingWizard);
            if (!baseCheck) return false;

            var structures = inBuildingWizard ? GetConstructionStructuresInRoom(true) : this.GetStructuresInRoom(true);

            bool hasSoldierSpawner = structures.Any(s => s.prefabId == PrefabIds.WarriorPortal);

            if (!hasSoldierSpawner)
            {
                string message = null;
                if (!hasSoldierSpawner)
                {
                    message = "Build Warrior Portal";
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
            return "Warrior Quarters";
        }
    }
}
