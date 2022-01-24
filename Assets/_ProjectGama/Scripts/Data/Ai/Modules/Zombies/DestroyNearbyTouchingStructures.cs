using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Util;
using UnityEditor;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Zombies
{
//    /// <summary>
//    /// if touching some enemy Structure constantly (eg. leaning on walls), after some time, start destroying it
//    /// </summary>
//    public class DestroyNearbyTouchingStructures : AiModule
//    {
//        private float nextCheckNearby = 0;
//        private float nextCheckNearbyInterval = 2f;
//
//        private Structure nearestTouchingStructure;
//
//        private float touchingTime = 0;
//        private float touchingToAttackTimeThreshold = 30f;
//
//        private const float lastDamageTimeMinAgeToRandomAttack = 10f;
//
//        private const int aggroGenerated = 20;
//
//        public DestroyNearbyTouchingStructures(float updateInterval) : base(updateInterval)
//        {
//        }
//
//        public override void OnStart(Character character)
//        {
//        }
//
//        Collider2D[] buffer = new Collider2D[2048];
//
//        private Structure GetNearestTouchingStructure(Zombie zombie)
//        {
//            float nearestStructureDist = float.MaxValue;
//            Structure nearestStructure = null;
//
//            var nearbyCount = Utils.GetObjectsAtPosition(zombie.GetPosition(), buffer, zombie.physicalSize - 0.33f);
//
//            for (int i = 0; i < nearbyCount; i++)
//            {
//                var collider = buffer[i];
//                var structure = collider.gameObject.GetStructure();
//                if (structure != null && !structure.IsFriendly(zombie) && zombie.attackTarget != structure && Utils.CanBeAttackedByZombie(structure, zombie))
//                {
//                    var dist = Utils.Dist2(structure.GetPosition(), zombie.GetPosition());
//
//                    if (dist < nearestStructureDist)
//                    {
//                        nearestStructureDist = dist;
//                        nearestStructure = structure;
//                    }
//                }
//            }
//
//            return nearestStructure;
//        }
//
//        public override void OnUpdate(Character character)
//        {
//            var zombie = (Zombie) character;
//
//            if (zombie.IsStunned() || zombie.isRooted)
//            {
//                touchingTime = 0;
//                return;
//            }
//
//            if ((Time.time - zombie.lastDamagedTime) < lastDamageTimeMinAgeToRandomAttack)
//            {
//                touchingTime = 0;
//                return;
//            }
//
//            /*if (!character.followingNoise && character.attackTarget == null && (zombie.scriptedWaveGroup == null))
//            {
//                return;
//            }*/
//
//
//            if (Time.time > nextCheckNearby)
//            {
//                nextCheckNearby = Time.time + nextCheckNearbyInterval;
//
//                var nearestStructure = GetNearestTouchingStructure(zombie);
//                if (nearestTouchingStructure != nearestStructure)
//                {
//                    nearestTouchingStructure = nearestStructure;
//                    touchingTime = 0;
//                }
//            }
//
//            if (nearestTouchingStructure != null)
//            {
//                Debug.DrawLine(zombie.GetPosition(), nearestTouchingStructure.GetPosition(), Color.blue, 0.5f);
//                touchingTime += character.GetAiModuleUpdateInterval(this);
//
//                if (touchingTime >= touchingToAttackTimeThreshold)
//                {
//                    var nearest = GetNearestTouchingStructure(zombie);
//
//                    // check one more time if still touching the same structure
//                    if (nearest == nearestTouchingStructure)
//                    {
//                        ShapesDrawer.Draw(() => Shapes.Draw.Line(zombie.GetPosition(), nearest.GetPosition(), Color.red, Color.blue), 10f, zombie.gameObject, false);
//                        
//                        zombie.AddAggression(nearestTouchingStructure, aggroGenerated, aggroGenerated, aggroGenerated);
//                        touchingTime = 0;
//                        nearestTouchingStructure = null;
//                    }
//                }
//            }
//        }
//
//        public override void OnAttack(Character character, Entity target, int damage)
//        {
//            Reset();
//        }
//
//        public override void OnKill(Character character, Entity target)
//        {
//            Reset();
//        }
//
//        private void Reset()
//        {
//            touchingTime = 0;
//            nearestTouchingStructure = null;
//        }
//    }
}
