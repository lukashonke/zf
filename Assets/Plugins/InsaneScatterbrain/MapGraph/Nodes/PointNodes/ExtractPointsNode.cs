using System;
using System.Collections.Generic;
using InsaneScatterbrain.ScriptGraph;
using UnityEngine;

namespace InsaneScatterbrain.MapGraph
{
    [ScriptNode("Extract Points", "Points"), Serializable]
    public class ExtractPointsNode : ProcessorNode
    {
        [InPort("Texture", typeof(TextureData), true), SerializeReference]
        private InPort textureIn = null;
        
        [InPort("Color To Extract", typeof(Color32), true), SerializeReference]
        private InPort colorIn = null;
        
        
        [OutPort("Points", typeof(Vector2Int[])), SerializeReference]
        private OutPort pointsOut = null;

        
        private List<Vector2Int> points;
        private TextureData texture;

        
#if UNITY_EDITOR
        public IList<Vector2Int> Points => points.AsReadOnly();
        public TextureData InputTextureData => texture;
#endif

        
        protected override void OnProcess()
        {
            texture = textureIn.Get<TextureData>();
            var color = colorIn.Get<Color32>();

            var colors = texture.Colors;
            var width = texture.Width;
            var height = texture.Height;

            points = new List<Vector2Int>();
            
            for (var i = 0; i < colors.Length; ++i)
            {
                if (!colors[i].Equals(color)) continue;
                
                points.Add(new Vector2Int(
                    i % width,
                    i / width));
            }

            var pointsArray = points.ToArray();
            
            pointsOut.Set(() => pointsArray);
        }
        
        public ExtractPointsNode(ScriptGraphGraph graph) : base(graph)
        {
        }
    }
}