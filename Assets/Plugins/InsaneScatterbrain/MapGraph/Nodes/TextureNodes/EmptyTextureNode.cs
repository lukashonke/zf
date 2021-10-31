using System;
using InsaneScatterbrain.ScriptGraph;
using UnityEngine;

namespace InsaneScatterbrain.MapGraph
{
    [ScriptNode("Empty Texture", "Textures"), Serializable]
    public class EmptyTextureNode : ProcessorNode
    {
        [InPort("Size", typeof(Vector2Int), true), SerializeReference] 
        private InPort sizeIn = null;

        [InPort("Default Color", typeof(Color32)), SerializeReference]
        private InPort defaultColorIn = null;
        
        [InPort("Mask", typeof(Mask)), SerializeReference] 
        private InPort maskIn = null;
        
        
        [OutPort("Empty Texture", typeof(TextureData)), SerializeReference] 
        private OutPort textureOut = null;

        protected override void OnProcess()
        {
            var size = sizeIn.Get<Vector2Int>();
            var defaultColor = defaultColorIn.Get<Color32>();
            var mask = maskIn.Get<Mask>();

            var textureData = new TextureData(size.x, size.y);
            for (var i = 0; i < textureData.Colors.Length; ++i)
            {
                if (maskIn.IsConnected && mask.IsPointMasked(i)) continue;
                
                textureData.Colors[i] = defaultColor;
            }

            textureOut.Set(() => textureData);
        }

        public EmptyTextureNode(ScriptGraphGraph graph) : base(graph)
        {
        }
    }
}