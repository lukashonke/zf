using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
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

        [SerializeField] [Tooltip("Number of processed damage levels of entities per frame")]
        public int updatesPerFrame = 10;

        private List<Entity> entities;
        private bool IsEnabled = false; // Indicates if this damage view is enabled or not

        /// <summary>
        /// The method enable (or disable) view of damage level of all entities on scene. 
        /// </summary>
        public void DamageViewAction()
        {
            if(this.IsEnabled) 
            {
                this.DisableView();
                gameObject.SetActive(false);
            }
            else
            {
                gameObject.SetActive(true);
                StartCoroutine(EnableView());
            }
        }

        #region Privates
        private IEnumerator EnableView()
        {
            this.IsEnabled = true;
            int updates = 0;

            while (this.IsEnabled)
            {
                this.entities = GetAllEntities();
                foreach (var valuePair in this.entities)
                {
                    updates++;
                    if (updates >= this.updatesPerFrame)
                    {
                        updates = 0;
                        yield return null;
                    }

                    var hpInPercent = GetCurrentHpInPercent(valuePair);
                    var colorToAdd = GetColorBasedOnHpPercentage(hpInPercent);

                    ChangeColor(valuePair, colorToAdd);
                }
            }
        }

        private void DisableView()
        {
            this.IsEnabled = false;

            this.entities = GetAllEntities();
            foreach (var entity in this.entities)
            {
                ChangeColor(entity, Color.white);
            }
        }

        private void ChangeColor(Entity entity, Color toColor)
        {
            if (entity.SpriteRenderer != null)
            {
                entity.SpriteRenderer.color = toColor;
            }
        }

        private List<Entity> GetAllEntities()
        {
            var allEntities = GameobjectHolder.Instance.references.Values;
            return allEntities.ToList();
        }

        private int GetCurrentHpInPercent(Entity entity)
        {
            float maxHp = entity.maxHp;
            float currentHp = entity.hp;

            if (maxHp == 0) return 0; // If entity doesn't have maximum health, return 0 percent.
            if (currentHp < 0) return 0; // Entities can have negative health. In that case return 0 percent. 

            double currentHpInPercent = (currentHp / maxHp) * 100;

            return (int)Math.Round(currentHpInPercent);
        }

        private Color GetColorBasedOnHpPercentage(int percentage)
        {
            if (percentage <= 100 && percentage > 90) return littleDamageColor;
            if (percentage <= 90 && percentage > 75) return middleDamageColor;
            if (percentage <= 75 && percentage > 30) return seriousDamageColor;
            if (percentage <= 30 && percentage > 0) return worseDamageColor;

            return defaultColor;
        }
        #endregion
    }
}