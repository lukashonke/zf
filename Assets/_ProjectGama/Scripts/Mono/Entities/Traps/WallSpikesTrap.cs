using System;
using System.Collections;
using _ProjectGama.Scripts.Common;
using _ProjectGama.Scripts.Data.Effects.ContinuousMonoEffects;
using Assets._ProjectGama.Scripts.Common.Attributes;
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

        [JsonProperty][FoldoutGroup("Trap")][Tooltip("How often can this trap give damage. This number is shared for all entities that touch this trap.")]
        public float damageDealInterval = 2f;

        [JsonProperty][FoldoutGroup("Trap")][Tooltip("Amount of damage given to nearby monsters.")]
        public int damageNearby = 30;

        [JsonProperty][FoldoutGroup("Trap")][Tooltip("When enemy hits this trap with velocity, the received damage = velocity * this value.")]
        public float velocityToDamageMultiplier = 3f;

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
        }

        [UpgradableReference]
        public GameObject bleedingEffectPrefab;
        
        /*private void StartBleeding(Character target)
        {
            if (target.GetEffects().activeContinuousEffectTypes.Contains(ContinuousEffectType.Bleeding)) return;

            var go = Instantiate(bleedingEffectPrefab, target.GetPosition(), Quaternion.identity, target.gameObject.transform);
            var bleedingDamage = go.GetComponent<BleedingDamageEffect>();

            bleedingDamage.Entity = target;
            bleedingDamage.DamagePerTime = this.bleedDamage;
            bleedingDamage.DamageDuration = this.bleedDuration;
            StartCoroutine(bleedingDamage.CreateEffect());
        }*/

        public override void OnTriggerEnter2D(Collider2D collider)
        {
            base.OnTriggerEnter2D(collider);
            
            //TODO deal base damage on any contact

            var entity = collider.gameObject.GetCharacter();
            if (entity != null && !entity.IsFriendly(this))
            {
                if (nextDealDamage < Time.time)
                {
                    nextDealDamage = Time.time + damageDealInterval;
                    int finalDamage = damageNearby;
                    Utils.CalculateFinalDamage(ref finalDamage, false, attackType, entity, this);
                    entity.ReceiveDamage(finalDamage, this, false, entity.GetPosition(), attackType);
                    PlaySound(dealDamageSound);
                }
            }
        }
    
        public override void OnTriggerExit2D(Collider2D collision)
        {
            base.OnTriggerExit2D(collision);
        }

        public override bool CollisionDamageHasReuse()
        {
            return false;
        }

        public override int GetCollisionDamage(Entity collidedWith, float velocity)
        {
            float damage = velocityToDamageMultiplier * velocity;
            return (int) damage;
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

                var objectAtTile = TilemapUtils.GetStructureGameobjectAtTile(gridInformation, posInt);
                if (objectAtTile != null)
                {
                    this.parentEntity = objectAtTile;
                    this.parentEntityEntity = objectAtTile.GetEntity();

                    var objectAtTileStructure = objectAtTile.GetStructure();
                    if (objectAtTileStructure != null)
                    {
                        objectAtTileStructure.AddChildObject(this);
                    }
                }
            }

            parentInitialized = true;
        }

        public bool Affects(Entity entity)
        {
            return this.triggerCollider.bounds.Contains(entity.GetPosition());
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

        }
        
        public override bool CanRandomRageMoveToThisEntity()
        {
            return false;
        }
    }
}
