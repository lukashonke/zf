using System;
using InsaneScatterbrain.ScriptGraph;
using UnityEngine;

namespace InsaneScatterbrain.MapGraph
{
    /// <summary>
    /// Generates a tilemap from a texture.
    /// </summary>
    [ScriptNode("Texture To Tilemap Data", "Tilemaps"), Serializable]
    public class TextureToTilemapNode : ProcessorNode
    {
        [InPort("Texture", typeof(TextureData), true), SerializeReference]
        private InPort textureIn = null;
         
        [InPort("Tileset", typeof(Tileset), true), SerializeReference]
        private InPort tilesetIn = null;
         
        
        [OutPort("Tilemap", typeof(TilemapData)), SerializeReference]
        private OutPort tilemapOut = null;

        /// <inheritdoc cref="ProcessorNode.OnProcess"/>
        protected override void OnProcess()
        {
            var mapGraph = (MapGraphGraph) Graph;
            
            var textureData = textureIn.Get<TextureData>();
            var tileset = tilesetIn.Get<Tileset>();

            var colors = textureData.Colors;
            var width = textureData.Width;
            var tilemap = new TilemapData();
            
            for (var i = 0; i < colors.Length; ++i)
            {
                var color = colors[i];
                if (color == new Color(0, 0, 0, 0)) continue;    // Empty space, skip it 
                
                var tileType = mapGraph.NamedColorSet.GetName(color); 
                if (tileType == null)
                {
                    Debug.LogError($"Unknown color: {color}");
                }

                var x = i % width;
                var y = i / width;

                var tile = tileset.GetRandomObject(tileType, Rng);
                tilemap.SetTile(new Vector2Int(x, y), tile);
            }

            tilemapOut.Set(() => tilemap);
        }
        
        public TextureToTilemapNode(ScriptGraphGraph graph) : base(graph)
        {
        }
    }
}