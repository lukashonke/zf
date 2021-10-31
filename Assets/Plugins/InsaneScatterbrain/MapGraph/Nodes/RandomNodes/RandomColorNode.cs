using System;
using InsaneScatterbrain.ScriptGraph;
using UnityEngine;

namespace InsaneScatterbrain.MapGraph
{
    /// <summary>
    /// Outputs a random color.
    /// </summary>
    [ScriptNode("Random Color", "Random"), Serializable]
    [ExplicitOutPortTypes(typeof(Color32))]
    public class RandomColorNode : RandomNode<Color32>
    {
        protected override Color32 GetRandomValue() => Rng.NextColor();
        
        public RandomColorNode(ScriptGraphGraph graph) : base(graph)
        {
        }
    }
}