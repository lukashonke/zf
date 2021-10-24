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
    /// Copies the tilemap data from the TilemapData object over to the Tilemap instance.
    /// </summary>
    [ScriptNode("Copy Tilemap Data", "Tilemaps", false), Serializable]
    public class CopyTilemapDataNode : ProcessorNode
    {
        [InPort("Data Source", typeof(TilemapData), true), SerializeReference] 
        private InPort dataSourceIn = null;
        
        [InPort("Copy To Target", typeof(Tilemap), true), SerializeReference] 
        private InPort copyToTargetIn = null;

        /// <inheritdoc cref="ProcessorNode.OnProcess"/>
        protected override void OnProcess()
        {
            var source = dataSourceIn.Get<TilemapData>();
            var target = copyToTargetIn.Get<Tilemap>();

            MainThread.Execute(() =>
            {
                target.ClearAllTiles();
            
                foreach (var tileBlock in source.Tiles) 
                {
                    var position2d = tileBlock.Key;
                    var tile = tileBlock.Value;
                    
                    var position = new Vector3Int(position2d.x, position2d.y, 0);
                    target.SetTile(position, tile);
                }
                
#if UNITY_EDITOR
                EditorUtility.SetDirty(target);
#endif
            });
        }
        
        public CopyTilemapDataNode(ScriptGraphGraph graph) : base(graph)
        {
        }
    }
}