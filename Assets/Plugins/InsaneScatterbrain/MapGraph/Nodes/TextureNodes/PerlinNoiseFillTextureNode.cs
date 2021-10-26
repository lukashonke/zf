using System;
using InsaneScatterbrain.ScriptGraph;
using UnityEngine;

namespace InsaneScatterbrain.MapGraph
{
    /// <summary>
    /// Fills the texture with a random Perlin noise pattern.
    /// </summary>
    [ScriptNode("Perlin Noise Fill Texture", "Textures"), Serializable]
    public class PerlinNoiseFillTextureNode : ProcessorNode
    {
        [InPort("Texture", typeof(TextureData), true), SerializeReference] 
        private InPort textureIn = null;
        
        [InPort("Mask", typeof(Mask)), SerializeReference] 
        private InPort maskIn = null;
        
        [InPort("Filled Color", typeof(Color32)), SerializeReference]
        private InPort filledColorIn = null;
        
        [InPort("Empty Color", typeof(Color32)), SerializeReference]
        private InPort emptyColorIn = null;

        [InPort("Scale", typeof(float)), SerializeReference]
        private InPort scaleIn = null;
        
        [InPort("Threshold", typeof(float)), SerializeReference]
        private InPort thresholdIn = null;
        
        
        [OutPort("Texture", typeof(TextureData)), SerializeReference] 
        private OutPort textureOut = null;
        
        [OutPort("Mask", typeof(Mask)), SerializeReference] 
        private OutPort maskOut = null;
        
        [OutPort("Noise Data", typeof(float[])), SerializeReference] 
        private OutPort noiseDataOut = null;
        

        private TextureData textureData;
#if UNITY_EDITOR
        public TextureData TextureData => textureData;
#endif

        protected override void OnProcess()
        {
            textureData = textureIn.Get<TextureData>().Clone();
            var mask = maskIn.Get<Mask>();
            var filledColor = filledColorIn.Get<Color32>();
            var emptyColor = emptyColorIn.Get<Color32>();
            var scale = scaleIn.IsConnected ? scaleIn.Get<float>() : 1f;
            var threshold = thresholdIn.IsConnected ? thresholdIn.Get<float>() / 100f : .5f;

            var seed = Rng.Next() / 10000f;

            if (!filledColorIn.IsConnected && !emptyColorIn.IsConnected)
            {
                Debug.LogWarning("No colors connected to Perlin Noise Node, won't draw anything.", Graph);
                textureOut.Set(() => textureData);
                return;
            }

            var colors = textureData.Colors;
            var width = textureData.Width;
            var height = textureData.Height;
            
            Mask outputMask = null;
            if (mask != null)
            {
                outputMask = mask.Clone();
            }
            else
            {
                if (maskOut.IsConnected)
                {
                    outputMask = new Mask();
                }
                for (var i = 0; i < width * height; ++i)
                {
                    outputMask?.UnmaskPoint(i);
                }
            }

            var noiseData = new float[width * height];
            for (var i = 0; i < colors.Length; ++i)
            {
                if (mask != null && mask.IsPointMasked(i)) continue;
                
                var x = i % width;
                var y = i / width;

                var xNormalized = (float) x / width * scale + seed;
                var yNormalized = (float) y / height * scale + seed;

                var value = Mathf.PerlinNoise(xNormalized, yNormalized);
                noiseData[i] = value;

                if (value >= threshold && filledColorIn.IsConnected)
                {
                    colors[i] = filledColor;
                }
                else if (value < threshold && emptyColorIn.IsConnected)
                {
                    colors[i] = emptyColor;
                }

                if (colors[i].a > 0)
                {
                    outputMask?.MaskPoint(i);
                }
            }

            textureOut.Set(() => textureData);
            noiseDataOut.Set(() => noiseData);
            maskOut.Set(() => outputMask);
        }
        
        public PerlinNoiseFillTextureNode(ScriptGraphGraph graph) : base(graph)
        {
        }
    }
}