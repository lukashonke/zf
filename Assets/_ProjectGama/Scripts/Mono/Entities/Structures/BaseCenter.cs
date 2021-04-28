using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Actions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Item;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.TestTools;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Structures
{
    [JsonObject(MemberSerialization.OptIn)]
    public class BaseCenter : Structure
    {
        public BaseCenter()
        {
        }
        
        private static PlayerOrder[] actions;
        public static List<PlayerOrder> GetActions()
        {
            if (actions == null)
            {
                actions = new PlayerOrder[]
                {
                    OrderBuilder.CreateUnlockOrder(0, "Unlock Stone Walls", "Unlocks stronger walls and doors.", null, UpgradeIds.UnlockStoneWalls, new List<PrefabIds>() { PrefabIds.StoneWall, PrefabIds.StoneDoor, PrefabIds.StonePassage, PrefabIds.StoneThinWall }, null, null),
                    OrderBuilder.CreateUnlockOrder(1, "Unlock Outpost", "Unlocks outpost in walls that soldiers can climb.", null, UpgradeIds.UnlockOutpost, new List<PrefabIds>() { PrefabIds.StoneBunker }, null, null),
                    
                    OrderBuilder.CreateUnlockOrder(4, "Heureka!", "Unlocks the second age.", null, UpgradeIds.UnlockSecondAge, new List<PrefabIds>() 
                        {PrefabIds.CentralStorage, PrefabIds.Forge, PrefabIds.Tavern, PrefabIds.ResourceCollectorAdvanced }, null, null, Gamesystem.References.resourceMoneyIcon),
                };
            }

            return actions.ToList();
        }
    }
}
