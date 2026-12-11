using System.Collections.Generic;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Content;
using Assets._ProjectGama.Scripts.Content.Skills;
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

        /// <summary>Gives the entity its own instance of the skill with this id in Content/skills.</summary>
        public EntitySkill CreateEntitySkill(Entity entity, string skillId, int? actionGridIndex, Hotkeys hotkey)
        {
            var skill = ContentDatabase.GetSkill(skillId);
            var entitySkill = skill.CreateEntitySkill(entity);

            entitySkill.skill = skill;
            entitySkill.actionGridIndex = actionGridIndex;
            entitySkill.hotkey = hotkey;

            return entitySkill;
        }
    }
}