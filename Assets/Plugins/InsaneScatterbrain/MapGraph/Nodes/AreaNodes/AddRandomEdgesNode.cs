using System;
using InsaneScatterbrain.Extensions;
using InsaneScatterbrain.ScriptGraph;
using UnityEngine;

namespace InsaneScatterbrain.MapGraph
{
    /// <summary>
    /// Takes random edges from the source graph and adds them to the area graph.
    /// </summary>
    [ScriptNode("Add Random Edges", "Areas"), Serializable]
    public class AddRandomEdgesNode : ProcessorNode
    {
        [InPort("Area Graph" ,typeof(AreaGraph), true), SerializeReference] 
        private InPort areaGraphIn = null;
        
        [InPort("Edges" ,typeof(AreaGraphEdge[]), true), SerializeReference] 
        private InPort edgesIn = null;
        
        [InPort("Percentage" ,typeof(float)), SerializeReference] 
        private InPort percentageIn = null;
        
        
        [OutPort("Area Graph", typeof(AreaGraph)), SerializeReference] 
        private OutPort areaGraphOut = null;
        
        
        private AreaGraph areaGraph;
        
        /// <summary>
        /// Gets the latest area graph result.
        /// </summary>
        public AreaGraph AreaGraph => areaGraph;
        

        protected override void OnProcess()
        {
            areaGraph = areaGraphIn.Get<AreaGraph>().Clone();
            
            var edges = edgesIn.Get<AreaGraphEdge[]>();
            var percentage = percentageIn.Get<float>();

            var numOfEdgesToAdd = Mathf.RoundToInt(edges.Length / 100f * percentage);
            edges.Shuffle(Rng);

            for (var i = 0; i < numOfEdgesToAdd; ++i)
            {
                areaGraph.AddEdge(edges[i]);
            }

            areaGraphOut.Set(() => areaGraph);
        }
        
        public AddRandomEdgesNode(ScriptGraphGraph graph) : base(graph) { }
    }
}