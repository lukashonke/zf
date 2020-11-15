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
    public class CombatSettings : SerializedScriptableObject
    {
        public AnimationCurve knightMeleeAnimationHalfSwing;

        public AnimationCurve knightMeleeAnimationFullSwing;

        public AnimationCurve spearmanAnimation;
    }
}
