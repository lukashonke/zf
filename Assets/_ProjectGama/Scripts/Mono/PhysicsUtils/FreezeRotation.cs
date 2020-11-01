using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.PhysicsUtils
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
