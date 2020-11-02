using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Building
{
    public class BuildMenuItem
    {
        public PrefabIds id;

        public string label;
        public BuildEntity entity;
        public ItemCost[] priceItems;
        public ItemCost[] sellItems;
        public ItemCost[] priceDaily;
        [HideInInspector]public BuildAction action;
        public BuildTool tool;
        public bool canBuildNearZombies;

        public Sprite icon;
        public Material material;

        public string description;
        [HideInInspector]public Func<string> descriptionFunc;

        public List<string> additionalDescription;
        [HideInInspector]public Func<List<string>> additionalDescriptionFunc;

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
