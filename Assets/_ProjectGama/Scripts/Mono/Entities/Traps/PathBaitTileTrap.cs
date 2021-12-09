using System;
using Assets._ProjectGama.Scripts.Mono.Entities.Environment;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using Pathfinding;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Traps
{
    [JsonObject(MemberSerialization.OptIn)]
    public class PathBaitTileTrap : NaturalObject
    {
        public PathBait parentPathBait;
        
        public override void Start()
        {
            base.Start();
            
            UpdatePathfindingGraph(GetPathfindingBounds(), false);
        }

        public override void DeleteMe()
        {
            base.DeleteMe();
            
            UpdatePathfindingGraph(GetPathfindingBounds(), true);
        }

        public void UpdatePathfindingGraph(Bounds bounds, bool destroying)
        {
            Utils.UpdatePathfindingGraph(bounds, (node) =>
            {
                if (!destroying)
                {
                    node.monsterPathBait = true;
                }
                else
                {
                    node.monsterPathBait = false;
                }
            });

            /*var update = new GraphUpdateObject(bounds);
            
            if (!destroying)
            {
                update.setPathBait = true;
                update.pathBaitUpdateMonsters = true;
                update.pathBaitUpdateMonstersValue = true;
            }
            else
            {
                update.setPathBait = true;
                update.pathBaitUpdateMonsters = true;
                update.pathBaitUpdateMonstersValue = false;
            }

            AstarPath.active.UpdateGraphs(update, Single.MinValue);*/
        }
    }
}