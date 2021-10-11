using System;
using System.Collections;
using System.Collections.Generic;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data
{
    public class Skill : SerializedScriptableObject
    {
        [Required]
        public string skillName;
        
        [Multiline(2)][Required]
        public string description;
        
        public float reuseDelay;

        public float castDuration;

        public Sprite defaultIcon = Gamesystem.References.genericIcon;

        public bool canMoveWhileCasting;

        public int defaultHotkey;

        public virtual bool Trigger(EntitySkill entitySkillData, Entity entity, TriggerType triggerType,
            SkillTriggerData skillTriggerData)
        {
            return true;
        }

        public virtual bool CanTrigger(EntitySkill entitySkill, Entity entity, SkillTriggerData skillTriggerData) => false;

        public virtual EntitySkill CreateEntitySkill(Entity owner) => new EntitySkill();

        public virtual void Initialize(Entity owner)
        {
            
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
            if (entity is Character ch)
            {
                return !ch.IsCastingSkill();
            }

            return false;
        }
    }

    public class EntitySkill
    {
        public Skill skill;

        public int? actionGridIndex;

        public float lastUsed;

        public virtual void Initialize(Entity owner)
        {
            skill.Initialize(owner);
        }

        public bool CanUse(Entity entity, SkillTriggerData triggerData)
        {
            return Time.time > (lastUsed + skill.reuseDelay) && skill.CanTrigger(this, entity, triggerData);
        }

        public bool OnTrigger(Entity entity, TriggerType triggerType, SkillTriggerData triggerData)
        {
            lastUsed = Time.time;

            return skill.Trigger(this, entity, triggerType, triggerData);
        }
    }

    public struct SkillTriggerData
    {
        public Entity target;
    }

    public enum TriggerType
    {
        ClickOnSkill,
        GoToEntityClick
    }

    [Serializable]
    public class SkillSlot
    {
        public Skill skill;

        public bool isVisibleInGrid = true;

        [ValueDropdown("actionGridValue")]
        [ShowIf("isVisibleInGrid")]
        public int actionGridSlot;
        
        private static IEnumerable actionGridValue = new ValueDropdownList<int>()
        {
            {"0 (top left)", 0},
            {"1", 1},
            {"2", 2},
            {"3 (top right)", 3},
            {"4", 4},
            {"5", 5},
            {"6", 6},
            {"7", 7},
            {"8 (bottom left)", 8},
            {"9", 9},
            {"10", 10},
            {"11 (buttom right)", 11},
        };
    }
}