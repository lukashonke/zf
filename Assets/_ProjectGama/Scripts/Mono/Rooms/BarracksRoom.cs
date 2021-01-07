using System.Linq;
using System.Text;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Newtonsoft.Json;
using UnityEngine.UIElements;

namespace Assets._ProjectGama.Scripts.Mono.Rooms
{
    [JsonObject(MemberSerialization.OptIn)]
    public class BarracksRoom : Room
    {
        public override RoomType GetRoomType()
        {
            return RoomType.Barracks;
        }

        public override bool CheckAndUpdateRequirementsNotifications(bool inBuildingWizard)
        {
            var baseCheck = base.CheckAndUpdateRequirementsNotifications(inBuildingWizard);
            if (!baseCheck) return false;

            var structures = inBuildingWizard ? GetConstructionStructuresInRoom(true) : this.GetStructuresInRoom(true);

            bool hasBed = structures.Any(s => s.prefabId == PrefabIds.Bed);
            bool hasSoldierSpawner = structures.Any(s => s.prefabId == PrefabIds.SoldierSpawner);

            hasBed = true; // TODO remove beds from barracks

            if (!hasBed || !hasSoldierSpawner)
            {
                string message = null;
                if (!hasBed && !hasSoldierSpawner)
                {
                    message = "Build Bed(s) and Soldier Portal";
                }
                else if (!hasBed)
                {
                    message = "Build Bed(s)";
                }
                else if (!hasSoldierSpawner)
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
            return "Barracks";
        }
    }
}
