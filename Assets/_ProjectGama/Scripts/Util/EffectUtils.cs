using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Util
{
    public static class EffectUtils
    {
        public static IEnumerator Flicker(SpriteRenderer renderer, Color initialColor, Color flickerColor, float flickerSpeed, float flickerDuration)
        {
            if (renderer == null)
            {
                yield break;
            }

            if (initialColor == flickerColor)
            {
                yield break;
            }

            float flickerStop = Time.time + flickerDuration;

            var flickerSpeedWait = new WaitForSeconds(flickerSpeed);

            while (Time.time < flickerStop)
            {
                SetColor(renderer, flickerColor);
                yield return flickerSpeedWait;
                SetColor(renderer, initialColor);
                yield return flickerSpeedWait;
            }

            SetColor(renderer, initialColor);
        }

        private static void SetColor(SpriteRenderer renderer, Color color)
        {
            renderer.material.color = color;
        }
    }
}
