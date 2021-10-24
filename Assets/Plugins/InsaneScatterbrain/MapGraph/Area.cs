using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace InsaneScatterbrain.MapGraph
{
    /// <summary>
    /// Represents a collection of adjacent points that form a single area.
    /// </summary>
    public class Area
    {
        private readonly List<Vector2Int> points = new List<Vector2Int>();
        private readonly HashSet<Vector2Int> pointSet = new HashSet<Vector2Int>();
        
        /// <summary>
        /// Gets all the points the area consists of.
        /// </summary>
        public IList<Vector2Int> Points => points.AsReadOnly();
        
        private readonly HashSet<Vector2Int> borderPoints = new HashSet<Vector2Int>();
        private readonly Dictionary<Vector2Int, int> numNeighbours = new Dictionary<Vector2Int, int>();

        /// <summary>
        /// Gets all the points on the outer edge of the area.
        /// </summary>
        public IReadOnlyCollection<Vector2Int> BorderPoints => borderPoints;

        /// <summary>
        /// Gets the centroid of the area.
        /// </summary>
        public Vector2Int Centroid { get; private set; }
        
        private Vector2Int centroidTotal = new Vector2Int(0,0);

        public Area()
        {
        }

        /// <summary>
        /// Creates a new area of the given points.
        /// </summary>
        /// <param name="points">The points.</param>
        public Area(IEnumerable<Vector2Int> points)
        {
            pointSet = new HashSet<Vector2Int>(points);
            foreach (var point in pointSet)
            {
                Add(point);
            }
        }
        
        /// <summary>
        /// Create an area from a rectangle.
        /// </summary>
        /// <param name="rect">The rectangle.</param>
        /// <returns>The area.</returns>
        public static Area CreateFromRect(RectInt rect)
        {
            var area = new Area();
            
            for (var x = 0; x < rect.width; ++x)
            {
                for (var y = 0; y < rect.height; ++y)
                {
                    var point = rect.min + new Vector2Int(x, y);
                    area.AddPoint(point);

                    if (x == 0 || x == rect.width - 1 || y == 0 || y == rect.height - 1)
                    {
                        area.borderPoints.Add(point);
                    }
                }
            }

            return area;
        }

        public void Add(Vector2Int point)
        {
            AddPoint(point);
            UpdatePoint(point);
        }

        private void UpdatePoint(Vector2Int point)
        {
            var x = point.x;
            var y = point.y;
            
            var north = new Vector2Int(x, y + 1);
            var south = new Vector2Int(x, y - 1);
            var west = new Vector2Int(x - 1, y);
            var east = new Vector2Int(x + 1, y);

            var neighbourCount = 0;
            if (pointSet.Contains(north)) neighbourCount++;
            if (pointSet.Contains(south)) neighbourCount++;
            if (pointSet.Contains(west)) neighbourCount++;
            if (pointSet.Contains(east)) neighbourCount++;
                
            numNeighbours.Add(point, neighbourCount);

            if (neighbourCount < 4)
            {
                borderPoints.Add(point);
            }
            else if (borderPoints.Contains(point))
            {
                borderPoints.Remove(point);
            }
        }

        /// <summary>
        /// Adds a point to the points list.
        /// </summary>
        /// <param name="point"></param>
        private void AddPoint(Vector2Int point)
        {
            points.Add(point);
            pointSet.Add(point);
            
            // Calculate the new centroid position.
            centroidTotal += point;
            Centroid = centroidTotal / points.Count;
        }

        /// <summary>
        /// Checks whether this area overlaps with another.
        /// </summary>
        /// <param name="other">The other area.</param>
        /// <returns>True if they overlap, false otherwise.</returns>
        public bool Overlaps(Area other)
        {
            foreach (var borderPoint in BorderPoints)
            {
                foreach (var otherBorderPoint in other.BorderPoints)
                {
                    if (borderPoint == otherBorderPoint) return true;
                }
            }

            foreach (var point in Points)
            {
                foreach (var otherPoint in other.Points)
                {
                    if (point == otherPoint) return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Merges this area and another one together, creating a new area object.
        /// </summary>
        /// <param name="other">The other area.</param>
        /// <returns>The merged area.</returns>
        public Area Merge(Area other)
        {
            var mergedPointsSet = new HashSet<Vector2Int>(pointSet);
            mergedPointsSet.UnionWith(other.pointSet);
            return new Area(mergedPointsSet.ToArray());
        }

        public bool Contains(Vector2Int point) => pointSet.Contains(point);
    }
}