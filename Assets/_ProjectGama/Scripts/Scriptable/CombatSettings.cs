using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Scriptable
{
    [CreateAssetMenu(fileName = "Combat Settings", menuName = "Gama/Configuration/Combat Settings")]
    [Title("Combat Settings [developer only]", "Specifies some core combat parameters, such as some animation curves. Will be made OBSOLETE.")]
    public class CombatSettings : SerializedScriptableObject
    {
        public AnimationCurve knightMeleeAnimationHalfSwing;

        public AnimationCurve knightMeleeAnimationFullSwing;

        public AnimationCurve spearmanAnimation;
    }
}
