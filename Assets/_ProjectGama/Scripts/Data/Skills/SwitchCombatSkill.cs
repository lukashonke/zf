using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters.Combat;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Skills
{
    [CreateAssetMenu(fileName = "NEW SKILL", menuName = "Gama/Skills/" + nameof(SwitchCombatSkill))]
    public class SwitchCombatSkill : Skill
    {
        public SwitchCombatSkill() : base()
        {
            
        }

        public override bool Trigger(EntitySkill entitySkillData, Entity entity, TriggerType triggerType,
            SkillTriggerData skillTriggerData)
        {
            if (triggerType != TriggerType.ClickOnSkill) return false;
            
            if (entity is Character character)
            {
                if (character.combat is HybridCharacterCombat hybridCombat)
                {
                    var index = hybridCombat.combats.IndexOf(hybridCombat.activeCombat);

                    if (index >= hybridCombat.combats.Count - 1)
                    {
                        hybridCombat.SetActiveCombat(hybridCombat.combats[0]);
                    }
                    else
                    {
                        hybridCombat.SetActiveCombat(hybridCombat.combats[index + 1]);
                    }
                }
            }
            
            entity.Message("skill triggered");

            return true;
        }

        public override bool CanTrigger(EntitySkill entitySkill, Entity entity, SkillTriggerData skillTriggerData)
        {
            return true;
        }

        public override EntitySkill CreateEntitySkill(Entity owner)
        {
            return new EntitySkill();
        }
    }
}