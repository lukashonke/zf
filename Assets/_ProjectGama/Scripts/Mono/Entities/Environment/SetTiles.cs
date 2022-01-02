using System;
using System.Linq;
using System.Security.Cryptography;
using Assets._ProjectGama.Scripts.Util;
using Pathfinding;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Environment
{
    public class SetTiles : MonoBehaviour
    {
        public Tile tile;

        public bool destroyOnSpawn = true;

        public bool setUnwalkable = true;
        
        public void Start()
        {
            var collider = gameObject.GetComponent<Collider2D>();

            var newTiles = TilemapUtils.GetTilePositionsFromBounds(collider.bounds, Gamesystem.Instance.StructuresTilemap);

            UpdatePathfindingGraph(newTiles, false);

            foreach (var t in newTiles)
            {
                Gamesystem.Instance.InvisibleObstaclesTilemap.SetTile(t, tile);
            }
            
            if(destroyOnSpawn)
            {
                Destroy(this.gameObject);
            }
        }

        public void OnDestroy()
        {
            //TODO not working properly
            
            var collider = gameObject.GetComponent<Collider2D>(); 

            // game ending, propably
            if (Gamesystem.Instance.StructuresTilemap == null) return;
            
            var newTiles = TilemapUtils.GetTilePositionsFromBounds(collider.bounds, Gamesystem.Instance.StructuresTilemap);

            UpdatePathfindingGraph(newTiles, true);
        }

        public void UpdatePathfindingGraph(Vector3Int[] tiles, bool destroying)
        {
            if (!setUnwalkable) return;

            try
            {
                AstarPath.active.AddWorkItem(() =>
                {
                    foreach (var vector3 in tiles)
                    {
                        var graph = AstarPath.active.data.gridGraph;
                        var node = graph.GetNearest(vector3).node as GridNode;

                        if (node != null)
                        {
                            node.Walkable = destroying;
                        }
                    }
                });
            }
            catch (NullReferenceException)
            {
                // ignore
            }
        }

        private void OnDrawGizmos()
        {
            DrawGizmos();
        }

        private void OnDrawGizmosSelected()
        {
            DrawGizmos();
        }

        private void DrawGizmos()
        {
            var collider = gameObject.GetComponent<Collider2D>();
            
            var newTiles = TilemapUtils.GetTilePositionsFromBounds(collider.bounds, Gamesystem.Instance.StructuresTilemap);

            Gizmos.color = new Color(.75f, .5f, .5f, 0.25f);
            foreach (var t in newTiles)
            {
                Gizmos.DrawCube(TilemapUtils.TileCenter(t, Gamesystem.Instance.StructuresTilemap), new Vector3(1, 1, 1));
            }
        }
    }
}