using System;
using System.Collections.Concurrent;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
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
        
        public override bool CanBeSelectedByPlayer()
        {
            return false;
        }

        public void UpdatePathfindingGraph(Bounds bounds, bool destroying)
        {
            Utils.UpdatePathfindingGraph(bounds, (node) =>
            {
                if (node.pathBaitEntityClasses == null)
                {
                    node.pathBaitEntityClasses = new ConcurrentDictionary<int, byte>();
                }
                
                if (!destroying)
                {
                    foreach (MonsterClass monsterClass in parentPathBait.affectedMonsterClass)
                    {
                        if (node.pathBaitEntityClasses.ContainsKey((int) monsterClass))
                        {
                            node.pathBaitEntityClasses[(int) monsterClass]++;
                        }
                        else
                        {
                            node.pathBaitEntityClasses.TryAdd((int) monsterClass, 1);
                        }
                    }
                }
                else
                {
                    foreach (MonsterClass monsterClass in parentPathBait.affectedMonsterClass)
                    {
                        if (node.pathBaitEntityClasses.ContainsKey((int) monsterClass))
                        {
                            node.pathBaitEntityClasses[(int) monsterClass]--;
                            if (node.pathBaitEntityClasses[(int) monsterClass] <= 0)
                            {
                                node.pathBaitEntityClasses.TryRemove((int) monsterClass, out _);
                            }
                        }
                    }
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