using System;
using System.Collections;
using _ProjectGama.Scripts.Common;
using UnityEngine;

namespace _ProjectGama.Scripts.Mono.ContinuousDamageEffect
{
    public class BleedingDamage : ContinuousDamageEffect
    {
        public ParticleSystem effect;
        private static WaitForSeconds waiter = new WaitForSeconds(.5f);
        
        private void Awake()
        {
            DamageType = ContinuousDamageType.Bleeding;
        }

        public override IEnumerator CreateEffectWithDamage()
        {
            if (!this.IsEffectActive)
            {
                this.LockEffect();

                float currentBleedingDuration = 0;
                this.effect.Play(true);

                while (currentBleedingDuration < this.DamageDuration)
                {
                    currentBleedingDuration++;
                    Character.ReceiveCalculateDamage(DamagePerTime, null, false, Vector3.zero, AttackType.Bleed);
                    yield return waiter;
                }
                
                this.effect.Stop(true);
                this.UnlockEffect();
            }
        }
    }
}