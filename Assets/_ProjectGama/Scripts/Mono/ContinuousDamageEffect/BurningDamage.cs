using System;
using System.Collections;
using System.Collections.Generic;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using UnityEngine;

namespace _ProjectGama.Scripts.Mono.ContinuousDamageEffect
{
    public class BurningDamage : ContinuousDamageEffect
    {
        public ParticleSystem effect;
        
        private static WaitForSeconds waiter = new WaitForSeconds(.5f);

        private void Awake()
        {
            DamageType = ContinuousDamageType.Burning;
        }

        private float burnCorpseDuration = 3f;
        private float burnCorpseProgress = 0f;

        public override IEnumerator CreateEffectWithDamage()
        {
            if (!this.IsEffectActive)
            {
                this.LockEffect();
                
                float currentBurningDuration = 0;
                this.effect.Play(true);
                while (currentBurningDuration < this.DamageDuration && Entity != null)
                {
                    currentBurningDuration++;

                    if (Entity.isAlive)
                    {
                        Entity.ReceiveCalculateDamage(DamagePerTime, null, false, Entity.GetPosition(), AttackType.Heat);
                    }
                    else
                    {
                        burnCorpseProgress += .5f;
                        if (burnCorpseProgress >= burnCorpseDuration)
                        {
                            Entity.DeleteMe();
                            break;
                        }
                    }
                    yield return waiter;
                }

                this.effect.Stop(true);
                
                this.UnlockEffect();
            }
        }

        public override void OnTriggerEnter2D(Collider2D collision)
        {
            base.OnTriggerEnter2D(collision);
        }

        public override void OnTriggerExit2D(Collider2D collision)
        {
            base.OnTriggerExit2D(collision);
        }

        public float spreadThreshold = 2f;

        private Dictionary<GameObject, float> spreadDurations = new Dictionary<GameObject, float>();

        public override void OnTriggerStay2D(Collider2D collision)
        {
            base.OnTriggerStay2D(collision);

            if (collision.gameObject != null)
            {
                Debug.DrawLine(transform.position, collision.gameObject.transform.position);

                spreadDurations.AddIfNotExists(collision.gameObject, 0);
                spreadDurations[collision.gameObject] += Time.deltaTime;

                if (spreadDurations[collision.gameObject] > spreadThreshold)
                {
                    var entity = collision.gameObject.GetEntity();

                    if (entity != null && entity.CanBurn())
                    {
                        if (entity.ActiveContinuousDamageEffectTypes == null)
                        {
                            entity.ActiveContinuousDamageEffectTypes = new HashSet<ContinuousDamageType>();
                        }
                        else if (entity.ActiveContinuousDamageEffectTypes.Contains(ContinuousDamageType.Burning))
                        {
                            return;
                        }
        
                        var go = Instantiate(this.gameObject, entity.GetPosition(), Quaternion.identity, entity.gameObject.transform);
                        var burningDamage = go.GetComponent<BurningDamage>();
        
                        burningDamage.Entity = entity;
                        burningDamage.DamagePerTime = DamagePerTime;
                        burningDamage.DamageDuration = DamageDuration;
                        burningDamage.StartCoroutine(burningDamage.CreateEffectWithDamage());

                        spreadDurations[collision.gameObject] = 0;
                    }
                }
            }
        }
    }
}
