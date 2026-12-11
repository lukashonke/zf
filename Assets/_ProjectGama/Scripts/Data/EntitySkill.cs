using System;
using System.Collections;
using System.Collections.Generic;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Content;
using Assets._ProjectGama.Scripts.Content.Skills;
using Assets._ProjectGama.Scripts.Mono.Entities;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data
{
    /// <summary>One unit's instance of a skill: its slot, hotkey and cooldown.</summary>
    public class EntitySkill
    {
        public SkillDef skill;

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

        public TriggerResult OnTrigger(Entity entity, TriggerType triggerType, SkillTriggerData triggerData)
        {
            var triggerResult = skill.Trigger(this, entity, triggerType, triggerData);

            if (!string.IsNullOrEmpty(skill.additionalSkillCalled))
            {
                ContentDatabase.GetSkill(skill.additionalSkillCalled).Trigger(this, entity, triggerType, triggerData);
            }
            
            SetTriggerResult(triggerResult);
            
            return triggerResult;
        }

        public void SetTriggerResult(TriggerResult triggerResult)
        {
            switch (triggerResult)
            {
                case TriggerResult.None:
                    break;
                case TriggerResult.Trigered:
                    if (skill.reuseDelay >= 0)
                    {
                        lastUsedTime = Time.time;
                        nextUseTime = Time.time + skill.reuseDelay;    
                    }
                    break;
                case TriggerResult.StartedAiming:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public bool OnCancel(Entity owner, CancelType cancelType)
        {
            return skill.Cancel(owner, cancelType);
        }
    }

    public enum TriggerResult
    {
        None,
        Trigered,
        StartedAiming
    }

    public struct SkillTriggerData
    {
        public Entity target;
    }

    public enum TriggerType
    {
        ClickOnSkill,
        GoToEntityClick,
    }

    public enum CancelType
    {
        Manual,
        Force
    }

    [Serializable]
    public class SkillSlot
    {
        /// <summary>Id of the skill in Content/skills.</summary>
        public string skillId;

        public bool isVisibleInGrid = true;
        
        public Hotkeys hotkey;

        public int actionGridSlot;
    }

    [Flags]
    public enum SkillTargetFilter
    {
        Enemies = 1,
        Soldiers = 2,
        Traps = 4,
        Walls = 8,
        Structures = 16,
        Workers = 32,
        OnlyDead = 64,
    }
}