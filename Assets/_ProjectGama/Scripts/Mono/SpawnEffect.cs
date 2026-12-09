using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono
{
    public class SpawnEffect : MonoBehaviour
    {
        /// <summary>
        /// Method that will play effect just once (disable effect loop) and destroy itself.
        /// </summary>
        public void PlaySpawnEffect()
        {
            effect = GetComponentInChildren<ParticleSystem>();
            if (effect != null)
            {
                this.PlayEffect();
            }
            else
            {
                Debug.LogWarning($"SpawnEffect doesn't have ParticleSystem in children");
            }
        }

        /// <summary>
        /// Method will play effect for effectDuration time and than destroy itself. Doesn't enable loop! 
        /// </summary>
        public void PlaySpawnEffect(float effectDuration)
        {
            effect = GetComponentInChildren<ParticleSystem>();
            if (effect != null)
            {
                StartCoroutine(this.PlayEffect(effectDuration));
            }
            else
            {
                Debug.LogWarning($"SpawnEffect doesn't have ParticleSystem in children");
            }
        }

        #region Privates
        private ParticleSystem effect;

        private void PlayEffect()
        {
            var main = effect.main;
            main.loop = false;
            var duration = main.duration;
            effect.Play(true);
            this.DestroyItself(duration);
        }

        private IEnumerator PlayEffect(float effectDuration)
        {
            effect.Play(true);
            float counter = 0;
            while (counter < effectDuration)
            {
                counter++;
                yield return null;
            }

            this.DestroyItself();
            yield return null;
        }

        private void DestroyItself()
        {
            Destroy(this.gameObject);
        }

        private void DestroyItself(float timer)
        {
            Destroy(this.gameObject, timer);
        }
        #endregion
    }
}