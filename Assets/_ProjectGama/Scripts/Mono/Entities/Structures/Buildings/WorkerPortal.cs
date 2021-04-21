using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Actions;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Newtonsoft.Json;

namespace _ProjectGama.Scripts.Mono.Entities.Structures.Buildings
{
    [JsonObject(MemberSerialization.OptIn)]
    public class WorkerPortal : Structure
    {
        public WorkerPortal()
        {
            width = 3;
        }

        public override void SaveReferences()
        {
            base.SaveReferences();
        }

        public override void RestoreReferences()
        {
            base.RestoreReferences();
        }
        
        public override bool HasSpawnWaypoint()
        {
            return true;
        }
        
        private static PlayerOrder[] actions;
        public static List<PlayerOrder> GetActions()
        {
            if (actions == null)
            {
                actions = new PlayerOrder[]
                {
                    new PlayerBuyOrder()
                    {
                        preferedSlotIndex = 0,
                        defaultLabel = "Worker",
                        menuItem = Gamesystem.Instance.buildingSettings.ItemsLookup[PrefabIds.Worker].First(),
                        icon = Gamesystem.Instance.visualSettings.prefabIcons[PrefabIds.Worker]
                    },
                };
            }

            return actions.ToList();
        }
    }
}
