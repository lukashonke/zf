using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Util;
using Pathfinding;
using UnityEditor;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Zombies
{
    /// <summary>
    /// if touching some enemy Structure constantly (eg. leaning on walls), after some time, start destroying it
    /// </summary>
    public class DestroyStructuresOnPath : AiModule
    {
        private float nextCheckNearby = 0;
        private float nextCheckNearbyInterval = 2f;
        
        private const float nextCheckNearbyIntervalAdd = 1f;

        private const int aggroGenerated = 4;

        public DestroyStructuresOnPath(float updateInterval) : base(updateInterval)
        {
        }

        public override void OnStart(Character character)
        {
            if (character is Zombie z)
            {
                z.nearbyStructures = new List<Structure>();
            }
        }

        public override bool CanUpdate(Character character)
        {
            if (character.pushedByTrapTime > 0)
            {
                if (Time.time - character.pushedByTrapTime < 3f)
                {
                    return false;
                }
            }

            return true;
        }

        Collider2D[] buffer = new Collider2D[2048];

        private void GetNearestStructures(Zombie zombie)
        {
            zombie.nearbyStructures.Clear();
            var nearbyCount = Utils.GetObjectsAtPosition(zombie.GetPosition(), buffer, 2f);

            for (int i = 0; i < nearbyCount; i++)
            {
                var collider = buffer[i];
                var structure = collider.gameObject.GetStructure();
                if (structure != null)
                {
                    if (!structure.IsFriendly(zombie) && Utils.CanBeAttackedByZombie(structure, zombie))
                    {
                        zombie.nearbyStructures.Add(structure);
                    }
                }
            }
        }

        public override void OnUpdate(Character character)
        {
            var zombie = (Zombie) character;
            
            if (zombie.GetCurrentPath() == null)
            {
                return;
            }

            if (zombie.hasRvoController)
            {
                //zombie.rvoController.rvoAgent.FlowFollowingStrength
            }

            var zombiePos = zombie.GetPosition();

            //var interpolator = zombie.GetCurrentPathInterpolator();

            //interpolator.MoveToClosestPoint(zombie.GetPosition());

            if (Time.time > nextCheckNearby)
            {
                nextCheckNearby = Time.time + (nextCheckNearbyInterval + Random.Range(-nextCheckNearbyIntervalAdd, nextCheckNearbyIntervalAdd));

                GetNearestStructures(zombie);
            }

            if (zombie.nearbyStructures.Any())
            {
                Entity attackTarget = null;

                zombie.nearbyStructures.RemoveAll(s => s == null || !s.isAlive);

                foreach (Structure structure in zombie.nearbyStructures.OrderBy(s => Utils.Dist2(s.GetPosition(), zombiePos)))
                {
                    var nearest = (GridNode) AstarPath.active.GetNearest(structure.GetPosition()).node;

                    Debug.DrawLine(zombiePos, (Vector3) nearest.position, Color.gray, .5f);

                    if (nearest.claimed.ContainsKey(zombie.entityId))
                    {
                        attackTarget = structure;
                        break;
                    }
                }

                // check one more time if still touching the same structure
                if (attackTarget != null)
                {
                    //ShapesDrawer.Draw(() => Shapes.Draw.Line(zombie.GetPosition(), attackTarget.GetPosition(), Color.green, Color.yellow), 10f, zombie.gameObject, false);
                    
                    Debug.Log("triggered destroy on path");
                    
                    Debug.DrawLine(zombie.GetPosition(), attackTarget.GetPosition(), Color.blue, 1f);
                    zombie.AddAggression(attackTarget, aggroGenerated, aggroGenerated, aggroGenerated);
                }
            }
        }
    }
}
