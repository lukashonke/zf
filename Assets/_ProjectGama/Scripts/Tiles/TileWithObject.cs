using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets._ProjectGama.Scripts.Tiles
{
    /// <summary>
    /// custom Tile implementation which somehow sets correct rotation for the GameObject attached to the Tile
    /// </summary>
    [CreateAssetMenu(fileName = "TileWithObject", menuName = "Gama/TileWithObject", order = 1)]
    public class TileWithObject : Tile
    {
        public override bool StartUp(Vector3Int position, ITilemap tilemap, GameObject go)
        {
            if (go != null)
            {
                var m = tilemap.GetTransformMatrix(position);
                go.transform.rotation = m.rotation;
            }
            
            return base.StartUp(position, tilemap, go);
        }
        
        
    }
}
