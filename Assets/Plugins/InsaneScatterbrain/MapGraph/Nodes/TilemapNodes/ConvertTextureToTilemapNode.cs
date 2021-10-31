using System;
using InsaneScatterbrain.ScriptGraph;
using InsaneScatterbrain.Threading;
using UnityEngine;
using UnityEngine.Tilemaps;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace InsaneScatterbrain.MapGraph
{
    /// <summary>
    /// Generates a tilemap from a texture.
    /// </summary>
    [ScriptNode("Texture To Tilemap", "Tilemaps"), Serializable]
    public class ConvertTextureToTilemapNode : ProcessorNode
    {
        [InPort("Texture", typeof(TextureData), true), SerializeReference]
        private InPort textureIn = null;
         
        [InPort("Tileset", typeof(Tileset), true), SerializeReference]
        private InPort tilesetIn = null;
        
        [InPort("Tilemap", typeof(Tilemap), true), SerializeReference]
        private InPort tilemapIn = null;
        

        /// <inheritdoc cref="ProcessorNode.OnProcess"/>
        protected override void OnProcess()
        {
            MainThread.Execute(() =>
            {
                var mapGraph = (MapGraphGraph) Graph;
            
                var textureData = textureIn.Get<TextureData>();
                var tileset = tilesetIn.Get<Tileset>();

                var colors = textureData.Colors;
                var width = textureData.Width;
                var tilemap = tilemapIn.Get<Tilemap>();
                
                tilemap.ClearAllTiles();

                for (var i = 0; i < colors.Length; ++i)
                {
                    var color = colors[i];
                    if (color == new Color(0, 0, 0, 0)) continue; // Empty space, skip it 

                    var tileType = mapGraph.NamedColorSet.GetName(color);
                    if (tileType == null)
                    {
                        Debug.LogError($"Unknown color: {color}");
                    }

                    var x = i % width;
                    var y = i / width;

                    var tile = tileset.GetRandomObject(tileType, Rng);
                    tilemap.SetTile(new Vector3Int(x, y, 0), tile);
                }

#if UNITY_EDITOR
                EditorUtility.SetDirty(tilemap);
#endif
            });
        }
        
        public ConvertTextureToTilemapNode(ScriptGraphGraph graph) : base(graph)
        {
        }
    }
}