using System;
using System.Collections;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Util;
using DarkTonic.MasterAudio;
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Traps
{
    public class WallSpikesTrap : StationaryTrap
    {
        [SoundGroup] [FoldoutGroup("Sounds")] [Tooltip("TODO")] public string spikedSound;
        [SoundGroup] [FoldoutGroup("Sounds")] [Tooltip("TODO")] public string dealDamageSound;
        [SoundGroup] [FoldoutGroup("Sounds")] [Tooltip("TODO")] public string onVelocityDamageSound;

        [JsonProperty][FoldoutGroup("Trap")][Tooltip("Minimum damage this trap deals to entities that touched this trap.")]
        public int minDamageDealt = 1;
        [JsonProperty][FoldoutGroup("Trap")][Tooltip("How often can this trap give damage. This number is shared for all entities that touch this trap.")]
        public float damageDealInterval = 2f;
        [JsonProperty][FoldoutGroup("Trap")][Tooltip("How often can this trap hold (spike) new enemies.  This number is shared for all entities that touch this trap.")]
        public float holdEnemyInterval = 2f;

        public float bleedDuration = 10f;

        public float bleedInterval = 1;
        public int bleedDamage = 10;

        [JsonProperty][FoldoutGroup("Trap")][Tooltip("Base chance to hold (spike) an enemy to this trap.")]
        public int baseChanceToHoldEnemy = 25;
        [JsonProperty][FoldoutGroup("Trap")][Tooltip("Current number of enemies held (spiked) to this trap.")]
        public int holdingEnemies = 0;
        [JsonProperty][FoldoutGroup("Trap")][Tooltip("Max number of enemies that can be held (spiked) to this trap.")]
        public int maxHoldingEnemies = 5;
        [JsonProperty][FoldoutGroup("Trap")][Tooltip("How much the chance to hold (spike) an enemy decreases by number of enemies that are already spiked.")]
        public int holdChanceDecreasePerEnemy = 15;
        [JsonProperty][FoldoutGroup("Trap")][Tooltip("How much the chance to hold (spike) and enemy increases with per 1 velocity point in the collision between entity and this trap.")]
        public int holdChanceIncreasePerVelocityPoint = 65;
        [JsonProperty][FoldoutGroup("Trap")][Tooltip("How much the chance to hold (spike) an enemy decreases by number of enemies that are already spiked. This value is used collision velocity > 'minVelocityToBeSpiked'.")]
        public int holdChanceDecreasePerEnemyFastVelocity = 15;
        [JsonProperty][FoldoutGroup("Trap")][Tooltip("Maximum collision velocity when hold chance and damage is still increased. If velocity is higher than this, it is capped at 10.")]
        public int holdChanceMaxVelocityToBoostChance = 10;

        public float holdDurationSeconds = 10f;

        [JsonProperty][FoldoutGroup("Trap")][Tooltip("Minimal collision velocity with entity and this object to calculate chance to be spiked (held) to this trap")]
        public float minVelocityToBeSpiked = 2;

        [JsonProperty][FoldoutGroup("Trap")][Tooltip("When enemy hits this trap with velocity, the received damage = velocity * this value.")]
        public float velocityToDamageMultiplier = 3f;

        private float nextHoldEnemy;
        private float nextDealDamage;

        public override void Start()
        {
            base.Start();

            RunDelayedStart();
        }

        protected override void DelayedStart()
        {
            InitializeParentEntity();
        }

        public override void OnNotifiedCollisionEnter2D(NotifyParentAboutCollisions notifier, Collision2D collision)
        {
            base.OnCollisionEnter2D(collision);

            var entity = collision.collider.gameObject.GetCharacterIncludeParent();
            if (entity != null)
            {
                if (holdingEnemies >= maxHoldingEnemies)
                {
                    // too many enemies spiked on the trap. The trap is no more doing anything.
                    return;
                }

                var angle = Utils.GetCollisionAngle(collision);

                if (angle < 95)
                {
                    //TODO stop?
                }

                var collisionVelocity = (int) collision.relativeVelocity.magnitude;
                bool isHighVelocity = collisionVelocity >= minVelocityToBeSpiked;

                int spikeRootChance;
                if (!isHighVelocity)
                {
                    spikeRootChance = baseChanceToHoldEnemy - (holdingEnemies * holdChanceDecreasePerEnemy);

                    if (!CanSpikeAtLowVelocity(entity)) spikeRootChance = 0;
                }
                else
                {
                    spikeRootChance = baseChanceToHoldEnemy + (holdChanceIncreasePerVelocityPoint * Math.Min(holdChanceMaxVelocityToBoostChance, collisionVelocity)) - (holdingEnemies * holdChanceDecreasePerEnemyFastVelocity);
                }

                Debug.Log("X velocity on impact " + entity.rb.velocity + ", chance " + spikeRootChance);

                spikeRootChance = Mathf.Clamp(spikeRootChance, 0, 100);

                if (nextHoldEnemy < Time.time && Utils.ChanceCheck(spikeRootChance))
                {
                    nextHoldEnemy = Time.time + holdEnemyInterval;
                    holdingEnemies++;
                    entity.SetRooted(true, this, Time.time + holdDurationSeconds);
                    entity.SetBleeding(true, bleedDuration, bleedDamage, bleedInterval);
                    entity.Message("Spiked!");

                    PlaySound(spikedSound);
                }
            }
        }

        public override void OnTriggerEnter2D(Collider2D collider)
        {
            base.OnTriggerEnter2D(collider);

            var entity = collider.gameObject.GetCharacter();
            if (entity != null && !entity.IsFriendly(this))
            {
                if (holdingEnemies >= maxHoldingEnemies)
                {
                    // too many enemies spiked on the trap. The trap is no more doing anything.
                    return;
                }

                var collisionVelocity = (int) entity.rb.velocity.magnitude;
                bool isHighVelocity = collisionVelocity >= minVelocityToBeSpiked;

                int spikeRootChance;
                if (!isHighVelocity)
                {
                    if (nextDealDamage < Time.time)
                    {
                        nextDealDamage = Time.time + damageDealInterval;

                        int finalDamage = minDamageDealt;

                        Utils.CalculateFinalDamage(ref finalDamage, false, attackType, entity, this);

                        entity.ReceiveDamage(finalDamage, this, false, entity.GetPosition(), attackType);

                        PlaySound(dealDamageSound);
                    }

                    spikeRootChance = baseChanceToHoldEnemy - (holdingEnemies * holdChanceDecreasePerEnemy);

                    if (!CanSpikeAtLowVelocity(entity)) spikeRootChance = 0;
                }
                else
                {
                    spikeRootChance = baseChanceToHoldEnemy + (holdChanceIncreasePerVelocityPoint * Math.Min(holdChanceMaxVelocityToBoostChance, collisionVelocity)) - (holdingEnemies * holdChanceDecreasePerEnemyFastVelocity);
                }

                spikeRootChance = Mathf.Clamp(spikeRootChance, 0, 100);

                /*if (nextHoldEnemy < Time.time && Utils.ChanceCheck(spikeRootChance))
                {
                    nextHoldEnemy = Time.time + holdEnemyInterval;
                    holdingEnemies++;
                    entity.SetRooted(true, this, Time.time + holdDurationSeconds);
                    entity.SetBleeding(true, bleedDuration, bleedDamage, bleedInterval);
                    entity.Message("Spiked!");

                    PlaySound(spikedSound);
                }*/
            }
        }
    
        public void RemoveSpikedEnemy(Character character)
        {
            this.holdingEnemies--;
        }

        private bool CanSpikeAtLowVelocity(Entity e)
        {
            // only zombies are dumb to be spiked when moving at slow speed
            return e is Zombie;
        }

        public override void OnTriggerExit2D(Collider2D collision)
        {
            base.OnTriggerExit2D(collision);
        }

        public override string GetEntityUiTitle()
        {
            return $"Wall Spikes";
        }

        public override string GetUiBriefDescription()
        {
            return "Increases damage received by physically smashing enemies into this wall. Also applies low damage to nearby passing monsters.";
        }

        public override bool CollisionDamageHasReuse()
        {
            return false;
        }

        public override int GetCollisionDamage(float velocity)
        {
            //TODO not applied because collider is trigger

            float damage = velocityToDamageMultiplier * velocity;
            float effectivity = 1 - holdingEnemies / (float)maxHoldingEnemies;

            /*Debug.Log("collision wall spike damage");

            Debug.Log("effectivity: " + effectivity);*/

            return (int) (damage * effectivity);
        }

        protected bool parentInitialized = false;

        private void InitializeParentEntity()
        {
            if (this.parentEntity == null)
            {
                var heading = -Utils.GetHeading(transform.parent);
                var headingInt = TilemapUtils.Cast(heading);

                GridInformation gridInformation = Gamesystem.Instance.GridInformation;
                var tilemap = Gamesystem.Instance.StructuresTilemap;
                var posInt = GetTilePosition(tilemap) + headingInt;

                TilemapUtils.DebugTile(posInt, Color.blue);

                var objectAtTile = TilemapUtils.GetStructureGameobjectAtTile(gridInformation, posInt);
                if (objectAtTile != null)
                {
                    this.parentEntity = objectAtTile;

                    var objectAtTileStructure = objectAtTile.GetStructure();
                    if (objectAtTileStructure != null)
                    {
                        objectAtTileStructure.AddChildObject(this);
                    }
                }

                /*GridInformation gridInformation = Gamesystem.Instance.GridInformation;
                var tilemap = Gamesystem.Instance.StructuresTilemap;
                var posInt = GetTilePosition(tilemap);

                var objectAtTile = TilemapUtils.GetStructureGameobjectAtTile(gridInformation, posInt);
                if (objectAtTile != null)
                {
                    this.parentEntity = objectAtTile;

                    var objectAtTileStructure = objectAtTile.GetStructure();
                    if (objectAtTileStructure != null)
                    {
                        objectAtTileStructure.AddChildObject(this);
                    }
                }*/
            }

            parentInitialized = true;
        }

        public override void DeleteMe()
        {
            base.DeleteMe();

            if (this.parentEntity != null)
            {
                if (this.parentEntity.GetEntity() is Structure s)
                {
                    s.RemoveChildObject(this);
                }    
            }
        }

        public override string GetVelocityDamageSound()
        {
            return onVelocityDamageSound;
        }

        public override bool AllowTriggerOnTiles()
        {
            return true;
        }

        public override void UpdatePathfindingGraph(Bounds bounds, bool destroying)
        {
            /*var update = new GraphUpdateObject(bounds);

            if (!destroying)
            {
                update.modifyTag = true;
                update.setTag = 5;
            }
            else
            {
                update.modifyTag = true;
                update.setTag = 0;
            }

            AstarPath.active.UpdateGraphs(update, Single.MinValue);*/
        }

        /*public override void OnCollisionEnter2D(Collision2D collision)
        {
            base.OnCollisionEnter2D(collision);
        }

        public override void OnCollisionExit2D(Collision2D collision)
        {
            base.OnCollisionExit2D(collision);
        }*/
    }
}
