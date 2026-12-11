using System;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Content.Skills
{
    /// <summary>
    /// A skill a unit can have, such as an area buff or a projectile. Stored in Content/skills/&lt;id&gt;.json.
    /// One instance per id is shared by every unit that has the skill; per-unit state lives in its EntitySkill.
    /// </summary>
    [Serializable]
    public abstract class SkillDef
    {
        /// <summary>The file name without .json; not written into the file.</summary>
        [NonSerialized] public string id;

        public string skillName;
        public string description;
        public float reuseDelay;
        public float castDuration;
        public Sprite defaultIcon;
        public bool canMoveWhileCasting;
        /// <summary>Id of a skill triggered together with this one, with this skill's entity data.</summary>
        public string additionalSkillCalled;

        public virtual TriggerResult Trigger(EntitySkill entitySkillData, Entity entity, TriggerType triggerType,
            SkillTriggerData skillTriggerData)
        {
            return TriggerResult.None;
        }

        public virtual bool CanTrigger(EntitySkill entitySkill, Entity entity, SkillTriggerData skillTriggerData) => true;

        public virtual EntitySkill CreateEntitySkill(Entity owner) => new EntitySkill();

        public virtual void Initialize(Entity owner)
        {
        }

        public virtual bool Cancel(Entity entity, CancelType cancelType)
        {
            return false;
        }

        protected T GetEntityData<T>(Entity entity) where T : EntitySkill
        {
            if (entity is Player player)
            {
                return (T) player.GetEntitySkill(this);
            }

            return default(T);
        }

        protected bool CanCastActiveSkill(Entity entity)
        {
            return entity.CanCastActiveSkill(this);
        }

        public bool IsTargeted(Entity targetEntity, SkillTargetFilter filter, Entity sourceEntity)
        {
            if (filter.IsFlagSet(SkillTargetFilter.OnlyDead))
            {
                if (targetEntity.isAlive) return false;
            }
            else
            {
                if (!targetEntity.isAlive) return false;
            }

            if(filter.IsFlagSet(SkillTargetFilter.Enemies) && targetEntity is Zombie) return true;
            
            if(filter.IsFlagSet(SkillTargetFilter.Soldiers) && targetEntity is Soldier) return true;
            
            if(filter.IsFlagSet(SkillTargetFilter.Workers) && targetEntity is Worker) return true;
            
            if(filter.IsFlagSet(SkillTargetFilter.Traps) && targetEntity is Trap) return true;
            
            if(filter.IsFlagSet(SkillTargetFilter.Walls) && targetEntity is Wall) return true;
            
            if(filter.IsFlagSet(SkillTargetFilter.Structures) && targetEntity is Structure s && !(targetEntity is PathBait) && !(targetEntity is Wall) && !(targetEntity is StationaryTrap) && targetEntity.IsFriendly(sourceEntity) && s.IsPlayersStructure()) return true;

            return false;
        }

        public override string ToString() => id;
    }
}
