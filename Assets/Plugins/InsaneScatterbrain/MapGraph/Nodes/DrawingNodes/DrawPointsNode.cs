using System;
using InsaneScatterbrain.ScriptGraph;
using UnityEngine;

namespace InsaneScatterbrain.MapGraph
{
    /// <summary>
    /// Applies the color to the given pixel positions.
    /// </summary>
    [ScriptNode("Draw Points", "Drawing"), Serializable]
    public class DrawPointsNode : ProcessorNode
    {
        [InPort("Texture", typeof(TextureData), true), SerializeReference] 
        private InPort textureIn = null;
        
        [InPort("Draw Color", typeof(Color32)), SerializeReference] 
        private InPort drawColorIn = null;
        
        [InPort("Points", typeof(Vector2Int[]), true), SerializeReference] 
        private InPort pointsIn = null;

        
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
            var points = pointsIn.Get<Vector2Int[]>();
            var drawColor = drawColorIn.Get<Color32>();
            textureData = textureIn.Get<TextureData>().Clone();
            
            var colors = textureData.Colors;
            var width = textureData.Width;

            foreach (var point in points)
            {
                var i = width * point.y + point.x;
                colors[i] = drawColor;
            }

            textureOut.Set(() => textureData);
        }
        
        public DrawPointsNode(ScriptGraphGraph graph) : base(graph)
        {
        }
    }
}