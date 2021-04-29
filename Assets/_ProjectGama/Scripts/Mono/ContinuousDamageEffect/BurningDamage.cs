using System;
using System.Collections;
using _ProjectGama.Scripts.Common;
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

        public override IEnumerator CreateEffectWithDamage()
        {
            if (!this.IsEffectActive)
            {
                this.LockEffect();
                
                float currentBurningDuration = 0;
                this.effect.Play(true);
                while (currentBurningDuration < this.DamageDuration)
                {
                    currentBurningDuration++;
                    Character.ReceiveCalculateDamage(DamagePerTime, null, false, Vector3.zero, AttackType.Heat);
                    yield return waiter;
                }

                this.effect.Stop(true);
                
                this.UnlockEffect();
            }
        }
    }
}
