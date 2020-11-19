using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.Serialization;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace LightingTilemapCollider {

	[System.Serializable]
    public class Rectangle : Base {
		public enum ShadowType {None, Grid, SpriteCustomPhysicsShape, CompositeCollider};
		public enum MaskType {None, Grid, Sprite, BumpedSprite, SpriteCustomPhysicsShape};
		
		public ShadowType shadowType = ShadowType.Grid;
		public MaskType maskType = MaskType.Sprite;

		public List<Polygon2D> compositeColliders = new List<Polygon2D>();

		private Tilemap tilemap2D;

		public override MapType TilemapType() {
			return(MapType.UnityRectangle);
		}

        public override bool ShadowsDisabled() {
            return(shadowType == ShadowType.None);
        }

        public override bool MasksDisabled() {
            return(maskType == MaskType.None);
        }

        public static ITilemap GetITilemap(Tilemap tilemap) {
			ITilemap iTilemap = (ITilemap) FormatterServices.GetUninitializedObject(typeof(ITilemap));
			typeof(ITilemap).GetField("m_Tilemap", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(iTilemap, tilemap);
			return iTilemap;
		}

		// That is not complete
		override public bool IsCustomPhysicsShape() {
			if (maskType == LightingTilemapCollider.Rectangle.MaskType.SpriteCustomPhysicsShape) {
				return(true);
			}

			if (shadowType == LightingTilemapCollider.Rectangle.ShadowType.SpriteCustomPhysicsShape) {
				return(true);
			}
			return(false);
		}

        public override void Initialize() {
			base.Initialize();
			
			if (UpdateProperties() == false) {
				return;
			}
						
			Tilemap tilemap2D = properties.tilemap;

			TilemapCollider2D tilemapCollider = gameObject.GetComponent<TilemapCollider2D>();
			if (tilemapCollider != null) {
				properties.colliderOffset = tilemapCollider.offset;
			}

			properties.cellAnchor += properties.colliderOffset;

			InitializeGrid();
			InitializeCompositeCollider();

			chunkManager.Update(mapTiles, this);
        }

		private void InitializeCompositeCollider() {
			compositeColliders.Clear();
			
			CompositeCollider2D compositeCollider2D = gameObject.GetComponent<CompositeCollider2D>();

			if (compositeCollider2D != null) {
				compositeColliders = Polygon2DHelper.CreateFromCompositeCollider(compositeCollider2D);
			}
		}
		
		public override Vector2 TileWorldPosition(LightingTile tile) {
			Vector2 position = tilemap2D.CellToWorld(tile.gridPosition);

			float rotation = properties.cellAnchor.Atan2() + tilemap2D.transform.eulerAngles.z * Mathf.Deg2Rad;
			float distance = Mathf.Sqrt(properties.cellAnchor.x * properties.cellAnchor.x + properties.cellAnchor.y * properties.cellAnchor.y);

			position = position.Push(rotation, distance);

			return(position);
		}

		public override float TileWorldRotation(LightingTile tile) {
			float worldRotation = tilemap2D.transform.eulerAngles.z;

			return(worldRotation);
		}

		public override Vector2 TileWorldScale() {
            Transform transform = properties.transform;

            Vector2 scale = Vector2.one;

            scale.x *= transform.lossyScale.x; 
            scale.y *= transform.lossyScale.y;

			bool isGrid = false;
            if (isGrid) {
                scale.x *= properties.cellSize.x;
                scale.y *= properties.cellSize.y;
            }

            return(scale);
        }

		private void InitializeGrid() {
			mapTiles.Clear();

			tilemap2D = properties.tilemap;
			ITilemap tilemap = GetITilemap(tilemap2D);

			foreach (Vector3Int position in tilemap2D.cellBounds.allPositionsWithin) {
				TileData tileData = new TileData();

				TileBase tilebase = tilemap2D.GetTile(position);

				if (tilebase != null) {
					tilebase.GetTileData(position, tilemap, ref tileData);
					
					LightingTile lightingTile = new LightingTile();
				
					lightingTile.gridPosition = position;

					lightingTile.SetOriginalSprite(tileData.sprite);
					lightingTile.GetCustomPhysicsShapePolygons();

					lightingTile.colliderType = tileData.colliderType;

					mapTiles.Add(lightingTile);
				}
			}
		}
    }
}