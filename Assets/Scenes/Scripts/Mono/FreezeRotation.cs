using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono
{
    public class FreezeRotation : MonoBehaviour
    {
        private Quaternion selectedIndicatorRotation;

        public void Start()
        {
            selectedIndicatorRotation = transform.rotation;
        }

        public void LateUpdate()
        {
            transform.rotation = selectedIndicatorRotation;
        }
    }
}
