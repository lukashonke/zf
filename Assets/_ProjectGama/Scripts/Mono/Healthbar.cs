using System;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono
{
    /// <summary>
    /// Healthbar of entity
    /// TODO replace with generic StatusBar
    /// </summary>
    public class Healthbar : MonoBehaviour
    {
        public int maxHealth;
        public int curHealth;

        public int maxArmor;
        public int curArmor;

        private GameObject healthbarSprite;
        private SpriteRenderer healthbarSpriteRenderer;
        private GameObject healthGo;

        private bool healthbarSpriteVisible;

        // how much HP to show hp bar (percent to max hp)
        public float displayThresholdPercent = 0.99f;
        public bool forceDraw = false;

        private float offsetY;
        private float offsetX;

        // Use this for initialization
        void Awake () 
        {
            var hbs = this.gameObject.GetChildrenWithName("Healthbar");

            if (hbs.Length == 0)
            {
                if (this.gameObject.transform.parent != null)
                {
                    hbs = this.gameObject.transform.parent.gameObject.GetChildrenWithName("Healthbar");
                }
            }

            if (hbs.Length > 0)
            {
                healthbarSprite = hbs[0].gameObject;

                foreach (Transform t in healthbarSprite.transform)
                {
                    if (t.gameObject.name == "Health")
                    {
                        healthGo = t.gameObject;
                    }
                }

                healthbarSprite.SetActive(false);
                healthbarSpriteRenderer = healthGo.GetComponent<SpriteRenderer>();
                healthbarSpriteVisible = false;

                healthbarSprite.transform.parent = null;//this.gameObject.transform.parent;

                healthbarSprite.transform.rotation = Quaternion.identity;

                offsetX = -healthbarSprite.transform.localScale.x;
                offsetY = Math.Abs((healthbarSprite.transform.position - this.gameObject.transform.position).magnitude);
            }
        }
   
        void LateUpdate()
        {
            if (healthbarSpriteVisible)
            {
                this.healthbarSprite.transform.position =
                    this.gameObject.transform.position + new Vector3(offsetX, offsetY, 0);
            }
        }

        public void DeleteMe()
        {
            if (this.healthbarSprite != null)
            {
                Destroy(this.healthbarSprite);
            }
        }

        public void SetMaxHp(int hp)
        {
            this.maxHealth = hp;
            Recalculate();
        }

        public void SetHp(int hp)
        {
            this.curHealth = hp;
            //LimitCurrentHealth();
            Recalculate();
        }

        public void SetArmor(int armor)
        {
            this.curArmor = armor;
            //LimitCurrentHealth();
            Recalculate();
        }

        public void SetMaxArmor(int armor)
        {
            maxArmor = armor;
            Recalculate();
        }

        void Recalculate()
        {
            if (healthbarSprite == null) return;

            const bool alwaysDisplayArmor = true;

            bool displayingArmor = curArmor > 0;

            int value = displayingArmor ? curArmor : curHealth;
            int maxValue = displayingArmor ? maxArmor : maxHealth;

            if(displayingArmor) healthbarSpriteRenderer.color = Color.yellow;
            else healthbarSpriteRenderer.color = Color.red;

            bool makeInvisible = false;
            bool makeVisible = false;

            if (!forceDraw && (value == maxValue || value <= 0) && (!displayingArmor || !alwaysDisplayArmor))
            {
                makeInvisible = true;
            }
            else
            {
                var valuePercent = value / (float)maxValue;

                if (valuePercent <= displayThresholdPercent || forceDraw || (displayingArmor && alwaysDisplayArmor))
                {
                    makeVisible = true;
                }
                else
                {
                    makeInvisible = true;
                }
            }
            
            if (makeVisible)
            {
                if (!healthbarSpriteVisible)
                {
                    healthbarSpriteVisible = true;
                    healthbarSprite.SetActive(true);
                }

                var scale = (value / (float)maxValue) * 1f;

                healthGo.transform.localScale = new Vector3(scale, 1, 1);

                return;
            }

            if(makeInvisible)
            {
                healthbarSprite.SetActive(false);
                healthbarSpriteVisible = false;
            }
        }
   
        public void LimitCurrentHealth() 
        {
            if (curHealth < 0)
                curHealth = 0;
       
            if (curHealth > maxHealth)
                curHealth = maxHealth;
       
            if(maxHealth < 1)
                maxHealth = 1;
        }
    }
}