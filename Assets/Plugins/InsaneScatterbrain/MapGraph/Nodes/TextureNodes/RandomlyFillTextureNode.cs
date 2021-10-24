using System;
using System.Collections.Generic;
using InsaneScatterbrain.Extensions;
using InsaneScatterbrain.ScriptGraph;
using UnityEngine;

namespace InsaneScatterbrain.MapGraph
{
    /// <summary>
    /// Randomly fills pixels with the given color.
    /// </summary>
    [ScriptNode("Randomly Fill Texture", "Textures"), Serializable]
    public class RandomlyFillTextureNode : ProcessorNode
    {
        [InPort("Texture", typeof(TextureData), true), SerializeReference] 
        private InPort textureIn = null;
        
        [InPort("Mask", typeof(Mask)), SerializeReference] 
        private InPort maskIn = null;
        
        [InPort("Fill Percentage", typeof(float), true), SerializeReference] 
        private InPort fillPercentageIn = null;
        
        [InPort("Draw Color", typeof(Color32)), SerializeReference] 
        private InPort fillColorIn = null;
        
        [InPort("Max. placements", typeof(int)), SerializeReference] 
        private InPort maxPlacementsIn = null;
        
        
        [OutPort("Texture", typeof(TextureData)), SerializeReference] 
        private OutPort textureOut = null;
        
        [OutPort("Mask", typeof(Mask)), SerializeReference] 
        private OutPort maskOut = null;
        
        [OutPort("Placements", typeof(Vector2Int[])), SerializeReference] 
        private OutPort placementsOut = null;
        
        
        private TextureData textureData;

#if UNITY_EDITOR
        /// <summary>
        /// Gets the latest generated texture data. Only available in the editor.
        /// </summary>
        public TextureData TextureData => textureData;
#endif

        /// <inheritdoc cref="ProcessorNode.OnProcess"/>
        protected override void OnProcess()
        {
            var fillColor = fillColorIn.Get<Color32>();

            var fillPercentage = fillPercentageIn.Get<float>();
            var maxPlacements = maxPlacementsIn.Get<int>();
            var mask = maskIn.Get<Mask>();
            textureData = textureIn.Get<TextureData>().Clone();

            var colors = textureData.Colors;
            var width = textureData.Width;
            var height = textureData.Height;
            
            Mask outputMask = null;
            
            var availableTiles = new List<int>();
           
            if (mask != null)
            {
                outputMask = mask.Clone();
                availableTiles.AddRange(mask.UnmaskedPoints);
            }
            else
            {
                if (maskOut.IsConnected)
                {
                    outputMask = new Mask();
                }
                for (var i = 0; i < width * height; ++i)
                {
                    availableTiles.Add(i);
                    outputMask?.UnmaskPoint(i);
                }
            }

            availableTiles.Shuffle(Rng);
            
            var numOfTiles = Mathf.RoundToInt(availableTiles.Count / 100f * fillPercentage);
            if (maxPlacementsIn.IsConnected && numOfTiles > maxPlacements)
            {
                numOfTiles = maxPlacements;
            }

            var placements = availableTiles.GetRange(0, numOfTiles);
            var placementCoords = new List<Vector2Int>(placements.Count);

            foreach (var index in placements)
            {
                colors[index] = fillColor;
                outputMask?.MaskPoint(index);
                placementCoords.Add(new Vector2Int(index % width, index / width));
            }

            var placementsArray = placementCoords.ToArray(); 
            
            textureOut.Set(() => textureData);
            maskOut.Set(() => outputMask);
            placementsOut.Set(() => placementsArray);
        }

        public RandomlyFillTextureNode(ScriptGraphGraph graph) : base(graph)
        {
        }
    }
}