using System;
using System.Collections.Generic;
using InsaneScatterbrain.DataStructures;
using InsaneScatterbrain.ScriptGraph;
using UnityEngine;

namespace InsaneScatterbrain.MapGraph
{
    /// <summary>
    /// Pairs random positions of each connected area pair in an area graph.
    /// </summary>
    [ScriptNode("Connect Area Graph (Random)", "Areas"), Serializable]
    public class ConnectAreaGraphRandomPointsNode : ProcessorNode
    {
        [InPort("Area Graph", typeof(AreaGraph), true), SerializeReference] 
        private InPort areaGraphIn = null;

        [OutPort("Connected Points", typeof(Pair<Vector2Int>[])), SerializeReference] 
        private OutPort connectedPointsOut = null;

        /// <inheritdoc cref="ProcessorNode.OnProcess"/>
        protected override void OnProcess()
        {
            var areaGraph = areaGraphIn.Get<AreaGraph>();

            var connectedPoints = new List<Pair<Vector2Int>>();
            foreach (var areaPair in areaGraph.Edges)
            {
                var areaA = areaPair.Source;
                var areaB = areaPair.Target;
                
                var randomPointAIndex = Rng.Next(0, areaA.Points.Count);
                var randomPointBIndex = Rng.Next(0, areaB.Points.Count);

                var randomPointA = areaA.Points[randomPointAIndex];
                var randomPointB = areaB.Points[randomPointBIndex];

                connectedPoints.Add(new Pair<Vector2Int>(randomPointA, randomPointB));
            }

            var connectedPointsArray = connectedPoints.ToArray();
            connectedPointsOut.Set(() => connectedPointsArray);
        }

        public ConnectAreaGraphRandomPointsNode(ScriptGraphGraph graph) : base(graph)
        {
        }
    }
}