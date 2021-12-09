using System;
using Unity.Mathematics;

namespace Assets._ProjectGama.Scripts.Mono.UI
{
    public static class Float3Extensions
    {
        public static float3 MoveTowards(float3 current, float3 target, float maxDistanceDelta)
        {
            float deltaX = target.x - current.x;
            float deltaY = target.y - current.y;
            float sqdist = deltaX * deltaX + deltaY * deltaY;
            if (sqdist == 0 || sqdist <= maxDistanceDelta * maxDistanceDelta)
                return target;
            var dist = (float)Math.Sqrt(sqdist);
            return new float3(current.x + deltaX / dist * maxDistanceDelta,
                current.y + deltaY / dist * maxDistanceDelta,
                0);
        }
    }
}