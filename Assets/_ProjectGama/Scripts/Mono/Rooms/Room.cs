using System.Collections.Generic;
using System.Linq;
using System.Net.Configuration;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using TMPro;
using UnityEngine;
using UnityEngine.Tilemaps;
using Object = UnityEngine.Object;

namespace Assets._ProjectGama.Scripts.Mono.Rooms
{
    /// <summary>
    /// Represents a room that was drawn by player on the ground. A room has XY tiles and a purpose.
    /// Objects can be placed into the room.
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public class Room : MonoBehaviour
    {
        [JsonProperty][Tooltip("Tiles where this room is.")]
        public List<Vector3Int> tiles = new List<Vector3Int>();
        
        protected long entityId = 0;

        private bool isRegistered = false;

        private float nextFindStructuresInRoom = 0f;
        private float findStructuresInRoomRecalcInterval = 1f;

        private List<Structure> structures = null;

        private bool canFunction = false;
        private float nextCanFunctionCheck = 0;
        private float nextCanFunctionInterval = 2f;

        public TextMeshPro warningText;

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

        void Start()
        {
            foreach (Transform child in this.gameObject.transform)
            {
                if (child.gameObject.name == "RoomWarning")
                {
                    warningText = child.gameObject.GetComponent<TextMeshPro>();
                }
            }
        }

        public void Reinitialize()
        {
            Initialize(this.tiles);
        }

        /// <summary>
        /// initializes room with a list of tiles. Removes old tiles.
        /// </summary>
        /// <param name="tiles"></param>
        public void Initialize(List<Vector3Int> tiles)
        {
            if (this.tiles.Any())
            {
                UnregisterTiles(this.tiles);
            }

            this.tiles = tiles;

            RegisterTiles(this.tiles);

            UpdateRoomCenter();

            GetStructuresInRoom(true);
        }

        public void DoRequirementsCheck()
        {
            GetStructuresInRoom(true);
        }

        /// <summary>
        /// extend room with new tiles
        /// </summary>
        public void Extend(List<Vector3Int> tiles)
        {
            var addedTiles = tiles.Except(this.tiles);

            RegisterTiles(addedTiles);

            this.tiles = this.tiles.Union(tiles).Distinct().ToList();
        }

        /// <summary>
        /// remove tiles from the room's tiles
        /// </summary>
        /// <param name="tiles"></param>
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

        public void SetWarning(string text)
        {
            if (warningText != null)
            {
                if (text == null)
                {
                    warningText.gameObject.SetActive(false);
                }
                else
                {
                    warningText.gameObject.SetActive(true);
                    warningText.text = text;
                }
            }
        }

        public virtual RoomType GetRoomType()
        {
            return RoomType.Unknown;
        }

        public virtual void RegisterRoom()
        {
            RegisterTiles(this.tiles);

            if(!Gamesystem.Instance.GameobjectHolder.rooms.Contains(this))
                Gamesystem.Instance.GameobjectHolder.rooms.Add(this);

            //UpdateRoomCenter();
        }

        public virtual void UnregisterRoom()
        {
            UnregisterTiles(this.tiles);

            Gamesystem.Instance.GameobjectHolder.rooms.Remove(this);

            Destroy(this.gameObject);
        }

        private void RegisterTiles(IEnumerable<Vector3Int> tiles)
        {
            foreach (Vector3Int tile in tiles)
            {
                Gamesystem.Instance.GridInformation.SetPositionProperty(tile, "Room", (Object) this);
                Gamesystem.Instance.CustomFloorsTilemap.SetTile(tile, GetDefaultRoomFloorTile());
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

        public virtual long GetEntityId()
        {
            return entityId;
        }

        public void SetEntityId(long entityId)
        {
            this.entityId = entityId;
        }

        /// <summary>
        /// returns list of structures located in the room.
        /// Caches the value so its quick.
        /// </summary>
        /// <param name="forceFindNew">force search for structures again</param>
        /// <returns></returns>
        public List<Structure> GetStructuresInRoom(bool forceFindNew=false)
        {
            if (structures == null || Time.time > nextFindStructuresInRoom || forceFindNew)
            {
                nextFindStructuresInRoom = Time.time + findStructuresInRoomRecalcInterval;
                this.structures = FindStructuresInRoom();

                OnFoundStructuresInRoom(structures);
            }

            return this.structures;
        }

        public virtual void CheckAndUpdateRequirementsNotifications()
        {

        }

        /// <summary>
        /// called right after structures in this room are initalized.
        /// Can use this method to store some references to structures in the room to have them accessible quickly
        /// </summary>
        public virtual void OnFoundStructuresInRoom(List<Structure> structures)
        {
            CheckAndUpdateRequirementsNotifications();
        }

        private List<Structure> FindStructuresInRoom()
        {
            GridInformation gridInformation = Gamesystem.Instance.GridInformation;

            var foundStructures = new List<Structure>();

            foreach (Vector3Int tile in tiles)
            {
                var s = TilemapUtils.GetStructureAtTile(gridInformation, tile);
                if (s != null)
                {
                    if (!foundStructures.Contains(s))
                    {
                        foundStructures.Add(s);
                    }
                }
            }

            return foundStructures;
        }

        public virtual void SaveReferences()
        {

        }

        public virtual void RestoreReferences()
        {

        }

        public virtual bool CanFunction(bool forceRefresh=false)
        {
            //TODO !! pridat nejaky obarveni mistnosti ze je nefunkcni - ze chybi nabytek a tak

            if (Time.time > nextCanFunctionCheck)
            {
                nextCanFunctionCheck = Time.timeScale + nextCanFunctionInterval;
                canFunction = CanFunctionInternal();
            }

            return canFunction;
        }

        /// <summary>
        /// returns true if all required structures are in this room.
        /// Value is cached for some time so it can contain less effective code
        /// </summary>
        protected virtual bool CanFunctionInternal()
        {
            return true;
        }

        public virtual Tile GetDefaultRoomFloorTile()
        {
            return Gamesystem.Instance.defaultRoomFloorTile;
        }
    }
}
