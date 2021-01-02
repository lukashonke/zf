using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.Configuration;
using Assets._ProjectGama.Scripts.Extensions;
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

        public int[][] tileMatrix;

        protected long entityId = 0;

        private bool isRegistered = false;

        private float nextFindStructuresInRoom = 0f;
        private float findStructuresInRoomRecalcInterval = 1f;

        private List<Structure> structures = null;

        private bool canFunction = false;
        private float nextCanFunctionCheck = 0;
        private float nextCanFunctionInterval = 2f;

        public int minimumWidthTiles = 3;
        public int minimumHeightTiles = 3;

        public bool mustBeSurroundedByWalls = true;

        public TextMeshPro warningText;

        public Room()
        {

        }

        void Awake()
        {
            foreach (Transform child in this.gameObject.transform)
            {
                if (child.gameObject.name == "RoomWarning")
                {
                    warningText = child.gameObject.GetComponent<TextMeshPro>();
                }
            }

            if (!isRegistered)
            {
                RegisterRoom();
                isRegistered = true;
            }

            //TODO unregister room on load
        }

        void Start()
        {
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

            UpdateTileMatrix();

            UpdateRoomCenter();

            GetStructuresInRoom(true);

            StartCoroutine(CheckRequirementsCoroutine());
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

            UpdateTileMatrix();

            GetStructuresInRoom(true);

            StartCoroutine(CheckRequirementsCoroutine());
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

            UpdateTileMatrix();

            GetStructuresInRoom(true);

            StartCoroutine(CheckRequirementsCoroutine());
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

        public virtual bool CheckAndUpdateRequirementsNotifications()
        {
            if (!CheckMinRoomSize())
            {
                SetWarning($"Minimum size is {minimumWidthTiles}x{minimumHeightTiles}.");
                return false;
            }

            if (mustBeSurroundedByWalls && !CheckSurroundedByWalls())
            {
                SetWarning($"Not within walls.");
                return false;
            }

            return true;
        }

        /// <summary>
        /// called right after structures in this room are initalized.
        /// Can use this method to store some references to structures in the room to have them accessible quickly
        /// </summary>
        public virtual void OnFoundStructuresInRoom(List<Structure> structures)
        {
            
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

        protected bool keepCheckingRequirements = true;
        static WaitForSeconds waiter = new WaitForSeconds(1f);
        private bool coroutineRunning = false;

        private IEnumerator CheckRequirementsCoroutine()
        {
            if (coroutineRunning) yield break;

            coroutineRunning = true;
            while (keepCheckingRequirements)
            {
                if(CheckAndUpdateRequirementsNotifications())
                {
                    break;
                }

                yield return waiter;
            }

            coroutineRunning = false;
        }

        private void UpdateTileMatrix()
        {
            this.tileMatrix = CreateTileMatrix();
        }

        private int[][] CreateTileMatrix()
        {
            if (!tiles.Any())
            {
                return new int[0][];
            }

            int minX = tiles.Min(t => t.x);
            int maxX = tiles.Max(t => t.x);
            int minY = tiles.Min(t => t.y);
            int maxY = tiles.Max(t => t.y);

            int offsetX = minX;
            int offsetY = minY;

            int rows = maxX - minX + 1;
            int columns = maxY - minY + 1;

            int[][] tileMatrix = new int[rows][];
            for (int i = 0; i < rows; i++)
            {
                tileMatrix[i] = new int[columns];
            }

            foreach (var tile in this.tiles)
            {
                tileMatrix[tile.x - offsetX][tile.y - offsetY] = 1;
            }

            return tileMatrix;
        }

        public virtual bool CheckMinRoomSize()
        {
            if (tiles.Any())
            {
                var matrix = CreateTileMatrix(); // we need to create a new one

                var rectangleSize = RoomUtils.MaxRectangle(matrix.Length, matrix[0].Length, matrix);

                //TODO bug- lze obelhat - jako rectangle se bere uz 2xN

                return rectangleSize >= minimumWidthTiles * minimumHeightTiles;
            }

            return false;
        }

        public virtual bool CheckSurroundedByWalls()
        {
            if (tiles.Any())
            {
                int[][] matrix = CreateTileMatrix();

                int minX = tiles.Min(t => t.x);
                int minY = tiles.Min(t => t.y);

                int offsetX = minX;
                int offsetY = minY;

                foreach (var tile in tiles)
                {
                    var left = new Vector3Int(tile.x - 1, tile.y, 0);
                    var leftUp = new Vector3Int(tile.x - 1, tile.y + 1, 0);
                    var leftDown = new Vector3Int(tile.x - 1, tile.y - 1, 0);
                    var right = new Vector3Int(tile.x + 1, tile.y, 0);
                    var rightUp = new Vector3Int(tile.x + 1, tile.y + 1, 0);
                    var rightDown = new Vector3Int(tile.x + 1, tile.y - 1, 0);

                    var up = new Vector3Int(tile.x, tile.y + 1, 0);
                    var down = new Vector3Int(tile.x, tile.y - 1, 0);

                    if (!IsTileOrWall(left, matrix, offsetX, offsetY)) return false;
                    if (!IsTileOrWall(leftUp, matrix, offsetX, offsetY)) return false;
                    if (!IsTileOrWall(leftDown, matrix, offsetX, offsetY)) return false;
                    if (!IsTileOrWall(right, matrix, offsetX, offsetY)) return false;
                    if (!IsTileOrWall(rightUp, matrix, offsetX, offsetY)) return false;
                    if (!IsTileOrWall(rightDown, matrix, offsetX, offsetY)) return false;
                    if (!IsTileOrWall(up, matrix, offsetX, offsetY)) return false;
                    if (!IsTileOrWall(down, matrix, offsetX, offsetY)) return false;
                }
            }

            return true;
        }

        private bool IsTileOrWall(Vector3Int tile, int[][] matrix, int offsetX, int offsetY)
        {
            var x = tile.x - offsetX;
            var y = tile.y - offsetY;

            if (x >= 0 && y >= 0)
            {
                if (tileMatrix.Length > x)
                {
                    if (tileMatrix[x].Length > y)
                    {
                        if (tileMatrix[x][y] == 1)
                        {
                            return true;
                        }
                    }
                }
            }
            
            var go = TilemapUtils.GetStructureGameobjectAtTile(Gamesystem.Instance.GridInformation, tile);

            if (go == null) return false;

            var structure = go.GetStructure();

            if (structure == null || !structure.isAlive) return false;

            return structure is Wall || structure is Door;
        }

        /// <summary>
        /// returns true if all required structures are in this room.
        /// Value is cached for some time so it can contain less effective code
        /// </summary>
        public virtual bool CanFunction(bool forceRefresh=false)
        {
            if (Time.time > nextCanFunctionCheck)
            {
                nextCanFunctionCheck = Time.timeScale + nextCanFunctionInterval;
                canFunction = CheckAndUpdateRequirementsNotifications() && CheckMinRoomSize() && (!mustBeSurroundedByWalls || CheckSurroundedByWalls());
            }

            return canFunction;
        }

        public virtual Tile GetDefaultRoomFloorTile()
        {
            return Gamesystem.Instance.defaultRoomFloorTile;
        }
    }
}
