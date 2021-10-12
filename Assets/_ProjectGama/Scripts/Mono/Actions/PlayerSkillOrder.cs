using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.MapEditors;
using UnityEngine;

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
                //RefreshIn(skill.skill.castDuration + skill.skill.reuseDelay + 0.1f);
            }
        }

        public override bool IsVisible(List<Entity> selectedEntities)
        {
            if (selectedEntities == null || selectedEntities.Count != 1) return false;

            return true;
        }

        public override void Activate()
        {
            base.Activate();

            Gamesystem.Instance.StartCoroutine(RefreshCoroutine());
        }

        private static WaitForSeconds refreshCoroutineWaiter = new WaitForSeconds(0.05f);

        private IEnumerator RefreshCoroutine()
        {
            while (isBeingDisplayed)
            {
                yield return refreshCoroutineWaiter;

                Refresh();
            }
        }

        public override bool IsClickable(List<Entity> selectedEntities)
        {
            //if (selectedEntities == null || selectedEntities.Count != 1) return false;

            return skill.GetReloadProgress() >= 0.999f;
        }
        
        public override void RefreshIn(float duration)
        {
            //Gamesystem.Instance.GameobjectSelector.ScheduleRefresh(this, duration, 0.05f);
        }
        
        public float GetCastProgress()
        {
            return 1;
        }

        public bool Refresh()
        {
            var button = actionPlaceholder.button;

            float progress = skill.GetReloadProgress();

            bool isFinished = progress > 0.999f;

            actionPlaceholder.overlay.color = new Color(0, 0, 0, 1 - progress);
            
            if (button.interactable != isFinished)
            {
                button.interactable = isFinished;
            }

            var time = skill.GetReloadRemainingSeconds();

            if (time > 0)
            {
                actionPlaceholder.time.enabled = true;
                actionPlaceholder.time.text = $"{time}";
            }
            else
            {
                if (actionPlaceholder.time.enabled)
                {
                    actionPlaceholder.time.enabled = false;
                }
            }

            return isFinished;
        }
    }
}