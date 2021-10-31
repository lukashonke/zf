using System;
using InsaneScatterbrain.ScriptGraph;
using UnityEngine;

namespace InsaneScatterbrain.MapGraph
{
    /// <summary>
    /// Create a mask from the texture. Any non-transparent pixels will be considered to be masked.
    /// </summary>
    [ScriptNode("Texture To Mask", "Masks"), Serializable]
    public class TextureToMaskNode : ProcessorNode
    {
        [InPort("Texture", typeof(TextureData), true), SerializeReference] 
        private InPort textureIn = null;
        
        /// <summary>
        /// If true, the mask is inversed, meaning that any transparent pixels will be masked instead of the
        /// non-transparent pixels.
        /// </summary>
        [InPort("Inverse?", typeof(bool)), SerializeReference] 
        private InPort inverseIn = null;
        
        
        [OutPort("Mask", typeof(Mask)), SerializeReference]
        private OutPort maskOut = null;
        
        private Mask mask;
        private TextureData texture;
        
#if UNITY_EDITOR
        public Mask Mask => mask;

        public TextureData TextureData => texture;
#endif

        /// <inheritdoc cref="ProcessorNode.OnProcess"/>
        protected override void OnProcess()
        {
            texture = textureIn.Get<TextureData>();
            var inverse = inverseIn.Get<bool>();

            var colors = texture.Colors;

            mask = new Mask();

            for (var i = 0; i < colors.Length; ++i)
            {
                if (inverse)
                {
                    if (colors[i].a > 0)
                    {
                        mask.UnmaskPoint(i);
                        continue;
                    }
                    
                    mask.MaskPoint(i);
                }
                else
                {
                    if (colors[i].a > 0)
                    {
                        continue;
                    }

                    mask.UnmaskPoint(i);
                }
            }

            maskOut.Set(() => mask);
        }

        public TextureToMaskNode(ScriptGraphGraph graph) : base(graph)
        {
        }
    }
}