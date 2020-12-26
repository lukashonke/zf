using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Newtonsoft.Json;
using UnityEngine.Tilemaps;

namespace Assets._ProjectGama.Scripts.Mono.Rooms
{
    [JsonObject(MemberSerialization.OptIn)]
    public class FarmRoom : Room
    {
        public List<Oven> ovens;

        public override bool CanFunction(bool forceRefresh = false)
        {
            //TODO pridat ze musi mit i pole

            var structures = GetStructuresInRoom(true);
            ovens = structures.OfType<Oven>().ToList();
            return ovens.Count > 0;
        }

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
