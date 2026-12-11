using System;
using System.Collections;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters.Combat;
using Assets._ProjectGama.Scripts.Data;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Content.Skills
{
    [Serializable]
    public class SwitchCombatSkillDef : SkillDef
    {
        public SwitchCombatSkillDef() : base()
        {
            
        }

        public override TriggerResult Trigger(EntitySkill entitySkillData, Entity entity, TriggerType triggerType, SkillTriggerData skillTriggerData)
        {
            if (triggerType != TriggerType.ClickOnSkill) return TriggerResult.None;

            if (entity is Character character)
            {
                if (character.combat is HybridCharacterCombat hybridCombat)
                {
                    entity.StartCoroutine(CastCoroutine(character, hybridCombat));
                }
            }
            
            return TriggerResult.Trigered;
        }

        private IEnumerator CastCoroutine(Character character, HybridCharacterCombat hybridCombat)
        {
            character.SetIsCastingSkill(true, this, castDuration);

            yield return new WaitForSeconds(castDuration);
            
            var index = hybridCombat.combats.IndexOf(hybridCombat.activeCombat);

            if (index >= hybridCombat.combats.Count - 1)
            {
                hybridCombat.SetActiveCombat(hybridCombat.combats[0]);
            }
            else
            {
                hybridCombat.SetActiveCombat(hybridCombat.combats[index + 1]);
            }
            
            character.SetIsCastingSkill(false);
            //character.Message("skill triggered");
        }

        public override bool CanTrigger(EntitySkill entitySkill, Entity entity, SkillTriggerData skillTriggerData)
        {
            return CanCastActiveSkill(entity);
        }

        public override EntitySkill CreateEntitySkill(Entity owner)
        {
            return new EntitySkill();
        }
    }
}