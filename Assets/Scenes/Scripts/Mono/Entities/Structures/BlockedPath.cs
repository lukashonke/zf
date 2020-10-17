using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Newtonsoft.Json;
using Pathfinding;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets.Scenes.Scripts.Mono.Entities.Structures
{
    [JsonObject(MemberSerialization.OptIn)]
    public class BlockedPath : Structure
    {
        public int corpsesCountBeforeUnwalkable = 7;
        public int minCorpsesToShowUp = 2;

        public int corpsesCount = 0;
        public float slowDownPerCorpse = .05f;

        public List<Entity> affectedList;

        public override void Start()
        {
            base.Start();
        }

        public void SetCorpses(List<Character> corpses)
        {
            corpsesCount = corpses.Count;

            foreach (var character in corpses)
            {
                character.blockedPathLinkedWithEntityId = this.GetSavedEntityId();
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

        public override void OnTriggerEnter2D(Collider2D collider)
        {
            base.OnTriggerEnter2D(collider);

            var collisionEntity = collider.gameObject.GetCharacter();
            if (collisionEntity != null && collisionEntity.isAlive)
            {
                var multiplier = slowDownPerCorpse * corpsesCount;

                if (!collisionEntity.movementSpeedMultipliers.ContainsKey(GetSavedEntityId()))
                {
                    collisionEntity.movementSpeedMultipliers.Add(GetSavedEntityId(), multiplier);
                    collisionEntity.currentMovementSpeedMultiplier = Math.Max(0.1f, collisionEntity.currentMovementSpeedMultiplier - multiplier); // apply new multiplier
                }
                else
                {
                    var existing = collisionEntity.movementSpeedMultipliers[GetSavedEntityId()];
                    collisionEntity.currentMovementSpeedMultiplier = Math.Min(1f, collisionEntity.currentMovementSpeedMultiplier + existing); // remove existing multiplier

                    collisionEntity.movementSpeedMultipliers[GetSavedEntityId()] = multiplier;
                    collisionEntity.currentMovementSpeedMultiplier = Math.Max(0.1f, collisionEntity.currentMovementSpeedMultiplier - multiplier); // apply new multiplier
                }

                collisionEntity.RecalculateMovementSpeed();

                AddAffectd(collisionEntity);
                StartCheckAffectedValidityCoroutine();
            }
        }

        public override bool IsStillAffectedByThis(Entity entity)
        {
            if (!entity.isAlive) return false;

            // TODO check if still within bounds or collider intersects
            return true;
        }

        public override void OnTriggerExit2D(Collider2D collision)
        {
            base.OnTriggerExit2D(collision);

            var collisionEntity = collision.gameObject.GetCharacter();
            if (collisionEntity != null && collisionEntity.isAlive)
            {
                if (collisionEntity.movementSpeedMultipliers.TryGetValue(GetSavedEntityId(), out var multiplier))
                {
                    collisionEntity.movementSpeedMultipliers.Remove(GetSavedEntityId());
                    collisionEntity.currentMovementSpeedMultiplier = Math.Min(1f, collisionEntity.currentMovementSpeedMultiplier + multiplier);
                }

                collisionEntity.RecalculateMovementSpeed();

                RemoveAffected(collisionEntity);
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
