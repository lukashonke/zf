using System;
using System.Collections;
using System.Collections.Generic;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Actions;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using NodeCanvas.BehaviourTrees;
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

        public Skill additionalSkillCalled;

        [BoxGroup("Custom Behaviour")]
        public BehaviourTree onCastBehaviourTree;

        [BoxGroup("Custom Behaviour")]
        [HideIf("onCastBehaviourTree", null)]
        public bool onCastBehaviourTreeRepeated;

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

        public void StartOnCastBehaviourTree(Entity entity)
        {
            if (onCastBehaviourTree != null)
            {
                var agent = entity.gameObject.AddComponent<BehaviourTreeOwner>();
                agent.StartBehaviour(onCastBehaviourTree);

                if (!onCastBehaviourTreeRepeated)
                {
                    entity.gameObject.GetComponent<BehaviourTreeOwner>().repeat = false;
                }
            }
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

        public TriggerResult OnTrigger(Entity entity, TriggerType triggerType, SkillTriggerData triggerData)
        {
            var triggerResult = skill.Trigger(this, entity, triggerType, triggerData);

            if (skill.additionalSkillCalled != null)
            {
                skill.additionalSkillCalled.Trigger(this, entity, triggerType, triggerData);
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