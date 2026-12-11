using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Scriptable
{
    [CreateAssetMenu(fileName = "Combat Animation Settings", menuName = "Gama/Configuration/Combat Animation Settings")]
    public class CombatAnimationSettings : ScriptableObject
    {
        public AnimationCurve knightMeleeAnimationHalfSwing;

        public AnimationCurve knightMeleeAnimationFullSwing;

        public AnimationCurve spearmanAnimation;

        public float knightMeleeStartBlockMovementTime = 0.8f;
    }
}
