using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Newtonsoft.Json;
using Pathfinding;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Structures
{
    //TODO continous checks if this pathblock is still relevant

    /// <summary>
    /// special helper object that is created automatically on places with many corpses. 
    /// Used to apply pathfinding penalty on this place and block or slow down movement. 
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public class BlockedPath : Structure
    {
        [JsonProperty][FoldoutGroup("Blocked Path")]
        public int corpsesCountBeforeUnwalkable = 7;
        [JsonProperty][FoldoutGroup("Blocked Path")]
        public int minCorpsesToShowUp = 2;

        [JsonProperty][FoldoutGroup("Blocked Path")]
        public int corpsesCount = 0;
        [JsonProperty][FoldoutGroup("Blocked Path")]
        public float slowDownPerCorpse = .05f;

        [FoldoutGroup("Blocked Path")]
        public List<Entity> affectedList;

        public override void Start()
        {
            base.Start();
        }

        public List<Character> corpses = new List<Character>();

        /// <summary>
        /// set list of corpses associated with this BlockedPath entity
        /// </summary>
        public void SetCorpses(List<Character> corpses)
        {
            corpsesCount = corpses.Count;

            foreach (var character in corpses)
            {
                character.blockedPathLinkedWithEntityId = this.GetEntityId();
            }

            var sr = this.GetComponent<SpriteRenderer>();
            UpdatePathfindingGraph(GetPathfindingBounds(), false);

            if (corpsesCount < minCorpsesToShowUp)
            {
                sr.enabled = false;
            }
            else
            {
                sr.enabled = true;
                if (corpsesCount < corpsesCountBeforeUnwalkable)
                {
                    sr.color = new Color(1, 1, 1, corpsesCount / (float)corpsesCountBeforeUnwalkable);
                }
                else
                {
                    sr.color = new Color(1, 0, 0, corpsesCount / (float)corpsesCountBeforeUnwalkable);
                }
            }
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

        /// <summary>
        /// applies slowdown to all entities passing through this object
        /// </summary>
        public override void ApplyAffectedBonuses(Entity entity, bool affected)
        {
            var collisionChar = (Character)entity;

            if (affected)
            {
                var multiplier = slowDownPerCorpse * corpsesCount;

                if (!collisionChar.movementSpeedMultipliers.ContainsKey(GetEntityId()))
                {
                    collisionChar.movementSpeedMultipliers.Add(GetEntityId(), multiplier);
                    collisionChar.currentMovementSpeedMultiplier = Math.Max(0.1f, collisionChar.currentMovementSpeedMultiplier - multiplier); // apply new multiplier
                }
                else
                {
                    var existing = collisionChar.movementSpeedMultipliers[GetEntityId()];
                    collisionChar.currentMovementSpeedMultiplier = Math.Min(1f, collisionChar.currentMovementSpeedMultiplier + existing); // remove existing multiplier

                    collisionChar.movementSpeedMultipliers[GetEntityId()] = multiplier;
                    collisionChar.currentMovementSpeedMultiplier = Math.Max(0.1f, collisionChar.currentMovementSpeedMultiplier - multiplier); // apply new multiplier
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

        public override void OnTriggerEnter2D(Collider2D collider)
        {
            base.OnTriggerEnter2D(collider);

            var collisionChar = collider.gameObject.GetCharacter();
            if (collisionChar != null && collisionChar.isAlive)
            {
                ApplyAffectedBonuses(collisionChar, true);

                AddAffected(collisionChar);
                StartCheckAffectedValidityCoroutine();
            }
        }

        public override bool IsStillAffectedByThis(Entity entity)
        {
            if (!entity.isAlive) return false;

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

        public override void OnTriggerExit2D(Collider2D collision)
        {
            base.OnTriggerExit2D(collision);

            var collisionChar = collision.gameObject.GetCharacter();
            if (collisionChar != null && collisionChar.isAlive)
            {
                ApplyAffectedBonuses(collisionChar, false);

                RemoveAffected(collisionChar);
            }
        }

        public override void UpdatePathfindingGraph(Bounds bounds, bool destroying)
        {
            var update = new GraphUpdateObject(bounds);

            if (corpsesCount >= corpsesCountBeforeUnwalkable && !destroying)
            {
                update.modifyTag = true;
                update.setTag = 3;
            }
            else
            {
                update.modifyTag = true;
                update.setTag = 0;
            }

            update.setCorpseCount = true;
            update.corpseCount = (uint) corpsesCount;

            AstarPath.active.UpdateGraphs(update, Single.MinValue);
        }
    }
}
