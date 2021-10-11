using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.MapEditors;

namespace Assets._ProjectGama.Scripts.Mono.Actions
{
    public class PlayerSkillOrder : PlayerOrder
    {
        public EntitySkill skill;

        public override void OnSelect(List<Entity> selectedEntities, int value)
        {
            var source = selectedEntities.FirstOrDefault();
            if (source == null) return;
            
            //TODO support for mass select

            var triggerData = new SkillTriggerData()
            {

            };

            if (skill.CanUse(source, triggerData))
            {
                skill.OnTrigger(source, TriggerType.ClickOnSkill, triggerData);
                RefreshIn(skill.skill.castDuration + skill.skill.reuseDelay + 0.1f);
            }
        }

        public override bool IsVisible(List<Entity> selectedEntities)
        {
            if (selectedEntities == null || selectedEntities.Count != 1) return false;
            var source = selectedEntities[0];
            
            //TODO support mass select

            return true;
        }

        public override void Activate()
        {
            base.Activate();
        }

        public override bool IsClickable(List<Entity> selectedEntities)
        {
            if (selectedEntities == null || selectedEntities.Count != 1) return false;
            var source = selectedEntities[0];

            return skill.CanUse(source, new SkillTriggerData()
            {
                
            });
        }
    }
}