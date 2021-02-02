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
    public class PortalRoom : Room
    {
        public override RoomType GetRoomType()
        {
            return RoomType.Portal;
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

            bool hasSoldierSpawner = structures.Any(s => s.prefabId == PrefabIds.SoldierSpawner);

            if (!hasSoldierSpawner)
            {
                string message = null;
                if (!hasSoldierSpawner)
                {
                    message = "Build Soldier Portal";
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
            return "Portal";
        }
    }
}
