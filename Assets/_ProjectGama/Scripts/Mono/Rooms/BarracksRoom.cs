using Newtonsoft.Json;

namespace Assets._ProjectGama.Scripts.Mono.Rooms
{
    [JsonObject(MemberSerialization.OptIn)]
    public class BarracksRoom : Room
    {
        public override RoomType GetRoomType()
        {
            return RoomType.Barracks;
        }
    }
}
