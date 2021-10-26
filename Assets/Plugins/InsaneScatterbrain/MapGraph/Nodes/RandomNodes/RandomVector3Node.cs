using System;
using InsaneScatterbrain.ScriptGraph;
using UnityEngine;

namespace InsaneScatterbrain.MapGraph
{
    /// <summary>
    /// Outputs a random Vector3 value.
    /// </summary>
    [ScriptNode("Random Vector3", "Random"), Serializable]
    [ExplicitInPortTypes(typeof(Vector3)), ExplicitOutPortTypes(typeof(Vector3))]
    public class RandomVector3Node : RangeRandomNode<Vector3>
    {
        protected override Vector3 GetRandomValue(Vector3 minValue, Vector3 maxValue)
        {
            return new Vector3(
                Rng.NextFloat(minValue.x, maxValue.x + 1), 
                Rng.NextFloat(minValue.y, maxValue.y + 1),
                Rng.NextFloat(minValue.z, maxValue.z + 1));
        }
        
        public RandomVector3Node(ScriptGraphGraph graph) : base(graph)
        {
        }
    }
}