using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using UnityEngine;
using UnityEngine.Tilemaps;
using Object = UnityEngine.Object;

namespace Assets._ProjectGama.Scripts.Util
{
    /// <summary>
    /// utility methods for working with Unity Tilemaps
    /// https://docs.unity3d.com/Manual/class-Tilemap.html
    /// </summary>
    public static class TilemapUtils
    {
        public static bool debug = false;

        /// <summary>
        /// casts 'world position vector' to 'tilemap vector'
        /// </summary>
        public static Vector3Int Cast(Vector3 v)
        {
            return new Vector3Int((int)Math.Round(v.x), (int)Math.Round(v.y), (int)Math.Round(v.z));
        }

        public static Vector3Int[] GetTilePositionsFromBounds(Bounds b, Tilemap tilemap)
        {
            return GetTilePositionsInRect(tilemap, b.min + new Vector3(0.01f, 0.01f), b.max - new Vector3(0.01f, 0.01f), false);
        }

        public static List<Vector3Int> GetSurroundingWalkableTiles(Vector3Int tilePosition, BuildDirectionType directionType, int distance)
        {
            Vector3Int[] positions;

            if (distance == 1)
            {
                if (directionType == BuildDirectionType.All8Directions)
                {
                    positions = new Vector3Int[]
                    {
                        new Vector3Int(tilePosition.x + 1, tilePosition.y, tilePosition.z),
                        new Vector3Int(tilePosition.x - 1, tilePosition.y, tilePosition.z),
                        new Vector3Int(tilePosition.x, tilePosition.y + 1, tilePosition.z),
                        new Vector3Int(tilePosition.x, tilePosition.y - 1, tilePosition.z),

                        new Vector3Int(tilePosition.x - 1, tilePosition.y - 1, tilePosition.z),
                        new Vector3Int(tilePosition.x - 1, tilePosition.y + 1, tilePosition.z),
                        new Vector3Int(tilePosition.x + 1 , tilePosition.y + 1, tilePosition.z),
                        new Vector3Int(tilePosition.x + 1 , tilePosition.y - 1, tilePosition.z)
                    };
                }
                else if (directionType == BuildDirectionType.UpDownLeftRight)
                {
                    positions = new Vector3Int[]
                    {
                        new Vector3Int(tilePosition.x + 1, tilePosition.y, tilePosition.z),
                        new Vector3Int(tilePosition.x - 1, tilePosition.y, tilePosition.z),
                        new Vector3Int(tilePosition.x, tilePosition.y + 1, tilePosition.z),
                        new Vector3Int(tilePosition.x, tilePosition.y - 1, tilePosition.z)
                    };
                }
                else if (directionType == BuildDirectionType.Diagonal4Directions)
                {
                    positions = new Vector3Int[]
                    {
                        new Vector3Int(tilePosition.x - 1, tilePosition.y - 1, tilePosition.z),
                        new Vector3Int(tilePosition.x - 1, tilePosition.y + 1, tilePosition.z),
                        new Vector3Int(tilePosition.x + 1 , tilePosition.y + 1, tilePosition.z),
                        new Vector3Int(tilePosition.x + 1 , tilePosition.y - 1, tilePosition.z)
                    };
                }
                else throw new InvalidOperationException("unsupported direction type");
            }
            else if (distance > 1)
            {
                // if distance more than 1, dont care about direction
                var minx = tilePosition.x - distance;
                var maxx = tilePosition.x + distance;

                var miny = tilePosition.y - distance;
                var maxy = tilePosition.y + distance;

                positions = GetTilePositionsInRect(new Vector3Int(minx, miny, 0), new Vector3Int(maxx, maxy, 0), true);
            }
            else
            {
                throw new InvalidOperationException("wrong distance");
            }

            var result = new List<Vector3Int>();
            var gridInformation = Gamesystem.Instance.GridInformation;

            //TODO what if someone places there something when worker is already heading there

            //Shapes.Draw.Rectangle();

            foreach (Vector3Int position in positions)
            {
                // debug
                /*if (distance > 1)
                {
                    ShapesDrawer.Draw(() => TilemapUtils.DebugTile(position, new Color(0, 1, 0, 0.15f)), .1f, true);
                }
                else if (directionType == BuildDirectionType.All8Directions)
                {
                    ShapesDrawer.Draw(() => TilemapUtils.DebugTile(position, new Color(0, 1, 0, 0.5f)), .1f, true);
                }
                else if (directionType == BuildDirectionType.Diagonal4Directions)
                {
                    ShapesDrawer.Draw(() => TilemapUtils.DebugTile(position, new Color(0, 1, 0, 0.25f)), .5f, true);
                }
                else if (directionType == BuildDirectionType.UpDownLeftRight)
                {
                    ShapesDrawer.Draw(() => TilemapUtils.DebugTile(position, new Color(0, 1, 0, 0.4f)), .1f, true);
                }*/

                if (Utils.CanStepOn(position))
                {
                    result.Add(position);
                }
            }

            return result;
        }

        /// <summary>
        /// from a fixed position, in a fixed direction, find first Tile in a Tilemap.
        /// Example usage: find first structure (in Structures tilemap) from some position in some direction
        /// </summary>
        /// <param name="fromPos">position to start looking from</param>
        /// <param name="direction">direction to look in</param>
        /// <param name="tilemap">tilemap with tiles. Example Structures tilemap</param>
        /// <param name="tilesContained">returns all tile positions which do not have any tile in the specified tilemap</param>
        /// <param name="limit">limit how far (how many tiles) to look</param>
        /// <returns></returns>
        public static Vector3Int? FirstTileInDirection(Vector3 fromPos, Vector3Int direction, Tilemap tilemap, out List<Vector3Int> tilesContained, int limit=100, Func<Vector3Int, bool> checkTilePossibleFunc = null)
        {
            var tilePos = tilemap.WorldToCell(fromPos);

            DebugHighlightTiles(fromPos, tilemap, false);

            tilesContained = new List<Vector3Int>();

            tilePos += direction;
            TileBase tile = tilemap.GetTile(tilePos);
            if (tile != null) return tilePos;

            while (limit-- > 0)
            {
                tilePos += direction;
                fromPos += direction;

                tilesContained.Add(tilemap.WorldToCell(fromPos));

                DebugHighlightTiles(fromPos, tilemap, false);

                if (checkTilePossibleFunc != null)
                {
                    if (!checkTilePossibleFunc(tilePos)) return tilePos;
                }
                else
                {
                    tile = tilemap.GetTile(tilePos);
                    if (tile != null) return tilePos;
                }
            }

            return null;
        }

        /// <summary>
        /// returns Tile at a position in a tilemap. Returns null if no tile is there
        /// </summary>
        public static TileBase GetTileAtPosition(Vector3Int posInt, Tilemap tilemaps)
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

            TileBase[] tilesAtPositions = positions.Select(p => GetTileAtPosition(p, tilemap)).ToArray();

            return tilesAtPositions;
        }

        /// <summary>
        /// returns Tiles in a position from a list of tilemaps.
        /// </summary>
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

        /// <summary>
        /// returns world position at a center of a tile in a tilemap
        /// </summary>
        public static Vector3 TileCenter(Vector3Int posInt, Tilemap tilemap)
        {
            var pos = tilemap.CellToWorld(posInt);

            var cellSize = tilemap.layoutGrid.cellSize / 2f;

            pos += cellSize;

            return pos;
        }

        /// <summary>
        /// returns tiles (if any tiles exist) from one position to another. 
        /// </summary>
        /// <param name="tilemap">tiles will be searched in this tilemap</param>
        /// <param name="from">world position from</param>
        /// <param name="to">world position to</param>
        /// <returns></returns>
        public static Vector3Int[] GetTilePositionsInLine(Tilemap tilemap, Vector3 from, Vector3 to)
        {
            var fromInt = tilemap.WorldToCell(@from);
            var toInt = tilemap.WorldToCell(to);

            return GetTilePositionsInLine(fromInt, toInt);
        }

        /// <summary>
        /// returns tiles (if any tiles exist) from one position to another. 
        /// </summary>
        /// <param name="fromInt">tile position from</param>
        /// <param name="toInt">tile position to</param>
        /// <returns></returns>
        public static Vector3Int[] GetTilePositionsInLine(Vector3Int fromInt, Vector3Int toInt)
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
        /// if input:
        /// TTTTT
        /// TTTTT
        /// TTTTT
        /// - selects X
        /// XXXXX
        /// XTTTX
        /// XXXXX
        /// </summary>
        public static List<Vector3Int> GetRectangleBorderTilePositions(Vector3Int[] rectTiles)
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
        /// If input:
        /// TTTTT
        /// TTTTT
        /// TTTTT
        /// -> selects X: (example assumes offset=1)
        /// XXXXXXX
        /// XTTTTTX
        /// XTTTTTX
        /// XTTTTTX
        /// XXXXXXX
        /// </summary>
        public static List<Vector3Int> GetRectangleNextToBorderTilePositions(Vector3Int[] rectTiles, int offset=1)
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

            return retValue;
        }

        public static List<Vector3Int> GetRectangleNextToBorderTilePositionsIncludeCorner(Vector3Int[] rectTiles, int offset = 1)
        {
            var retValue = new List<Vector3Int>();

            foreach (Vector3Int tile in rectTiles)
            {
                var left = new Vector3Int(tile.x - 1, tile.y, 0);
                var right = new Vector3Int(tile.x + 1, tile.y, 0);
                var up = new Vector3Int(tile.x, tile.y + 1, 0);
                var down = new Vector3Int(tile.x, tile.y - 1, 0);

                var upLeft = new Vector3Int(tile.x - 1, tile.y + 1, 0);
                var upRight = new Vector3Int(tile.x + 1, tile.y + 1, 0);
                var downLeft = new Vector3Int(tile.x - 1, tile.y - 1, 0);
                var downRight = new Vector3Int(tile.x + 1, tile.y - 1, 0);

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

                if (rectTiles.All(r => r != upLeft))
                {
                    retValue.Add(upLeft);
                }

                if (rectTiles.All(r => r != downLeft))
                {
                    retValue.Add(downLeft);
                }

                if (rectTiles.All(r => r != upRight))
                {
                    retValue.Add(upRight);
                }

                if (rectTiles.All(r => r != downRight))
                {
                    retValue.Add(downRight);
                }
            }

            return retValue.Distinct().ToList();
        }
        
        public static Vector3Int[] GetTilePositionsFromCenter(Vector3Int center, Vector3Int[] tilesToAdd)
        {
            var tiles = Pathfinding.Util.ListPool<Vector3Int>.Claim();

            try
            {
                for (var index = 0; index < tilesToAdd.Length; index++)
                {
                    Vector3Int tile = tilesToAdd[index];
                    
                    tiles.Add(tile + center);
                }

                return tiles.ToArray();
            }
            finally
            {
                Pathfinding.Util.ListPool<Vector3Int>.Release(tiles);
            }
        }

        /// <summary>
        /// create a rectangle with FROM position (bottom left corner) and TO position (top right corner)
        /// returns all tile positions that are within this rectangle
        /// </summary>
        /// <param name="fromInt">from position</param>
        /// <param name="toInt">to position</param>
        /// <param name="borderOnly">if true, returns only border tile position</param>
        /// <returns></returns>
        public static Vector3Int[] GetTilePositionsInRect(Vector3Int fromInt, Vector3Int toInt, bool borderOnly)
        {
            int fromX = Math.Min(fromInt.x, toInt.x);
            int targetX = Math.Max(fromInt.x, toInt.x);

            int fromY = Math.Min(fromInt.y, toInt.y);
            int targetY = Math.Max(fromInt.y, toInt.y);

            var tiles = Pathfinding.Util.ListPool<Vector3Int>.Claim();

            try
            {
                for (int x = fromX; x <= targetX; x++)
                {
                    for (int y = fromY; y <= targetY; y++)
                    {
                        if (!borderOnly || x == fromX || x == targetX || y == fromY || y == targetY)
                        {
                            var v = new Vector3Int(x, y, fromInt.z);

                            tiles.Add(v);
                        }
                    }
                }
                
                return tiles.ToArray();
            }
            finally
            {
                Pathfinding.Util.ListPool<Vector3Int>.Release(tiles);
            }
        }

        // same as GetTilePositionsInRect but uses world position
        public static Vector3Int[] GetTilePositionsInRect(Tilemap tilemap, Vector3 from, Vector3 to, bool borderOnly)
        {
            var fromInt = tilemap.WorldToCell(@from);
            var toInt = tilemap.WorldToCell(to);

            return GetTilePositionsInRect(fromInt, toInt, borderOnly);
        }

        /// <summary>
        /// convert world position to tile position
        /// </summary>
        public static Vector3Int PositionToTilePos(Vector3 pos, Tilemap tilemap)
        {
            var posInt = tilemap.WorldToCell(pos);

            return posInt;
        }

        /// <summary>
        /// returns Structure gameobject at a certain tile position. 
        /// Can return null
        /// </summary>
        public static GameObject GetStructureGameobjectAtTile(GridInformation gridInformation, Vector3Int posInt)
        {
            return gridInformation.GetPositionProperty(posInt, "Structure", (Object) null) as GameObject;
        }

        /// <summary>
        /// returns Structure at a certain tile position. 
        /// Can return null
        /// </summary>
        public static Structure GetStructureAtTile(GridInformation gridInformation, Vector3Int posInt)
        {
            var obj = (gridInformation.GetPositionProperty(posInt, "Structure", (Object) null) as GameObject);
            if(obj != null)
                return obj.GetEntity() as Structure;
            return null;
        }

        public static ConstructionEntity GetConstructionEntityAtTile(GridInformation gridInformation, Vector3Int posInt)
        {
            var obj = (gridInformation.GetPositionProperty(posInt, "ConstructionEntity", (Object) null) as GameObject);
            if(obj != null)
                return obj.GetComponent<ConstructionEntity>();

            return null;
        }

        public static GameObject GetConstructionGameobjectAtTile(GridInformation gridInformation, Vector3Int posInt)
        {
            return gridInformation.GetPositionProperty(posInt, "ConstructionEntity", (Object)null) as GameObject;
        }

        public static bool IsWallOnTile(GridInformation gridInformation, Vector3Int posInt)
        {
            var entity = GetStructureAtTile(gridInformation, posInt);
            if (entity != null && entity is Wall) return true;

            var cEntity = GetConstructionEntityAtTile(gridInformation, posInt);
            if (cEntity != null && cEntity.prefab.GetEntity() is Wall) return true;

            return false;
        }

        public static bool IsWallOrDoorOnTile(GridInformation gridInformation, Vector3Int posInt)
        {
            var entity = GetStructureAtTile(gridInformation, posInt);
            if (entity != null && (entity is Wall || entity is Door)) return true;

            var cEntity = GetConstructionEntityAtTile(gridInformation, posInt);
            if (cEntity != null && (cEntity.prefab.GetEntity() is Wall || cEntity.prefab.GetEntity() is Door)) return true;

            return false;
        }

        private static void DebugHighlightTiles(Vector3 pos, Tilemap tilemap, bool onlyIfExists)
        {
            if (!debug) return;

            var tilePos = tilemap.WorldToCell(pos);

            if (onlyIfExists && tilemap.GetTile(tilemap.WorldToCell(pos)) == null)
            {
                return;
            }

            Gamesystem.Instance.GamespaceCanvas.AddMessage(pos, $"{tilePos.x},{tilePos.y}", 10f, false);
        }

        public static void DebugTile(Vector3Int tile, Color color)
        {
            var tilemap = Gamesystem.Instance.StructuresTilemap;

            var min = tilemap.CellToWorld(tile);

            Shapes.Draw.Rectangle(new Rect(min, new Vector2(1, 1)), color);
        }
        
        public static Bounds GetTileBounds(Vector3 position)
        {
            var tilePos = Gamesystem.Instance.StructuresTilemap.WorldToCell(position);
            var pos = TilemapUtils.TileCenter(tilePos, Gamesystem.Instance.StructuresTilemap);

            var bounds = new Bounds(pos, new Vector3(1.5f, 1.5f));

            return bounds;
        }
    }
}
