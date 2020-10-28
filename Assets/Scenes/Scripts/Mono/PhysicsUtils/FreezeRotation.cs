using UnityEngine;

namespace Assets.Scenes.Scripts.Mono.PhysicsUtils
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
