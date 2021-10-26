using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Scriptable
{
    [CreateAssetMenu(fileName = "Combat Animation Settings", menuName = "Gama/Configuration/Combat Animation Settings")]
    [Title("Combat Animation Settings [developer only]", "Specifies some core combat parameters, such as some animation curves.")]
    public class CombatAnimationSettings : SerializedScriptableObject
    {
        public AnimationCurve knightMeleeAnimationHalfSwing;

        public AnimationCurve knightMeleeAnimationFullSwing;

        public AnimationCurve spearmanAnimation;

        public float knightMeleeStartBlockMovementTime = 0.8f;
    }
}
