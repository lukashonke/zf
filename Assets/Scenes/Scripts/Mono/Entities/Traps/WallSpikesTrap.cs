using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Util;
using Newtonsoft.Json;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono.Entities.Traps
{
    public class WallSpikesTrap : StationaryTrap
    {
        [JsonProperty] public int damageDealt = 2;
        [JsonProperty] public float damageDealInterval = 2f;
        [JsonProperty] public float holdEnemyInterval = 3f;

        [JsonProperty] public int baseChanceToHoldEnemy = 30;
        [JsonProperty] public int holdingEnemies = 0;
        [JsonProperty] public int holdChanceDecreasePerEnemy = 15;
        [JsonProperty] public int holdChanceIncreasePerFastVelocity = 65;
        [JsonProperty] public int holdChanceDecreasePerEnemyFastVelocity = 15;

        private float nextHoldEnemy;
        private float nextDealDamage;

        public override void OnTriggerEnter2D(Collider2D collider)
        {
            base.OnTriggerEnter2D(collider);

            var entity = collider.gameObject.GetCharacter();
            if (entity != null)
            {
                if (nextDealDamage < Time.time)
                {
                    nextDealDamage = Time.time + damageDealInterval;
                    entity.ReceiveDamage(damageDealt, this, false);
                }

                bool isHighVelocity = entity.rb.velocity.magnitude > 1f;

                Debug.Log("velocity on impact " + entity.rb.velocity);
                 
                int chance;

                if (isHighVelocity)
                {
                    chance = baseChanceToHoldEnemy + holdChanceIncreasePerFastVelocity - (holdingEnemies * holdChanceDecreasePerEnemyFastVelocity);
                }
                else
                {
                    chance = baseChanceToHoldEnemy - (holdingEnemies * holdChanceDecreasePerEnemy);
                }

                if (nextHoldEnemy < Time.time && Utils.ChanceCheck(chance))
                {
                    nextHoldEnemy = Time.time + holdEnemyInterval;
                    entity.SetRooted(true, this);
                    entity.Message("Spiked!");
                }
            }
        }

        public override void OnTriggerExit2D(Collider2D collision)
        {
            base.OnTriggerExit2D(collision);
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
