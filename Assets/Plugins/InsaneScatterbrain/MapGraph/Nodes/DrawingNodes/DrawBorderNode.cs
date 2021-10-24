using System;
using InsaneScatterbrain.ScriptGraph;
using UnityEngine;

namespace InsaneScatterbrain.MapGraph
{
    /// <summary>
    /// Draws a border of the given color on the other edge of the texture.
    /// </summary>
    [ScriptNode("Draw Border", "Drawing"), Serializable]
    public class DrawBorderNode : ProcessorNode
    {
        [InPort("Texture", typeof(TextureData), true), SerializeReference] 
        private InPort textureIn = null;
        
        [InPort("Width", typeof(int)), SerializeReference] 
        private InPort widthIn = null;

        [InPort("Border Color", typeof(Color32)), SerializeReference] 
        private InPort borderColorIn = null;
        
        
        [OutPort("Texture", typeof(TextureData)), SerializeReference] 
        private OutPort textureOut = null;
        
        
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
            var borderColor = borderColorIn.Get<Color32>();
            var borderWidth = widthIn.Get<int>();
            textureData = textureIn.Get<TextureData>().Clone();

            if (!widthIn.IsConnected) borderWidth = 1;

            var colors = textureData.Colors;
            var width = textureData.Width;
            var height = textureData.Height;

            for (var x = 0; x < width; ++x)
            {
                for (var i = 0; i < borderWidth; ++i)
                {
                    var row = i * width;
                    
                    colors[x + row] = borderColor;                            // Top
                    colors[width * (height - 1) + x - row] = borderColor;     // Bottom
                }
            }

            for (var y = 0; y < height; ++y)
            {
                for (var i = 0; i < borderWidth; ++i)
                {
                    colors[y * width + i] = borderColor;                    // Left
                    colors[y * width + (width - 1) - i] = borderColor;      // Right
                }
            }
            
            textureOut.Set(() => textureData);
        }

        public DrawBorderNode(ScriptGraphGraph graph) : base(graph)
        {
        }
    }
}