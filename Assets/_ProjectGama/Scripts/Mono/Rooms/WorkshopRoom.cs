using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Newtonsoft.Json;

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

        public override bool CanFunction(bool forceRefresh = false)
        {
            var structures = GetStructuresInRoom(true);
            workshopBenches = structures.OfType<WorkshopBench>().ToList();
            return workshopBenches.Count > 0;
        }

        public override void CheckAndUpdateRequirementsNotifications()
        {
            base.CheckAndUpdateRequirementsNotifications();

            var structures = this.GetStructuresInRoom();

            if (!structures.OfType<WorkshopBench>().Any())
            {
                SetWarning("Build Workshop Bench");
                Invoke("DoRequirementsCheck", 1f);
            }
            else
            {
                SetWarning(null);
            }
        }
    }
}
