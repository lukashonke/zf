using UnityEngine;
using LightSettings;

namespace Rendering.Light {

    public class TilemapRectangle {
        public static VirtualSpriteRenderer virtualSpriteRenderer = new VirtualSpriteRenderer();
        
        static public void Sprite(Light2D light, LightTilemapCollider2D id, Material material, LayerSetting layerSetting) {
            Vector2 lightPosition = -light.transform.position;

            LightingTilemapCollider.Base tilemap = id.GetCurrentTilemap();
            Vector2 scale = tilemap.TileWorldScale();
            float rotation = id.transform.eulerAngles.z;
            
            int count = id.rectangle.chunkManager.GetTiles(light.GetWorldRect());

            Texture2D currentTexture = null;
            Color currentColor = Color.black;

            GL.Begin(GL.QUADS);

            for(int i = 0; i < count; i++) {
                LightingTile tile = id.rectangle.chunkManager.display[i];

                if (tile.GetOriginalSprite() == null) {
                    return;
                }

                Vector2 tilePosition = tile.GetWorldPosition(tilemap);

                tilePosition += lightPosition;

                if (tile.NotInRange(tilePosition, light.size)) {
                    continue;
                }

                virtualSpriteRenderer.sprite = tile.GetOriginalSprite();

                if (virtualSpriteRenderer.sprite.texture == null) {
                    continue;
                }

                
                Color color = LayerSettingColor.Get(tilePosition, layerSetting, MaskEffect.Lit);
                

                if (currentTexture != virtualSpriteRenderer.sprite.texture || currentColor != color) {
                    currentTexture = virtualSpriteRenderer.sprite.texture;
                    currentColor = color;

                    material.mainTexture = currentTexture;
                    material.color = currentColor;

                    material.SetPass(0);
                }
    
                Universal.Sprite.FullRect.Simple.Draw(tile.spriteMeshObject, material, virtualSpriteRenderer, tilePosition, scale, rotation);
            }

             GL.End();

            material.mainTexture = null;
        }

        static public void BumpedSprite(Light2D light, LightTilemapCollider2D id, Material material) {
            Texture bumpTexture = id.bumpMapMode.GetBumpTexture();

            if (bumpTexture == null) {
                return;
            }

            material.SetTexture("_Bump", bumpTexture);

            Vector2 lightPosition = -light.transform.position;

            LightingTilemapCollider.Base tilemap = id.GetCurrentTilemap();
            Vector2 scale = tilemap.TileWorldScale();

            Texture2D currentTexture = null;

            GL.Begin(GL.QUADS);

            foreach(LightingTile tile in id.rectangle.mapTiles) {
                if (tile.GetOriginalSprite() == null) {
                    return;
                }

                Vector2 tilePosition = tilemap.TileWorldPosition(tile);

                tilePosition += lightPosition;

                if (tile.NotInRange(tilePosition, light.size)) {
                    continue;
                }

                virtualSpriteRenderer.sprite = tile.GetOriginalSprite();

                if (virtualSpriteRenderer.sprite.texture == null) {
                    continue;
                }

                if (currentTexture != virtualSpriteRenderer.sprite.texture) {
                    currentTexture = virtualSpriteRenderer.sprite.texture;
                    material.mainTexture = currentTexture;

                    material.SetPass(0);
                }
    
                Universal.Sprite.FullRect.Simple.DrawPass(tile.spriteMeshObject, virtualSpriteRenderer, tilePosition, scale, tile.worldRotation);
            }

            GL.End();

            material.mainTexture = null;
        }

        static public void MaskShape(Light2D light, LightTilemapCollider2D id) {
            Vector2 lightPosition = -light.transform.position;
            bool isGrid = id.rectangle.maskType == LightingTilemapCollider.Rectangle.MaskType.Grid;

            LightingTilemapCollider.Base tilemap = id.GetCurrentTilemap();
            Vector2 scale = tilemap.TileWorldScale();

            float rotation = id.transform.eulerAngles.z;

            MeshObject tileMesh = null;	
            if (isGrid) {
                tileMesh = LightingTile.Rectangle.GetStaticMesh(id);
            }

            GL.Color(Color.white);

            int count = id.superTilemapEditor.chunkManager.GetTiles(light.GetWorldRect());

            for(int i = 0; i < count; i++) {
                LightingTile tile = id.superTilemapEditor.chunkManager.display[i];

                Vector2 tilePosition = tilemap.TileWorldPosition(tile);

                tilePosition += lightPosition;
                
                if (tile.NotInRange(tilePosition, light.size)) {
                    continue;
                }

                if (isGrid == false) {
                    tileMesh = null;
                    tileMesh = tile.GetDynamicMesh();
                }

                if (tileMesh == null) {
                    continue;
                }

                GLExtended.DrawMeshPass(tileMesh, tilePosition, scale, rotation);		
            }
        }
    }
}