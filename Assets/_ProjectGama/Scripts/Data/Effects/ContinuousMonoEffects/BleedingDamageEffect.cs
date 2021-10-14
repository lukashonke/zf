using System.Collections;
using _ProjectGama.Scripts.Common;
using UnityEngine;

namespace _ProjectGama.Scripts.Data.Effects.ContinuousMonoEffects
{
    public class BleedingDamageEffect : ContinuousDamageEffect
    {
        public ParticleSystem effect;
        private static WaitForSeconds waiter = new WaitForSeconds(.5f);
        
        private void Awake()
        {
            EffectType = ContinuousEffectType.Bleeding;
        }

        public override IEnumerator CreateEffect()
        {
            if (!this.IsEffectActive)
            {
                this.LockEffect();

                float currentBleedingDuration = 0;
                this.effect.Play(true);

                while (currentBleedingDuration < this.DamageDuration)
                {
                    currentBleedingDuration++;
                    Entity.ReceiveCalculateDamage(DamagePerTime, null, false, Vector3.zero, AttackType.Bleed);
                    yield return waiter;
                }
                
                this.effect.Stop(true);
                this.UnlockEffect();
            }
        }
    }
}