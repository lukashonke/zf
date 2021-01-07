using System;
using Newtonsoft.Json;
using Pathfinding;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Structures
{
    [JsonObject(MemberSerialization.OptIn)]
    public class Wall : Structure
    {
        public bool canSurroundRooms = true;

        public int pathfindingTag = 2;

        public override bool CanWalkOnThisEntity()
        {
            return false;
        }

        public override void UpdatePathfindingGraph(Bounds bounds, bool destroying)
        {
            var update = new GraphUpdateObject(GetPathfindingBounds());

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

            AstarPath.active.UpdateGraphs(update, Single.MinValue);
        }

        public override bool AllowRoomOnTiles()
        {
            return false;
        }

        public bool CanSurroundRooms()
        {
            return canSurroundRooms;
        }
    }
}
