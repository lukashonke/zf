using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono;
using Assets.Scenes.Scripts.Mono.Entities.Structures;
using UnityEngine;
using UnityEngine.Tilemaps;
using Object = UnityEngine.Object;

namespace Assets.Scenes.Scripts.Util
{
    public static class TilemapUtils
    {
        public static bool debug = false;

        public static Vector3Int Cast(Vector3 v)
        {
            return new Vector3Int((int)Math.Round(v.x), (int)Math.Round(v.y), (int)Math.Round(v.z));
        }

        public static void DebugHighlightTiles(Vector3 pos, Tilemap tilemap, bool onlyIfExists)
        {
            if (!debug) return;

            var tilePos = tilemap.WorldToCell(pos);

            if (onlyIfExists && tilemap.GetTile(tilemap.WorldToCell(pos)) == null)
            {
                return;
            }

            Gamesystem.Instance.GamespaceCanvas.AddMessage(pos, $"{tilePos.x},{tilePos.y}", 10f, false);
        }

        public static Vector3Int? FirstTileInDirection(Vector3 fromPos, Vector3Int direction, Tilemap tilemap, out List<Vector3Int> tilesContained, int limit=100)
        {
            var tilePos = tilemap.WorldToCell(fromPos);

            DebugHighlightTiles(fromPos, tilemap, false);

            tilesContained = new List<Vector3Int>();

            tilePos += direction;
            TileBase tile = tilemap.GetTile(tilePos);
            if (tile != null) return tilePos;

            while (--limit > 0)
            {
                tilePos += direction;
                fromPos += direction;

                tilesContained.Add(tilemap.WorldToCell(fromPos));

                DebugHighlightTiles(fromPos, tilemap, false);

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

        public static Vector3 TileCenter(Vector3Int posInt, Tilemap tilemap)
        {
            var pos = tilemap.CellToWorld(posInt);

            var cellSize = tilemap.layoutGrid.cellSize / 2f;

            pos += cellSize;

            return pos;
        }

        public static Vector3Int[] GetTilesInLine(Tilemap tilemap, Vector3 from, Vector3 to)
        {
            var fromInt = tilemap.WorldToCell(from);
            var toInt = tilemap.WorldToCell(to);

            return GetTilesInLine(tilemap, fromInt, toInt);
        }

        public static Vector3Int[] GetTilesInLine(Tilemap tilemap, Vector3Int fromInt, Vector3Int toInt)
        {
            if (fromInt == toInt) return new[] {fromInt};

            var diffX = fromInt.x - toInt.x;
            var diffY = fromInt.y - toInt.y;

            bool horizontal = Math.Abs(diffX) > Math.Abs(diffY);
            bool plus = (horizontal && diffX < 0) || (!horizontal && diffY < 0);

            Vector3Int direction;
            if (horizontal)
            {
                if (plus) direction = new Vector3Int(1, 0, 0);
                else direction = new Vector3Int(-1, 0, 0);
                toInt.y = fromInt.y;
            }
            else
            {
                if (plus) direction = new Vector3Int(0, 1, 0);
                else direction = new Vector3Int(0, -1, 0);
                toInt.x = fromInt.x;
            }

            Vector3Int current = fromInt;
            var limit = 100;

            List<Vector3Int> points = new List<Vector3Int>();

            while (current != toInt && --limit > 0)
            {
                points.Add(current);

                current += direction;
            }

            points.Add(toInt);

            return points.ToArray();
        }

        /// <summary>
        /// - selects X
        /// XXXXX
        /// XTTTX
        /// XXXXX
        /// </summary>
        /// <param name="rectTiles"></param>
        /// <returns></returns>
        public static List<Vector3Int> GetRectangleBorderTiles(Vector3Int[] rectTiles)
        {
            int minX = rectTiles.Min(t => t.x);
            int maxX = rectTiles.Max(t => t.x);
            int minY = rectTiles.Min(t => t.y);
            int maxY = rectTiles.Max(t => t.y);

            var retValue = new List<Vector3Int>();

            for (int x = minX; x <= maxX; x++)
            {
                for (int y = minY; y <= maxY; y++)
                {
                    if (x == minX || x == maxX || y == minY || y == maxY)
                    {
                        retValue.Add(new Vector3Int(x, y, 0));
                    }
                }
            }

            return retValue;
        }

        /// <summary>
        /// Selects X: (if offset=1)
        /// XXXXXXX
        /// XTTTTTX
        /// XTTTTTX
        /// XTTTTTX
        /// XXXXXXX
        /// </summary>
        /// <param name="rectTiles"></param>
        /// <param name="offset"></param>
        /// <returns></returns>
        public static List<Vector3Int> GetRectangleNextToBorderTiles(Vector3Int[] rectTiles, int offset=1)
        {
            var retValue = new List<Vector3Int>();

            foreach (Vector3Int tile in rectTiles)
            {
                var left = new Vector3Int(tile.x - 1, tile.y, 0);
                var right = new Vector3Int(tile.x + 1, tile.y, 0);
                var up = new Vector3Int(tile.x, tile.y + 1, 0);
                var down = new Vector3Int(tile.x, tile.y - 1, 0);

                if (rectTiles.All(r => r != left))
                {
                    retValue.Add(left);
                }

                if (rectTiles.All(r => r != right))
                {
                    retValue.Add(right);
                }

                if (rectTiles.All(r => r != up))
                {
                    retValue.Add(up);
                }

                if (rectTiles.All(r => r != down))
                {
                    retValue.Add(down);
                }
            }

            /*int minX = rectTiles.Min(t => t.x) - offset;
            int maxX = rectTiles.Max(t => t.x) + offset;
            int minY = rectTiles.Min(t => t.y) - offset;
            int maxY = rectTiles.Max(t => t.y) + offset;

            for (int x = minX; x <= maxX; x++)
            {
                for (int y = minY; y <= maxY; y++)
                {
                    if (x == minX || x == maxX || y == minY || y == maxY)
                    {
                        retValue.Add(new Vector3Int(x, y, 0));
                    }
                }
            }*/

            return retValue;
        }

        public static Vector3Int[] GetTilesInRect(Tilemap tilemap, Vector3 from, Vector3 to, bool borderOnly)
        {
            var fromInt = tilemap.WorldToCell(from);
            var toInt = tilemap.WorldToCell(to);

            int fromX = Math.Min(fromInt.x, toInt.x);
            int targetX = Math.Max(fromInt.x, toInt.x);

            int fromY = Math.Min(fromInt.y, toInt.y);
            int targetY = Math.Max(fromInt.y, toInt.y);

            var tiles = new List<Vector3Int>();

            for (int x = fromX; x <= targetX; x++)
            {
                for (int y = fromY; y <= targetY; y++)
                {
                    if (!borderOnly || x == fromX || x == targetX || y == fromY || y == targetY)
                    {
                        tiles.Add(new Vector3Int(x, y, fromInt.z));
                    }
                }
            }

            return tiles.ToArray();

            /*var a = fromInt;
            var b = toInt;

            if(a == b) return new Vector3Int[] {a};

            // is actually a line
            if (a.x == b.x || a.y == b.y) return GetTilesInLine(tilemap, from, to);

            b = new Vector3Int(toInt.x, fromInt.y, a.z);
            var c = toInt;
            var d = new Vector3Int(fromInt.x, toInt.y, a.z);

            var borders = GetTilesInLine(tilemap, a, b)
                .Union(GetTilesInLine(tilemap, b, c))
                .Union(GetTilesInLine(tilemap, c, d))
                .Union(GetTilesInLine(tilemap, d, a));

            //return new Vector3Int[] {a, b, c, d};
            return borders.ToArray();*/
            
        }

        public static Vector3Int PositionToTilePos(Vector3 pos, Tilemap tilemap)
        {
            var posInt = tilemap.WorldToCell(pos);

            return posInt;
        }

        public static GameObject GetStructureGameobjectAtTile(GridInformation gridInformation, Vector3Int posInt)
        {
            return gridInformation.GetPositionProperty(posInt, "Structure", (Object) null) as GameObject;
        }

        public static Structure GetStructureAtTile(GridInformation gridInformation, Vector3Int posInt)
        {
            return (gridInformation.GetPositionProperty(posInt, "Structure", (Object) null) as GameObject)?.GetEntity() as Structure;
        }
    }
}
