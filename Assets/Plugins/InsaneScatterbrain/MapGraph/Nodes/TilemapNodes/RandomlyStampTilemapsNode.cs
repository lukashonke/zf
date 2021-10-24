using System;
using System.Collections.Generic;
using System.Linq;
using InsaneScatterbrain.Extensions;
using InsaneScatterbrain.ScriptGraph;
using UnityEngine;

namespace InsaneScatterbrain.MapGraph
{
    /// <summary>
    /// Randomly stamps the given tilemap onto the the texture. Useful when you want to use pre-defined tilemap chunks
    /// to generate maps from.
    /// </summary>
    [ScriptNode("Randomly Stamp Tilemaps", "Tilemaps"), Serializable]
    public class RandomlyStampTilemapsNode : ProcessorNode
    {
        [InPort("Bounds", typeof(Vector2Int), true), SerializeReference] 
        private InPort sizeIn = null;
        
        [InPort("Tilemap Set", typeof(TilemapSet), true), SerializeReference] 
        private InPort tilemapSetIn = null;
        
        [InPort("Tilemap Type Name", typeof(string), true), SerializeReference] 
        private InPort tilemapTypeNameIn = null;
        
        [InPort("Mask", typeof(Mask)), SerializeReference] 
        private InPort maskIn = null;
        
        [InPort("Fill Percentage", typeof(float), true), SerializeReference] 
        private InPort fillPercentageIn = null;
        
        [InPort("Max. placements", typeof(int)), SerializeReference] 
        private InPort maxPlacementsIn = null;

        [InPort("Margin", typeof(int)), SerializeReference] 
        private InPort marginIn = null;
        
        [InPort("Precise Margin?", typeof(bool)), SerializeReference] 
        private InPort preciseMarginIn = null;
        
        
        [OutPort("Tilemap", typeof(TilemapData)), SerializeReference]
         private OutPort tilemapOut = null;
         
        [OutPort("Placements", typeof(Vector2Int[])), SerializeReference]
         private OutPort placementsOut = null;
         
        [OutPort("Margin Placements", typeof(Vector2Int[])), SerializeReference]
         private OutPort marginPlacementsOut = null;
         
        [OutPort("Empty Points", typeof(Vector2Int[])), SerializeReference]
         private OutPort emptyPointsOut = null;
         

#if UNITY_EDITOR
        public TextureData TextureData { get; private set; }
#endif
        
        private Outliner outliner;
        private Outliner Outliner => outliner ?? (outliner = new Outliner());

        /// <inheritdoc cref="ProcessorNode.OnProcess"/>
        protected override void OnProcess()
        {
            var bounds = sizeIn.Get<Vector2Int>();
            var tilemapSet = tilemapSetIn.Get<TilemapSet>();
            var tilemapTypeName = tilemapTypeNameIn.Get<string>();
            var mask = maskIn.Get<Mask>();
            var fillPercentage = fillPercentageIn.Get<float>();
            var maxPlacements = maxPlacementsIn.Get<int>();
            var margin = marginIn.Get<int>();
            var preciseMargin = preciseMarginIn.Get<bool>();

#if UNITY_EDITOR
            TextureData = new TextureData(bounds.x, bounds.y);
#endif

            var width = bounds.x;
            var height = bounds.y;

            // Create a new empty mask or create a copy of the one provided.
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

            // Randomize the order of the unmasked points for placement.
            var unmaskedPointsList = new List<int>();
            unmaskedPointsList.AddRange(mask.UnmaskedPoints);
            unmaskedPointsList.Shuffle(Rng);

            // Calculate the target number of points that should be filled after this is been done, based on the provided,
            // fill percentage.
            var targetNumPointsToFill = Mathf.RoundToInt(unmaskedPointsList.Count / 100f * fillPercentage);

            var points = new Stack<int>(unmaskedPointsList);

            var placementCount = 0;

            var tilemap = new TilemapData();
            var placementSet = new HashSet<Vector2Int>();
            var marginPlacementSet = new HashSet<Vector2Int>();
            var blockPlacements = new List<Vector2Int>();
            var emptyPoints = new List<Vector2Int>();

            while (points.Count > 0)
            {
                // Get a random tilemap to place
                var tilemapChunk = tilemapSet.GetRandomTilemapData(tilemapTypeName, Rng);
                
                var point = points.Pop();
                if (mask.IsPointMasked(point)) continue;
                
                var innerX = point % width;
                var innerY = point / width;

                var innerPosition = new Vector2Int(innerX, innerY);
                
                var innerBounds = tilemapChunk.GetOffsetAdjustedBounds(innerPosition);
                var outerBounds = new RectInt(
                    innerBounds.xMin - margin,
                    innerBounds.yMin - margin,
                    innerBounds.width + margin * 2,
                    innerBounds.height + margin * 2);

                if (outerBounds.xMin < 0 || outerBounds.xMax > width || outerBounds.yMin < 0 || outerBounds.yMax > height)
                {
                    // The tilemap chunk can't be placed in this position, its out of bounds.
                    continue;
                }

                var validPlacement = true;
                
                // Check whether placing the chunk here would be likely to overlap with something else.
                foreach (var outerBoundsPoint in outerBounds.allPositionsWithin)
                {
                    var pointIndex = outerBoundsPoint.y * width + outerBoundsPoint.x;
                    if (!mask.IsPointMasked(pointIndex)) continue;

                    // The tilemap chunk can't be placed in this position, it would intersect with a masked point.
                    validPlacement = false;
                    break;
                }

                if (!validPlacement) continue;

                // Stamp the tiles of the random chunk onto the target tilemap.
                tilemap.SetTilesBlock(innerPosition, tilemapChunk, ref blockPlacements);

                // These points are no longer available for placement, mask them.
                foreach (var blockPlacement in blockPlacements)
                {
                    placementSet.Add(blockPlacement);

                    var pointIndex = blockPlacement.y * width + blockPlacement.x;
                    mask.MaskPoint(pointIndex);

                    // Decrement the number of points to fill.
                    targetNumPointsToFill--;
                }

                var marginPlacements = new List<Vector2Int>();
                
                if (preciseMargin)
                {
                    // If the precise margin should be calculated, that's done by generating the outline of the placed tiles.
                    Outliner.Bounds = bounds;
                    Outliner.Thickness = margin;
                    Outliner.CalculateOutline(blockPlacements, ref marginPlacements);

                    foreach (var placement in marginPlacements)
                    {
                        var pointIndex = placement.y * width + placement.x;
                        mask.MaskPoint(pointIndex);
                        
                        marginPlacementSet.Add(placement);
                    }
                }
                else
                {
                    // Otherwise we just use the outer bounds, used before for determining valid placement.
                    foreach (var outerBoundsPoint in outerBounds.allPositionsWithin)
                    {
                        var pointIndex = outerBoundsPoint.y * width + outerBoundsPoint.x;
                        mask.MaskPoint(pointIndex);

                        if (placementSet.Contains(outerBoundsPoint)) continue;
                        
                        if (innerBounds.Contains(outerBoundsPoint))
                        {
                            emptyPoints.Add(outerBoundsPoint);
                        }
                        else
                        {
                            marginPlacementSet.Add(outerBoundsPoint);
                        }
                    }
                }
                
                // Keep track of the number of stamped chunks and if it's reached the max. number of placement (if provided)
                // stop stamping.
                placementCount++;
                
                if (maxPlacementsIn.IsConnected && placementCount >= maxPlacements) break;
                
                // If the target number of points to fill has been reached, stop stamping.
                if (targetNumPointsToFill <= 0) break;
            }

            var placements = placementSet.ToArray();
            var marginPlacementsArray = marginPlacementSet.ToArray();
            var emptyPointsArray = emptyPoints.ToArray();


#if UNITY_EDITOR
            foreach (var placement in placements)
            {
                TextureData.Colors[placement.y * width + placement.x] = Color.white;
            }
            
            foreach (var placement in marginPlacementsArray)
            {
                TextureData.Colors[placement.y * width + placement.x] = Color.red;
            }
            
            foreach (var placement in emptyPointsArray)
            {
                TextureData.Colors[placement.y * width + placement.x] = Color.black;
            }
#endif

            tilemapOut.Set(() => tilemap);
            placementsOut.Set(() => placements);
            marginPlacementsOut.Set(() => marginPlacementsArray);
            emptyPointsOut.Set(() => emptyPointsArray);
        }
        
        public RandomlyStampTilemapsNode(ScriptGraphGraph graph) : base(graph)
        {
        }
    }
}