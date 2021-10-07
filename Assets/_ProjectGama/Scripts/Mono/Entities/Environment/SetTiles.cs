using System;
using System.Security.Cryptography;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Environment
{
    public class SetTiles : MonoBehaviour
    {
        public Tile tile;

        public bool destroyOnSpawn = true;
        
        public void Start()
        {
            var collider = gameObject.GetComponent<Collider2D>();
            
            var newTiles = TilemapUtils.GetTilePositionsFromBounds(collider.bounds, Gamesystem.Instance.StructuresTilemap);

            foreach (var t in newTiles)
            {
                Gamesystem.Instance.InvisibleObstaclesTilemap.SetTile(t, tile);
            }
            
            if(destroyOnSpawn)
            {
                Destroy(this.gameObject);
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