using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Util;
using Newtonsoft.Json;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Assets.Scenes.Scripts.Mono.Rooms
{
    [JsonObject(MemberSerialization.OptIn)]
    public class Room : MonoBehaviour
    {
        [JsonProperty] public List<Vector3Int> tiles = new List<Vector3Int>();
        
        protected long entityId = 0;

        private bool isRegistered = false;

        public Room()
        {

        }

        void Awake()
        {
            if (!isRegistered)
            {
                RegisterRoom();
                isRegistered = true;
            }

            //TODO unregister room on load
        }

        public void Reinitialize()
        {
            Initialize(this.tiles);
        }

        public void Initialize(List<Vector3Int> tiles)
        {
            if (this.tiles.Any())
            {
                UnregisterTiles(this.tiles);
            }

            this.tiles = tiles;

            RegisterTiles(this.tiles);

            UpdateRoomCenter();
        }

        public void Extend(List<Vector3Int> tiles)
        {
            var addedTiles = tiles.Except(this.tiles);

            RegisterTiles(addedTiles);

            this.tiles = this.tiles.Union(tiles).Distinct().ToList();
        }

        public void Reduce(List<Vector3Int> tiles)
        {
            var removedTiles = this.tiles.Intersect(tiles);

            UnregisterTiles(removedTiles);

            this.tiles = this.tiles.Except(tiles).Distinct().ToList();
        }

        public void UpdateRoomCenter()
        {
            if(tiles.Any())
                this.gameObject.transform.position = RoomUtils.GetRoomCenter(this);
        }

        public virtual RoomType GetRoomType()
        {
            return RoomType.Unknown;
        }

        private void RegisterTiles(IEnumerable<Vector3Int> tiles)
        {
            foreach (Vector3Int tile in tiles)
            {
                Gamesystem.Instance.GridInformation.SetPositionProperty(tile, "Room", (Object) this);
                Gamesystem.Instance.CustomFloorsTilemap.SetTile(tile, Gamesystem.Instance.defaultRoomFloorTile);
            }
        }

        private void UnregisterTiles(IEnumerable<Vector3Int> tiles)
        {
            foreach (Vector3Int tile in tiles)
            {
                Gamesystem.Instance.GridInformation.ErasePositionProperty(tile, "Room");
                Gamesystem.Instance.CustomFloorsTilemap.SetTile(tile, null);
            }
        }

        public virtual void RegisterRoom()
        {
            RegisterTiles(this.tiles);

            if(!Gamesystem.Instance.GameobjectSelector.rooms.Contains(this))
                Gamesystem.Instance.GameobjectSelector.rooms.Add(this);

            //UpdateRoomCenter();
        }

        public virtual void UnregisterRoom()
        {
            UnregisterTiles(this.tiles);

            Gamesystem.Instance.GameobjectSelector.rooms.Remove(this);

            Destroy(this.gameObject);
        }

        public virtual long GetSavedEntityId()
        {
            return entityId;
        }

        public void SetSavedEntityId(long entityId)
        {
            this.entityId = entityId;
        }

        public virtual void SaveReferences()
        {

        }

        public virtual void RestoreReferences()
        {

        }
    }
}
