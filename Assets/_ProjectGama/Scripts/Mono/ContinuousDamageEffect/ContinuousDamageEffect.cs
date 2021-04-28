using System.Collections;
using UnityEngine;

namespace _ProjectGama.Scripts.Mono.ContinuousDamageEffect
{
    public abstract class ContinuousDamageEffect : MonoBehaviour
    {
        public abstract IEnumerator CreateEffectWithDamage();
    }
}