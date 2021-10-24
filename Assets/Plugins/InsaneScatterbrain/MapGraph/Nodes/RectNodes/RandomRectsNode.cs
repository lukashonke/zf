using System;
using System.Collections.Generic;
using InsaneScatterbrain.Extensions;
using InsaneScatterbrain.ScriptGraph;
using UnityEngine;

namespace InsaneScatterbrain.MapGraph
{
    /// <summary>
    /// Creates random rectangles within the given bounds.
    /// </summary>
    [ScriptNode("Random Rectangles", "Rectangles"), Serializable]
    public class RandomRectsNode : ProcessorNode
    {
        [InPort("Size", typeof(Vector2Int), true), SerializeReference] 
        private InPort sizeIn = null;
        
        [InPort("Mask", typeof(Mask)), SerializeReference] 
        private InPort maskIn = null;
        
        /// <summary>
        /// How much of the bounds should approximately be filled with rectangles.
        /// </summary>
        [InPort("Fill Percentage", typeof(float), true), SerializeReference] 
        private InPort fillPercentageIn = null;
        
        [InPort("Max. Rectangles", typeof(int)), SerializeReference] 
        private InPort maxRectsIn = null;
        
        [InPort("Min. Width", typeof(int), true), SerializeReference] 
        private InPort minWidthIn = null;
        
        [InPort("Max. Width", typeof(int), true), SerializeReference] 
        private InPort maxWidthIn = null;
        
        [InPort("Min. Height", typeof(int), true), SerializeReference] 
        private InPort minHeightIn = null;
        
        [InPort("Max. Height", typeof(int), true), SerializeReference] 
        private InPort maxHeightIn = null;
        
        [InPort("Overlap?", typeof(bool)), SerializeReference] 
        private InPort overlapIn = null;
        
        
        [OutPort("Rectangles", typeof(RectInt[])), SerializeReference]
        private OutPort rectsOut = null;
        
        [OutPort("Mask", typeof(Mask)), SerializeReference]
        private OutPort maskOut = null;
        
        
        private Vector2Int bounds;
        private RectInt[] rects;
        
#if UNITY_EDITOR
        /// <summary>
        /// Gets the latest provided bounds. Only available in the editor.
        /// </summary>
        public Vector2Int Bounds => bounds;
        
        /// <summary>
        /// Gets the latest generated rectangles. Only available in the editor.
        /// </summary>
        public RectInt[] Rects => rects;
#endif

        /// <inheritdoc cref="ProcessorNode.OnProcess"/>
        protected override void OnProcess()
        {
            bounds = sizeIn.Get<Vector2Int>();

            var mask = maskIn.Get<Mask>();
            
            var minWidth = minWidthIn.Get<int>();
            var maxWidth = maxWidthIn.Get<int>();
            
            var minHeight = minHeightIn.Get<int>();
            var maxHeight = maxHeightIn.Get<int>();

            var fillPercentage = fillPercentageIn.Get<float>();
            var maxPlacements = maxRectsIn.Get<int>();
            
            var overlap = overlapIn.Get<bool>();
            
            var rectsList = new List<RectInt>();
            
            var width = bounds.x;
            var height = bounds.y;
            
            if (mask == null)
            {
                mask = new Mask();
                for (var i = 0; i < width * height; ++i)
                {
                    mask.UnmaskPoint(i);
                }
            }
            else
            {
                mask = mask.Clone();
            }
            
            var unmaskedPointsList = new List<int>();
            unmaskedPointsList.AddRange(mask.UnmaskedPoints);
            unmaskedPointsList.Shuffle(Rng);
            
            var numOfPoints = Mathf.RoundToInt(unmaskedPointsList.Count / 100f * fillPercentage);

            var points = new Stack<int>(unmaskedPointsList);
            var pointsFilled = new HashSet<Vector2Int>();

            while (points.Count > 0)
            {
                var rectWidth = Rng.Next(minWidth, maxWidth + 1);
                var rectHeight = Rng.Next(minHeight, maxHeight + 1);
                
                var point = points.Pop();
                
                if (mask.IsPointMasked(point)) continue;

                var x = point % width;
                var y = point / width;
                
                var rect = new RectInt(x, y, rectWidth, rectHeight);
                
                // Rectangle would be out of bounds, try with another point.
                if (rect.xMax - 1 >= bounds.x || rect.yMax - 1 >= bounds.y) continue;

                var validRect = true;

                // Check if the rectangle can be placed at the randomly gotten position.
                foreach (var rectPoint in rect.allPositionsWithin)
                {
                    var pointIndex = rectPoint.y * width + rectPoint.x;
                    if (!mask.IsPointMasked(pointIndex)) continue;

                    validRect = false;
                    break;
                }

                if (!validRect) continue;
                
                rectsList.Add(rect);

                if (!overlap)
                {
                    // If rectangles shouldn't overlap, add the points to the mask.
                    foreach (var rectPoint in rect.allPositionsWithin)
                    {
                        var pointIndex = rectPoint.y * width + rectPoint.x;
                        mask.MaskPoint(pointIndex);
                    }
                }
                
                // If a max. number of rectangles is provided, quit placing them if the max. number is reached.
                if (maxRectsIn.IsConnected && rectsList.Count >= maxPlacements) break;
            
                if (!overlap)
                {
                    numOfPoints -= rect.width * rect.height;
                }
                else
                {
                    foreach (var rectPoint in rect.allPositionsWithin)
                    {
                        if (pointsFilled.Contains(rectPoint)) continue;
                        
                        numOfPoints--;
                        pointsFilled.Add(rectPoint);
                    }
                }
            
                if (numOfPoints <= 0) break;
            }

            if (overlap)
            {
                // If rectangles can overlap, wait with updating the mask until all rectangles have been created,
                // so they don't interfere with the placement process (meaning they won't overlap).
                foreach (var rect in rectsList)
                {
                    foreach (var rectPoint in rect.allPositionsWithin)
                    {
                        var pointIndex = rectPoint.y * width + rectPoint.x;
                        mask.MaskPoint(pointIndex);
                    }
                }
            }

            rects = rectsList.ToArray();

            rectsOut.Set(() => rects);
            maskOut.Set(() => mask);
        }
        
        public RandomRectsNode(ScriptGraphGraph graph) : base(graph)
        {
        }
    }
}