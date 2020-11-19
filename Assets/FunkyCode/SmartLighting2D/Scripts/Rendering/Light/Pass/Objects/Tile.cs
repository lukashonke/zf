using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using LightSettings;

namespace Rendering.Light {

    public class Tile {
		public static VirtualSpriteRenderer virtualSpriteRenderer = new VirtualSpriteRenderer();

       	static public void MaskSprite(LightingTile tile, LayerSetting layerSetting, Material material, Vector2 lightPosition, LightTilemapCollider2D tilemap, float lightSizeSquared) {
			virtualSpriteRenderer.sprite = tile.GetOriginalSprite();

			if (virtualSpriteRenderer.sprite == null) {
				return;
			}

			LightingTilemapCollider.Base tilemapBase = tilemap.GetCurrentTilemap();

			Vector2 tilePosition = tile.GetWorldPosition(tilemapBase) + lightPosition;

			material.color = LayerSettingColor.Get(tilePosition, layerSetting, MaskEffect.Lit);

			material.mainTexture = virtualSpriteRenderer.sprite.texture;

			Universal.Sprite.FullRect.Simple.Draw(tile.spriteMeshObject, material, virtualSpriteRenderer, tilePosition, tile.worldScale, tile.worldRotation);
			
			material.mainTexture = null;
		}
    }
}