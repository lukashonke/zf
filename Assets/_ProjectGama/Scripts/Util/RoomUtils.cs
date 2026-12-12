using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Util
{
    public static class RoomUtils
    {
        private static List<PrefabIds> storageAllowedStructures = new List<PrefabIds>() {PrefabIds.LargeStorageBox, PrefabIds.LargeCorpseStorageBox, PrefabIds.Lamp};
        private static List<PrefabIds> monsterExtractorAllowedStructures = new List<PrefabIds>() {PrefabIds.MonsterExtractor, PrefabIds.Lamp};
        private static List<PrefabIds> workshopAllowedStructures = new List<PrefabIds>() {PrefabIds.WorkshopBench, PrefabIds.WoodenDoor, PrefabIds.WoodenWall, PrefabIds.StoneWall, PrefabIds.Lamp };
        private static List<PrefabIds> farmAllowedStructures = new List<PrefabIds>() {PrefabIds.Oven, PrefabIds.LargeOven, PrefabIds.CropField, PrefabIds.WoodenDoor, PrefabIds.WoodenWall, PrefabIds.StoneWall, PrefabIds.Lamp };
        private static List<PrefabIds> heroLoungeAllowedStructures = new List<PrefabIds>() {PrefabIds.Bed, PrefabIds.WoodenDoor, PrefabIds.WoodenWall, PrefabIds.StoneWall, PrefabIds.Lamp };
        private static List<PrefabIds> warriorPortalAllowedStructures = new List<PrefabIds>() {PrefabIds.Barracks, PrefabIds.WoodenDoor, PrefabIds.WoodenWall, PrefabIds.StoneWall, PrefabIds.Lamp };
        private static List<PrefabIds> workerPortalAllowedStructures = new List<PrefabIds>() { PrefabIds.WorkerPortal, PrefabIds.WoodenDoor, PrefabIds.WoodenWall, PrefabIds.StoneWall, PrefabIds.Lamp };
        private static List<PrefabIds> woodcuttersHutAllowedStructures = new List<PrefabIds>() { PrefabIds.StorageBox, PrefabIds.WoodenDoor, PrefabIds.WoodenWall, PrefabIds.StoneWall, PrefabIds.Lamp };
        private static List<PrefabIds> minersHutAllowedStructures = new List<PrefabIds>() { PrefabIds.StorageBox, PrefabIds.WoodenDoor, PrefabIds.WoodenWall, PrefabIds.StoneWall, PrefabIds.Lamp };

        private static List<PrefabIds> storageMinimumRequiredStructures = new List<PrefabIds>() {PrefabIds.LargeStorageBox, PrefabIds.LargeCorpseStorageBox };
        private static List<PrefabIds> monsterExtractorRequiredStructures = new List<PrefabIds>() {PrefabIds.MonsterExtractor };
        private static List<PrefabIds> workshopRequiredStructures = new List<PrefabIds>() {PrefabIds.WorkshopBench};
        private static List<PrefabIds> farmRequiredStructures = new List<PrefabIds>() {PrefabIds.Oven, PrefabIds.CropField};
        private static List<PrefabIds> heroLoungeRequiredStructures = new List<PrefabIds>() {PrefabIds.Bed};
        private static List<PrefabIds> warriorPortalRequiredStructures = new List<PrefabIds>() {PrefabIds.Barracks};
        private static List<PrefabIds> workerPortalRequiredStructures = new List<PrefabIds>() { PrefabIds.WorkerPortal };
        private static List<PrefabIds> woodcuttersHutRequiredStructures = new List<PrefabIds>() { PrefabIds.StorageBox };
        private static List<PrefabIds> minersHutRequiredStructures = new List<PrefabIds>() { PrefabIds.StorageBox };

        public static List<PrefabIds> GetMinimumRequiredStructuresForRoom(RoomType roomType)
        {
            switch (roomType)
            {
                case RoomType.Unknown:
                    return null;
                case RoomType.HeroLounge:
                    return heroLoungeRequiredStructures;
                case RoomType.ZombieExtractor:
                    return monsterExtractorRequiredStructures;
                case RoomType.Storage:
                    return storageMinimumRequiredStructures;
                case RoomType.Workshop:
                    return workshopRequiredStructures;
                case RoomType.Farm:
                    return farmRequiredStructures;
                case RoomType.WarriorQuarters:
                    return warriorPortalRequiredStructures;
                case RoomType.WorkerQuarters:
                    return workerPortalRequiredStructures;
                case RoomType.WoodcuttersHut:
                    return woodcuttersHutRequiredStructures;
                case RoomType.MinersHut:
                    return minersHutRequiredStructures;
                default:
                    throw new ArgumentOutOfRangeException(nameof(roomType), roomType, null);
            }
        }

        public static List<PrefabIds> GetAllowedStructuresForRoom(RoomType roomType)
        {
            switch (roomType)
            {
                case RoomType.Unknown:
                    return null;
                case RoomType.HeroLounge:
                    return heroLoungeAllowedStructures;
                case RoomType.ZombieExtractor:
                    return monsterExtractorAllowedStructures;
                case RoomType.Storage:
                    return storageAllowedStructures;
                case RoomType.Workshop:
                    return workshopAllowedStructures;
                case RoomType.Farm:
                    return farmAllowedStructures;
                case RoomType.WarriorQuarters:
                    return warriorPortalAllowedStructures;
                case RoomType.WorkerQuarters:
                    return workerPortalAllowedStructures;
                case RoomType.WoodcuttersHut:
                    return woodcuttersHutAllowedStructures;
                case RoomType.MinersHut:
                    return minersHutAllowedStructures;
                default:
                    throw new ArgumentOutOfRangeException(nameof(roomType), roomType, null);
            }
        }

        public static Room GetRoomAtPosition(Vector3 pos)
        {
            var posInt = Gamesystem.Instance.GroundTilemap.WorldToCell(pos);

            foreach (Room room in Gamesystem.Instance.GameobjectHolder.rooms)
            {
                if (room.tiles.Any(t => t == posInt))
                {
                    return room;
                }
            }

            return null;
        }

        public static Room GetRoomAtTile(Vector3Int tile)
        {
            return Gamesystem.Instance.GridInformation.GetPositionProperty(tile, "Room", (Object)null) as Room;
        }

        /// <summary>
        /// get nearest room of a certain type from a specified position
        /// </summary>
        public static Room GetNearestRoom(RoomType roomType, Vector3 pos)
        {
            //TODO sort by dist !!! it doesnt take 'pos' into account at all now
            return Gamesystem.Instance.GameobjectHolder.rooms.FirstOrDefault(r => r.GetRoomType() == roomType);
        }

        public static Vector3 GetRandomPositionInRoom(Room room)
        {
            return TilemapUtils.TileCenter(room.tiles[Random.Range(0, room.tiles.Count - 1)], Gamesystem.Instance.StructuresTilemap);
        }

        public static Vector3 GetRoomCenter(Room room)
        {
            int minX = room.tiles.Min(t => t.x);
            int maxX = room.tiles.Max(t => t.x);
            int minY = room.tiles.Min(t => t.y);
            int maxY = room.tiles.Max(t => t.y);

            return new Vector3((maxX + minX) / 2f, (maxY + minY) / 2f);
        }

        /// <summary>
        /// vrati skupiny ("ostruvky") tiles, které spolu nesousedí.
        /// </summary>
        public static List<List<Vector3Int>> GetInconsistentRoomSegments(Room room)
        {
            if(!room.tiles.Any()) return new List<List<Vector3Int>>();

            var retValue = new List<List<Vector3Int>>();

            var tilesArray = room.tiles.ToArray();

            while (tilesArray.Any())
            {
                var firstTile = tilesArray.First();
                var segment = BFS(firstTile, tilesArray);
                retValue.Add(segment.ToList());
                tilesArray = tilesArray.Except(segment).ToArray();
            }

            return retValue;
        }

        /// <summary>
        /// from 'alltiles', returns which tiles are neighbours of 'pos'
        /// </summary>
        private static Vector3Int[] GetNeighbours(Vector3Int pos, Vector3Int[] allTiles)
        {
            var positions = new Vector3Int[]
            {
                new Vector3Int(pos.x + 1, pos.y, pos.z), 
                new Vector3Int(pos.x - 1, pos.y, pos.z), 
                new Vector3Int(pos.x, pos.y + 1, pos.z), 
                new Vector3Int(pos.x, pos.y - 1, pos.z)
            };

            if (allTiles == null) return positions;

            return positions.Where(allTiles.Contains).ToArray();
        }

        /// <summary>
        /// Breadth-first search
        /// takes a starting tile and runs through all tiles
        /// </summary>
        public static HashSet<Vector3Int> BFS(Vector3Int start, Vector3Int[] allTiles) 
        {
            var visited = new HashSet<Vector3Int>();

            if (!allTiles.Contains(start))
            {
                return visited;
            }
                
            var queue = new Queue<Vector3Int>();
            queue.Enqueue(start);

            while (queue.Count > 0) 
            {
                var vertex = queue.Dequeue();

                if (visited.Contains(vertex))
                    continue;

                visited.Add(vertex);

                foreach (var neighbor in GetNeighbours(vertex, allTiles))
                {
                    if (!visited.Contains(neighbor))
                        queue.Enqueue(neighbor);
                }
                    
            }

            return visited;
        }

        public static int MaxHist(int R, int C, int[] row)
        {
            // Create an empty stack. The stack
            // holds indexes of hist[] array.
            // The bars stored in stack are always
            // in increasing order of their heights.
            Stack<int> result = new Stack<int>();

            int top_val; // Top of stack

            int max_area = 0; // Initialize max area in
                              // current row (or histogram)

            int area = 0; // Initialize area with
                          // current top

            // Run through all bars of
            // given histogram (or row)
            int i = 0;
            while (i < C)
            {
                // If this bar is higher than the
                // bar on top stack, push it to stack
                if (result.Count == 0
                    || row[result.Peek()] <= row[i])
                {
                    result.Push(i++);
                }

                else
                {
                    // If this bar is lower than top
                    // of stack, then calculate area of
                    // rectangle with stack top as
                    // the smallest (or minimum height)
                    // bar. 'i' is 'right index' for
                    // the top and element before
                    // top in stack is 'left index'
                    top_val = row[result.Peek()];
                    result.Pop();
                    area = top_val * i;

                    if (result.Count > 0)
                    {
                        area
                            = top_val * (i - result.Peek() - 1);
                    }
                    max_area = Math.Max(area, max_area);
                }
            }

            // Now pop the remaining bars from
            // stack and calculate area with
            // every popped bar as the smallest bar
            while (result.Count > 0)
            {
                top_val = row[result.Peek()];
                result.Pop();
                area = top_val * i;
                if (result.Count > 0)
                {
                    area = top_val * (i - result.Peek() - 1);
                }

                max_area = Math.Max(area, max_area);
            }
            return max_area;
        }

        // Returns area of the largest
        // rectangle with all 1s in A[][]
        public static int MaxRectangle(int R, int C, int[][] A)
        {
            // Calculate area for first row
            // and initialize it as result
            int result = MaxHist(R, C, A[0]);

            // iterate over row to find
            // maximum rectangular area
            // considering each row as histogram
            for (int i = 1; i < R; i++)
            {
                for (int j = 0; j < C; j++)
                {

                    // if A[i][j] is 1 then
                    // add A[i -1][j]
                    if (A[i][j] == 1)
                    {
                        A[i][j] += A[i - 1][j];
                    }
                }

                // Update result if area with current
                // row (as last row of rectangle) is more
                result = Math.Max(result, MaxHist(R, C, A[i]));
            }

            return result;
        }
    }
}
