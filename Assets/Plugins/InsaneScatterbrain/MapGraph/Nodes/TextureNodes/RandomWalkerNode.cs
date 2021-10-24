using System;
using System.Collections.Generic;
using InsaneScatterbrain.Extensions;
using InsaneScatterbrain.ScriptGraph;
using UnityEngine;

namespace InsaneScatterbrain.MapGraph
{
    /// <summary>
    /// Uses a random walk algorithm to draw a random path onto a texture.
    /// </summary>
    [ScriptNode("Random Walker", "Textures"), Serializable]
    public class RandomWalkerNode : ProcessorNode
    {
        [InPort("Texture", typeof(TextureData), true), SerializeReference]
        private InPort textureIn = null;
        
        [InPort("Fill Percentage", typeof(float), true), SerializeReference]
        private InPort fillPercentageIn = null;
        
        [InPort("Start", typeof(Vector2Int)), SerializeReference]
        private InPort startIn = null;

        [InPort("Color", typeof(Color32)), SerializeReference]
        private InPort colorIn = null;
        
        [InPort("Carve Radius", typeof(int)), SerializeReference]
        private InPort radiusIn = null;
        
        
        [OutPort("Texture", typeof(TextureData)), SerializeReference]
        private OutPort textureOut = null;

        private List<Vector2Int> validNextPoints;
        private List<Vector2Int> availableBorderPoints;
        private int width;
        private int height;
        private Vector2Int currentPoint;
        private Area area;

        private TextureData textureData;
        public TextureData TextureData => textureData;


        private bool IsValidNextPoint(Vector2Int point)
        {
            if (point.x < 0 || point.x >= width) return false;
            if (point.y < 0 || point.y >= height) return false;
            if (area.Contains(point)) return false;
            return true;
        }
        
        private Vector2Int Next()
        {
            var north = new Vector2Int(currentPoint.x, currentPoint.y + 1);
            var south = new Vector2Int(currentPoint.x, currentPoint.y - 1);
            var west = new Vector2Int(currentPoint.x - 1, currentPoint.y);
            var east = new Vector2Int(currentPoint.x + 1, currentPoint.y);

            validNextPoints.Clear();
            if (IsValidNextPoint(north)) validNextPoints.Add(north);
            if (IsValidNextPoint(south)) validNextPoints.Add(south);
            if (IsValidNextPoint(west)) validNextPoints.Add(west);
            if (IsValidNextPoint(east)) validNextPoints.Add(east);
            
            if (validNextPoints.Count < 1) return -Vector2Int.one;

            var index = Rng.Next(validNextPoints.Count);

            return validNextPoints[index];
        }
        
        protected override void OnProcess()
        {
            textureData = textureIn.Get<TextureData>().Clone();
            width = textureData.Width;
            height = textureData.Height;

            var radius = radiusIn.IsConnected ? radiusIn.Get<int>() : 1;
            
            var fillPercentage = fillPercentageIn.Get<float>();
            currentPoint = startIn.IsConnected
                ? startIn.Get<Vector2Int>()
                : new Vector2Int(width / 2, height / 2);

            var color = colorIn.Get<Color32>();

            var numPointsToFill = width * height / 100f * fillPercentage;

            area = new Area();
            area.Add(currentPoint);
            
            validNextPoints = new List<Vector2Int>();
            availableBorderPoints = new List<Vector2Int>();

            Vector2Int[] circlePoints = null;
            if (radius > 1)
            {
                circlePoints = TrigMath.CalculateAllPointsWithinCircle(radius);
            }
            
            while (area.Points.Count < numPointsToFill)
            {
                currentPoint = Next();
                if (currentPoint != -Vector2Int.one)
                {
                    if (circlePoints == null)
                    {
                        area.Add(currentPoint);
                        continue;
                    }

                    foreach (var circlePoint in circlePoints)
                    {
                        var worldCirclePoint = currentPoint + circlePoint;
                        
                        if (!IsValidNextPoint(worldCirclePoint)) continue;
                        
                        area.Add(worldCirclePoint);
                    }
                }
                
                availableBorderPoints.Clear();
                availableBorderPoints.AddRange(area.BorderPoints);
                availableBorderPoints.Shuffle(Rng);

                foreach (var borderPoint in availableBorderPoints)
                {
                    currentPoint = borderPoint;
                    currentPoint = Next();

                    if (currentPoint != -Vector2Int.one) break;
                }
                
                if (currentPoint == -Vector2Int.one)
                {
                    break;
                }
                
                area.Add(currentPoint);
            }
            
            textureData.DrawArea(area, color);
            textureOut.Set(() => textureData);
        }
        
        public RandomWalkerNode(ScriptGraphGraph graph) : base(graph)
        {
        }
    }
}