using System;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Traps
{
    public class WallSpikesTrap : StationaryTrap
    {
        [JsonProperty][FoldoutGroup("Trap")]
        public int minDamageDealt = 1;
        [JsonProperty][FoldoutGroup("Trap")]
        public float damageDealInterval = 2f;
        [JsonProperty][FoldoutGroup("Trap")]
        public float holdEnemyInterval = 2f;

        [JsonProperty][FoldoutGroup("Trap")]
        public int baseChanceToHoldEnemy = 25;
        [JsonProperty][FoldoutGroup("Trap")]
        public int holdingEnemies = 0;
        [JsonProperty][FoldoutGroup("Trap")]
        public int maxHoldingEnemies = 5;
        [JsonProperty][FoldoutGroup("Trap")]
        public int holdChanceDecreasePerEnemy = 15;
        [JsonProperty][FoldoutGroup("Trap")]
        public int holdChanceIncreasePerVelocityPoint = 65;
        [JsonProperty][FoldoutGroup("Trap")]
        public int holdChanceDecreasePerEnemyFastVelocity = 15;
        [JsonProperty][FoldoutGroup("Trap")]
        public int holdChanceMaxVelocityToBoostChance = 10;
        [JsonProperty][FoldoutGroup("Trap")]
        public float minVelocityToBeSpiked = 2;

        [JsonProperty][FoldoutGroup("Trap")]
        public float velocityToDamageMultiplier = 2f;

        private float nextHoldEnemy;
        private float nextDealDamage;

        public override void OnTriggerEnter2D(Collider2D collider)
        {
            base.OnTriggerEnter2D(collider);

            var entity = collider.gameObject.GetCharacter();
            if (entity != null)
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
                        entity.ReceiveDamage(minDamageDealt, this);
                    }

                    spikeRootChance = baseChanceToHoldEnemy - (holdingEnemies * holdChanceDecreasePerEnemy);

                    if (!CanSpikeAtLowVelocity(entity)) spikeRootChance = 0;
                }
                else
                {
                    spikeRootChance = baseChanceToHoldEnemy + (holdChanceIncreasePerVelocityPoint * Math.Min(holdChanceMaxVelocityToBoostChance, collisionVelocity)) - (holdingEnemies * holdChanceDecreasePerEnemyFastVelocity);
                }

                Debug.Log("velocity on impact " + entity.rb.velocity + ", chance " + spikeRootChance);

                spikeRootChance = Mathf.Clamp(spikeRootChance, 0, 100);

                if (nextHoldEnemy < Time.time && Utils.ChanceCheck(spikeRootChance))
                {
                    nextHoldEnemy = Time.time + holdEnemyInterval;
                    entity.SetRooted(true, this);
                    entity.Message("Spiked!");
                }
            }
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

        public override int GetCollisionDamage(float velocity)
        {
            //TODO not applied because collider is trigger

            float damage = velocityToDamageMultiplier * velocity;
            float effectivity = 1 - holdingEnemies / (float)maxHoldingEnemies;

            Debug.Log("effectivity: " + effectivity);

            return (int) (damage * effectivity);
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
