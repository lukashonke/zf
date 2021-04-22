using System.Collections.Generic;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Data.Skills;
using Assets._ProjectGama.Scripts.Mono.Entities;

namespace Assets._ProjectGama.Scripts.Mono
{
    public class SkillSystem
    {
        public Dictionary<SkillTypeId, Skill> skills = new Dictionary<SkillTypeId, Skill>();
        
        public void Initialize()
        {
            skills.Add(SkillTypeId.TestSkill, new TestSkill(2f, "Test skill", "Test skill name", SkillTypeId.TestSkill));
            skills.Add(SkillTypeId.SwitchCombat, new SwitchCombatSkill(1f, "Toggles to next combat type", "Switch Combat", SkillTypeId.SwitchCombat));
        }

        public Skill GetSkill(SkillTypeId typeId)
        {
            if (skills.ContainsKey(typeId))
            {
                return skills[typeId];
            }

            return null;
        }

        public EntitySkill CreateEntitySkill(SkillTypeId typeId, int? actionGridIndex)
        {
            var skill = GetSkill(typeId);
            if (skill == null) return null;

            return new EntitySkill
            {
                skill = skill,
                actionGridIndex = actionGridIndex
            };
        }
    }
}