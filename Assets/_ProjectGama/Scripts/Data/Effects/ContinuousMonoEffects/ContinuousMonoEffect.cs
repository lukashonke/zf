using System.Collections;
using Assets._ProjectGama.Scripts.Mono.Entities;
using UnityEngine;

namespace _ProjectGama.Scripts.Data.Effects.ContinuousMonoEffects
{
    public abstract class ContinuousMonoEffect : MonoBehaviour
    {
        public Entity Entity { get; set; }
        
        public ContinuousEffectType EffectType { get; set; }
        
        public bool IsEffectActive { get; internal set; } = false;

        public abstract IEnumerator CreateEffect();

        protected virtual void LockEffect()
        {
            Entity.GetEffects().activeContinuousEffectTypes.Add(EffectType);
            IsEffectActive = true;
        }

        protected virtual void UnlockEffect()
        {
            Entity.GetEffects().activeContinuousEffectTypes.Remove(EffectType);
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