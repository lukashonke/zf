using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Newtonsoft.Json;
using Pathfinding;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Structures
{
    [JsonObject(MemberSerialization.OptIn)]
    [Obsolete("Replaced by PathBaitTileTrap")]
    public class PathBait : Structure
    {
        public int strength = 25000;

        public List<ZombieClass> classes = new List<ZombieClass>();
        private List<int> classesInt;

        public override void Awake()
        {
            base.Awake();

            classesInt = classes.Select(c => (int) c).ToList();
        }

        public override void Start()
        {
            base.Start();
        }
        
        public override void UpdatePathfindingGraph(Bounds bounds, bool destroying)
        {
            var update = new GraphUpdateObject(triggerCollider.bounds);
            
            if (!destroying)
            {
                update.setPathBait = true;
                /*update.pathBaitAdd = true;
                update.pathBaitEntityClasses = classesInt;
                update.pathBaitStrength = (uint) strength;*/
                
                update.pathBaitUpdateMonsters = true;
                update.pathBaitUpdateMonstersValue = true;
                
            }
            else
            {
                update.setPathBait = true;
                /*update.pathBaitAdd = false;
                update.pathBaitEntityClasses = classesInt;*/
                
                update.pathBaitUpdateMonsters = true;
                update.pathBaitUpdateMonstersValue = false;
            }

            AstarPath.active.UpdateGraphs(update, Single.MinValue);
        }
    }
}