using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Assets.Scenes.Scripts.Mono.Rooms
{
    [JsonObject(MemberSerialization.OptIn)]
    public class ZombieStorageRoom : Room
    {
        public override RoomType GetRoomType()
        {
            return RoomType.ZombieStorage;
        }
    }
}
