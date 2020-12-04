using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Scriptable;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono
{
    public class DropShadow : MonoBehaviour
    {
        public ShadowType shadowType;

        [Button("Recalculate shadow")]
        public void RecalculateShadow()
        {
            var pos = Gamesystem.Instance.visualSettings.shadowPosition[shadowType];
            var color = Gamesystem.Instance.visualSettings.shadowColor[shadowType];

            gameObject.transform.localPosition = pos;
            GetComponent<SpriteRenderer>().color = color;
        }

        public void Awake()
        {
            RecalculateShadow();
        }
    }
}
