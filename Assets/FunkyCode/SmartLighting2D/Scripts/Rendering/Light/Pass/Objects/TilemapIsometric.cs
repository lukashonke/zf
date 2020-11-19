using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using LightingTilemapCollider;

namespace Rendering.Light {

    public class TilemapIsometric {
		public static VirtualSpriteRenderer virtualSpriteRenderer = new VirtualSpriteRenderer();
        
        static public void MaskSprite(Light2D light, LightTilemapCollider2D id, Material material) {
			GL.Color(Color.white);
			
			Vector2 lightPosition = -light.transform.position;

			LightingTilemapCollider.Base tilemap = id.GetCurrentTilemap();
			Vector2 scale = tilemap.TileWorldScale();

			foreach(LightingTile tile in id.isometric.mapTiles) {
				virtualSpriteRenderer.sprite = tile.GetOriginalSprite();

				Vector2 tilePosition = tilemap.TileWorldPosition(tile);

				tilePosition += lightPosition;

				if (Vector2.Distance(Vector2.zero, tilePosition) > light.size) {
					continue;
				}

				material.mainTexture = virtualSpriteRenderer.sprite.texture;

				Rendering.Universal.Sprite.FullRect.Simple.Draw(tile.spriteMeshObject, material, virtualSpriteRenderer, tilePosition, scale, 0);
				
				material.mainTexture = null;
			}
		}

		// Supports only static "tile" shape
		// No support for Custom Physics Shape
		static public void MaskShape(Light2D light, LightTilemapCollider2D id) {
			if (id.mapType != MapType.UnityIsometric) {
				return;
			}

			if (id.isometric.maskType == LightingTilemapCollider.Isometric.MaskType.None) {
				return;
			}

			if (id.isometric.maskType == LightingTilemapCollider.Isometric.MaskType.Sprite) {
				return;
			}

			GL.Color(Color.white);

			Vector2 lightPosition = -light.transform.position;
			LightingTilemapCollider.Base tilemapCollider = id.GetCurrentTilemap();
			Vector2 scale = tilemapCollider.TileWorldScale();

			MeshObject tileMesh = LightingTile.Isometric.GetStaticMesh(id);

			foreach(LightingTile tile in id.isometric.mapTiles) {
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