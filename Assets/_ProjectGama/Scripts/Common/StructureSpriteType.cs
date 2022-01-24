using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Common
{
    public enum StructureSpriteType
    {
        LineHorizontal,
        LineVertical,
        TurnLU,
        TurnRU,
        TurnRD,
        TurnLD,
        ThreeSectionU,
        ThreeSectionR,
        ThreeSectionL,
        ThreeSectionD,
        FourSection,
        TrapOnTop
    }

    [Serializable]
    public class DynamicStructureSprite
    {
        public Sprite sprite;
        public float rotation;
    }
}
