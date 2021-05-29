using System.Collections;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using UnityEngine;

namespace _ProjectGama.Scripts.Mono.ContinuousDamageEffect
{
  public abstract class ContinuousDamageEffect : MonoBehaviour
    {
        public Entity Entity { get; set; }
        public int DamagePerTime { get; set; } = 4;
        public float DamageDuration { get; set; } = 15f;
        public ContinuousDamageType DamageType { get; set; }
        public bool IsEffectActive { get; internal set; } = false;

        public abstract IEnumerator CreateEffectWithDamage();

        protected virtual void LockEffect()
        {
            Entity.ActiveContinuousDamageEffectTypes.Add(DamageType);
            IsEffectActive = true;
        }

        protected virtual void UnlockEffect()
        {
            Entity.ActiveContinuousDamageEffectTypes.Remove(DamageType);
            IsEffectActive = false;
        }

        public virtual void OnTriggerEnter2D(Collider2D collision)
        {

        }

        public virtual void OnTriggerExit2D(Collider2D collision)
        {

        }

        public virtual void OnTriggerStay2D(Collider2D collision)
        {

        }
    }
}