using System;
using InsaneScatterbrain.ScriptGraph;
using UnityEngine;

namespace InsaneScatterbrain.MapGraph
{
    /// <summary>
    /// Scales the texture by the given ratio.
    /// </summary>
    [ScriptNode("Scale Texture", "Textures"), Serializable]
    public class ScaleTextureNode : ProcessorNode
    {
        [InPort("Texture", typeof(TextureData), true), SerializeField] 
        private InPort textureIn = null;
        
        [InPort("Scale", typeof(float), true), SerializeField] 
        private InPort scaleIn = null;
        

        [OutPort("Texture", typeof(TextureData)), SerializeField] 
        private OutPort textureOut = null;

        
        private TextureData textureData;
        
#if UNITY_EDITOR
        public TextureData TextureData => textureData;
#endif

        /// <inheritdoc cref="ProcessorNode.OnProcess"/>
        protected override void OnProcess()
        {
            var originalTextureData = textureIn.Get<TextureData>();
            var scale = scaleIn.Get<float>();

            var newWidth = Mathf.FloorToInt(originalTextureData.Width * scale);
            var newHeight = Mathf.FloorToInt(originalTextureData.Height * scale);

            textureData = new TextureData(newWidth, newHeight);

            for (var x = 0; x < newWidth; ++x)
            {
                for (var y = 0; y < newHeight; ++y)
                {
                    var originalX = Mathf.FloorToInt(x / scale);
                    var originalY = Mathf.FloorToInt(y / scale);
                    var originalIndex = originalTextureData.Width * originalY + originalX;

                    var color = originalTextureData.Colors[originalIndex];

                    var index = newWidth * y + x;
                    textureData.Colors[index] = color;
                }
            }

            textureOut.Set(() => textureData);
        }

        public ScaleTextureNode(ScriptGraphGraph graph) : base(graph)
        {
        }
    }
}
