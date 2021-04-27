using System.Collections;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.DamageCustomEffects
{
    public abstract class ContinuousDamageEffect : MonoBehaviour
    {
        public abstract IEnumerator CreateEffectWithDamage();
    }
}