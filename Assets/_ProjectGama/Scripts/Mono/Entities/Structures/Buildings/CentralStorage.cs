using System.Collections.Generic;
using System.Linq;
using _ProjectGama.Scripts.Common;
using _ProjectGama.Scripts.Data.Upgrades.CentralStorage;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data.Upgrades.WarriorPortal;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Actions;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Newtonsoft.Json;

namespace _ProjectGama.Scripts.Mono.Entities.Structures.Buildings
{
    [JsonObject(MemberSerialization.OptIn)]
    public class CentralStorage : Structure
    {
        public CentralStorage()
        {
        }
        
        private static PlayerOrder[] actions;
        public static List<PlayerOrder> GetActions()
        {
            if (actions == null)
            {
                actions = new PlayerOrder[]
                {
                    OrderBuilder.CreateBuyUpgradeOrder(0, "Storage Capacity I", "Increases max amount of resources in storage by 100%", Gamesystem.References.resourceWoodIcon, null, UpgradeIds.CentralStorageCapacity1, new CentralStorageCapacity1Upgrade(), null, null),
                };
            }

            return actions.ToList();
        }
    }
}
