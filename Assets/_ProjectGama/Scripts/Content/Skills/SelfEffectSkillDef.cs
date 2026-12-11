using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using _ProjectGama.Scripts.Common.Aiming;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Interfaces;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;
using Shapes;
using Assets._ProjectGama.Scripts.Data;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Content.Skills
{
    [Serializable]
    public class SelfEffectSkillDef : SkillDef
    {
        public GameObject hitEffectPrefab;
        public float hitEffectLifetime;
        
        public GameObject castEffectPrefab;
        public float castEffectLifetime;

        public List<Effect> effects;

        public GameObject prefabToSpawnOnTargets;

        public float prefabToSpawnOnTargetsLifetime;

        public override TriggerResult Trigger(EntitySkill entitySkillData, Entity entity, TriggerType triggerType, SkillTriggerData skillTriggerData)
        {
            if (triggerType != TriggerType.ClickOnSkill) return TriggerResult.None;

            if (entity is Character character)
            {
                entity.StartCoroutine(CastCoroutine(character, null, entitySkillData));
            }

            return TriggerResult.Trigered;
        }
        
        private IEnumerator CastCoroutine(Character character, Vector3? aimPosition, EntitySkill entitySkillData)
        {
            character.SetIsCastingSkill(true, this, castDuration);
            
            entitySkillData.SetTriggerResult(TriggerResult.Trigered);
            
            if (castEffectPrefab != null && castEffectLifetime > 0)
            {
                var effect = UnityEngine.Object.Instantiate(castEffectPrefab, character.GetPosition(), character.transform.rotation);
                UnityEngine.Object.Destroy(effect, castEffectLifetime);
            }

            yield return new WaitForSeconds(castDuration);

            if (hitEffectPrefab != null && hitEffectLifetime > 0)
            {
                var effect = UnityEngine.Object.Instantiate(hitEffectPrefab, character.GetPosition(), character.transform.rotation);
                UnityEngine.Object.Destroy(effect, hitEffectLifetime);
            }
            
            var target = character;
            if (target != null)
            {
                foreach (var effect in effects)
                {
                    if (Utils.ChanceCheck(effect.chance, 1000))
                    {
                        target.GetEffects().AddEffect(target, effect, effect.CreateStackId(character.GetEntityId()), character);
                    }
                }

                if (prefabToSpawnOnTargets != null)
                {
                    var effect = UnityEngine.Object.Instantiate(prefabToSpawnOnTargets, target.GetPosition(), Quaternion.identity, target.transform);
                    if (prefabToSpawnOnTargetsLifetime > 0)
                    {
                        UnityEngine.Object.Destroy(effect, prefabToSpawnOnTargetsLifetime);
                    }
                }
            }
            
            character.SetIsCastingSkill(false);
        }

        public override bool CanTrigger(EntitySkill entitySkill, Entity entity, SkillTriggerData skillTriggerData)
        {
            return CanCastActiveSkill(entity);
        }

        public override EntitySkill CreateEntitySkill(Entity owner)
        {
            return new SelfEffectSkillEntityData();
        }
    }

    public class SelfEffectSkillEntityData : EntitySkill
    {
    }
}