using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using LightingTilemapCollider;

namespace Rendering.Light.Shadow {

    public class TilemapHexagon {
        
        static public void Draw(Light2D light, LightTilemapCollider2D id) {
            Vector2 lightPosition = -light.transform.position;
            LightingTilemapCollider.Base tilemapCollider = id.GetCurrentTilemap();
 
            foreach(LightingTile tile in id.hexagon.mapTiles) {
                List<Polygon2D> polygons = tile.GetWorldPolygons(tilemapCollider);
                Vector2 tilePosition = tile.GetWorldPosition(tilemapCollider);

                if (tile.NotInRange(tilePosition + lightPosition, light.size)) {
					continue;
				}

                ShadowEngine.Draw(polygons, 0, 0);
            }
        }
    }
}