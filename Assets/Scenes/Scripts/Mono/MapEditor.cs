using System;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Util;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.Configuration;
using Assets.Scenes.Scripts.Common;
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
    public class MapEditor : MonoBehaviour
    {
        public TileType[] tileTypes;

        // new building system
        public GameObject itemSelectorPanel;
        public GameObject itemTemplate;

        public GameObject buildTooltip;
        public GameObject buildRowTemplate;
        public GameObject resourcesPanel;
        public GameObject resourcesPanelContent;

        public GameObject zombieStoragePanel;
        public GameObject zombieStoragePanelContent;

        public GameObject entityClickInfo;
        public GameObject entityClickActionTemplate;
        public GameObject entityClickUpgradeTemplate;

        public GameObject finishTrapTriggerButton;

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

        public bool isChangingTrigger = false;
        public Trap changingTriggerTrap;

        public bool noCostMode;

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

        public void SpeedupTimeMore()
        {
            Time.timeScale += 1f;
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
                structure.OnPlayerDestroy();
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

        public void NoCostModeCHange(bool val)
        {
            noCostMode = val;
        }

        public bool IsEnabled()
        {
            return activeBuildingItem != null || isChangingTrigger;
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
            isChangingTrigger = false;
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

        private Dictionary<GameObject, Material> savedMaterials = new Dictionary<GameObject, Material>();

        private void SetPlaceholderPossibleToBuild(GameObject o, bool v)
        {
            if (!savedMaterials.ContainsKey(o))
            {
                savedMaterials.Add(o, o.GetComponentInChildren<SpriteRenderer>().material);
            }

            var renderer = o.GetComponentInChildren<SpriteRenderer>();

            if (!v)
            {
                renderer.material = Gamesystem.Instance.unbuildableMaterial;
            }
            else
            {
                renderer.material = savedMaterials[o];
            }
        }

        private float nextPlaceholdersBuildabilityUpdate;
        private float placeholdersBuildabilityUpdateInterval = .05f;

        public void Update()
        {
            UpdateTime();

            UpdateBuildItemHovers();

            /*var mousePos = Utils.GetMousePosition();
            Debug.Log(Gamesystem.Instance.FogOfWar.GetFogValue(mousePos));
            Gamesystem.Instance.FogOfWar.DrawNearestFog(mousePos);*/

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

            if (Input.GetMouseButtonDown(0))
            {
                CloseActiveMenu(false);
            }

            if (Input.GetKeyDown(KeyCode.Delete))
            {
                PreselectDestroyTool();
            }

            if (isChangingTrigger)
            {
                // RIGHT CLICK - CLOSE MENU
                if (Input.GetKeyDown(KeyCode.Escape))
                {
                    ConfirmTrapTrigger();
                    return;
                }

                var mousePositionWorld = Utils.GetMousePosition();
                var tilemap = Gamesystem.Instance.StructuresTilemap;
                var tilePos = tilemap.WorldToCell(mousePositionWorld);

                if (this.placeholder == null)
                {
                    this.placeholder = CreatePlaceholder(Gamesystem.Instance.roomPlaceholder);
                }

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
                else if (Input.GetMouseButtonUp(0))
                {
                    if (isDragging)
                    {
                        var tiles = TilemapUtils.GetTilesInRect(tilemap, mouseClickFrom, mousePositionWorld, false);

                        tiles = tiles.Where(t => CanBuildTrapTrigger(t, Gamesystem.Instance.StructuresTilemap.WorldToCell(changingTriggerTrap.GetPosition()), changingTriggerTrap.maxTriggerDistanceFromTrap)).ToArray();

                        changingTriggerTrap.OnTrapTriggerUpdate(tiles, true);
                    }

                    isDragging = false;
                    isDeleteDragging = false;
                    DeletePlaceholder();
                    DeletePlaceholders();
                }
                else if (Input.GetMouseButtonUp(1))
                {
                    if (isDragging)
                    {
                        var tiles = TilemapUtils.GetTilesInRect(tilemap, mouseClickFrom, mousePositionWorld, false);

                        changingTriggerTrap.OnTrapTriggerUpdate(tiles, false);
                    }

                    isDragging = false;
                    isDeleteDragging = false;
                    DeletePlaceholder();
                    DeletePlaceholders();
                }
                else if (isDragging)
                {
                    Vector3Int[] tiles = null;
                    UnmarkAll();

                    tiles = TilemapUtils.GetTilesInRect(tilemap, mouseClickFrom, mousePositionWorld, false);

                    tiles = tiles.Where(t => CanBuildTrapTrigger(t, Gamesystem.Instance.StructuresTilemap.WorldToCell(changingTriggerTrap.GetPosition()), changingTriggerTrap.maxTriggerDistanceFromTrap)).ToArray();

                    var selectedPlaceholder = isDeleteDragging ? Gamesystem.Instance.roomDeletePlaceholder : Gamesystem.Instance.roomPlaceholder;
                    CreateAndUpdatePlaceholders(selectedPlaceholder, tiles, Gamesystem.Instance.StructuresTilemap);
                }
                else
                {
                    var newPos = TilemapUtils.TileCenter(tilePos, tilemap);
                    this.placeholder.transform.position = newPos;
                }
            }
            else if (activeBuildingItem != null)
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

                if (this.placeholder != null && nextPlaceholdersBuildabilityUpdate < Time.time)
                {
                    nextPlaceholdersBuildabilityUpdate = Time.time + placeholdersBuildabilityUpdateInterval;

                    if (CanBuildAtPosition(mousePositionWorld))
                    {
                        SetPlaceholderPossibleToBuild(this.placeholder, true);
                    }
                    else
                    {
                        SetPlaceholderPossibleToBuild(this.placeholder, false);
                    }
                }

                if (this.placeholders != null && nextPlaceholdersBuildabilityUpdate < Time.time)
                {
                    nextPlaceholdersBuildabilityUpdate = Time.time + placeholdersBuildabilityUpdateInterval;

                    foreach (var kp in this.placeholders)
                    {
                        if (CanBuildAtPosition(kp.Key))
                        {
                            SetPlaceholderPossibleToBuild(kp.Value, true);
                        }
                        else
                        {
                            SetPlaceholderPossibleToBuild(kp.Value, false);
                        }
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
                            if (CanBuildAtPosition(xpos, true))
                            {
                                RemoveTile(tilePos);

                                var bounds = new Bounds(xpos, new Vector3(1, 1));
                                StartCoroutine(UpdatePathfinding(bounds));
                            }
                            else
                            {
                                Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("Cannot build here", false);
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

                            bool showMessage = true;

                            // filter only empty tiles
                            foreach (Vector3Int tile in tiles)
                            {
                                var xpos = tilemap.CellToWorld(tile);

                                if (CanBuildAtPosition(xpos, true))
                                {
                                    RemoveTile(tile);
                                    var bounds = new Bounds(xpos, new Vector3(1, 1));

                                    boundsList.Add(bounds);
                                }
                            }

                            var hoverSelected = Gamesystem.Instance.ContextMenuManager.hoverSelected;

                            if (hoverSelected != null)
                            {
                                if (hoverSelected is PlayerObject)
                                {
                                    hoverSelected.OnPlayerDestroy();
                                    hoverSelected.DeleteMe();
                                    Gamesystem.Instance.ContextMenuManager.hoverSelected = null;
                                }
                            }

                            if (tiles.Length > 0 && boundsList.Count == 0)
                            {
                                Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("Cannot build here", false);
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
                                if (CanBuy(activeBuildingItem))
                                {
                                    if (CanBuildAtPosition(mousePositionWorld, true))
                                    {
                                        Buy(activeBuildingItem);

                                        SpawnObject(TilemapUtils.TileCenter(tilePos, tilemap), buildingTile.prefab, placeholder?.transform.rotation ?? Quaternion.identity, null);

                                        var xpos = tilemap.CellToWorld(tilePos);
                                        var bounds = new Bounds(xpos, new Vector3(1, 1));
                                        StartCoroutine(UpdatePathfinding(bounds));
                                    }
                                    else
                                    {
                                        Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("Cannot build here", false);
                                    }
                                }
                                else
                                {
                                    Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("Not enought resources", false);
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

                                Dictionary<GameResource, ItemCost> costs = new Dictionary<GameResource, ItemCost>();
                                List<Vector3Int> toBuildOn = new List<Vector3Int>();

                                // filter only empty tiles
                                foreach (Vector3Int tile in tiles)
                                {
                                    var worldPos = TilemapUtils.TileCenter(tile, Gamesystem.Instance.StructuresTilemap);

                                    if (CanBuildOn(activeBuildingItem, worldPos) && CanBuildAtPosition(worldPos))
                                    {
                                        foreach (ItemCost cost in activeBuildingItem.priceItems)
                                        {
                                            if (!costs.ContainsKey(cost.resource))
                                            {
                                                costs.Add(cost.resource, new ItemCost(cost.resource, cost.ammount));
                                            }
                                            else
                                            {
                                                costs[cost.resource].ammount += cost.ammount;
                                            }
                                        }

                                        toBuildOn.Add(tile);
                                    }
                                }

                                bool canBuyAll = true;
                                foreach (KeyValuePair<GameResource, ItemCost> kp in costs)
                                {
                                    if (!CanBuy(kp.Value.ammount, kp.Value.resource))
                                    {
                                        canBuyAll = false;
                                        break;
                                    }
                                }

                                if (canBuyAll)
                                {
                                    foreach (var kp in costs)
                                    {
                                        Buy(kp.Value.ammount, kp.Value.resource);
                                    }

                                    foreach (Vector3Int vector3Int in toBuildOn)
                                    {
                                        SpawnObject(TilemapUtils.TileCenter(vector3Int, tilemap), buildingTile.prefab, placeholder?.transform.rotation ?? Quaternion.identity, null);
                                    }
                                }
                                else
                                {
                                    Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("Not enought resources", false);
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
                            if (CanBuy(activeBuildingItem))
                            {
                                if (CanBuildAtPosition(targetPos, true))
                                {
                                    Buy(activeBuildingItem);
                                    SpawnObject(targetPos, spawnTile.prefab, placeholder?.transform.rotation ?? Quaternion.identity, spawnTile.onSpawnAction);
                                }
                                else
                                {
                                    Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("Cannot build here", false);
                                }
                            }
                            else
                            {
                                Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("Not enought resources", false);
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

            Vector3 roomPrefabPos = new Vector3();
            if(tiles.Any())
                roomPrefabPos = TilemapUtils.TileCenter(Gamesystem.Instance.StructuresTilemap.WorldToCell(tiles[0]), Gamesystem.Instance.StructuresTilemap);

            switch (roomType)
            {
                case RoomType.Barracks:
                {
                    roomGo = Instantiate(Gamesystem.Instance.baracksRoomPrefab, roomPrefabPos, Quaternion.identity);
                    break;
                }
                case RoomType.ZombieStorage:
                {
                    roomGo = Instantiate(Gamesystem.Instance.zombieStorageRoomPrefab, roomPrefabPos, Quaternion.identity);
                    break;
                }
                case RoomType.Storage:
                {
                    roomGo = Instantiate(Gamesystem.Instance.resourceStorageRoomPrefab, roomPrefabPos, Quaternion.identity);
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
            this.buildTooltip.SetActive(false);
            this.buildRowTemplate.SetActive(false);
            this.resourcesPanel.SetActive(false);

            this.zombieStoragePanel.SetActive(false);

            this.entityClickInfo.SetActive(false);
            this.entityClickUpgradeTemplate.SetActive(false);
            this.entityClickActionTemplate.SetActive(false);

            this.finishTrapTriggerButton.SetActive(false);

            tileTypes = new TileType[]
            {
                //new TileType{ order = 0, name = "Stone wall", tile = Gamesystem.Instance.stoneWallTile, tilemap = Gamesystem.Instance.StructuresTilemap },
                //new TileType{ order = 1, name = "Wood wall", tile = Gamesystem.Instance.woodenWallTile, tilemap = Gamesystem.Instance.StructuresTilemap},
                //new BuildType{ order = 2, name = "Arrow trap", tile = Gamesystem.Instance.arrowTrapTile, tilemap = Gamesystem.Instance.TrapsTilemap },
                //new BuildType{ order = 3, name = "Zombie hole", tile = Gamesystem.Instance.zombieSpawnerTile, tilemap = Gamesystem.Instance.StructuresTilemap },

                //TODO bude nutne kvuli ukladani a nacitani
            };

            buildMenus = MapEditorItems.BuildItemsTree();

            itemSelectorPanel.SetActive(false);
            itemTemplate.SetActive(false);

            foreach (BuildMenuCategory menu in buildMenus)
            {
                menu.mainButton = GameObject.Find($"BuildMenu_{menu.label}");
                BuildMenu(menu);
            }

            noCostMode = GameObject.Find("NoCostModeToggle").GetComponent<Toggle>().isOn;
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
                isChangingTrigger = false;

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

                text.buttonText = $"{item.label}";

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

                var trigger = itemGo.GetComponent<EventTrigger>();

                EventTrigger.Entry entry = new EventTrigger.Entry();
                entry.eventID = EventTriggerType.PointerEnter;
                entry.callback.AddListener( (eventData) => { OnBuildItemHoverEnter(itemGo, item); } );
                trigger.triggers.Add(entry);

                entry = new EventTrigger.Entry();
                entry.eventID = EventTriggerType.PointerExit;
                entry.callback.AddListener( (eventData) => { OnBuildItemHoverExit(itemGo, item); } );
                trigger.triggers.Add(entry);
            }

            menu.buildPanel = panel;
            panel.SetActive(false);
        }

        private void OnBuildMenuItemSelected(BuildMenuItem menuItem, BuildMenuCategory category)
        {
            CloseActiveMenu(false);

            Gamesystem.Instance.GameobjectSelector.ClearSelected();

            this.activeBuildingCategory = category;
            this.activeBuildingItem = menuItem;
            this.isChangingTrigger = false;

            DeletePlaceholders();
            DeletePlaceholder();

            this.buildTooltip.SetActive(false);

            this.placeholderRotation = Quaternion.identity;
        }

        private bool CanBuildAtPosition(Vector3 pos, bool sendMsg=false)
        {
            if (this.activeBuildingItem != null && this.activeBuildingItem.canBuildNearZombies) return true;

            if (Gamesystem.Instance.FogOfWar.GetFogValue(pos) == 255) // TODO nechat takto? 
            {
                if (activeBuildingItem == null || activeBuildingItem.requiredStructures == null)
                {
                    return false;
                }
            }

            if (activeBuildingItem != null)
            {
                if (activeBuildingItem.requiredRooms != null)
                {
                    var room = RoomUtils.GetRoomAtPosition(pos);

                    if (room == null || !activeBuildingItem.requiredRooms.Contains(room.GetRoomType()))
                    {
                        return false;
                    }
                }

                if (activeBuildingItem.buildOnGround) // check if there is no structure
                {
                    var tilePos = Gamesystem.Instance.StructuresTilemap.WorldToCell(pos);

                    var structure = TilemapUtils.GetStructureGameobjectAtTile(Gamesystem.Instance.GridInformation, tilePos);
                    if (structure != null)
                    {
                        return false;
                    }
                }

                if (activeBuildingItem.buildOnWallSide)
                {
                    var tilemap = Gamesystem.Instance.StructuresTilemap;

                    var tilePos = tilemap.WorldToCell(pos);

                    var structure = TilemapUtils.GetStructureGameobjectAtTile(Gamesystem.Instance.GridInformation, tilePos);
                    if (structure != null)
                    {
                        return false;
                    }

                    var neighbourStructureTiles = TilemapUtils.GetSurroundingTiles(tilePos, tilemap);

                    if (neighbourStructureTiles.All(t => t == null))
                    {
                        return false;
                    }
                }

                if (activeBuildingItem.requiredStructures != null)
                {
                    var tilePos = Gamesystem.Instance.StructuresTilemap.WorldToCell(pos);

                    var structure = TilemapUtils.GetStructureAtTile(Gamesystem.Instance.GridInformation, tilePos);

                    if (structure == null || !activeBuildingItem.requiredStructures.Contains(structure.GetType()))
                    {
                        return false;
                    }
                }
            }

            var colliders = Utils.GetObjectsAtPosition(pos, buildNoZombiesAreaRadius);
            foreach (var collider1 in colliders)
            {
                var entity = collider1.GetEntity();
                if (entity is Zombie zombie && zombie.isAlive && Utils.CanSee(zombie.GetPosition(), pos))
                {
                    if(sendMsg) Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("Enemies are nearby.", false);
                    return false;
                }
            }

            return true;
        }

        private bool CanBuy(int price, GameResource resource)
        {
            if (noCostMode) return true;

            return Gamesystem.Instance.Status.HasResource(price, resource);
        }

        private bool CanBuy(BuildMenuItem item)
        {
            if (noCostMode) return true;

            foreach (ItemCost cost in item.priceItems)
            {
                if (!Gamesystem.Instance.Status.HasResource(cost.ammount, cost.resource))
                {
                    return false;
                }
            }

            return true;
        }

        private void Buy(BuildMenuItem item)
        {
            if (noCostMode) return;

            foreach (ItemCost cost in item.priceItems)
            {
                Gamesystem.Instance.Status.Buy(cost.ammount, false, cost.resource);
            }
        }

        private void Buy(int price, GameResource resource)
        {
            if (noCostMode) return;

            Gamesystem.Instance.Status.Buy(price, false, resource);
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
                    -30.5f, 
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
                    -52.15f, 
                    rect.anchoredPosition3D.z);

                buildMenuHovered.Remove(go);
            }
        }

        public void OnBuildItemHoverEnter(GameObject go, BuildMenuItem data)
        {
            var rect = go.GetComponent<RectTransform>();
            var tooltipRect = buildTooltip.GetComponent<RectTransform>();
            tooltipRect.position = rect.position;

            var buildCostPanel = buildTooltip.GetChildByNameRecursively("ItemCostPanel");
            var dailyCostPanel = buildTooltip.GetChildByNameRecursively("ItemDailyCostLabel");

            foreach (Transform child in buildCostPanel.transform)
            {
                if(child.gameObject != this.buildRowTemplate) GameObject.Destroy(child.gameObject);
            }

            foreach (Transform child in dailyCostPanel.transform)
            {
                if(child.gameObject != this.buildRowTemplate) GameObject.Destroy(child.gameObject);
            }

            buildTooltip.GetChildByNameRecursively("ItemTitle").GetComponent<TextMeshProUGUI>().text = $"{data.label}";

            buildTooltip.GetChildByNameRecursively("ItemBriefDescription").GetComponent<TextMeshProUGUI>().text = $"{(data.descriptionFunc != null ? data.descriptionFunc() : (data.description ?? ""))}";

            List<string> additionalDescription = null;
            if (data.additionalDescriptionFunc != null)
            {
                additionalDescription = data.additionalDescriptionFunc();
            }
            else if (data.additionalDescription != null)
            {
                additionalDescription = data.additionalDescription.ToList();
            }

            if (additionalDescription != null)
            {
                buildTooltip.GetChildByNameRecursively("ItemAdditionalDescription").SetActive(true);
                buildTooltip.GetChildByNameRecursively("ItemAdditionalDescription").GetComponent<TextMeshProUGUI>().text = string.Join($"\\n", additionalDescription);
            }
            else
            {
                buildTooltip.GetChildByNameRecursively("ItemAdditionalDescription").SetActive(false);
            }

            if (data.priceItems.Any())
            {
                buildTooltip.GetChildByNameRecursively("ItemCostLabel").SetActive(true);
                buildTooltip.GetChildByNameRecursively("ItemCostLabel").SetActive(true);

                foreach (ItemCost cost in data.priceItems)
                {
                    var costRow = Instantiate(buildRowTemplate, buildCostPanel.transform);

                    var iconGo = costRow.GetChildrenWithName("Icon").First();
                    var ammountGo = costRow.GetChildrenWithName("Ammount").First();

                    var sprite = Utils.LoadResource<Sprite>(cost.resource.GetResourceIconPath());
                    iconGo.GetComponent<Image>().overrideSprite = sprite;

                    costRow.SetActive(true);

                    ammountGo.GetComponent<TextMeshProUGUI>().text = $"{cost.ammount} {cost.resource.GetResourceUiName().ToLower()}";
                }
            }
            else
            {
                buildTooltip.GetChildByNameRecursively("ItemCostLabel").SetActive(false);
                buildTooltip.GetChildByNameRecursively("ItemCostLabel").SetActive(false);
            }

            if (data.priceDaily.Any())
            {
                buildTooltip.GetChildByNameRecursively("ItemDailyCostLabel").SetActive(true);
                buildTooltip.GetChildByNameRecursively("ItemDailyCostLabel").SetActive(true);

                foreach (ItemCost cost in data.priceDaily)
                {
                    var costRow = Instantiate(buildRowTemplate, buildCostPanel.transform);

                    var iconGo = costRow.GetChildrenWithName("Icon").First();
                    var ammountGo = costRow.GetChildrenWithName("Ammount").First();

                    var sprite = Utils.LoadResource<Sprite>(cost.resource.GetResourceIconPath());
                    iconGo.GetComponent<Image>().overrideSprite = sprite;

                    costRow.SetActive(true);

                    ammountGo.GetComponent<TextMeshProUGUI>().text = $"{cost.ammount} {cost.resource.ToString().ToLower()} / day";
                }
            }
            else
            {
                buildTooltip.GetChildByNameRecursively("ItemDailyCostLabel").SetActive(false);
                buildTooltip.GetChildByNameRecursively("ItemDailyCostLabel").SetActive(false);
            }

            this.buildTooltip.SetActive(true);
        }

        public void OnBuildItemHoverExit(GameObject itemGo, BuildMenuItem data)
        {
            this.buildTooltip.SetActive(false);
        }

        private bool resourcesOpened = false;
        private bool zombieStorageOpened = false;

        public void OpenResourcesTab()
        {
            if (!resourcesOpened)
            {
                TransparentResourcesTab(false);
                this.resourcesPanel.SetActive(true);

                resourcesOpened = true;
            }
            else
            {
                this.resourcesPanel.SetActive(false);

                resourcesOpened = false;
            }
        }

        public void OpenZombieStorageTab()
        {
            if (!zombieStorageOpened)
            {
                TransparentZombieStorageTab(false);
                this.zombieStoragePanel.SetActive(true);

                zombieStorageOpened = true;
            }
            else
            {
                this.zombieStoragePanel.SetActive(false);

                zombieStorageOpened = false;
            }
        }

        public void OpenTransparentResourcesTab()
        {
            if (resourcesOpened) return;
            TransparentResourcesTab(true);

            this.resourcesPanel.SetActive(true);
        }

        public void OpenTransparentZombieStorageTab()
        {
            if (zombieStorageOpened) return;
            TransparentZombieStorageTab(true);

            this.zombieStoragePanel.SetActive(true);
        }

        private void TransparentResourcesTab(bool b)
        {
            var content = this.resourcesPanel.GetChildByNameRecursively("ResourcesContent");
            this.resourcesPanel.GetChildByNameRecursively("Bar").SetActive(!b);
            var border = this.resourcesPanel.GetChildByNameRecursively("BackgroundBorder");

            content.GetComponent<Image>().enabled = !b;
            border.GetComponent<Image>().enabled = !b;
        }

        private void TransparentZombieStorageTab(bool b)
        {
            var content = this.zombieStoragePanel.GetChildByNameRecursively("ZombieStorageContent");
            this.zombieStoragePanel.GetChildByNameRecursively("Bar").SetActive(!b);
            var border = this.resourcesPanel.GetChildByNameRecursively("BackgroundBorder");

            content.GetComponent<Image>().enabled = !b;
            border.GetComponent<Image>().enabled = !b;
        }

        public void CloseTransparentResourcesTab()
        {
            if (resourcesOpened) return;

            TransparentResourcesTab(false);
            this.resourcesPanel.SetActive(false);
        }

        public void CloseTransparentZombieStorageTab()
        {
            if (zombieStorageOpened) return;

            TransparentZombieStorageTab(false);
            this.zombieStoragePanel.SetActive(false);
        }

        public void CloseResourcesTab()
        {
            this.resourcesPanel.SetActive(false);
            resourcesOpened = false;
        }

        public void CloseZombieStorageTab()
        {
            this.zombieStoragePanel.SetActive(false);
            zombieStorageOpened = false;
        }

        public bool CanBuildTrapTrigger(Vector3Int vector, Vector3Int sourcePosition, int maxDistance)
        {
            if (Math.Abs(vector.x - sourcePosition.x) > maxDistance)
            {
                return false;
            }

            if (Math.Abs(vector.y - sourcePosition.y) > maxDistance)
            {
                return false;
            }

            var structure = TilemapUtils.GetStructureGameobjectAtTile(Gamesystem.Instance.GridInformation, vector);
            if (structure != null)
            {
                return false;
            }

            if (Gamesystem.Instance.TerrainTilemap.GetTile(vector) != null)
            {
                return false;
            }

            return true;
        }

        public void ConfirmTrapTrigger()
        {
            if (changingTriggerTrap != null)
            {
                changingTriggerTrap.ForceShowTrigger(false);
                changingTriggerTrap = null;
            }

            CloseActiveMenu(true);
            DeletePlaceholders();
            isDragging = false;
            isDeleteDragging = false;
            isChangingTrigger = false;

            finishTrapTriggerButton.SetActive(false);
        }

        public void StartSettingTrigger(Trap t)
        {
            isChangingTrigger = true;
            changingTriggerTrap = t;

            t.ForceShowTrigger(true);

            finishTrapTriggerButton.SetActive(true);
        }

        public BuildMenuItem GetBuildMenuItem(PrefabIds id)
        {
            foreach (var mapEditorBuildMenu in Gamesystem.Instance.MapEditor.buildMenus)
            {
                foreach (BuildMenuItem menuItem in mapEditorBuildMenu.items)
                {
                    if (menuItem.id == id)
                        return menuItem;
                }
            }

            return null;
        }
    }

    public class BuildMenuCategory
    {
        public string label;
        public GameObject mainButton;
        public List<BuildMenuItem> items;
        public GameObject buildPanel;
    }

    public class ItemCost
    {
        public GameResource resource;
        public int ammount;

        public ItemCost(GameResource resource, int ammount)
        {
            this.resource = resource;
            this.ammount = ammount;
        }
    }

    public class BuildMenuItem
    {
        public PrefabIds id;

        public string label;
        public BuildEntity entity;
        public ItemCost[] priceItems;
        public ItemCost[] sellItems;
        public ItemCost[] priceDaily;
        public Action action;
        public BuildTool tool;
        public bool canBuildNearZombies;

        public string iconPath;
        public string materialPath;

        public string description;
        public Func<string> descriptionFunc;

        public List<string> additionalDescription;
        public Func<List<string>> additionalDescriptionFunc;

        public List<RoomType> requiredRooms;
        public List<Type> requiredStructures;
        public bool buildOnGround;
        public bool buildOnWallSide;

        public BuildMenuItem()
        {
            if (priceItems == null)
            {
                priceItems = new ItemCost[0];
            }

            if (priceDaily == null)
            {
                priceDaily = new ItemCost[0];
            }

            if (sellItems == null)
            {
                sellItems = new ItemCost[0];
            }
        }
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

    public class DropdownItem
    {
        public string name;
        public string iconPath = $"Sprites/Icons/GenericIcon";

        public bool selected;

        public object value;
    }
}
