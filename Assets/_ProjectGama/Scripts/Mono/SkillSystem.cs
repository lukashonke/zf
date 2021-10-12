using System.Collections.Generic;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Data.Skills;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono
{
    [CreateAssetMenu(fileName = "Skill Settings", menuName = "Gama/Configuration/Skill Settings")]
    public class SkillSystem : SerializedScriptableObject
    {
        public void Initialize()
        {
        }

        public EntitySkill CreateEntitySkill(Entity entity, Skill skill, int? actionGridIndex, Hotkeys hotkey)
        {
            if (skill == null) return null;

            var entitySkill = skill.CreateEntitySkill(entity);

            entitySkill.skill = skill;
            entitySkill.actionGridIndex = actionGridIndex;
            entitySkill.hotkey = hotkey;

            return entitySkill;
        }
    }
}