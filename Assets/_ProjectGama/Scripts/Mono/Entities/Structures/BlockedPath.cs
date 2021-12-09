using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Scriptable;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using Pathfinding;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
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
        public int minCorpsesToShowUp = 2;

        [JsonProperty][FoldoutGroup("Blocked Path")]
        public int corpsesCount = 0;
        [JsonProperty][FoldoutGroup("Blocked Path")]
        public float slowDownPerCorpse = .05f;

        [FoldoutGroup("Blocked Path")]
        public List<Entity> affectedList;

        public override void Awake()
        {
            base.Awake();

            cellPos = Gamesystem.Instance.StructuresTilemap.WorldToCell(this.transform.position);
            tileCenterPos = Gamesystem.Instance.StructuresTilemap.CellToWorld(cellPos);

            Gamesystem.Instance.CreatePathBlock(this);
        }

        public override void Start()
        {
            base.Start();
        }

        public HashSet<Character> corpses = new HashSet<Character>();

        public Vector3Int cellPos;
        public Vector3 tileCenterPos;

        public void RegisterCharacterInPathblock(Character character, out bool canBeDeleted)
        {
            corpses.Add(character);

            character.linkedPathBlockId = this.GetEntityId();

            UpdateBlockedPath(out canBeDeleted);

            if (canBeDeleted)
            {

            }
        }

        public void UnregisterCharacterInPathblock(Character character, out bool canBeDeleted)
        {
            corpses.Remove(character);

            character.linkedPathBlockId = 0;

            UpdateBlockedPath(out canBeDeleted);
        }

        private Collider2D[] blockedPathBuffer = new Collider2D[2048];

        public void UpdateBlockedPath(out bool canBeDeleted)
        {
            int objectsAtTileCount = Utils.GetObjectsAtSquare(tileCenterPos, blockedPathBuffer, 1f, 1f);

            var newDeadBodies = CountDeadBodies(objectsAtTileCount);

            if (newDeadBodies.Any())
            {
                bool removeAny = false;
                foreach (Character corpse in corpses)
                {
                    if (!newDeadBodies.Contains(corpse))
                    {
                        corpse.linkedPathBlockId = 0;
                        removeAny = true;
                    }
                }

                if (removeAny) corpses = corpses.Where(c => c.linkedPathBlockId == GetEntityId()).ToHashSet();

                foreach (var newDeadBody in newDeadBodies)
                {
                    if (!corpses.Contains(newDeadBody))
                    {
                        newDeadBody.linkedPathBlockId = GetEntityId();
                        corpses.Add(newDeadBody);
                    }
                }


                canBeDeleted = corpsesCount == 0;
            }
            else
            {
                corpses.Clear();
                canBeDeleted = true;
            }

            corpsesCount = corpses.Count;

            UpdateVisual();
        }

        /// <summary>
        /// set list of corpses associated with this BlockedPath entity
        /// </summary>
        public void UpdateVisual()
        {
            var sr = this.GetComponent<SpriteRenderer>();
            UpdatePathfindingGraph(GetPathfindingBounds(), false);

            if (corpsesCount < minCorpsesToShowUp)
            {
                sr.enabled = false;
            }
            else
            {
                sr.enabled = true;
                if (corpsesCount < PathfindingSettings.corpsesCountBeforeUnwalkableStatic)
                {
                    sr.color = new Color(1, 0.2117f, 0.2392f, corpsesCount / (float)PathfindingSettings.corpsesCountBeforeUnwalkableStatic);
                }
                else
                {
                    sr.color = new Color(1, 0.2117f, 0.2392f, corpsesCount / (float)PathfindingSettings.corpsesCountBeforeUnwalkableStatic);
                }
            }
        }

        public override void DeleteMe()
        {
            foreach (Character character in corpses)
            {
                if (character != null)
                {
                    character.linkedPathBlockId = 0;
                }
            }

            Gamesystem.Instance.RemovePathBlock(this);

            base.DeleteMe();
        }

        /// <summary>
        /// counts dead bodies from a list of colliders
        /// </summary>
        /// <param name="objects">list of objects to count dead bodies from</param>
        /// <returns></returns>
        private HashSet<Character> CountDeadBodies(int objectsCount)
        {
            HashSet<Character> dead = new HashSet<Character>();

            for (int i = 0; i < objectsCount; i++)
            {
                var o = blockedPathBuffer[i];
                var entity = o.gameObject.GetEntity();

                if (entity != null && entity is Character character)
                {
                    if (!character.isAlive && (character.carriedBy == null && character.drawnById == null)/* && (character.linkedPathBlockId == 0 || character.linkedPathBlockId == GetEntityId())*/)
                    {
                        var charCellPos = Gamesystem.Instance.StructuresTilemap.WorldToCell(character.GetPosition());

                        if (charCellPos == cellPos)
                        {
                            dead.Add(character);
                        }
                    }
                }
            }

            return dead;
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
                SlowDownEntityWithVelocity(collisionChar);

                AddAffected(collisionChar);
                StartCheckAffectedValidityCoroutine();
            }
        }

        public float velocitySlowdownPerCorpse = 0.05f;
        public int minCorpsesForVelocitySlowdown = 1;

        public void SlowDownEntityWithVelocity(Character character)
        {
            if (corpsesCount > minCorpsesForVelocitySlowdown)
            {
                var slowdownMul = Math.Min((corpsesCount-minCorpsesForVelocitySlowdown) * velocitySlowdownPerCorpse, 0.5f);

                if (character.hasRb)
                {
                    if (character.rb.velocity.sqrMagnitude > 0.05f)
                    {
                        StartCoroutine(SlowDown(character, 1 - slowdownMul, 5));
                    }
                }
            }
        }

        private WaitForFixedUpdate waitForFixedUpdate;

        private IEnumerator SlowDown(Character character, float slowDown, int frames)
        {
            for (int i = 0; i < frames; i++)
            {
                if (character == null || character.rb == null || character.rb.velocity.sqrMagnitude < 0.05f)
                {
                    break;
                }
                
                character.rb.velocity = character.rb.velocity * slowDown;

                yield return waitForFixedUpdate;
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
            Utils.UpdatePathfindingGraph(bounds, (node) =>
            {
                if (corpsesCount >= PathfindingSettings.corpsesCountBeforeUnwalkableStatic && !destroying)
                {
                    if (node.Tag == 0)
                    {
                        node.Tag = 3;
                    }
                }
                else
                {
                    if (node.Tag == 3)
                    {
                        node.Tag = 0;
                    }
                }

                node.corpseCount = destroying ? 0 : (uint) corpsesCount;
            });
            
            /*var update = new GraphUpdateObject(bounds);
            
            if (corpsesCount >= PathfindingSettings.corpsesCountBeforeUnwalkableStatic && !destroying)
            {
                update.modifyTag = true;
                update.setTag = 3;

                update.modifyTagOnlyIfItHasTag = true;
                update.modifyTagOnlyIfItHasTagValue = 0;
            }
            else
            {
                update.modifyTag = true;
                update.setTag = 0;
                
                update.modifyTagOnlyIfItHasTag = true;
                update.modifyTagOnlyIfItHasTagValue = 3;
            }

            update.setCorpseCount = true;
            update.corpseCount = destroying ? 0 : (uint) corpsesCount;

            AstarPath.active.UpdateGraphs(update, Single.MinValue);*/
        }

        public float blockChancePerDeadBody = 2f;
        public int blockChanceDeadBodyDecrease = 2;

        public int GetBlockProjectileChance()
        {
            return (int) Math.Round((corpsesCount - blockChanceDeadBodyDecrease) * blockChancePerDeadBody * blockChancePerDeadBody);
        }

        public override bool AllowTriggerOnTiles()
        {
            return true;
        }

        public override bool ActsAsGroundWhenBuilding()
        {
            return true;
        }

        public override bool IsPlayersStructure()
        {
            return false;
        }

        public override bool RegisterStructureToTile(Vector3 position)
        {
            return false;
        }
    }
}
