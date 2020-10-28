using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Mono.Rooms;

namespace Assets.Scenes.Scripts.Mono.Building
{
    public class BuildMenuItem
    {
        public PrefabIds id;

        public string label;
        public BuildEntity entity;
        public ItemCost[] priceItems;
        public ItemCost[] sellItems;
        public ItemCost[] priceDaily;
        public BuildAction action;
        public BuildTool tool;
        public bool canBuildNearZombies;

        public string iconPath;
        public string materialPath;

        public string description;
        public Func<string> descriptionFunc;

        public List<string> additionalDescription;
        public Func<List<string>> additionalDescriptionFunc;

        public List<RoomType> requiredRooms;
        public List<Type> requiredStructures;
        public bool buildOnGround;
        public bool buildOnWallSide;

        public BuildMenuItem()
        {
            if (priceItems == null)
            {
                priceItems = new ItemCost[0];
            }

            if (priceDaily == null)
            {
                priceDaily = new ItemCost[0];
            }

            if (sellItems == null)
            {
                sellItems = new ItemCost[0];
            }
        }
    }
}
