using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data
{
    public abstract class Skill
    {
        public Skill(float reuseDelay, string description, string name, SkillTypeId skillTypeId)
        {
            Description = description;
            Name = name;
            SkillTypeId = skillTypeId;
            ReuseDelay = reuseDelay;
        }
        
        public string Name { get; }
        public string Description { get; }
        public SkillTypeId SkillTypeId { get; }
        public float ReuseDelay { get; }

        public virtual Sprite DefaultIcon { get; } = Gamesystem.References.genericIcon;

        public virtual int? DefaultHotkey { get; } = null;

        
        public abstract void Trigger(Entity entity);

        public abstract bool CanTrigger(Entity entity);
    }

    public class EntitySkill
    {
        public Skill skill;

        public int? actionGridIndex;

        public float lastUsed;

        public bool CanUse(Entity entity)
        {
            return Time.time > (lastUsed + skill.ReuseDelay) && skill.CanTrigger(entity);
        }

        public void OnTrigger(Entity entity)
        {
            lastUsed = Time.time;

            skill.Trigger(entity);
        }
    }
}