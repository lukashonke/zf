using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets.Scenes.Scripts.Util
{
    public static class TilemapUtils
    {
        public static bool debug = false;

        public static Vector3Int Cast(Vector3 v)
        {
            return new Vector3Int((int)Math.Round(v.x), (int)Math.Round(v.y), (int)Math.Round(v.z));
        }

        public static void HighlightTiles(Vector3 pos, Tilemap tilemap, bool onlyIfExists)
        {
            if (!debug) return;

            var tilePos = tilemap.WorldToCell(pos);

            if (onlyIfExists && tilemap.GetTile(tilemap.WorldToCell(pos)) == null)
            {
                return;
            }

            Gamesystem.Instance.GamespaceCanvas.AddMessage(pos, $"{tilePos.x},{tilePos.y}", 10f, false);
        }

        public static Vector3Int? FirstTileInDirection(Vector3 fromPos, Vector3Int direction, Tilemap tilemap, int limit=100)
        {
            var tilePos = tilemap.WorldToCell(fromPos);

            HighlightTiles(fromPos, tilemap, false);

            tilePos += direction;
            TileBase tile = tilemap.GetTile(tilePos);
            if (tile != null) return tilePos;

            while (--limit > 0)
            {
                tilePos += direction;
                fromPos += direction;

                HighlightTiles(fromPos, tilemap, false);

                tile = tilemap.GetTile(tilePos);
                if (tile != null) return tilePos;
            }

            return null;
        }

        public static TileBase GetTilesAtPosition(Vector3Int posInt, Tilemap tilemaps)
        {
            return tilemaps.GetTile(posInt);
        }

        /// <summary>
        /// Returns array of 4 elements: 
        /// [0] = x + 1 (right); 
        /// [1] = x - 1 (left); 
        /// [2] = y + 1 (up); 
        /// [3] = y - 1 (down).
        /// </summary>
        public static TileBase[] GetSurroundingTiles(Vector3Int tilePosition, Tilemap tilemap)
        {
            var positions = new Vector3Int[]
            {
                new Vector3Int(tilePosition.x + 1, tilePosition.y, tilePosition.z), 
                new Vector3Int(tilePosition.x - 1, tilePosition.y, tilePosition.z), 
                new Vector3Int(tilePosition.x, tilePosition.y + 1, tilePosition.z), 
                new Vector3Int(tilePosition.x, tilePosition.y - 1, tilePosition.z)
            };

            TileBase[] tilesAtPositions = positions.Select(p => GetTilesAtPosition(p, tilemap)).ToArray();

            return tilesAtPositions;
        }

        public static TileBase[] GetTilesAtPosition(Vector3Int posInt, params Tilemap[] tilemaps)
        {
            if (tilemaps.Length == 1)
            {
                return new [] { tilemaps[0].GetTile(posInt) };
            }
            else
            {
                var tiles = new List<TileBase>();
                foreach (Tilemap tilemap in tilemaps)
                {
                    var t = tilemap.GetTile(posInt);
                    if (t != null)
                    {
                        tiles.Add(t);
                    }
                }

                return tiles.ToArray();
            }
        }

        public static Vector3 PathToTile(Vector3Int posInt, Tilemap tilemap)
        {
            var pos = tilemap.CellToWorld(posInt);

            var cellSize = tilemap.layoutGrid.cellSize / 2f;

            pos += cellSize;

            return pos;
        }

        public static Vector3Int PositionToTilePos(Vector3 pos, Tilemap tilemap)
        {
            var posInt = tilemap.WorldToCell(pos);

            return posInt;
        }
    }
}
