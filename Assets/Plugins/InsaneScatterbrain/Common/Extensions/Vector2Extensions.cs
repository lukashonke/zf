using UnityEngine;

namespace InsaneScatterbrain.Extensions
{
    public static class Vector2Extensions
    {
        public static Vector2 RotateAround(this Vector2 v, Vector2 rotateAround, float angle)
        {
            var rotation = Quaternion.Euler(0, 0, angle);
            v -= rotateAround;
            v = rotation * v;
            v += rotateAround;
            return v;
        }
    }
}