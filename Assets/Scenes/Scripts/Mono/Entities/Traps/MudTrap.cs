using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Pathfinding;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono.Entities.Traps
{
    public class MudTrap : StationaryTrap
    {
        public float slowDownMul = 0.25f;

        public List<Entity> affectedList = new List<Entity>();

        public override void Start()
        {
            base.Start();

            UpdatePathfindingGraph(GetPathfindingBounds(), false);
        }

        public override List<Entity> GetAffectedList()
        {
            return affectedList;
        }

        public override void AddAffectd(Entity e)
        {
            if(affectedList == null) affectedList = new List<Entity>();

            affectedList.Add(e);
        }

        public override void RemoveAffected(Entity e)
        {
            if (affectedList == null) return;

            affectedList.Remove(e);
        }

        public override bool IsStillAffectedByThis(Entity entity)
        {
            if(!entity.isAlive)
            {
                return false;
            }

            return true;

            //collider.bounds.In
            //TODO finish
        }

        public override void OnTriggerEnter2D(Collider2D collider)
        {
            base.OnTriggerEnter2D(collider);

            var collisionChar = collider.gameObject.GetCharacter();
            if (collisionChar != null && collisionChar.isAlive)
            {
                if (!collisionChar.movementSpeedMultipliers.ContainsKey(GetSavedEntityId()))
                {
                    collisionChar.movementSpeedMultipliers.Add(GetSavedEntityId(), slowDownMul);
                    collisionChar.currentMovementSpeedMultiplier = Math.Max(0.1f, collisionChar.currentMovementSpeedMultiplier - slowDownMul); // apply new multiplier
                }
                else
                {
                    var existing = collisionChar.movementSpeedMultipliers[GetSavedEntityId()];
                    collisionChar.currentMovementSpeedMultiplier = Math.Min(1f, collisionChar.currentMovementSpeedMultiplier + existing); // remove existing multiplier

                    collisionChar.movementSpeedMultipliers[GetSavedEntityId()] = slowDownMul;
                    collisionChar.currentMovementSpeedMultiplier = Math.Max(0.1f, collisionChar.currentMovementSpeedMultiplier - slowDownMul); // apply new multiplier
                }

                collisionChar.currentMovementSpeedMultiplier = Math.Max(0.25f,
                    collisionChar.currentMovementSpeedMultiplier - slowDownMul);

                collisionChar.RecalculateMovementSpeed();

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
                if (collisionChar.movementSpeedMultipliers.TryGetValue(GetSavedEntityId(), out var multiplier))
                {
                    collisionChar.movementSpeedMultipliers.Remove(GetSavedEntityId());
                    collisionChar.currentMovementSpeedMultiplier = Math.Min(1f, collisionChar.currentMovementSpeedMultiplier + multiplier);
                }

                collisionChar.RecalculateMovementSpeed();

                affectedList.Remove(collisionChar);
            }
        }

        public override void UpdatePathfindingGraph(Bounds bounds, bool destroying)
        {
            var update = new GraphUpdateObject(bounds);

            if (!destroying)
            {
                update.modifyTag = true;
                update.setTag = 4; // TODO not reflected - raycast modifier messes it up
            }
            else
            {
                update.modifyTag = true;
                update.setTag = 0;
            }

            AstarPath.active.UpdateGraphs(update, Single.MinValue);
        }
    }
}
