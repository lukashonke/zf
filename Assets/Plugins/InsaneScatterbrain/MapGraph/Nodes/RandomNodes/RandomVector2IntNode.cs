using System;
using InsaneScatterbrain.ScriptGraph;
using UnityEngine;

namespace InsaneScatterbrain.MapGraph
{
    /// <summary>
    /// Outputs a random Vector2Int value.
    /// </summary>
    [ScriptNode("Random Vector2Int", "Random"), Serializable]
    [ExplicitInPortTypes(typeof(Vector2Int)), ExplicitOutPortTypes(typeof(Vector2Int))]
    public class RandomVector2IntNode : RangeRandomNode<Vector2Int>
    {
        protected override Vector2Int GetRandomValue(Vector2Int minValue, Vector2Int maxValue)
        {
            return new Vector2Int(
                Rng.Next(minValue.x, maxValue.x + 1), 
                Rng.Next(minValue.y, maxValue.y + 1));
        }
        
        public RandomVector2IntNode(ScriptGraphGraph graph) : base(graph)
        {
        }
    }
}