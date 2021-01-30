using System;
using System.Collections;
using Assets._ProjectGama.Scripts.Mono.Entities;
using UnityEngine;
using UnityEngine.Events;

namespace Assets._ProjectGama.Scripts.Mono.UI.Views
{
    public class DamageStateView : MonoBehaviour
    {
        [SerializeField][Tooltip("Color for health between 0% and 30%")]
        public Color worseDamageColor;

        [SerializeField]
        [Tooltip("Color for health between 30% and 75%")]
        public Color seriousDamageColor;

        [SerializeField]
        [Tooltip("Color for health between 75% and 90%")]
        public Color middleDamageColor;

        [SerializeField]
        [Tooltip("Color for health between 90% and 100%")]
        public Color littleDamageColor;

        [SerializeField]
        [Tooltip("Color for health between 90% and 100%")]
        public Color defaultColor;

        [SerializeField]
        public float DelayBetweenUpdate = 5f;

        private bool IsEnabled = false;

        public void DamageViewClick()
        {
            Debug.Log("User clicked on DameStateView button.");
            if(this.IsEnabled)
            {
                StopCoroutine("EnableView");
                this.DisableView();
            }
            else
            {
                StartCoroutine("EnableView");

            }
        }

        private IEnumerator EnableView()
        {
            Debug.Log("Damage View is enabled");
            this.IsEnabled = true;

            // enabling of view
            while (this.IsEnabled)
            {
                foreach (Entity entity in GetAllEntities())
                {
                    var hpInPercent = GetCurrentHpInPercent(entity);
                    var colorToAdd = GetColorBasedOnHpPercentage(hpInPercent);

                    ChangeColor(entity, colorToAdd);
                }

                yield return new WaitForSeconds(this.DelayBetweenUpdate);
            }

        }

        private void DisableView()
        {
            Debug.Log("Damage View is disabled");
            this.IsEnabled = false;

            foreach (Entity entity in GetAllEntities())
            {
                ChangeColor(entity, Color.white);
            }
        }

        private static void ChangeColor(Entity entity, Color toColor)
        {
            if (entity.spriteRenrer != null)
            {
                entity.spriteRenrer.color = toColor;
            }
        }

        private static Entity[] GetAllEntities()
        {
           var allEntities = GameObject.FindObjectsOfType<Entity>();
           return allEntities;
        }

        private static int GetCurrentHpInPercent(Entity entity)
        {
            float maxHp = entity.maxHp;
            float currentHp = entity.hp;

            if (maxHp == 0) return 0;
            if (currentHp < 0) return 0; //   

            var test = currentHp / maxHp;
            double currentHpInPercent = (currentHp / maxHp) * 100;

            return (int)Math.Round(currentHpInPercent);
        }

        private Color GetColorBasedOnHpPercentage(int percentage)
        {
            if (percentage <= 100 && percentage > 90) return littleDamageColor;
            if (percentage <= 90 && percentage > 75) return middleDamageColor;
            if (percentage <= 75 && percentage > 30) return seriousDamageColor; 
            if (percentage <= 30 && percentage > 0) return worseDamageColor;

            return Color.grey;
        }
    }
}