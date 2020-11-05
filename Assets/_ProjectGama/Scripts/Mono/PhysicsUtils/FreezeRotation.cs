using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.PhysicsUtils
{
    public class FreezeRotation : MonoBehaviour
    {
        private Quaternion storedRotation;

        public void Start()
        {
            storedRotation = transform.rotation;
        }

        public void LateUpdate()
        {
            transform.rotation = storedRotation;
        }
    }
}
