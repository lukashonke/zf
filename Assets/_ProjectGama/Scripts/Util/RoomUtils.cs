using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Util
{
    public static class RoomUtils
    {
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
    }
}
