using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.PhysicsUtils
{
    public class BlinkChangeSize : MonoBehaviour
    {
        public float maxScale = 1.1f;
        public float minScale = 0.9f;
        public float scaleChangePerSecond = 0.2f;
        
        private float currentScale;
        private bool increasing = true;

        public void Start()
        {
            currentScale = transform.localScale.x;
        }

        public void Update()
        {
            if (increasing)
            {
                currentScale += scaleChangePerSecond * Time.deltaTime;

                if (currentScale >= maxScale)
                {
                    increasing = false;
                }
            }
            else
            {
                currentScale -= scaleChangePerSecond * Time.deltaTime;

                if (currentScale <= minScale)
                {
                    increasing = true;
                }
            }

            currentScale = Mathf.Clamp(currentScale, minScale, maxScale);

            this.transform.localScale = new Vector3(currentScale, currentScale, 1);
        }
    }
}
