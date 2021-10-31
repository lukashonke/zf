using System;
using InsaneScatterbrain.ScriptGraph;

namespace InsaneScatterbrain.MapGraph
{
    /// <summary>
    /// Outputs a random integer value.
    /// </summary>
    [ScriptNode("Random Int", "Random"), Serializable]
    [ExplicitInPortTypes(typeof(int)), ExplicitOutPortTypes(typeof(int))]
    public class RandomIntNode : RangeRandomNode<int>
    {
        protected override int GetRandomValue(int minValue, int maxValue)
        {
            return Rng.Next(minValue, maxValue + 1);
        }
        
        public RandomIntNode(ScriptGraphGraph graph) : base(graph)
        {
        }
    }
}