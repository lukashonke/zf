using System;
using InsaneScatterbrain.ScriptGraph;

namespace InsaneScatterbrain.MapGraph
{
    /// <summary>
    /// Outputs random boolean value.
    /// </summary>
    [ScriptNode("Random Bool", "Random"), Serializable]
    [ExplicitOutPortTypes(typeof(bool))]
    public class RandomBoolNode : RandomNode<bool>
    {
        protected override bool GetRandomValue() => Rng.Next(0, 2) == 1;
        
        public RandomBoolNode(ScriptGraphGraph graph) : base(graph)
        {
        }
    }
}