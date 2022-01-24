using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Item;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using Pathfinding;
using UnityEngine;
using UnityEngine.TestTools;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Structures
{
    [JsonObject(MemberSerialization.OptIn)]
    public class Repulsor : Structure
    {
        public int strength = 25000;

        public List<MonsterClass> classes = new List<MonsterClass>();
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
            Utils.UpdatePathfindingGraph(GetPathfindingBounds(), (node) =>
            {
                if (!destroying)
                {
                    if(node.repulsorEntityClasses == null) node.repulsorEntityClasses = new ConcurrentDictionary<int, uint>();

                    foreach (int repulsorZombieClass in classesInt)
                    {
                        if (!node.repulsorEntityClasses.ContainsKey(repulsorZombieClass))
                        {
                            node.repulsorEntityClasses.TryAdd(repulsorZombieClass, (uint) strength);
                        }
                    }
                }
                else
                {
                    if (node.repulsorEntityClasses != null)
                    {
                        foreach (int repulsorZombieClass in classesInt)
                        {
                            node.repulsorEntityClasses.TryRemove(repulsorZombieClass, out _);
                        }
                    }
                }
            });
            
            /*var update = new GraphUpdateObject(GetPathfindingBounds());

            if (!destroying)
            {
                update.setRepulsor = true;
                update.repulsorAdd = true;
                update.repulsorEntityClasses = classesInt;
                update.repulsorStrength = (uint) strength;
            }
            else
            {
                update.setRepulsor = true;
                update.repulsorAdd = false;
                update.repulsorEntityClasses = classesInt;
            }

            AstarPath.active.UpdateGraphs(update, Single.MinValue);*/
        }

        public override void SaveReferences()
        {
            base.SaveReferences();
        }

        public override void RestoreReferences()
        {
            base.RestoreReferences();
        }
    }
}
