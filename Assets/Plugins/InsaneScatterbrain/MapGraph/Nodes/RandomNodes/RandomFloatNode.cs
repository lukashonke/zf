using System;
using InsaneScatterbrain.ScriptGraph;

namespace InsaneScatterbrain.MapGraph
{
    /// <summary>
    /// Outputs a random float value.
    /// </summary>
    [ScriptNode("Random Float", "Random"), Serializable]
    [ExplicitInPortTypes(typeof(float)), ExplicitOutPortTypes(typeof(float))]
    public class RandomFloatNode : RangeRandomNode<float>
    {
        protected override float GetRandomValue(float minValue, float maxValue)
        {
            return Rng.NextFloat(minValue, maxValue);
        }
        
        public RandomFloatNode(ScriptGraphGraph graph) : base(graph)
        {
        }
    }
}