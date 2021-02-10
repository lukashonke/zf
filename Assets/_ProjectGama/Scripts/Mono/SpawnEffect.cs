using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono
{
    public class SpawnEffect : MonoBehaviour
    {
        [SerializeField]
        public ParticleSystem effect;

        public float effectDuration = 2f;

        public void PlaySpawnEffect()
        {
            if (effect != null) StartCoroutine(this.PlayEffect());
        }

        private IEnumerator PlayEffect()
        {
            effect.Play(true);
            float counter = 0;
            while (counter < effectDuration)
            {
                counter++;
                yield return null;
            }

            yield return null;
        }
    }
}