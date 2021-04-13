using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Skills
{
    public class TestSkill : Skill
    {
        public TestSkill(float reuseDelay, string description, string name, SkillTypeId skillTypeId) : base(reuseDelay, description, name, skillTypeId)
        {
            
        }

        public override void Trigger(Entity entity)
        {
            entity.Message("skill triggered");
        }

        public override bool CanTrigger(Entity entity)
        {
            return true;
        }
    }
}