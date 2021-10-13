using System.Collections;
using System.Collections.Generic;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters.Combat;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Skills
{
    [CreateAssetMenu(fileName = "NEW SKILL", menuName = "Gama/Skills/" + nameof(GenerateResourcesActiveSkill))]
    public class GenerateResourcesActiveSkill : Skill
    {
        public bool canAbortByMoving;
        public bool continueProgressOnAbort;

        public bool restartWhenFinished;

        public string messageWhenDone;

        public string visualSettingsName;

        public Dictionary<GameResource, int> resourcesGained = new Dictionary<GameResource, int>();
        
        public override void Initialize(Entity owner)
        {
            if (owner is Character character)
            {
                if (canAbortByMoving)
                {
                    character.PlayerMoveTargetChange += entity =>
                    {
                        Cancel(entity, CancelType.Manual);
                    };
                }
            }
        }

        public override TriggerResult Trigger(EntitySkill entitySkillData, Entity entity, TriggerType triggerType, SkillTriggerData skillTriggerData)
        {
            if (triggerType != TriggerType.ClickOnSkill) return TriggerResult.None;

            if (entity is Player player)
            {
                entity.StartCoroutine(CastCoroutine(player, skillTriggerData));
            }
            
            return TriggerResult.Trigered;
        }

        private IEnumerator CastCoroutine(Player player, SkillTriggerData skillTriggerData)
        {
            var data = GetEntityData<GenerateResourcesActiveSkillData>(player);

            if (visualSettingsName != null)
            {
                player.SetVisuals(visualSettingsName);
            }
            
            float startCastingAt = continueProgressOnAbort ? castDuration * (data.currentProgress) : 0;
            
            player.SetIsCastingSkill(true, this, castDuration, startCastingAt);

            float remainingTime = castDuration - startCastingAt;

            while (remainingTime > 0)
            {
                if (player.GetCurrentCastingSkill() != this) // skill aborted
                {
                    yield break;
                }
                
                yield return null;

                remainingTime -= Time.deltaTime;
            }

            player.SetIsCastingSkill(false);
            
            if (visualSettingsName != null)
            {
                player.ResetVisuals();
            }

            data.currentProgress = 0;
            
            foreach (var kp in resourcesGained)
            {
                Gamestatus.Instance.AddResource(kp.Value, kp.Key, true, true);
            }

            if (messageWhenDone != null)
            {
                player.Message(messageWhenDone);
            }

            if (restartWhenFinished)
            {
                //TODO zabugované
                data.OnTrigger(player, TriggerType.ClickOnSkill, skillTriggerData);
            }
        }

        public override bool Cancel(Entity entity, CancelType cancelType)
        {
            if (entity is Player player && player.GetCurrentCastingSkill() == this)
            {
                var data = GetEntityData<GenerateResourcesActiveSkillData>(player);
                data.currentProgress = data.currentProgress + data.GetCastProgress();
                
                Debug.Log(data.currentProgress);
                
                player.SetIsCastingSkill(false);
                
                if (visualSettingsName != null)
                {
                    player.ResetVisuals();
                }

                return true;
            }

            return false;
        }

        public override bool CanTrigger(EntitySkill entitySkill, Entity entity, SkillTriggerData skillTriggerData)
        {
            return CanCastActiveSkill(entity);
        }

        public override EntitySkill CreateEntitySkill(Entity owner)
        {
            return new GenerateResourcesActiveSkillData();
        }
    }
    
    public class GenerateResourcesActiveSkillData : EntitySkill
    {
        public float currentProgress;
    }
}