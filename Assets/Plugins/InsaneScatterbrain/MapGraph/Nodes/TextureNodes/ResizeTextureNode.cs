using System;
using InsaneScatterbrain.ScriptGraph;
using UnityEngine;

namespace InsaneScatterbrain.MapGraph
{
    /// <summary>
    /// Resizes a texture.
    /// </summary>
    [ScriptNode("Resize Texture", "Textures"), Serializable]
    public class ResizeTextureNode : ProcessorNode
    {
        [InPort("Texture", typeof(TextureData), true), SerializeReference]
        private InPort textureIn = null;
        
        [InPort("New Size", typeof(Vector2Int), true), SerializeReference]
        private InPort newSizeIn = null;
        
        
        [OutPort("Texture", typeof(TextureData)), SerializeReference]
        private OutPort textureOut = null;
        
        
        private TextureData textureData;
        public TextureData TextureData => textureData;

        protected override void OnProcess()
        {
            textureData = textureIn.Get<TextureData>().Clone();
            var newSize = newSizeIn.Get<Vector2Int>();
            
            textureData.Resize(newSize.x, newSize.y);
            
            textureOut.Set(() => textureData);
        }
        
        public ResizeTextureNode(ScriptGraphGraph graph) : base(graph)
        {
        }
    }
}