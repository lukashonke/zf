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
            
            if (collider is BoxCollider2D boxCollider)
            {
                var b = boxCollider.bounds;

                var from = b.min + new Vector3(0.01f, 0.01f);
                var to = b.max - new Vector3(0.01f, 0.01f);
                
                var fromInt = TilemapUtils.TileCenter(Gamesystem.Tilemap.WorldToCell(@from), Gamesystem.Tilemap) - new Vector3(0.5f, 0.5f);
                var toInt = TilemapUtils.TileCenter(Gamesystem.Tilemap.WorldToCell(to), Gamesystem.Tilemap) + new Vector3(0.5f, 0.5f);

                var center = new Vector3((fromInt.x + toInt.x) / 2f, (fromInt.y + toInt.y) / 2f);

                var targetBounds = new Bounds(center,
                    new Vector3(Math.Abs(toInt.x - fromInt.x), Math.Abs(toInt.y - fromInt.y)));

                boxCollider.offset = center - transform.position;
                boxCollider.size = new Vector2(Math.Abs(toInt.x - fromInt.x), Math.Abs(toInt.y - fromInt.y));
            }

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
            if (Gamesystem.Instance.StructuresTilemap != null)
            {
                var newTiles = TilemapUtils.GetTilePositionsFromBounds(collider.bounds, Gamesystem.Instance.StructuresTilemap);

                UpdatePathfindingGraph(newTiles, true);
            }
        }

        public void UpdatePathfindingGraph(Vector3Int[] tiles, bool destroying)
        {
            if (!setUnwalkable) return;

            if (AstarPath.active == null) return;
            
            AstarPath.active.AddWorkItem(() =>
            {
                // The item runs later: after a level unload the tilemap may be gone, and the graph with it.
                var tilemap = Gamesystem.Instance != null ? Gamesystem.Tilemap : null;
                if (tilemap == null) return;
                foreach (var vector3 in tiles)
                {
                    var graph = AstarPath.active.data.gridGraph;
                    var node = graph.GetNearest(TilemapUtils.TileCenter(vector3, tilemap)).node as GridNode;

                    if (node != null)
                    {
                        node.Walkable = destroying;
                    }
                }
            });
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