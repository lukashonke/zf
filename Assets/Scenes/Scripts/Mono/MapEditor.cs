using System;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Util;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Scenes.Scripts.Mono.Entities.Environment;
using Assets.Scenes.Scripts.Mono.Entities.Structures;
using Assets.Scenes.Scripts.Mono.Entities.Traps;
using Assets.Scenes.Scripts.Mono.Rooms;
using Michsky.UI.ModernUIPack;
using Pathfinding;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
using Button = UnityEngine.UI.Button;
using Object = UnityEngine.Object;

namespace Assets.Scenes.Scripts.Mono
{
    public class TileType
    {
        public int order;
        public string name;
        public Tile tile;
        public Tilemap tilemap;
    }

    public class SpawnType
    {
        public int order;
        public string name;
        public GameObject prefab;
    }

    public class MapEditor : MonoBehaviour
    {
        public TileType[] tileTypes;

        // new building system
        public GameObject itemSelectorPanel;
        public GameObject itemTemplate;

        public BuildMenuCategory[] buildMenus;

        private BuildMenuCategory openedMenuCategory;
        private BuildMenuCategory activeBuildingCategory;
        private BuildMenuItem activeBuildingItem;

        private GameObject placeholder;
        private Dictionary<Vector3, GameObject> placeholders;

        private Vector3 mouseClickFrom;
        private bool isDragging = false;
        private bool isDeleteDragging = false;

        private double totalGameSeconds = 21601;
        public double secondsPerSecond = 60;

        public TextMeshProUGUI timeLabel;
        private int lastSecond;
        private int lastMinute;

        public float buildNoZombiesAreaRadius = 5f;

        public bool isNight = false;

        void Awake()
        {

        }

        private void Start()
        {
            Init();
        }

        private void UpdateTime()
        {
            totalGameSeconds += secondsPerSecond * Time.deltaTime;

            int currentSeconds = (int)totalGameSeconds;

            if (currentSeconds != lastSecond) // only when seconds change
            {
                this.lastSecond = currentSeconds;

                int minutes = currentSeconds / 60 % 60;
                int hours = currentSeconds / 3600 % 24;
                int days = currentSeconds / (86400) % 24;

                timeLabel.text = $"{hours:D2}:{minutes:D2} D{days}";

                if (lastMinute != minutes)
                {
                    UpdateDaylight();
                    this.lastMinute = minutes;
                }

                if (nextUpdateSkipToNightButtonTime < Time.time)
                {
                    nextUpdateSkipToNightButtonTime = Time.time + updateSkipToNightButtonInterval;
                }
            }
        }

        public void SkipToNight()
        {
            if (!CanSkipToNight()) return;

            DateTime now = new DateTime();
            now = now.AddSeconds(totalGameSeconds);

            if (now.Hour < 18)
            {
                now = now.AddHours(-now.Hour).AddMinutes(-now.Minute).AddHours(18);

                double result = now.Subtract(DateTime.MinValue).TotalSeconds;


                totalGameSeconds = result;
            }
        }

        public void SkipToDay()
        {
            DateTime now = new DateTime();
            now = now.AddSeconds(totalGameSeconds);

            if (now.Hour < 8)
            {
                now = now.AddHours(-now.Hour).AddMinutes(-now.Minute).AddHours(8);
            }
            else if (now.Hour <= 23)
            {
                now = now.AddDays(1).AddHours(-now.Hour).AddMinutes(-now.Minute).AddHours(8);
            }

            double result = now.Subtract(DateTime.MinValue).TotalSeconds;

            totalGameSeconds = result;
        }

        public bool CanSkipToDay()
        {
            if (!isNight)
            {
                return false;
            }

            if (!Gamesystem.Instance.currentLevel.CanSkipToDay())
            {
                return false;
            }

            if (Gamesystem.Instance.GameobjectSelector.zombies.Any(z => z.isAlive))
            {
                return false;
            }

            return true;
        }

        public bool CanSkipToNight()
        {
            if (isNight)
            {
                return false;
            }

            /*if (!Gamesystem.Instance.currentLevel.IsFinished())
            {
                return false;
            }*/

            if (Gamesystem.Instance.GameobjectSelector.zombies.Any(z => z.isAlive))
            {
                return false;
            }

            return true;
        }

        private int daylightStartMinutes = 60 * 6;
        private int daylightEndMinutes = 60 * 18;

        private float nextUpdateSkipToNightButtonTime = 0f;
        private float updateSkipToNightButtonInterval = 2f;

        private void UpdateDaylight()
        {
            int dayMinutes = (int)totalGameSeconds / 60 % 1440;

            float diff = 360 * (dayMinutes / (float)(daylightStartMinutes + daylightEndMinutes));

            int diffInt = (int) diff;

            Lighting2D.dayLightingSettings.sunDirection = diffInt;

            if (dayMinutes <= daylightStartMinutes || dayMinutes >= daylightEndMinutes)
            {
                if(!isNight) ToggleNight(true);
            }
            else
            {
                if(isNight) ToggleNight(false);
            }

            /*if (dayMinutes > daylightEndMinutes)
            {
                ToggleNight(true);
            }

            if (dayMinutes > daylightStartMinutes)
            {
                ToggleNight(false);
            }*/

            // tma = 0
            // svetlo = 1

            //Lighting2D.commonSettings.darknessColor = new Color(0, 0, 0);
        }

        public void StopTime()
        {
            Time.timeScale = 0;
        }

        public void ResumeTime()
        {
            Time.timeScale = 1;
        }

        public void SpeedupTime()
        {
            Time.timeScale += .5f;
        }

        public void SkipTime()
        {
            totalGameSeconds += 3600;
            //ToggleNight();
        }

        public void ToggleNight(bool setNight)
        {
            isNight = setNight;

            if (isNight)
            {
                Lighting2D.commonSettings.darknessColor = Color.black;
                Lighting2D.dayLightingSettings.shadowDarkness = 0.9f;
                foreach (Zombie zombie in Gamesystem.Instance.GameobjectSelector.zombies)
                    zombie.OnNight();

                foreach (Player player in Gamesystem.Instance.GameobjectSelector.players)
                    player.OnNight();

                foreach (Structure structure in Gamesystem.Instance.GameobjectSelector.structures.SelectMany(s => s.Value))
                    structure.OnNight();

                foreach (Trap trap in Gamesystem.Instance.GameobjectSelector.traps)
                    trap.OnNight();

                foreach (Entity entity in Gamesystem.Instance.GameobjectSelector.genericObjects.SelectMany(s => s.Value))
                    entity.OnNight();

                Gamesystem.Instance.currentLevel.OnNight();
            }
            else
            {
                Lighting2D.commonSettings.darknessColor = Color.white;
                Lighting2D.dayLightingSettings.shadowDarkness = 0.7f;

                foreach (Zombie zombie in Gamesystem.Instance.GameobjectSelector.zombies)
                    zombie.OnDay();

                foreach (Player player in Gamesystem.Instance.GameobjectSelector.players)
                {
                    player.OnDay();
                    player.PayDailyWage();
                }

                Gamesystem.Instance.Status.OnDay();

                foreach (Structure structure in Gamesystem.Instance.GameobjectSelector.structures.SelectMany(s => s.Value))
                    structure.OnDay();

                foreach (Trap trap in Gamesystem.Instance.GameobjectSelector.traps)
                    trap.OnDay();

                foreach (Entity entity in Gamesystem.Instance.GameobjectSelector.genericObjects.SelectMany(s => s.Value))
                    entity.OnDay();
            }
        }

        private void SpawnObject(Vector3 pos, GameObject prefab, Quaternion rotation, Action<GameObject> spawnTileOnSpawnAction)
        {
            var go = Gamesystem.CreateObject(prefab, pos, rotation, true);
            if (spawnTileOnSpawnAction != null && go != null)
            {
                spawnTileOnSpawnAction(go);
            }
        }

        private void RemoveTile(Vector3Int posInt)
        {
            var structure = TilemapUtils.GetStructureAtTile(Gamesystem.Instance.GridInformation, posInt);
            if (structure != null)
            {
                structure.DeleteMe();
            }
        }

        private IEnumerator UpdatePathfinding(Bounds bounds)
        {
            yield return new WaitForEndOfFrame();
            AstarPath.active.UpdateGraphs(bounds);
        }

        private IEnumerator UpdatePathfinding(List<Bounds> bounds)
        {
            yield return new WaitForEndOfFrame();

            foreach (Bounds bound in bounds)
            {
                AstarPath.active.UpdateGraphs(bound);
            }
        }

        public void SelectZombieChange(bool val)
        {
            Gamesystem.Instance.GameobjectSelector.ClearSelected();
            Gamesystem.Instance.GameobjectSelector.isSelectingZombies = val;
        }

        public bool IsEnabled()
        {
            return activeBuildingItem != null;
        }

        /*public void DeleteAllTiles()
        {
            DeleteAllTiles(Gamesystem.Instance.StructuresTilemap);
            DeleteAllTiles(Gamesystem.Instance.TerrainTilemap);
        }*/

        public void DeleteAllTiles(Tilemap tilemap)
        {
            var gridInformation = Gamesystem.Instance.GridInformation;
            foreach (var pos in tilemap.cellBounds.allPositionsWithin)
            {   
                Vector3Int localPlace = new Vector3Int(pos.x, pos.y, pos.z);
                var tilebase = tilemap.GetTile(localPlace);
                if (tilebase != null)
                {
                    tilemap.SetTile(localPlace, null);
                    gridInformation.ErasePositionProperty(localPlace, "Structure");
                }
            }
        }

        private void DeletePlaceholders()
        {
            if (this.placeholders != null)
            {
                foreach (var kp in placeholders)
                {
                    Destroy(kp.Value);
                }

                this.placeholders = null;
            }
        }

        private void CreateAndUpdatePlaceholders(GameObject prefab, Vector3Int[] tiles, Tilemap tilemap)
        {
            if (tiles.Length == 0)
            {
                DeletePlaceholders();
                return;
            }

            if (this.placeholders == null)
            {
                this.placeholders = new Dictionary<Vector3, GameObject>();
            }

            var tilesV3 = tiles.Select(t => TilemapUtils.TileCenter(t, tilemap)).ToList();

            foreach (var kp in this.placeholders.ToList())
            {
                if (!tilesV3.Contains(kp.Key))
                {
                    Destroy(kp.Value);
                    this.placeholders.Remove(kp.Key);
                }
            }

            foreach (var vector3Int in tilesV3)
            {
                if (!this.placeholders.ContainsKey(vector3Int))
                {
                    var newPlaceholder = CreatePlaceholder(prefab);
                    this.placeholders.Add(vector3Int, newPlaceholder);

                    newPlaceholder.transform.position = vector3Int;
                }
            }
        }

        private GameObject CreatePlaceholder(GameObject prefab)
        {
            return Utils.CreatePlaceholder(prefab, placeholderRotation);
        }

        private Dictionary<GameObject, Color> marked = new Dictionary<GameObject, Color>();
        private Vector3Int? markedTile;
        private Quaternion placeholderRotation = Quaternion.identity;

        private void Mark(GameObject obj)
        {
            if (marked.ContainsKey(obj)) return;

            var sr = obj.GetComponentInChildren<SpriteRenderer>();
            if (sr != null)
            {
                marked.Add(obj, sr.color);
                sr.color = new Color(sr.color.r * 0.5f, sr.color.g * 0.5f, sr.color.b * 0.5f, sr.color.a);
            }
        }

        private void Mark(Vector3Int posInt)
        {
            var structure = TilemapUtils.GetStructureGameobjectAtTile(Gamesystem.Instance.GridInformation, posInt);
            if (structure != null)
            {
                Mark(structure);
            }
        }

        private void UnmarkAll()
        {
            if (marked.Any())
            {
                foreach (var o in marked)
                {
                    if (o.Key == null) continue;
                    var sr = o.Key.GetComponentInChildren<SpriteRenderer>();
                    sr.color = o.Value;
                }

                marked.Clear();
            }
        }

        private bool CanBuildOn(BuildMenuItem item, Vector3 pos)
        {
            if (item.entity is TiledBuildEntity tiledItem)
            {
                var tilePos = Gamesystem.Instance.StructuresTilemap.WorldToCell(pos);

                var structure = TilemapUtils.GetStructureGameobjectAtTile(Gamesystem.Instance.GridInformation, tilePos);
                if (structure != null)
                {
                    return false;
                }

                if (Gamesystem.Instance.TerrainTilemap.GetTile(tilePos) != null)
                {
                    return false;
                }
            }

            return true;
        }

        private void PreselectDestroyTool()
        {
            CloseActiveMenu(true);
            DeletePlaceholders();

            this.activeBuildingCategory = buildMenus.First(w => w.label == "Structures");
            this.activeBuildingItem = this.activeBuildingCategory.items.First(i => i.label == "Destroy");
        }

        public bool CanBuildRoomAt(RoomDefineEntity room, Vector3Int tile)
        {
            var r = Gamesystem.Instance.GetRoomAtTile(tile);

            if (r == null) return true;

            if (r.GetRoomType() != room.roomType)
            {
                return false;
            }

            return true;
        }

        public bool GetIfNoRoomAt(Vector3Int tile)
        {
            return Gamesystem.Instance.GetRoomAtTile(tile) == null;
        }

        public void Update()
        {
            UpdateTime();

            UpdateBuildItemHovers();

            if (Gamesystem.Instance.MouseOverUi()) return;

            if (Input.GetKeyDown(KeyCode.Space))
            {
                if (Time.timeScale == 0)
                {
                    Time.timeScale = 1;
                }
                else
                {
                    Time.timeScale = 0;
                }

                return;
            }

            if (Input.GetKeyDown(KeyCode.Delete))
            {
                PreselectDestroyTool();
            }

            if (activeBuildingItem != null)
            {
                var mousePositionWorld = Utils.GetMousePosition();

                // ROTATE PLACEHOLDER
                if (Input.GetKeyDown(KeyCode.R))
                {
                    if (this.placeholder != null)
                    {
                        this.placeholder.transform.Rotate(0, 0, -90);
                        this.placeholderRotation = this.placeholder.transform.rotation;
                    }
                }

                // RIGHT CLICK - CLOSE MENU
                if (Input.GetKeyDown(KeyCode.Escape))
                {
                    CloseActiveMenu(true);
                    DeletePlaceholders();
                    isDragging = false;
                    isDeleteDragging = false;
                }
                // DELETE STRUCTURES
                else if (activeBuildingItem.action == Action.DeleteStructure)
                {
                    var tilemap = Gamesystem.Instance.StructuresTilemap;
                    var tilePos = tilemap.WorldToCell(mousePositionWorld);

                    if (isDragging)
                    {
                        Vector3Int[] tiles = null;
                        UnmarkAll();

                        if (activeBuildingItem.tool == BuildTool.Line)
                        {
                            tiles = TilemapUtils.GetTilesInLine(tilemap, mouseClickFrom, mousePositionWorld);
                        }
                        else if (activeBuildingItem.tool == BuildTool.RectWalls)
                        {
                            tiles = TilemapUtils.GetTilesInRect(tilemap, mouseClickFrom, mousePositionWorld, true);
                        }
                        else if (activeBuildingItem.tool == BuildTool.Rect)
                        {
                            tiles = TilemapUtils.GetTilesInRect(tilemap, mouseClickFrom, mousePositionWorld, false);
                        }

                        foreach (var vector3Int in tiles)
                        {
                            Mark(vector3Int);
                        }
                    }
                    else
                    {
                        UnmarkAll();
                        Mark(tilePos);
                    }

                    if (Input.GetMouseButtonDown(0))
                    {
                        if (activeBuildingItem.tool == BuildTool.Single)
                        {
                            var xpos = tilemap.CellToWorld(tilePos);
                            if (CanBuildAtPosition(xpos))
                            {
                                RemoveTile(tilePos);

                                var bounds = new Bounds(xpos, new Vector3(1, 1));
                                StartCoroutine(UpdatePathfinding(bounds));
                            }
                        }
                        else if (activeBuildingItem.tool == BuildTool.Line || activeBuildingItem.tool == BuildTool.RectWalls || activeBuildingItem.tool == BuildTool.Rect)
                        {
                            mouseClickFrom = mousePositionWorld;
                            isDragging = true;
                            isDeleteDragging = false;
                        }
                    }
                    else if (Input.GetMouseButtonUp(0))
                    {
                        if (isDragging)
                        {
                            Vector3Int[] tiles = null;
                            if (activeBuildingItem.tool == BuildTool.Line)
                            {
                                tiles = TilemapUtils.GetTilesInLine(tilemap, mouseClickFrom, mousePositionWorld);
                            }
                            else if (activeBuildingItem.tool == BuildTool.RectWalls)
                            {
                                tiles = TilemapUtils.GetTilesInRect(tilemap, mouseClickFrom, mousePositionWorld, true);
                            }
                            else if (activeBuildingItem.tool == BuildTool.Rect)
                            {
                                tiles = TilemapUtils.GetTilesInRect(tilemap, mouseClickFrom, mousePositionWorld, false);
                            }

                            List<Bounds> boundsList = new List<Bounds>();

                            // filter only empty tiles
                            foreach (Vector3Int tile in tiles)
                            {
                                var xpos = tilemap.CellToWorld(tile);

                                if (CanBuildAtPosition(xpos))
                                {
                                    RemoveTile(tile);
                                    var bounds = new Bounds(xpos, new Vector3(1, 1));

                                    boundsList.Add(bounds);
                                }
                            }

                            StartCoroutine(UpdatePathfinding(boundsList));
                            DeletePlaceholders();
                        }

                        isDragging = false;
                    }
                }
                // DELETE LIVING
                else if (activeBuildingItem.action == Action.DeleteLiving)
                {
                    var colliders = Physics2D.OverlapCircleAll(mousePositionWorld, .3f);

                    UnmarkAll();

                    foreach (Collider2D collider1 in colliders)
                    {
                        var entity = collider1.gameObject.GetEntity();

                        if (entity is Character || entity is NaturalObject || entity is ZombieHole)
                        {
                            if (Input.GetMouseButtonDown(0))
                            {
                                UnmarkAll();
                                entity.DeleteMe();
                            }
                            else
                            {
                                Mark(entity.gameObject);                   
                            }
                        }
                    }
                }
                else
                {
                    UnmarkAll();

                    if (activeBuildingItem.entity is RoomDefineEntity room)
                    {
                        var tilemap = Gamesystem.Instance.StructuresTilemap;
                        var tilePos = tilemap.WorldToCell(mousePositionWorld);

                        if (Input.GetMouseButtonDown(0))
                        {
                            mouseClickFrom = mousePositionWorld;
                            isDragging = true;
                            isDeleteDragging = false;
                        }
                        else if (Input.GetMouseButtonDown(1))
                        {
                            mouseClickFrom = mousePositionWorld;
                            isDragging = true;
                            isDeleteDragging = true;
                        }
                        else if (Input.GetMouseButtonUp(0) || Input.GetMouseButtonUp(1))
                        {
                            if (isDragging)
                            {
                                Vector3Int[] tiles = null;
                                if (activeBuildingItem.tool == BuildTool.Line)
                                {
                                    tiles = TilemapUtils.GetTilesInLine(Gamesystem.Instance.StructuresTilemap, mouseClickFrom, mousePositionWorld);
                                }
                                else if (activeBuildingItem.tool == BuildTool.RectWalls)
                                {
                                    tiles = TilemapUtils.GetTilesInRect(Gamesystem.Instance.StructuresTilemap, mouseClickFrom, mousePositionWorld, true);
                                }
                                else if (activeBuildingItem.tool == BuildTool.Rect)
                                {
                                    tiles = TilemapUtils.GetTilesInRect(Gamesystem.Instance.StructuresTilemap, mouseClickFrom, mousePositionWorld, false);
                                }

                                if (isDeleteDragging)
                                {
                                    UnsetRoomAtTiles(activeBuildingItem, tiles);
                                }
                                else
                                {
                                    var buildableTiles = new List<Vector3Int>();

                                    bool notOverwritingAnotherRoom = true;

                                    foreach (Vector3Int tile in tiles)
                                    {
                                        if (!CanBuildRoomAt(room, tile))
                                        {
                                            notOverwritingAnotherRoom = false;
                                            break;
                                        }

                                        if (GetIfNoRoomAt(tile))
                                        {
                                            buildableTiles.Add(tile);
                                        }
                                    }

                                    if (notOverwritingAnotherRoom && buildableTiles.Any())
                                    {
                                        SetRoomAtTiles(activeBuildingItem, tiles);
                                    }
                                }

                                DeletePlaceholders();

                                isDragging = false;
                                isDeleteDragging = false;
                            }
                        }
                        else
                        {
                            if (room.placeholder != null && room.deletePlaceholder != null)
                            {
                                if (this.placeholder == null)
                                {
                                    this.placeholder = CreatePlaceholder(room.placeholder);
                                }

                                if (isDragging)
                                {
                                    Vector3Int[] tiles = null;
                                    if (activeBuildingItem.tool == BuildTool.Line)
                                    {
                                        tiles = TilemapUtils.GetTilesInLine(Gamesystem.Instance.StructuresTilemap, mouseClickFrom, mousePositionWorld);
                                    }
                                    else if (activeBuildingItem.tool == BuildTool.RectWalls)
                                    {
                                        tiles = TilemapUtils.GetTilesInRect(Gamesystem.Instance.StructuresTilemap, mouseClickFrom, mousePositionWorld, true);
                                    }
                                    else if (activeBuildingItem.tool == BuildTool.Rect)
                                    {
                                        tiles = TilemapUtils.GetTilesInRect(Gamesystem.Instance.StructuresTilemap, mouseClickFrom, mousePositionWorld, false);
                                    }

                                    var selectedPlaceholder = isDeleteDragging ? room.deletePlaceholder : room.placeholder;
                                    CreateAndUpdatePlaceholders(selectedPlaceholder, tiles, Gamesystem.Instance.StructuresTilemap);
                                }
                                else
                                {
                                    var newPos = TilemapUtils.TileCenter(tilePos, tilemap);
                                    this.placeholder.transform.position = newPos;
                                }
                            }
                        }
                    }
                    else if (activeBuildingItem.entity is TileBuildEntity simpleTile)
                    {
                        var tilemap = simpleTile.tilemap;
                        var tilePos = tilemap.WorldToCell(mousePositionWorld);

                        if (Input.GetMouseButtonDown(0))
                        {
                            mouseClickFrom = mousePositionWorld;
                            isDragging = true;
                            isDeleteDragging = false;
                        }
                        else if (Input.GetMouseButtonDown(1))
                        {
                            mouseClickFrom = mousePositionWorld;
                            isDragging = true;
                            isDeleteDragging = true;
                        }
                        else if (Input.GetMouseButtonUp(0) || Input.GetMouseButtonUp(1))
                        {
                            if (isDragging)
                            {
                                Vector3Int[] tiles = null;
                                if (activeBuildingItem.tool == BuildTool.Line)
                                {
                                    tiles = TilemapUtils.GetTilesInLine(Gamesystem.Instance.StructuresTilemap, mouseClickFrom, mousePositionWorld);
                                }
                                else if (activeBuildingItem.tool == BuildTool.RectWalls)
                                {
                                    tiles = TilemapUtils.GetTilesInRect(Gamesystem.Instance.StructuresTilemap, mouseClickFrom, mousePositionWorld, true);
                                }
                                else if (activeBuildingItem.tool == BuildTool.Rect)
                                {
                                    tiles = TilemapUtils.GetTilesInRect(Gamesystem.Instance.StructuresTilemap, mouseClickFrom, mousePositionWorld, false);
                                }

                                if (isDeleteDragging)
                                {
                                    foreach (Vector3Int tile in tiles)
                                    {
                                        tilemap.SetTile(tile, null);
                                        Gamesystem.Instance.GameobjectSelector.customFloors.Remove(tile);
                                    }
                                }
                                else
                                {
                                    var tileId = Gamesystem.Instance.GetTileId(simpleTile.tile);

                                    foreach (Vector3Int tile in tiles)
                                    {
                                        tilemap.SetTile(tile, simpleTile.tile);
                                        Gamesystem.Instance.GameobjectSelector.customFloors[tile] = tileId;
                                    }
                                }

                                DeletePlaceholders();

                                isDragging = false;
                                isDeleteDragging = false;
                            }
                        }
                        else
                        {
                            if (simpleTile.placeholder != null)
                            {
                                if (this.placeholder == null)
                                {
                                    this.placeholder = CreatePlaceholder(simpleTile.placeholder);
                                }

                                if (isDragging)
                                {
                                    Vector3Int[] tiles = null;
                                    if (activeBuildingItem.tool == BuildTool.Line)
                                    {
                                        tiles = TilemapUtils.GetTilesInLine(Gamesystem.Instance.StructuresTilemap, mouseClickFrom, mousePositionWorld);
                                    }
                                    else if (activeBuildingItem.tool == BuildTool.RectWalls)
                                    {
                                        tiles = TilemapUtils.GetTilesInRect(Gamesystem.Instance.StructuresTilemap, mouseClickFrom, mousePositionWorld, true);
                                    }
                                    else if (activeBuildingItem.tool == BuildTool.Rect)
                                    {
                                        tiles = TilemapUtils.GetTilesInRect(Gamesystem.Instance.StructuresTilemap, mouseClickFrom, mousePositionWorld, false);
                                    }

                                    var selectedPlaceholder = simpleTile.placeholder;
                                    CreateAndUpdatePlaceholders(selectedPlaceholder, tiles, Gamesystem.Instance.StructuresTilemap);
                                }
                                else
                                {
                                    var newPos = TilemapUtils.TileCenter(tilePos, tilemap);
                                    this.placeholder.transform.position = newPos;
                                }
                            }
                        }
                    }
                    else if (activeBuildingItem.entity is TiledBuildEntity buildingTile)
                    {
                        var tilemap = Gamesystem.Instance.StructuresTilemap;
                        var tilePos = tilemap.WorldToCell(mousePositionWorld);

                        // BUILD TILE
                        if (Input.GetMouseButtonDown(0))
                        {
                            if (activeBuildingItem.tool == BuildTool.Single)
                            {
                                if (CanBuy(activeBuildingItem) && CanBuildAtPosition(mousePositionWorld))
                                {
                                    Buy(activeBuildingItem);

                                    SpawnObject(TilemapUtils.TileCenter(tilePos, tilemap), buildingTile.prefab, placeholder?.transform.rotation ?? Quaternion.identity, null);

                                    var xpos = tilemap.CellToWorld(tilePos);
                                    var bounds = new Bounds(xpos, new Vector3(1, 1));
                                    StartCoroutine(UpdatePathfinding(bounds));
                                }
                            }
                            else if (activeBuildingItem.tool == BuildTool.Line || activeBuildingItem.tool == BuildTool.RectWalls)
                            {
                                mouseClickFrom = mousePositionWorld;
                                isDragging = true;
                                isDeleteDragging = false;
                            }
                        }
                        else if (Input.GetMouseButtonUp(0))
                        {
                            if (isDragging)
                            {
                                Vector3Int[] tiles = null;
                                if (activeBuildingItem.tool == BuildTool.Line)
                                {
                                    tiles = TilemapUtils.GetTilesInLine(Gamesystem.Instance.StructuresTilemap, mouseClickFrom, mousePositionWorld);
                                }
                                else if (activeBuildingItem.tool == BuildTool.RectWalls)
                                {
                                    tiles = TilemapUtils.GetTilesInRect(Gamesystem.Instance.StructuresTilemap, mouseClickFrom, mousePositionWorld, true);
                                }
                                else if (activeBuildingItem.tool == BuildTool.Rect)
                                {
                                    tiles = TilemapUtils.GetTilesInRect(Gamesystem.Instance.StructuresTilemap, mouseClickFrom, mousePositionWorld, false);
                                }

                                int totalPrice = 0;
                                List<Vector3Int> toBuildOn = new List<Vector3Int>();

                                // filter only empty tiles
                                foreach (Vector3Int tile in tiles)
                                {
                                    var worldPos = TilemapUtils.TileCenter(tile, Gamesystem.Instance.StructuresTilemap);

                                    if (CanBuildOn(activeBuildingItem, worldPos) && CanBuildAtPosition(worldPos))
                                    {
                                        totalPrice += activeBuildingItem.price;
                                        toBuildOn.Add(tile);
                                    }
                                }

                                if (CanBuy(totalPrice))
                                {
                                    Buy(totalPrice);
                                    foreach (Vector3Int vector3Int in toBuildOn)
                                    {
                                        SpawnObject(TilemapUtils.TileCenter(vector3Int, tilemap), buildingTile.prefab, placeholder?.transform.rotation ?? Quaternion.identity, null);
                                    }
                                }

                                DeletePlaceholders();

                                isDragging = false;
                            }
                        }
                        else
                        {
                            if (buildingTile.prefab != null)
                            {
                                if (this.placeholder == null)
                                {
                                    this.placeholder = CreatePlaceholder(buildingTile.prefab);
                                }

                                if (isDragging)
                                {
                                    Vector3Int[] tiles = null;
                                    if (activeBuildingItem.tool == BuildTool.Line)
                                    {
                                        tiles = TilemapUtils.GetTilesInLine(Gamesystem.Instance.StructuresTilemap, mouseClickFrom, mousePositionWorld);
                                    }
                                    else if (activeBuildingItem.tool == BuildTool.RectWalls)
                                    {
                                        tiles = TilemapUtils.GetTilesInRect(Gamesystem.Instance.StructuresTilemap, mouseClickFrom, mousePositionWorld, true);
                                    }
                                    else if (activeBuildingItem.tool == BuildTool.Rect)
                                    {
                                        tiles = TilemapUtils.GetTilesInRect(Gamesystem.Instance.StructuresTilemap, mouseClickFrom, mousePositionWorld, false);
                                    }

                                    CreateAndUpdatePlaceholders(buildingTile.prefab, tiles, Gamesystem.Instance.StructuresTilemap);
                                }
                                else
                                {
                                    if (buildingTile.snapToTileCenter)
                                    {
                                        var newPos = TilemapUtils.TileCenter(tilePos, tilemap);
                                        this.placeholder.transform.position = newPos;
                                    }
                                    else
                                    {
                                        this.placeholder.transform.position = mousePositionWorld;
                                    }
                                }
                            }
                            //Mark(tilePos, tilemap, buildingTile.tile);
                        }
                    }
                    else if (activeBuildingItem.entity is SpawnBuildEntity spawnTile)
                    {
                        Vector3 targetPos;
                        if (spawnTile.snapToTileCenter)
                        {
                            var tilemap = Gamesystem.Instance.GroundTilemap;
                            var tilePos = tilemap.WorldToCell(mousePositionWorld);

                            var newPos = TilemapUtils.TileCenter(tilePos, tilemap);
                            targetPos = newPos;
                        }
                        else
                        {
                            targetPos = mousePositionWorld;
                        }

                        if (Input.GetMouseButtonDown(0))
                        {
                            if (CanBuy(activeBuildingItem) && CanBuildAtPosition(targetPos))
                            {
                                Buy(activeBuildingItem);
                                SpawnObject(targetPos, spawnTile.prefab, placeholder?.transform.rotation ?? Quaternion.identity, spawnTile.onSpawnAction);
                            }
                        }
                        else
                        {
                            if (this.placeholder == null)
                            {
                                this.placeholder = CreatePlaceholder(spawnTile.prefab);
                            }

                            if (spawnTile.snapToTileCenter)
                            {
                                this.placeholder.transform.position = targetPos;
                            }
                            else
                            {
                                this.placeholder.transform.position = targetPos;
                            }
                        }
                    }
                }
            }
        }

        private void UnsetRoomAtTiles(BuildMenuItem buildMenuItem, Vector3Int[] tiles)
        {
            var existingRooms = tiles.Select(t => Gamesystem.Instance.GetRoomAtTile(t)).Where(r => r != null).Distinct().ToList();

            foreach (Room existingRoom in existingRooms)
            {
                existingRoom.Reduce(tiles.ToList());
            }

            foreach (Room existingRoom in existingRooms)
            {
                if (!existingRoom.tiles.Any())
                {
                    existingRoom.UnregisterRoom();
                }
                else
                {
                    var createdDividedRoomParts = RoomUtils.GetInconsistentRoomSegments(existingRoom);

                    if (createdDividedRoomParts.Count >= 2)
                    {
                        var first = existingRoom;
                        first.Initialize(createdDividedRoomParts.First());

                        foreach (var otherPart in createdDividedRoomParts.Skip(1))
                        {
                            CreateNewRoom(first.GetRoomType(), otherPart.ToArray());
                        }
                    }
                }
            }
        }

        public GameObject CreateNewRoom(RoomType roomType, Vector3Int[] tiles)
        {
            GameObject roomGo = null;

            switch (roomType)
            {
                case RoomType.Barracks:
                {
                    Vector3 roomPrefabPos = new Vector3();
                    if(tiles.Any())
                        roomPrefabPos = TilemapUtils.TileCenter(Gamesystem.Instance.StructuresTilemap.WorldToCell(tiles[0]), Gamesystem.Instance.StructuresTilemap);

                    roomGo = Instantiate(Gamesystem.Instance.baracksRoomPrefab, roomPrefabPos, Quaternion.identity);
                    break;
                }
                case RoomType.ZombieStorage:
                {
                    Vector3 roomPrefabPos = new Vector3();
                    if(tiles.Any())
                        roomPrefabPos = TilemapUtils.TileCenter(Gamesystem.Instance.StructuresTilemap.WorldToCell(tiles[0]), Gamesystem.Instance.StructuresTilemap);

                    roomGo = Instantiate(Gamesystem.Instance.storageRoomPrefab, roomPrefabPos, Quaternion.identity);
                    break;
                }
            }

            if (roomGo == null) return null;

            var room = roomGo.GetComponent<Room>();

            room.Initialize(tiles.ToList());

            room.RegisterRoom();
            room.UpdateRoomCenter();

            Gamesystem.Instance.AssignRoomEntityId(room, null);

            return roomGo;
        }

        private void SetRoomAtTiles(BuildMenuItem buildMenuItem, Vector3Int[] tiles)
        {
            GameObject roomGo = null;
            Room room = null;

            var buildingRoom = ((RoomDefineEntity) buildMenuItem.entity);

            // zjistit jestli vytvarim novou room nebo jestli extenduju jednu ze stavajicich

            var borderTiles = TilemapUtils.GetRectangleNextToBorderTiles(tiles);

            var possibleExistingRooms = tiles.Union(borderTiles).Select(t => Gamesystem.Instance.GetRoomAtTile(t)).Where(r => r != null).Distinct().ToList();

            // mistnosti ktere se spoji do novhn
            var existingRoomsExtendingNewRoom = possibleExistingRooms.Where(r => r.GetRoomType() == buildingRoom.roomType);

            // TODO find better position

            if (!existingRoomsExtendingNewRoom.Any())
            {
                CreateNewRoom(buildingRoom.roomType, tiles);
            }
            else
            {
                Gamesystem.Instance.MergeRoomsOfSameType(existingRoomsExtendingNewRoom.ToList(), tiles.ToList());
            }
        }

        public void Init()
        {
            tileTypes = new TileType[]
            {
                //new TileType{ order = 0, name = "Stone wall", tile = Gamesystem.Instance.stoneWallTile, tilemap = Gamesystem.Instance.StructuresTilemap },
                //new TileType{ order = 1, name = "Wood wall", tile = Gamesystem.Instance.woodenWallTile, tilemap = Gamesystem.Instance.StructuresTilemap},
                //new BuildType{ order = 2, name = "Arrow trap", tile = Gamesystem.Instance.arrowTrapTile, tilemap = Gamesystem.Instance.TrapsTilemap },
                //new BuildType{ order = 3, name = "Zombie hole", tile = Gamesystem.Instance.zombieSpawnerTile, tilemap = Gamesystem.Instance.StructuresTilemap },

                //TODO bude nutne kvuli ukladani a nacitani
            };

            buildMenus = new BuildMenuCategory[]
            {
                new BuildMenuCategory { label = "Structures", items = new List<BuildMenuItem>()
                {
                    new BuildMenuItem
                    {
                        label = "Wooden wall",
                        price = 100,
                        action = Action.Buy,
                        tool = BuildTool.Line,
                        entity = new TiledBuildEntity
                        {
                            prefab = Gamesystem.Instance.woodenWallPrefab,
                            snapToTileCenter = true
                        }
                    },
                    new BuildMenuItem
                    {
                        label = "Wooden wall room",
                        price = 100,
                        action = Action.Buy,
                        tool = BuildTool.RectWalls,
                        entity = new TiledBuildEntity
                        {
                            prefab = Gamesystem.Instance.woodenWallPrefab,
                            snapToTileCenter = true
                        }
                    },
                    new BuildMenuItem
                    {
                        label = "Wooden door",
                        price = 100,
                        action = Action.Buy,
                        entity = new TiledBuildEntity
                        {
                            prefab = Gamesystem.Instance.woodenDoor,
                            snapToTileCenter = true
                        }
                    },
                    new BuildMenuItem
                    {
                        label = "Destroy",
                        price = 0,
                        action = Action.DeleteStructure,
                        tool = BuildTool.Rect,
                        entity = new TiledBuildEntity
                        {
                        }
                    }
                }},
                new BuildMenuCategory { label = "Rooms", items = new List<BuildMenuItem>()
                {
                    new BuildMenuItem
                    {
                        label = "Barracks",
                        action = Action.Buy,
                        tool = BuildTool.Rect,
                        entity = new RoomDefineEntity()
                        {
                            roomType = RoomType.Barracks,
                            placeholder = Gamesystem.Instance.roomPlaceholder,
                            deletePlaceholder = Gamesystem.Instance.roomDeletePlaceholder
                        }
                    },
                    new BuildMenuItem
                    {
                        label = "Storage",
                        action = Action.Buy,
                        tool = BuildTool.Rect,
                        entity = new RoomDefineEntity()
                        {
                            roomType = RoomType.ZombieStorage,
                            placeholder = Gamesystem.Instance.roomPlaceholder,
                            deletePlaceholder = Gamesystem.Instance.roomDeletePlaceholder
                        }
                    },
                }},
                new BuildMenuCategory { label = "Decorations", items = new List<BuildMenuItem>()
                {
                    new BuildMenuItem
                    {
                        label = "Wooden floor",
                        action = Action.Buy,
                        tool = BuildTool.Rect,
                        entity = new TileBuildEntity()
                        {
                            placeholder = Gamesystem.Instance.roomPlaceholder,
                            tile = Gamesystem.Instance.woodenFloorTile,
                            tilemap = Gamesystem.Instance.CustomFloorsTilemap
                        }
                    },
                    new BuildMenuItem
                    {
                        label = "Sand Path",
                        action = Action.Buy,
                        tool = BuildTool.Rect,
                        entity = new TileBuildEntity()
                        {
                            placeholder = Gamesystem.Instance.roomPlaceholder,
                            tile = Gamesystem.Instance.sandPathFloorTile,
                            tilemap = Gamesystem.Instance.CustomFloorsTilemap
                        }
                    },
                    new BuildMenuItem
                    {
                        label = "Stone Path",
                        action = Action.Buy,
                        tool = BuildTool.Rect,
                        entity = new TileBuildEntity()
                        {
                            placeholder = Gamesystem.Instance.roomPlaceholder,
                            tile = Gamesystem.Instance.stonePathFloorTile,
                            tilemap = Gamesystem.Instance.CustomFloorsTilemap
                        }
                    },
                    new BuildMenuItem
                    {
                        label = "Concrete floor",
                        action = Action.Buy,
                        tool = BuildTool.Rect,
                        entity = new TileBuildEntity()
                        {
                            placeholder = Gamesystem.Instance.roomPlaceholder,
                            tile = Gamesystem.Instance.concreteFloorTile,
                            tilemap = Gamesystem.Instance.CustomFloorsTilemap
                        }
                    },
                }},
                new BuildMenuCategory { label = "Objects", items = new List<BuildMenuItem>()
                {
                    new BuildMenuItem
                    {
                        label = "Lamp",
                        price = 50,
                        priceDaily = 0,
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.lampPrefab,
                        }
                    },
                    new BuildMenuItem
                    {
                        label = "Ammo Box",
                        price = 50,
                        priceDaily = 0,
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.ammoBox,
                            snapToTileCenter = true
                        }
                    },
                }},
                new BuildMenuCategory { label = "Traps", items = new List<BuildMenuItem>()
                {
                    new BuildMenuItem
                    {
                        label = "Arrow trap",
                        price = 2000,
                        action = Action.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.Instance.arrowTrapPrefab,
                            snapToTileCenter = true
                        },
                        iconPath = "Sprites/Traps/CrossbowTrap/crossbow",
                        materialPath = "Materials/Trap2Material"
                    },
                    new BuildMenuItem
                    {
                        label = "Zombie bait",
                        price = 500,
                        action = Action.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.Instance.zombieBaitPrefab,
                            snapToTileCenter = true
                        }
                    },
                }},
                new BuildMenuCategory { label = "Soldiers", items = new List<BuildMenuItem>()
                {
                    new BuildMenuItem
                    {
                        label = "Soldier - handgun",
                        price = Gamesystem.Instance.SoldierHolder.GetSoldierPrice(SoldierHolder.SoldierWeapon.Handgun),
                        priceDaily = 2000,
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.soldierPrefab,
                        }
                    },
                    new BuildMenuItem
                    {
                        label = "Soldier - crossbow",
                        price = Gamesystem.Instance.SoldierHolder.GetSoldierPrice(SoldierHolder.SoldierWeapon.Crossbow),
                        priceDaily = 3000,
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.soldierCrossbowPrefab,
                        }
                    },
                    new BuildMenuItem
                    {
                        label = "Soldier - SMG",
                        price = Gamesystem.Instance.SoldierHolder.GetSoldierPrice(SoldierHolder.SoldierWeapon.Smg),
                        priceDaily = 3000,
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.soldierSmgPrefab,
                            onSpawnAction = (go) => go.GetComponent<Soldier>().ChangeWeapon(SoldierHolder.SoldierWeapon.Smg)
                        }
                    },
                    new BuildMenuItem
                    {
                        label = "Soldier - rifle",
                        price = Gamesystem.Instance.SoldierHolder.GetSoldierPrice(SoldierHolder.SoldierWeapon.Rifle),
                        priceDaily = 3000,
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.soldierRiflePrefab,
                            onSpawnAction = (go) => go.GetComponent<Soldier>().ChangeWeapon(SoldierHolder.SoldierWeapon.Rifle)
                        }
                    },
                    new BuildMenuItem
                    {
                        label = "Worker",
                        price = 400,
                        priceDaily = 400,
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.workerPrefab,
                        }
                    }
                }},
                new BuildMenuCategory { label = "Admin", items = new List<BuildMenuItem>()
                {
                    new BuildMenuItem
                    {
                        label = "Infected",
                        price = 0,
                        priceDaily = 0,
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.infectedPrefab,
                        },
                        canBuildNearZombies = true
                    },
                    new BuildMenuItem
                    {
                        label = "Infected Leader",
                        price = 0,
                        priceDaily = 0,
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.infectedPrefab,
                            onSpawnAction = (go) =>
                            {
                                go.GetZombie().isZombieLeader = true;
                            }
                        },
                        canBuildNearZombies = true
                    },
                    new BuildMenuItem
                    {
                        label = "Infected Runner",
                        price = 0,
                        priceDaily = 0,
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.infectedRunnerPrefab,
                        },
                        canBuildNearZombies = true
                    },
                    new BuildMenuItem
                    {
                        label = "Infected Armored",
                        price = 0,
                        priceDaily = 0,
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.infectedArmoredPrefab,
                        },
                        canBuildNearZombies = true
                    },
                    new BuildMenuItem
                    {
                        label = "Zombie",
                        price = 0,
                        priceDaily = 0,
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.zombiePrefab,
                        },
                        canBuildNearZombies = true
                    },
                    new BuildMenuItem
                    {
                        label = "Zombie Leader",
                        price = 0,
                        priceDaily = 0,
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.zombiePrefab,
                            onSpawnAction = (go) =>
                            {
                                go.GetZombie().isZombieLeader = true;
                            }
                        },
                        canBuildNearZombies = true
                    },
                    new BuildMenuItem
                    {
                        label = "Possessed",
                        price = 0,
                        priceDaily = 0,
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.possessedPrefab,
                        },
                        canBuildNearZombies = true
                    },
                    new BuildMenuItem
                    {
                        label = "Possessed",
                        price = 0,
                        priceDaily = 0,
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.possessedPrefab,
                            onSpawnAction = (go) =>
                            {
                                go.GetZombie().isZombieLeader = true;
                            }
                        },
                        canBuildNearZombies = true
                    },
                    new BuildMenuItem
                    {
                        label = "Dummy zombie",
                        price = 0,
                        priceDaily = 0,
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.shootingTargetPrefab,
                        },
                        canBuildNearZombies = true
                    },
                    new BuildMenuItem
                    {
                        label = "Zombie hole",
                        price = 0,
                        priceDaily = 0,
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.zombieSpawnerPrefab,
                            snapToTileCenter = true
                        },
                        canBuildNearZombies = true
                    },
                    new BuildMenuItem
                    {
                        label = "Tree",
                        price = 0,
                        priceDaily = 0,
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.treePrefab,
                        },
                        canBuildNearZombies = true
                    },
                    new BuildMenuItem
                    {
                        label = "Delete",
                        price = 0,
                        priceDaily = 0,
                        action = Action.DeleteLiving
                    }
                }}
            };

            itemSelectorPanel.SetActive(false);
            itemTemplate.SetActive(false);

            foreach (BuildMenuCategory menu in buildMenus)
            {
                menu.mainButton = GameObject.Find($"BuildMenu_{menu.label}");
                BuildMenu(menu);
            }
        }

        private void CloseActiveMenu(bool stopBuildingCompletely)
        {
            if (openedMenuCategory != null)
            {
                openedMenuCategory.buildPanel.SetActive(false);
                openedMenuCategory = null;
            }

            if (stopBuildingCompletely)
            {
                activeBuildingItem = null;
                activeBuildingCategory = null;

                DeletePlaceholder();

                UnmarkAll();
            }
        }

        private void DeletePlaceholder()
        {
            if (placeholder != null)
            {
                Destroy(placeholder);
                this.placeholder = null;
            }
        }

        public void OpenMenu(string menuLabel)
        {
            var menu = buildMenus.First(m => m.label == menuLabel);

            if (openedMenuCategory != null)
            {
                if (menu == openedMenuCategory)
                {
                    CloseActiveMenu(false);
                    //close
                    return;
                }
                else
                {
                    CloseActiveMenu(false);
                }
            }

            menu.buildPanel.SetActive(true);

            openedMenuCategory = menu;
        }

        private void BuildMenu(BuildMenuCategory menu)
        {
            var panel = GameObject.Instantiate(itemSelectorPanel, itemSelectorPanel.transform.parent);

            var panelTransform = panel.GetComponent<RectTransform>();

            panelTransform.SetAsFirstSibling();

            foreach (BuildMenuItem item in menu.items)
            {
                var itemGo = GameObject.Instantiate(itemTemplate, panelTransform);

                itemGo.SetActive(true);

                var text = itemGo.GetComponent<ButtonManagerBasic>();

                if (item.priceDaily <= 0)
                {
                    text.buttonText = $"{item.label}";
                }
                else
                {
                    text.buttonText = $"{item.label}";
                    /*if (item.price > 0)
                    {
                        text.buttonText = $"{item.label}\n({Utils.FormatMoney(item.price)} $ + {Utils.FormatMoney(item.priceDaily)} $/day)";
                    }
                    else
                    {
                        text.buttonText = $"{item.label}";
                    }*/
                }

                if (item.iconPath != null)
                {
                    var sprite = Resources.Load<Sprite>(item.iconPath);

                    itemGo.GetChildrenWithName("Icon").First().GetComponent<Image>().overrideSprite = sprite;
                }

                if (item.materialPath != null)
                {
                    var material = Resources.Load<Material>(item.materialPath);

                    itemGo.GetComponent<Image>().material = material;
                }


                var button = itemGo.GetComponent<Button>();
                button.onClick.AddListener(() =>
                {
                    OnBuildMenuItemSelected(item, menu);
                });
            }

            menu.buildPanel = panel;
            panel.SetActive(false);
        }

        private void OnBuildMenuItemSelected(BuildMenuItem menuItem, BuildMenuCategory category)
        {
            CloseActiveMenu(false);

            this.activeBuildingCategory = category;
            this.activeBuildingItem = menuItem;

            DeletePlaceholders();
            DeletePlaceholder();

            this.placeholderRotation = Quaternion.identity;
        }

        private bool CanBuildAtPosition(Vector3 pos)
        {
            if (this.activeBuildingItem != null && this.activeBuildingItem.canBuildNearZombies) return true;

            var colliders = Utils.GetObjectsAtPosition(pos, buildNoZombiesAreaRadius);
            foreach (var collider1 in colliders)
            {
                var entity = collider1.GetEntity();
                if (entity is Zombie zombie && zombie.isAlive)
                {
                    return false;
                }
            }

            return true;
        }

        private bool CanBuy(int price)
        {
            return Gamesystem.Instance.Status.CanBuy(price);
        }

        private bool CanBuy(BuildMenuItem item)
        {
            return Gamesystem.Instance.Status.CanBuy(item.price);
        }

        private void Buy(BuildMenuItem item)
        {
            Gamesystem.Instance.Status.Buy(item.price);
        }

        private void Buy(int price)
        {
            Gamesystem.Instance.Status.Buy(price);
        }

        public Dictionary<GameObject, float> buildMenuHovered = new Dictionary<GameObject, float>();

        private void UpdateBuildItemHovers()
        {
            /*if (buildMenuHovered.Count == 0) return;

            foreach (var kp in buildMenuHovered.ToArray())
            {
                if (Time.time - kp.Value > 1f)
                {
                    var go = kp.Key;
                    var rect = go.GetComponent<RectTransform>();

                    rect.anchoredPosition3D = new Vector3(
                        rect.anchoredPosition3D.x,
                        -47, 
                        rect.anchoredPosition3D.z);

                    buildMenuHovered.Remove(go);
                }
            }*/
        }

        public void OnBuildItemCategoryHoverEnter(BaseEventData data)
        {
            var pointerData = (PointerEventData) data;

            GameObject go;
            if (pointerData.pointerEnter.GetComponent<EventTrigger>() != null)
            {
                go = pointerData.pointerEnter;
            }
            else
            {
                go = pointerData.pointerEnter.GetComponentInParent<EventTrigger>().gameObject;
            }

            if (!buildMenuHovered.ContainsKey(go))
            {
                var rect = go.GetComponent<RectTransform>();

                rect.anchoredPosition3D = new Vector3(
                    rect.anchoredPosition3D.x,
                    -21, 
                    rect.anchoredPosition3D.z);

                buildMenuHovered.Add(go, Time.time);
            }
        }

        public void OnBuildItemCategoryHoverExit(BaseEventData data)
        {
            var pointerData = (PointerEventData) data;

            GameObject go;
            if (pointerData.pointerEnter.GetComponent<EventTrigger>() != null)
            {
                go = pointerData.pointerEnter;
            }
            else
            {
                go = pointerData.pointerEnter.GetComponentInParent<EventTrigger>().gameObject;
            }

            if (buildMenuHovered.ContainsKey(go))
            {
                var rect = go.GetComponent<RectTransform>();

                rect.anchoredPosition3D = new Vector3(
                    rect.anchoredPosition3D.x,
                    -47, 
                    rect.anchoredPosition3D.z);

                buildMenuHovered.Remove(go);
            }
        }
    }

    public class BuildMenuCategory
    {
        public string label;
        public GameObject mainButton;
        public List<BuildMenuItem> items;
        public GameObject buildPanel;
    }

    public class BuildMenuItem
    {
        public string label;
        public BuildEntity entity;
        public int price;
        public int priceDaily;
        public Action action;
        public BuildTool tool;
        public bool canBuildNearZombies;

        public string iconPath;
        public string materialPath;
    }

    public enum Action
    {
        None,
        Buy,
        DeleteLiving,
        DeleteStructure
    }

    public enum BuildTool
    {
        Single = 0,
        Line = 1,
        RectWalls = 2,
        Rect = 3
    }

    public abstract class BuildEntity
    {
        public bool snapToTileCenter;
    }

    public class TiledBuildEntity : BuildEntity
    {
        public GameObject prefab;
    }

    public class TileBuildEntity : BuildEntity
    {
        public GameObject placeholder;
        public Tile tile;
        public Tilemap tilemap;
    }

    public class RoomDefineEntity : BuildEntity
    {
        public RoomType roomType;
        public GameObject placeholder;
        public GameObject deletePlaceholder;
    }

    public class SpawnBuildEntity : BuildEntity
    {
        public GameObject prefab;
        public Action<GameObject> onSpawnAction;
    }
}
