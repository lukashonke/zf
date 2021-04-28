using System.Collections.Generic;
using System.Linq;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data.Upgrades.WarriorPortal;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Actions;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Newtonsoft.Json;

namespace _ProjectGama.Scripts.Mono.Entities.Structures.Buildings
{
    [JsonObject(MemberSerialization.OptIn)]
    public class WarriorPortal : Structure
    {
        public WarriorPortal()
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
                    OrderBuilder.CreateBuildOrder(0, "Spearman", PrefabIds.Spearman),
                    OrderBuilder.CreateBuildOrder(1, "Bowman", PrefabIds.Bowman),
                    OrderBuilder.CreateBuildOrder(2, "Knight", PrefabIds.Knight),
                    OrderBuilder.CreateBuildOrder(3, "Blunderbussman", PrefabIds.Blunderbussman),
                    OrderBuilder.CreateBuildOrder(4, "Machinegunman", PrefabIds.Machinegunman),
                    OrderBuilder.CreateBuildOrder(5, "Scientist", PrefabIds.Scientist),
                    
                    //OrderBuilder.CreateBuyUpgradeOrder(7, "Test upgrade", null, Gamesystem.Instance.references.genericIcon, null, UpgradeIds.TestUpgrade, new WarriorPortalBuildCountUpgrade(), null, null),
                };
            }

            return actions.ToList();
        }
    }
}
