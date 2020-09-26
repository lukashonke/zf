using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Item;
using Assets.Scenes.Scripts.Mono.Entities.Structures;
using Assets.Scenes.Scripts.Util;
using Newtonsoft.Json;
using UnityEngine;
using Random = Unity.Mathematics.Random;

namespace Assets.Scenes.Scripts.Mono.Rooms
{
    //TODO when deleted, remove resources as well

    [JsonObject(MemberSerialization.OptIn)]
    public class StorageRoom : Room
    {
        [JsonProperty] public int lastUsedTile = 0;

        public override RoomType GetRoomType()
        {
            return RoomType.Storage;
        }

        public Vector3 GetNextPositionForDrop(Entity droppedEntity)
        {
            return TilemapUtils.TileCenter(tiles[lastUsedTile], Gamesystem.Instance.StructuresTilemap);
        }

        public StorageBox GetBoxForDrop(BoxType typ)
        {
            var structures = this.GetStructuresInRoom();

            var box = structures.OfType<StorageBox>().Where(b => b.GetStorageBoxType() == typ).FirstOrDefault(s => s.IsFree());

            return box;
        }
    }
}
