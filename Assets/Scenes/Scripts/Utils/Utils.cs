using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scenes.Scripts.Utils
{
    public static class Utils
    {
        public static Vector3 GetMousePosition()
        {
            var v = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            return new Vector3(v.x, v.y);
        }

        public static float Dist(Vector3 x, Vector3 y)
        {
            return (x - y).sqrMagnitude;
        }

        public static Vector3 GetHeading(Transform transform)
        {
            float angleRad = (transform.rotation.eulerAngles.z + 90) * Mathf.Deg2Rad;
            return new Vector3(Mathf.Cos(angleRad), Mathf.Sin(angleRad), 0);
        }

        public static Vector3 GetDirectionVector(Vector3 from, Vector3 to)
        {
            return from - to;
        }

        public static Quaternion GetRotationToDirectionVector(Vector3 vector)
        {
            return Quaternion.LookRotation(vector, Vector3.forward);
        }
    }
}
