using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Structures;
using Assets.Scenes.Scripts.Util;
using Newtonsoft.Json;
using UnityEngine;
using Random = Unity.Mathematics.Random;

namespace Assets.Scenes.Scripts.Mono.Rooms
{
    [JsonObject(MemberSerialization.OptIn)]
    public class ZombieStorageRoom : Room
    {
        [JsonProperty] public int lastUsedTile = 0;

        public override RoomType GetRoomType()
        {
            return RoomType.ZombieStorage;
        }

        [Obsolete]
        public Vector3 GetNextPositionForDrop(Entity droppedEntity)
        {
            return TilemapUtils.TileCenter(tiles[lastUsedTile], Gamesystem.Instance.StructuresTilemap);
        }

        [Obsolete]
        public void AddDropped(List<Entity> dropped)
        {
            lastUsedTile++;

            if (tiles.Count <= lastUsedTile)
            {
                lastUsedTile = 0;
            }

            foreach (Entity entity in dropped)
            {
                if (entity is Zombie zombie)
                {
                    zombie.ScheduleBeSold(60f);
                }
            }
        }

        public StorageBox GetBoxForDrop(BoxType typ)
        {
            var structures = this.GetStructuresInRoom();

            var box = structures.OfType<StorageBox>().Where(b => b.GetStorageBoxType() == typ).FirstOrDefault(s => s.IsFree());

            return box;
        }
    }
}
