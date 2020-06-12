using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.Scenes.Scripts.Mono.Rooms
{
    public class BarracksRoom : Room
    {
        public override RoomType GetRoomType()
        {
            return RoomType.Barracks;
        }
    }
}
