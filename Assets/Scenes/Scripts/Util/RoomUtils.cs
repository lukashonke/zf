using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono;
using Assets.Scenes.Scripts.Mono.Rooms;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Scenes.Scripts.Util
{
    public static class RoomUtils
    {
        public static Room GetNearestRoom(RoomType roomType)
        {
            //TODO sort by dist
            return Gamesystem.Instance.GameobjectSelector.rooms.FirstOrDefault(r => r is BarracksRoom);
        }

        public static Vector3 GetRandomRoomPosition(Room room)
        {
            return TilemapUtils.TileCenter(room.tiles[Random.Range(0, room.tiles.Count - 1)], Gamesystem.Instance.StructuresTilemap);
        }
    }
}
