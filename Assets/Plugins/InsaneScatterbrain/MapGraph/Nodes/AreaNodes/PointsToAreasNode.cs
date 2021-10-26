using System;
using System.Collections.Generic;
using InsaneScatterbrain.ScriptGraph;
using UnityEngine;

namespace InsaneScatterbrain.MapGraph
{
    /// <summary>
    /// Converts each point in the points set to its own area.
    /// </summary>
    [ScriptNode("Points To Areas", "Convert"), Serializable]
    public class PointsToAreasNode : ProcessorNode
    {
        [InPort("Points", typeof(Vector2Int[]), true), SerializeReference]
        private InPort pointsIn = null;
        
        [OutPort("Areas", typeof(Area[])), SerializeReference]
        private OutPort areasOut = null;

        /// <inheritdoc cref="ProcessorNode.OnProcess"/>
        protected override void OnProcess()
        {
            var points = pointsIn.Get<Vector2Int[]>();

            var areas = new List<Area>();

            foreach (var point in points)
            {
                var area = new Area(new List<Vector2Int> {point});
                areas.Add(area);
            }

            areasOut.Set(() => areas.ToArray());
        }
        
        public PointsToAreasNode(ScriptGraphGraph graph) : base(graph)
        {
        }
    }
}