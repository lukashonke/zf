using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using LightingTilemapCollider;

 #if (SUPER_TILEMAP_EDITOR)

    namespace SuperTilemapEditorSupport {
        
        public class RenderingColliderMask { 

            public class WithoutAtlas {   
            
                static public void Sprite(Light2D light, LightTilemapCollider2D id, Material material) {
                    Vector2 lightPosition = -light.transform.position;
                    LightingTilemapCollider.Base tilemapCollider = id.GetCurrentTilemap();

                    if (id.superTilemapEditor.tilemap != null) {
                        if (id.superTilemapEditor.tilemap.Tileset != null) {
                            material.mainTexture = id.superTilemapEditor.tilemap.Tileset.AtlasTexture;
                        }
                    }
                
                    material.SetPass (0); 
                    GL.Begin (GL.QUADS);
        
                    foreach(LightingTile tile in id.superTilemapEditor.mapTiles) {
                        tile.UpdateTransform(tilemapCollider);
                        
                        Vector2 tilePosition = tile.GetWorldPosition(tilemapCollider);
                        tilePosition += lightPosition;

                        if (tile.NotInRange(tilePosition, light.size)) {
                            continue;
                        }

                        Vector2 scale = tile.worldScale * 0.5f;

                        if (tile.flipX) {
                            scale.x = -scale.x;
                        }

                        if (tile.flipY) {
                            scale.y = -scale.y;
                        }
                    
                        Rendering.Universal.Texture.DrawPassSTE(tilePosition, scale, tile.uv, tile.worldRotation, 0);
                    }

                    GL.End ();

                    material.mainTexture = null;
                }

                static public void BumpedSprite(Light2D light, LightTilemapCollider2D id, Material material) {
                    Texture bumpTexture = id.bumpMapMode.GetBumpTexture();

                    if (bumpTexture == null) {
                        return;
                    }

                    material.SetTexture("_Bump", bumpTexture);
                    
                    Vector2 lightPosition = -light.transform.position;
                    LightingTilemapCollider.Base tilemapCollider = id.GetCurrentTilemap();

                    if (id.superTilemapEditor.tilemap != null) {
                        if (id.superTilemapEditor.tilemap.Tileset != null) {
                            material.mainTexture = id.superTilemapEditor.tilemap.Tileset.AtlasTexture;
                        }
                    }
                
                    material.SetPass (0); 
                    GL.Begin (GL.QUADS);
        
                    foreach(LightingTile tile in id.superTilemapEditor.mapTiles) {
                        tile.UpdateTransform(tilemapCollider);
                        
                        Vector2 tilePosition = tile.GetWorldPosition(tilemapCollider);
                        tilePosition += lightPosition;

                        if (tile.NotInRange(tilePosition, light.size)) {
                            continue;
                        }

                        Vector2 scale = tile.worldScale * 0.5f;

                        if (tile.flipX) {
                            scale.x = -scale.x;
                        }

                        if (tile.flipY) {
                            scale.y = -scale.y;
                        }
                    
                        Rendering.Universal.Texture.DrawPassSTE(tilePosition, scale, tile.uv, tile.worldRotation, 0);
                    }

                    GL.End ();

                    material.mainTexture = null;
                }

            }
            
            static public void Grid(Light2D light, LightTilemapCollider2D id) {
                if (id.superTilemapEditor.maskType != SuperTilemapEditorSupport.TilemapCollider2D.MaskType.Grid) {
                    return;
                }

                Vector2 lightPosition = -light.transform.position;
                MeshObject tileMesh = LightingTile.Rectangle.GetStaticMesh(id);
          
                GL.Color(Color.white);

                LightingTilemapCollider.Base tilemapBase = id.GetCurrentTilemap();

                foreach(LightingTile tile in id.superTilemapEditor.mapTiles) {
                    Vector2 tilePosition = tile.GetWorldPosition(tilemapBase);
                    tilePosition += lightPosition;
                    
                    if (tile.NotInRange(tilePosition, light.size)) {
                        continue;
                    }

                    GLExtended.DrawMeshPass(tileMesh, tilePosition, tile.worldScale, tile.worldRotation);		
                }
            }

        }
    }

#else  

    namespace SuperTilemapEditorSupport {
        public class RenderingColliderMask { 
            static public void Grid(Light2D light, LightTilemapCollider2D id) {}

            public class WithoutAtlas {
                static public void Sprite(Light2D light, LightTilemapCollider2D id, Material material) {}
                static public void BumpedSprite(Light2D light, LightTilemapCollider2D id, Material material) {}
            }
    
         }
    }

#endif