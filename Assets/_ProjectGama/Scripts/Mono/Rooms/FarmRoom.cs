using Newtonsoft.Json;
using UnityEngine.Tilemaps;

namespace Assets._ProjectGama.Scripts.Mono.Rooms
{
    [JsonObject(MemberSerialization.OptIn)]
    public class FarmRoom : Room
    {
        public override RoomType GetRoomType()
        {
            return RoomType.Farm;
        }

        public override Tile GetDefaultRoomFloorTile()
        {
            return Gamesystem.Instance.grassTile;
        }
    }
}
