using UnityEngine;

namespace InsaneScatterbrain.Extensions
{
    public static class Vector2IntExtensions
    {
        public static Vector2Int RotateAround(this Vector2Int v, Vector2 rotateAround, float angle)
        {
            var vFloat = ((Vector2) v).RotateAround(rotateAround, -angle);

            return new Vector2Int(
                Mathf.RoundToInt(vFloat.x),
                Mathf.RoundToInt(vFloat.y));
        }
    }
}