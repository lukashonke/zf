using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Newtonsoft.Json;
using Pathfinding;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Traps
{
    public class MudTrap : StationaryTrap
    {
        [JsonProperty][FoldoutGroup("Trap")][Tooltip("How much are entities slowed down when walking over this trap. 0.25 represents slow down by 25%.")]
        public float slowDownMul = 0.25f;

        [FoldoutGroup("Trap")][Tooltip("List of entities affected by this trap.")]
        public List<Entity> affectedList = new List<Entity>();

        public override void Start()
        {
            base.Start();

            UpdatePathfindingGraph(GetPathfindingBounds(), false);
        }

        public override string GetEntityUiTitle()
        {
            return $"Mud Trap";
        }

        public override string GetUiBriefDescription()
        {
            return "Slows down passing enemies.";
        }

        public override List<Entity> GetAffectedList()
        {
            return affectedList;
        }

        public override void AddAffected(Entity entity)
        {
            if(affectedList == null) affectedList = new List<Entity>();

            affectedList.Add(entity);
        }

        public override void RemoveAffected(Entity entity)
        {
            if (affectedList == null) return;

            affectedList.Remove(entity);
        }

        public override void ApplyAffectedBonuses(Entity entity, bool affected)
        {
            var collisionChar = (Character)entity;

            if (affected)
            {
                if (!collisionChar.movementSpeedMultipliers.ContainsKey(GetEntityId()))
                {
                    collisionChar.movementSpeedMultipliers.Add(GetEntityId(), slowDownMul);
                    collisionChar.currentMovementSpeedMultiplier = Math.Max(0.1f, collisionChar.currentMovementSpeedMultiplier - slowDownMul); // apply new multiplier
                }
                else
                {
                    var existing = collisionChar.movementSpeedMultipliers[GetEntityId()];
                    collisionChar.currentMovementSpeedMultiplier = Math.Min(1f, collisionChar.currentMovementSpeedMultiplier + existing); // remove existing multiplier

                    collisionChar.movementSpeedMultipliers[GetEntityId()] = slowDownMul;
                    collisionChar.currentMovementSpeedMultiplier = Math.Max(0.1f, collisionChar.currentMovementSpeedMultiplier - slowDownMul); // apply new multiplier
                }

                collisionChar.RecalculateMovementSpeed();
            }
            else
            {
                if (collisionChar.movementSpeedMultipliers.TryGetValue(GetEntityId(), out var multiplier))
                {
                    collisionChar.movementSpeedMultipliers.Remove(GetEntityId());
                    collisionChar.currentMovementSpeedMultiplier = Math.Min(1f, collisionChar.currentMovementSpeedMultiplier + multiplier);
                }

                collisionChar.RecalculateMovementSpeed();
            }
        }

        public override bool IsStillAffectedByThis(Entity entity)
        {
            if(!entity.isAlive)
            {
                return false;
            }

            bool isInside = false;

            if (this.triggerCollider.bounds.Contains(entity.GetPosition()))
            {
                isInside = true;
            }
            else if (this.triggerCollider.IsTouching(entity.GetPhysicsCollider()))
            {
                isInside = true;
            }

            if (isInside)
            {
                return true;
            }

            return false;
        }

        public override void OnTriggerEnter2D(Collider2D collider)
        {
            base.OnTriggerEnter2D(collider);

            var collisionChar = collider.gameObject.GetCharacter();
            if (collisionChar != null && collisionChar.isAlive)
            {
                ApplyAffectedBonuses(collisionChar, true);

                affectedList.Add(collisionChar);
                StartCheckAffectedValidityCoroutine();
            }
        }

        public override void OnTriggerExit2D(Collider2D collision)
        {
            base.OnTriggerExit2D(collision);

            var collisionChar = collision.gameObject.GetCharacter();
            if (collisionChar != null && collisionChar.isAlive)
            {
                ApplyAffectedBonuses(collisionChar, false);

                affectedList.Remove(collisionChar);
            }
        }

        /*public override void UpdatePathfindingGraph(Bounds bounds, bool destroying)
        {
            //TODO problem - blockedpath zrusi tagy kdyz zmizi
            var update = new GraphUpdateObject(bounds);

            if (!destroying)
            {
                update.modifyTag = true;
                update.setTag = 4;
            }
            else
            {
                update.modifyTag = true;
                update.setTag = 0;
            }

            AstarPath.active.UpdateGraphs(update, Single.MinValue);
        }*/

        public override bool AllowTriggerOnTiles()
        {
            return true;
        }

        public override StructureMaterial GetMaterial()
        {
            return StructureMaterial.Mud;
        }
    }
}
