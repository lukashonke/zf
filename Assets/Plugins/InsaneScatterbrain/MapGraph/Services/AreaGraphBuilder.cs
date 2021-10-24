using System;
using System.Collections.Generic;
using MIConvexHull;

namespace InsaneScatterbrain.MapGraph
{
    /// <summary>
    /// Builder to create connected area graphs of lists of areas.
    /// </summary>
    public class AreaGraphBuilder
    {
        private class AreaVertex : IVertex
        {
            public Area Area { get; }
            
            public AreaVertex(Area area)
            {
                Area = area;
                var point = area.Centroid;
                Position = new[] { (double)point.x, point.y};
            }

            public double[] Position { get; }
        }

        /// <summary>
        /// Builds a connected area graph from a list of areas.
        /// </summary>
        /// <param name="areas">The areas.</param>
        /// <returns>The connected area graph.</returns>
        public AreaGraph BuildGraph(IList<Area> areas)
        {
            var graph = new AreaGraph();
            if (areas.Count == 0) return graph;
            
            var triangulationVertices = new List<AreaVertex>();

            foreach (var area in areas)
            {
                graph.AddVertex(area);
                triangulationVertices.Add(new AreaVertex(area));
            }

            // For 3 or less areas, just connected them together here, triangulation is overkill (and will even throw an exception)
            switch (areas.Count)
            {
                case 1:
                    return graph;
                case 2:
                    graph.AddEdge(new AreaGraphEdge(areas[0], areas[1]));
                    return graph;
                case 3:
                    graph.AddEdge(new AreaGraphEdge(areas[0], areas[1]));
                    graph.AddEdge(new AreaGraphEdge(areas[1], areas[2]));
                    graph.AddEdge(new AreaGraphEdge(areas[2], areas[0]));
                    return graph;
            }

            ITriangulation<AreaVertex, DefaultTriangulationCell<AreaVertex>> result;
            try
            {
                result = Triangulation.CreateDelaunay(triangulationVertices);
            }
            catch (Exception e) when (
                e is ConvexHullGenerationException ||
                e is IndexOutOfRangeException ||
                e is NullReferenceException)
            {
                // This is a workaround for a bug in the MIConvexHull library: https://github.com/DesignEngrLab/MIConvexHull/issues/30
                // This exception seems to occur with sets of 4 vertices that create a perfect square.
                // To work around this issue, shift the first vertex a bit and try again.
                // The same workaround also works for sporadic IndexOutOfRangeExceptions. (#270)
                // A NullReferenceException occurs when triangulation isn't possible, with the set of points, for
                // example, when all points have the exact same x or y position. This workaround fixes that issue as well.
                triangulationVertices[0].Position[0] += .05;
                result = Triangulation.CreateDelaunay(triangulationVertices);
            }

            // The resulting cells are used to create the area graphs edges.
            foreach (var cell in result.Cells)
            {
                var cellVertices = cell.Vertices;
                graph.AddEdge(new AreaGraphEdge(cellVertices[0].Area, cellVertices[1].Area));
                graph.AddEdge(new AreaGraphEdge(cellVertices[1].Area, cellVertices[2].Area));
                graph.AddEdge(new AreaGraphEdge(cellVertices[2].Area, cellVertices[0].Area));
            }

            return graph;
        }
    }
}