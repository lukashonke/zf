using System;
using InsaneScatterbrain.ScriptGraph;
using UnityEngine;

namespace InsaneScatterbrain.MapGraph
{
    /// <summary>
    /// Applies a mask to a texture, meaning that it replaces colors with transparency if their position is masked.
    /// </summary>
    [ScriptNode("Apply Mask", "Masks"), Serializable]
    public class ApplyMaskNode : ProcessorNode
    {
        [InPort("Texture", typeof(TextureData), true), SerializeReference]
        private InPort textureIn = null;
        
        [InPort("Mask", typeof(Mask), true), SerializeReference] 
        private InPort maskIn = null;
        
        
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
            textureData = textureIn.Get<TextureData>().Clone();
            var mask = maskIn.Get<Mask>();

            var colors = textureData.Colors;
            for (var i = 0; i < colors.Length; i++)
            {
                if (!mask.IsPointMasked(i)) continue;
                
                colors[i] = new Color32(0,0,0,0);
            }
            
            textureOut.Set(() => textureData);
        }
        
        public ApplyMaskNode(ScriptGraphGraph graph) : base(graph)
        {
        }
    }
}