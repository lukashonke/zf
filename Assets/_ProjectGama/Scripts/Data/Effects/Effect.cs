using Assets._ProjectGama.Scripts.Mono.Entities;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data
{
    [System.Serializable]
    public abstract class Effect
    {
        public float duration;

        public bool onlyOneEffectOfThisTypeOnEntity;

        public bool refreshWhenEffectAdded;

        [Tooltip("100% = 1000")]
        public int chance = 1000;
        
        public virtual bool IsValid(Entity entity, EffectData effectData)
        {
            if (entity == null || !entity.isAlive) return false;
            
            if (effectData.markToBeRemoved) return false;
            
            if (Time.time > effectData.validUntil) return false;

            return true;
        }

        public virtual void Remove(Entity entity, EffectData effectData)
        {
            
        }

        public virtual void Apply(Entity entity, EffectData effectData)
        {
            
        }

        public virtual void Refresh(Entity entity, EffectData effectData)
        {
            effectData.validUntil = Time.time + duration;
        }

        public virtual void OnTick(Entity entity, EffectData effectData)
        {
            
        }

        public virtual EffectData CreateEffectData(Entity entity, Entity source)
        {
            return new EffectData(this, Time.time + duration);
        }

        public virtual float CalculateDuration(Entity entity, Entity source=null)
        {
            return duration;
        }
    }

    public class EffectData
    {
        public EffectData(Effect effect, float validUntil)
        {
            this.effect = effect;
            SetDuration(validUntil);
        }

        public void SetDuration(float validUntilTime)
        {
            this.validUntil = validUntilTime;
            this.duration = validUntilTime - Time.time;
        }
        
        public readonly Effect effect;
        
        public float validUntil;
        public bool markToBeRemoved;

        public string stackId;

        public float duration;
    }
}