using System.Collections;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using UnityEngine;

namespace _ProjectGama.Scripts.Mono.ContinuousDamageEffect
{
  public abstract class ContinuousDamageEffect : MonoBehaviour
    {
        public Character Character { get; set; }
        public int DamagePerTime { get; set; } = 4;
        public float DamageDuration { get; set; } = 15f;
        public ContinuousDamageType DamageType { get; set; }
        public bool IsEffectActive { get; internal set; } = false;

        public abstract IEnumerator CreateEffectWithDamage();

        protected virtual void LockEffect()
        {
            Character.activeContinuousDamageEffectTypes.Add(DamageType);
            IsEffectActive = true;
        }

        protected virtual void UnlockEffect()
        {
            Character.activeContinuousDamageEffectTypes.Remove(DamageType);
            IsEffectActive = false;
        }
    }
}