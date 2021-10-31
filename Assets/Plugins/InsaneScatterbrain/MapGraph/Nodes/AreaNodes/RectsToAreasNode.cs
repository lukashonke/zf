using System;
using System.Linq;
using InsaneScatterbrain.ScriptGraph;
using UnityEngine;

namespace InsaneScatterbrain.MapGraph
{
    /// <summary>
    /// Generates an area for each rectangle in the set that contains all the points within that rectangle.
    /// </summary>
    [ScriptNode("Rectangles To Areas", "Convert"), Serializable]
    public class RectsToAreasNode : ProcessorNode
    {
        [InPort("Rectangles", typeof(RectInt[]), true), SerializeReference] 
        private InPort rectsIn = null;
        
        [OutPort("Areas", typeof(Area[])), SerializeReference] 
        private OutPort areasOut = null;

        /// <inheritdoc cref="ProcessorNode.OnProcess"/>
        protected override void OnProcess()
        {
            var rects = rectsIn.Get<RectInt[]>();

            var areasArray = rects.Select(Area.CreateFromRect).ToArray();

            areasOut.Set(() => areasArray);
        }
        
        public RectsToAreasNode(ScriptGraphGraph graph) : base(graph)
        {
        }
    }
}