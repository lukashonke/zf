using System;
using InsaneScatterbrain.ScriptGraph;
using UnityEngine;

namespace InsaneScatterbrain.MapGraph
{
    /// <summary>
    /// Outputs a random Vector3Int value.
    /// </summary>
    [ScriptNode("Random Vector3Int", "Random"), Serializable]
    [ExplicitInPortTypes(typeof(Vector3Int)), ExplicitOutPortTypes(typeof(Vector3Int))]
    public class RandomVector3IntNode : RangeRandomNode<Vector3Int>
    {
        protected override Vector3Int GetRandomValue(Vector3Int minValue, Vector3Int maxValue)
        {
            return new Vector3Int(
                Rng.Next(minValue.x, maxValue.x + 1), 
                Rng.Next(minValue.y, maxValue.y + 1),
                Rng.Next(minValue.z, maxValue.z + 1));
        }
        
        public RandomVector3IntNode(ScriptGraphGraph graph) : base(graph)
        {
        }
    }
}