using System.Security.Cryptography;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Environment
{
    public class SetTiles : MonoBehaviour
    {
        public Tile tile;
        
        public void Start()
        {
            var collider = gameObject.GetComponent<Collider2D>();
            
            var newTiles = TilemapUtils.GetTilePositionsFromBounds(collider.bounds, Gamesystem.Instance.StructuresTilemap);

            foreach (var t in newTiles)
            {
                Gamesystem.Instance.InvisibleObstaclesTilemap.SetTile(t, tile);
            }
            
            Destroy(this.gameObject);
        }
    }
}