using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters.Combat;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Skills
{
    public class SwitchCombatSkill : Skill
    {
        public SwitchCombatSkill(float reuseDelay, string description, string name, SkillTypeId skillTypeId) : base(reuseDelay, description, name, skillTypeId)
        {
            
        }

        public override void Trigger(Entity entity)
        {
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
        }

        public override bool CanTrigger(Entity entity)
        {
            return true;
        }
    }
}