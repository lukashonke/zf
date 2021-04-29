using System.Collections;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using UnityEngine;

namespace _ProjectGama.Scripts.Mono.ContinuousDamageEffect
{
    public class Burning : ContinuousDamageEffect
    {
        public ParticleSystem effect;
        public Character character { get; set; }

        public float BurningDuration { get; set; } = 15f;
        public int BurningDamagePerTime { get; set; } = 4;
        public bool IsEffectActive { get; private set; } = false;
        private static WaitForSeconds waiter = new WaitForSeconds(.5f);
        public ContinuousDamageType ContinuousDamageType = ContinuousDamageType.Burning;
    
        public override IEnumerator CreateEffectWithDamage()
        {
            if (!this.IsEffectActive)
            {
                character.activeContinuousDamageEffectTypes.Add(ContinuousDamageType.Burning);
                float currentBurningDuration = 0;
                this.IsEffectActive = true;
                this.effect.Play(true);
                while (currentBurningDuration < this.BurningDuration)
                {
                    currentBurningDuration++;
                    character.ReceiveCalculateDamage(BurningDamagePerTime, null, false, Vector3.zero, AttackType.Heat);
                    yield return waiter;
                }

                this.effect.Stop(true);
                this.IsEffectActive = false;
                character.activeContinuousDamageEffectTypes.Remove(ContinuousDamageType.Burning);
            }
        }
    }
}
