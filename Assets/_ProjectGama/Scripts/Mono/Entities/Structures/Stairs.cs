using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Data.Upgrades.StunTrap;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using Pathfinding;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Structures
{
    [JsonObject(MemberSerialization.OptIn)]
    public class Stairs : Structure
    {
        public int pathfindingTag;

        public override bool CanWalkOnThisEntity()
        {
            return true;
        }
        
        public override void UpdatePathfindingGraph(Bounds bounds, bool destroying)
        {
            Utils.UpdatePathfindingGraph(GetPathfindingBounds(), (node) => node.Tag = (uint) (destroying ? 0 : pathfindingTag));
            
            /*var update = new GraphUpdateObject(GetPathfindingBounds());

            if (!destroying)
            {
                update.modifyTag = true;
                update.setTag = pathfindingTag;
            }
            else
            {
                update.modifyTag = true;
                update.setTag = 0;
            }

            AstarPath.active.UpdateGraphs(update, Single.MinValue);*/
        }

        public override bool AllowRoomOnTiles()
        {
            return true;
        }

        public override string GetEntityUiTitle()
        {
            return "Stairs";
        }
    }
}
