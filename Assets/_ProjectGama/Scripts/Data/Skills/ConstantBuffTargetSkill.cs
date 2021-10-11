using System;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Skills
{
    [CreateAssetMenu(fileName = "NEW SKILL", menuName = "Gama/Skills/" + nameof(ConstantBuffTargetSkill))]
    public class ConstantBuffTargetSkill : Skill
    {
        public override EntitySkill CreateEntitySkill(Entity owner)
        {
            return new ConstantBuffTargetSkillEntityData();
        }

        public override void Initialize(Entity owner)
        {
            if (owner is Character character)
            {
                character.PlayerMoveTargetChange += CharacterOnPlayerMoveTargetChange;
            }
        }

        private void CharacterOnPlayerMoveTargetChange(Entity entity)
        {
            var data = GetEntityData<ConstantBuffTargetSkillEntityData>(entity);
            
            Target(null);
        }

        public override bool Trigger(EntitySkill entitySkillData, Entity entity, TriggerType triggerType,
            SkillTriggerData skillTriggerData)
        {
            var data = (ConstantBuffTargetSkillEntityData) entitySkillData;

            data.currentBuffEntity = entity;
            
            Target(entity);

            return true;
        }

        public override bool CanTrigger(EntitySkill entitySkill, Entity entity, SkillTriggerData skillTriggerData)
        {
            if (entity is Character ch && ch.IsCastingSkill()) return false;

            return true;
        }

        public void Target(Entity target)
        {
            Debug.Log("Changed target to " + target);

            if (target != null)
            {
                //TODO jdi bliz a kdyz dostatecne blizko, zacni castit
            }
            else
            {
                //TODO prerusit casteni
            }
        }
    }

    public class ConstantBuffTargetSkillEntityData : EntitySkill
    {
        public Entity currentBuffEntity;
    }
}