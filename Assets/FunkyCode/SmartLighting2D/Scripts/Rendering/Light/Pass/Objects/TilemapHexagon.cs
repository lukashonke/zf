using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using LightingTilemapCollider;

namespace Rendering.Light {

    public class TilemapHexagon {

        // Supports only static "tile" shape
		// No support for Custom Physics Shape
		static public void MaskShape(Light2D light, LightTilemapCollider2D id) {
			if (id.mapType != MapType.UnityHexagon) {
				return;
			}

			if (id.hexagon.maskType == LightingTilemapCollider.Hexagon.MaskType.None) {
				return;
			}

			if (id.hexagon.maskType == LightingTilemapCollider.Hexagon.MaskType.Sprite) {
				return;
			}

			GL.Color(Color.white);

			Vector2 lightPosition = -light.transform.position;
			LightingTilemapCollider.Base tilemapCollider = id.GetCurrentTilemap();
			Vector2 scale = tilemapCollider.TileWorldScale();
			
			MeshObject tileMesh = LightingTile.Hexagon.GetStaticMesh(id);
			
			foreach(LightingTile tile in id.hexagon.mapTiles) {
				List<Polygon2D> polygons = tile.GetLocalPolygons(tilemapCollider);

				Vector2 tilePosition = tilemapCollider.TileWorldPosition(tile);
			
				tilePosition += lightPosition;

				if (tile.NotInRange(tilePosition, light.size)) {
					continue;
				}

				GLExtended.DrawMesh(tileMesh, tilePosition, scale, 0);
			}
		}
        
    }
}