using System;
using System.Collections;
using System.Collections.Generic;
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

        private Dictionary<long, Entity> entities;
        private bool IsEnabled = false;

        void Start()
        {
            GameObject go = GameObject.Find("DamageView");
            go.SetActive(true);
        }

        public void DamageViewClick()
        {
            Debug.Log("User clicked on DameStateView button.");
            if(this.IsEnabled)
            {
                StopCoroutine(EnableView());
                this.DisableView();
            }
            else
            {
                StartCoroutine(EnableView());

            }
        }

        private IEnumerator EnableView()
        {
            Debug.Log("Damage View is enabled");
            this.IsEnabled = true;

            // enabling of view
         
                this.entities = GetAllEntities();
                foreach (var valuePair in this.entities)
                {
                    var hpInPercent = GetCurrentHpInPercent(valuePair.Value);
                    var colorToAdd = GetColorBasedOnHpPercentage(hpInPercent);

                    ChangeColor(valuePair.Value, colorToAdd);
                    yield return null;
            }

                
            
        }

        private void DisableView()
        {
            Debug.Log("Damage View is disabled");
            this.IsEnabled = false;

            this.entities = GetAllEntities();
            foreach (var entity in this.entities)
            {
                ChangeColor(entity.Value, Color.white);
            }
        }

        private void ChangeColor(Entity entity, Color toColor)
        {
            if (entity.SpriteRenderer != null)
            {
                entity.SpriteRenderer.color = toColor;
            }
        }

        private static Dictionary<long, Entity> GetAllEntities()
        {
           //var allEntities = GameObject.FindObjectsOfType<Entity>();
           var allEntities = GameobjectHolder.Instance.references;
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