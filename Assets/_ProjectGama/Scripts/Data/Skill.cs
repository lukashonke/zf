using System;
using System.Collections;
using System.Collections.Generic;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Actions;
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

        public Sprite defaultIcon;

        public bool canMoveWhileCasting;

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
    }

    public class EntitySkill
    {
        public Skill skill;

        public int? actionGridIndex;
        
        public Hotkeys hotkey;

        public float lastUsedTime;
        public float nextUseTime;
        
        public virtual void Initialize(Entity owner)
        {
            skill.Initialize(owner);
        }

        public bool CanUse(Entity entity, SkillTriggerData triggerData)
        {
            return Time.time > (nextUseTime) && skill.CanTrigger(this, entity, triggerData);
        }

        public float GetReloadProgress()
        {
            if (nextUseTime > Time.time)
            {
                return Mathf.InverseLerp(lastUsedTime, nextUseTime, Time.time);
            }

            return 1;
        }

        public int GetReloadRemainingSeconds()
        {
            if (nextUseTime > Time.time)
            {
                return (int) Mathf.Ceil(nextUseTime - Time.time);
            }

            return 0;
        }

        public float GetCastProgress()
        {
            return Mathf.InverseLerp(lastUsedTime, lastUsedTime + skill.castDuration, Time.time);
        }

        public bool OnTrigger(Entity entity, TriggerType triggerType, SkillTriggerData triggerData)
        {
            lastUsedTime = Time.time;
            nextUseTime = Time.time + skill.reuseDelay;

            return skill.Trigger(this, entity, triggerType, triggerData);
        }

        public bool OnCancel(Entity owner, CancelType cancelType)
        {
            return skill.Cancel(owner, cancelType);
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

    public enum CancelType
    {
        Manual
    }

    [Serializable]
    public class SkillSlot
    {
        public Skill skill;

        public bool isVisibleInGrid = true;
        
        public Hotkeys hotkey;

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