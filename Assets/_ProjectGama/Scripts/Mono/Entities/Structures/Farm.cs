using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Actions;
using Assets._ProjectGama.Scripts.Mono.Building;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Structures
{
    public class Farm : CompositeStructure
    {
        public List<CropField> cropFields = new List<CropField>();
        public List<Oven> ovens = new List<Oven>();
        
        public override void Awake()
        {
            base.Awake();

            cropFields = childStructures.OfType<CropField>().ToList();
            ovens = childStructures.OfType<Oven>().ToList();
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
                        preferedSlotIndex = 1,
                        defaultLabel = "Global Upgrade",
                        menuItem = new BuildMenuItem
                        {
                            
                        },
                        //priceItems = new ItemCost[] { new ItemCost(GameResource.Wood, 1)},
                        //onClick = OnSell,
                        icon = Gamesystem.References.orderStopIcon
                    },
                };
            }

            return actions.ToList();
        }
    }
}