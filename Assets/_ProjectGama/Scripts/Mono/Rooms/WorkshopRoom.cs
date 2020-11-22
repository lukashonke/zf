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
        public Worker assignedWorker = null;
        public long assignedWorkerId;

        //TODO make configurable
        public GameResource craftedResource = GameResource.Arrow;

        public WorkshopBench workshopBench;

        public override RoomType GetRoomType()
        {
            return RoomType.Workshop;
        }

        public override bool CanFunction(bool forceRefresh = false)
        {
            switch (craftedResource)
            {
                case GameResource.Arrow:
                    var structures = GetStructuresInRoom(true);
                    workshopBench = structures.FirstOrDefault(s => s is WorkshopBench) as WorkshopBench;
                    return workshopBench != null;
                //TODO support for other resources
            }

            return false;
        }

        public override void SaveReferences()
        {
            if (assignedWorker != null)
            {
                assignedWorkerId = assignedWorker.GetEntityId();
            }
        }

        public override void RestoreReferences()
        {
            if (assignedWorkerId > 0)
            {
                assignedWorker = (Worker) Gamesystem.Instance.GetEntityById(assignedWorkerId);
            }
        }
    }
}
