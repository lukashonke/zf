using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets.Scenes.Scripts.Tiles
{
    [CreateAssetMenu(fileName = "TileWithObject", menuName = "Zombie Farm/TileWithObject", order = 1)]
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
