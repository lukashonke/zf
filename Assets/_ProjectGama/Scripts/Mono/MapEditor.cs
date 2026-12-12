using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using _ProjectGama.Scripts.Mono.Entities.Structures.Buildings;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Content;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Environment;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Mono.MapEditors;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Assets._ProjectGama.Scripts.Mono.Scenarios;
using Assets._ProjectGama.Scripts.Mono.UI;
using Assets._ProjectGama.Scripts.Mono.UI.Views;
using Assets._ProjectGama.Scripts.Scriptable;
using Assets._ProjectGama.Scripts.Util;
using DarkTonic.MasterAudio;
using Michsky.UI.ModernUIPack;
using QFSW.QC;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
using Button = UnityEngine.UI.Button;
using Object = UnityEngine.Object;

namespace Assets._ProjectGama.Scripts.Mono
{
    /// <summary>
    /// Handles building, destroying, purchasing things by player.
    /// This class is relatively complicated, you may wanna stay out of it 
    /// </summary>
    public class MapEditor : MonoBehaviour, ICanQueueBuild
    {
        // new building system
        public GameObject itemSelectorPanel;
        public GameObject itemTemplate;
        
        public GameObject unitSelectorPanel;

        public GameObject buildTooltip;
        public GameObject buildRowTemplate;
        public GameObject resourcesPanel;
        public GameObject resourcesPanelContent;

        public GameObject zombieStoragePanel;
        public GameObject zombieStoragePanelContent;

        public EntityClickInfoCache entityClickInfoCache;

        public GameObject entityClickInfo;
        public GameObject entityClickActionTemplate;
        public GameObject entityClickUpgradeTemplate;
        public GameObject entityClickAmmoEffect;

        public GameObject entityBuildQueueItemTemplate;

        public GameObject popupPage;

        public GameObject codexWindow;
        
        public TextMeshProUGUI populationText;
        public TextMeshProUGUI zombieStatusText;
        public TextMeshProUGUI buildCapacityText;
        
        public GameObject ordersPanel;
        public GameObject orderItem;
        public GameObject orderTooltip;
        public GameObject orderBuyTooltip;

        public GameObject topViewObject;

        public GameObject topResourcesPanel;

        public GameObject finishTrapTriggerButton;

        public GameObject buildCategoriesContainer;

        public GameObject buildingModeIndicator;

        public GameObject damageView;

        public Dropdown gameActionsDropdown;

        public GameObject minimapImageObject;

        public TextMeshProUGUI environmentStatusName;
        public TextMeshProUGUI environmentStatusCountdown;
        public Image environmentStatusIcon;

        public GameObject environmentStateIconPrefab;

        public BuildMenuCategory[] buildMenus;

        public float buildNoZombiesAreaRadius = 5f;

        public bool isChangingTrigger = false;
        public Trap changingTriggerTrap;

        public bool noCostMode;

        public BuildMenuCategory openedMenuCategory;
        public BuildMenuCategory activeBuildingCategory;
        public BuildMenuItem activeBuildingItem;

        public GameObject placeholder;
        public Dictionary<Vector3, GameObject> placeholders;
        
        public Vector3 mouseClickFrom;
        public bool isDragging = false;
        public bool isDeleteDragging = false;

        public Dictionary<GameObject, Color> marked = new Dictionary<GameObject, Color>();
        public Vector3Int? markedTile;
        public Quaternion placeholderRotation = Quaternion.identity;

        public Dictionary<GameObject, Material> savedMaterials = new Dictionary<GameObject, Material>();

        public float nextPlaceholdersBuildabilityUpdate;
        public float placeholdersBuildabilityUpdateInterval = .05f;

        public bool resourcesOpened = false;
        public bool zombieStorageOpened = false;

        public bool automaticContinousConstruction = false;

        public GameObject spawnWaypoint;

        public GameObject researchButtonGo;

        public RoomBuildWizard roomBuildWizard = null;

        public GameObject researchItemPrefab;

        public ResearchManager researchManager;

        public BuildMenuItem placeWallBelowPrefab;

        [NonSerialized] public bool pathIndicatorsEnabled = true;
        
        public class EntityClickInfoCache
        {
            public GameObject entityClickInfo;
            
            public GameObject itemTitle;
            public GameObject itemBriefDescription;
            public GameObject itemAdditionalDescription;
            public GameObject upgradesContainer;
            public GameObject buildingInfo;
            public GameObject itemActionsPanel;

            public GameObject dropdown1;
            public GameObject dropdown2;
            
            public GameObject dropdownLabel1;
            public GameObject dropdownLabel2;
        }

        void Awake()
        {
            //Gamesystem.Instance.buildingSettings.InitDefault();
            entityClickInfoCache = new EntityClickInfoCache()
            {
                entityClickInfo = this.entityClickInfo,
                
                itemTitle = this.entityClickInfo.GetChildByNameRecursively("ItemTitle"),
                itemBriefDescription = this.entityClickInfo.GetChildByNameRecursively("ItemBriefDescription"),
                itemAdditionalDescription = this.entityClickInfo.GetChildByNameRecursively("ItemAdditionalDescription"),
                upgradesContainer = this.entityClickInfo.GetChildByNameRecursively("UpgradesContainer"),
                buildingInfo = this.entityClickInfo.GetChildByNameRecursively("BuildingInfo"),
                itemActionsPanel = this.entityClickInfo.GetChildByNameRecursively("ItemActionsPanel"),
                
                dropdown1 = this.entityClickInfo.GetChildByNameRecursively("ItemDropdown1"),
                dropdown2 = this.entityClickInfo.GetChildByNameRecursively("ItemDropdown2"),
                
                dropdownLabel1 = this.entityClickInfo.GetChildByNameRecursively("ItemDropdown1Label"),
                dropdownLabel2 = this.entityClickInfo.GetChildByNameRecursively("ItemDropdown2Label"),
            };
            
            gameActionsDropdown.onValueChanged.AddListener((i) => Gamesystem.Instance.GameAction(i));
            
            buildingModeIndicator.SetActive(false);
            
            environmentStateIconPrefab.SetActive(false);
            
            popupPage.SetActive(false);
            codexWindow.SetActive(false);

            researchManager = new ResearchManager();

            foreach (MonsterClass monsterClass in Enum.GetValues(typeof(MonsterClass)))
            {
                if (!pathVisualisersPerClass.ContainsKey(monsterClass))
                {
                    pathVisualisersPerClass.Add(monsterClass, true);
                }
            }
        }

        private void Start()
        {
            Init();

            if (!Gamesystem.Instance.scenarioSettings.enableResearch)
            {
                researchButtonGo.SetActive(false);
            }
        }

        public void Init()
        {
            this.buildTooltip.SetActive(false);
            this.buildRowTemplate.SetActive(false);
            this.resourcesPanel.SetActive(false);
            
            this.orderTooltip.SetActive(false);
            this.orderBuyTooltip.SetActive(false);

            this.zombieStoragePanel.SetActive(false);

            this.entityClickInfo.SetActive(false);
            this.entityClickUpgradeTemplate.SetActive(false);
            this.entityClickActionTemplate.SetActive(false);
            
            this.entityBuildQueueItemTemplate.SetActive(false);

            this.buildWizard.SetActive(false);

            this.finishTrapTriggerButton.SetActive(false);

            /*tileTypes = new TileType[]
            {
                //new TileType{ order = 0, name = "Stone wall", tile = Gamesystem.Instance.stoneWallTile, tilemap = Gamesystem.Instance.StructuresTilemap },
                //new TileType{ order = 1, name = "Wood wall", tile = Gamesystem.Instance.woodenWallTile, tilemap = Gamesystem.Instance.StructuresTilemap},
                //new BuildType{ order = 2, name = "Arrow trap", tile = Gamesystem.Instance.arrowTrapTile, tilemap = Gamesystem.Instance.TrapsTilemap },
                //new BuildType{ order = 3, name = "Zombie hole", tile = Gamesystem.Instance.zombieSpawnerTile, tilemap = Gamesystem.Instance.StructuresTilemap },
            };*/

            buildMenus = Gamesystem.Instance.buildingSettings.Items;

            itemSelectorPanel.SetActive(false);
            unitSelectorPanel.SetActive(false);
            itemTemplate.SetActive(false);

            foreach (BuildMenuCategory menu in buildMenus)
            {
                var go = GameObject.Find($"BuildMenu_{menu.label}");

                if (go != null)
                {
                    menu.mainButton = go;
                    BuildMenu(menu);
                }
            }

            noCostMode = GameObject.Find("NoCostModeToggle").GetComponent<Toggle>().isOn;

            PrepareAttacksWindow();

            InitializeResearchWindow();
            
            StartCoroutine(CanBuildCheckCoroutine());
        }

        public void Update()
        {
            UpdateBuildItemHovers();
            
            researchManager.Update();

            bool consoleOpened = QuantumConsole.Instance.IsActive;

            if (scheduledBuilds.Count > 0)
            {
                foreach (ScheduledBuild build in scheduledBuilds)
                {
                    if (build.aborted)
                    {
                        scheduledBuilds.Remove(build);
                        inProgressBuilds.Remove(build);
                        break;
                    }

                    build.OnUpdateInProgress();
                }
            }
            
            if (GamePointer.CancelWasPressedThisFrame())
            {
                MapEditorEscapeButton.OnClick();

                if (codexWindow.activeSelf)
                {
                    CloseCodex();
                }

                if (popupPage.activeSelf)
                {
                    ClosePopupPage();
                }

                if (researchPanelWindow.activeSelf)
                {
                    researchPanelWindow.SetActive(false);
                }
            }

            if (Gamesystem.Instance.MouseOverUi()) return;

            if (consoleOpened) return;

            if (GameInput.Pause.WasPressedThisFrame())
            {
                if (Time.timeScale == 0)
                {
                    ResumeTime();
                }
                else
                {
                    StopTime(false);
                }

                return;
            }

            if (GamePointer.Left.WasPressedThisFrame())
            {
                CloseActiveMenu(false);
            }

            if (GameInput.DestroyTool.WasPressedThisFrame())
            {
                PreselectDestroyTool();
            }

            if (GameInput.SlowDown.WasPressedThisFrame())
            {
                SlowDownTime();
                return;
            }

            if (GameInput.SpeedUp.WasPressedThisFrame())
            {
                SpeedupTimeMore();
                return;
            }

            if (GamePointer.Right.WasPressedThisFrame())
            {
                bool updated = false;

                if (Gamesystem.Instance.GameobjectSelector.GetSingleSelectedEntity() != null)
                {
                    var singleSelectedEntity = Gamesystem.Instance.GameobjectSelector.GetSingleSelectedEntity();

                    if (singleSelectedEntity.HasSpawnWaypoint())
                    {
                        singleSelectedEntity.SetSpawnWaypoint(Utils.GetMousePosition());
                        updated = true;
                    }
                }

                if (openedMenuCategory != null && !updated)
                {
                    if (openedMenuCategory.setsWarriorWaypointOnRightClick)
                    {
                        Waypoints.warriorWaypoint = Utils.GetMousePosition();
                        updated = true;
                    }

                    if (openedMenuCategory.setsWorkerWaypointOnRightClick)
                    {
                        Waypoints.workerWaypoint = Utils.GetMousePosition();
                        updated = true;
                    }
                }

                if (updated)
                {
                    RefreshSpawnWaypointVisibility();
                }
            }
            
            

            if (isChangingTrigger)
            {
                MapEditorChangingTrapTrigger.Handle();
            }
            else if (activeBuildingItem != null)
            {
                var mousePositionWorld = Utils.GetMousePosition();

                // ROTATE PLACEHOLDER
                if (GameInput.RotatePlaceholder.WasPressedThisFrame())
                {
                    RotatePlaceholder();
                }

                if (this.placeholder != null && nextPlaceholdersBuildabilityUpdate < Time.unscaledTime)
                {
                    nextPlaceholdersBuildabilityUpdate = Time.unscaledTime + placeholdersBuildabilityUpdateInterval;

                    if (CanBuildAtPosition(activeBuildingItem, mousePositionWorld, false, false, true))
                    {
                        SetPlaceholderPossibleToBuild(this.placeholder, true);
                    }
                    else
                    {
                        SetPlaceholderPossibleToBuild(this.placeholder, false);
                    }
                }

                if (this.placeholders != null && nextPlaceholdersBuildabilityUpdate < Time.unscaledTime)
                {
                    nextPlaceholdersBuildabilityUpdate = Time.unscaledTime + placeholdersBuildabilityUpdateInterval;

                    foreach (var kp in this.placeholders)
                    {
                        if (CanBuildAtPosition(activeBuildingItem, kp.Key, false, false, true))
                        {
                            SetPlaceholderPossibleToBuild(kp.Value, true);
                        }
                        else
                        {
                            SetPlaceholderPossibleToBuild(kp.Value, false);
                        }
                    }
                }

                
                // DELETE STRUCTURES
                if (activeBuildingItem.action == BuildAction.DeleteStructure)
                {
                    MapEditorDeleteStructure.Handle(activeBuildingItem, mousePositionWorld, mouseClickFrom);
                }
                // DELETE LIVING
                else if (activeBuildingItem.action == BuildAction.DeleteLiving)
                {
                    MapEditors.MapEditorDeleteLiving.Handle(mousePositionWorld);
                }
                else
                {
                    UnmarkAll();

                    if (activeBuildingItem.entity is RoomDefineEntity room)
                    {
                        MapEditorRoomDefineEntity.Handle(activeBuildingItem, room, mousePositionWorld);
                    }
                    else if (activeBuildingItem.entity is PassageBuildEntity passageTile)
                    {
                        MapEditorPassageBuild.Handle(activeBuildingItem, passageTile, mousePositionWorld);
                    }
                    else if (activeBuildingItem.entity is TileBuildEntity simpleTile)
                    {
                        MapEditorTileBuild.Handle(activeBuildingItem, simpleTile, mousePositionWorld);
                    }
                    else if (activeBuildingItem.entity is TiledBuildEntity buildingTile)
                    {
                        MapEditorTiledBuild.Handle(activeBuildingItem, buildingTile, mousePositionWorld);
                    }
                    else if (activeBuildingItem.entity is SpawnBuildEntity spawnTile)
                    {
                        MapEditorSpawnBuild.Handle(activeBuildingItem, spawnTile, mousePositionWorld, this, false);
                    }
                }
            }
        }

        /// <summary>Turns the build ghost 90° clockwise (the R key, the touch toolbar's Rotate).</summary>
        public void RotatePlaceholder()
        {
            if (this.placeholder != null)
            {
                this.placeholder.transform.Rotate(0, 0, -90);
                this.placeholderRotation = this.placeholder.transform.rotation;
            }
        }

        /// <summary>Drops a line, area or delete drag without building anything; the tool stays selected.</summary>
        public void AbortDrag()
        {
            isDragging = false;
            isDeleteDragging = false;
            DeletePlaceholders();
            UnmarkAll();
        }

        [NonSerialized] private float previousTimeScale = 1f;

        public void StopTime(bool rememberTimeScaleForResume)
        {
            if (roomBuildWizard != null) return;

            if (Time.timeScale == 0) return;

            if (rememberTimeScaleForResume)
            {
                previousTimeScale = Time.timeScale;

                if (previousTimeScale < 0.01f) previousTimeScale = 1f;
            }
            else
            {
                previousTimeScale = 1;
            }
            
            Time.timeScale = 0;
        }

        public void ResumeTime()
        {
            if (roomBuildWizard != null) return;
            Time.timeScale = previousTimeScale;
        }

        public void SpeedupTime()
        {
            if (roomBuildWizard != null) return;
            Time.timeScale += .5f;
        }

        public void SlowDownTime()
        {
            if (roomBuildWizard != null) return;
            Time.timeScale /= 2;
        }

        public void SpeedupTimeMore()
        {
            if (roomBuildWizard != null) return;
            Time.timeScale *= 2;
        }

        public void SelectZombieChange(bool val)
        {
            Gamesystem.Instance.GameobjectSelector.ClearSelected();
            Gamesystem.Instance.GameobjectSelector.isSelectingZombies = val;
        }

        [Command("nocost")]
        public void NoCostModeToggle()
        {
            NoCostModeCHange(!noCostMode);
        }

        public void NoCostModeCHange(bool val)
        {
            noCostMode = val;
        }

        [Command("instantbuild")]
        public void InstantBuildModeToggle()
        {
            InstantBuildModeChange(!Constants.InstantBuild);
        }
        
        public void InstantBuildModeChange(bool val)
        {
            Constants.InstantBuild = val;
        }

        public void AutomaticContinousBuildModeChange(bool val)
        {
            automaticContinousConstruction = val;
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

        public bool CanBuildRoomAt(RoomDefineEntity room, Vector3Int tile)
        {
            var r = RoomUtils.GetRoomAtTile(tile);

            if (r == null) return true;

            if (r.GetRoomType() != room.roomType)
            {
                return false;
            }

            return true;
        }

        public bool GetIfNoRoomAt(Vector3Int tile)
        {
            return RoomUtils.GetRoomAtTile(tile) == null;
        }

        public GameObject CreateNewRoom(RoomType roomType, Vector3Int[] tiles)
        {
            GameObject roomGo = null;

            foreach (BuildMenuItem item in Gamesystem.Instance.buildingSettings.Items.First(m => m.label == "Rooms").items)
            {
                if (item.entity is RoomDefineEntity roomBuildSettings && roomBuildSettings.roomType == roomType && item.limitUnits > 0)
                {
                    var roomsCount = GameobjectHolder.Instance.rooms.Count(r => r.GetRoomType() == roomType);
                    if (roomsCount >= item.limitUnits)
                    {
                        return null;
                    }
                }
            }

            Vector3 roomPrefabPos = new Vector3();
            if(tiles.Any())
                roomPrefabPos = TilemapUtils.TileCenter(Gamesystem.Instance.StructuresTilemap.WorldToCell(tiles[0]), Gamesystem.Instance.StructuresTilemap);

            switch (roomType)
            {
                case RoomType.HeroLounge:
                {
                    roomGo = Instantiate(Gamesystem.References.baracksRoomPrefab, roomPrefabPos, Quaternion.identity);
                    break;
                }
                case RoomType.ZombieExtractor:
                {
                    roomGo = Instantiate(Gamesystem.References.monsterExtractorRoomPrefab, roomPrefabPos, Quaternion.identity);
                    break;
                }
                case RoomType.Storage:
                {
                    roomGo = Instantiate(Gamesystem.References.resourceStorageRoomPrefab, roomPrefabPos, Quaternion.identity);
                    break;
                }
                case RoomType.Workshop:
                {
                    roomGo = Instantiate(Gamesystem.References.workshopRoomPrefab, roomPrefabPos, Quaternion.identity);
                    break;
                }
                case RoomType.Farm:
                {
                    roomGo = Instantiate(Gamesystem.References.farmRoomPrefab, roomPrefabPos, Quaternion.identity);
                    break;
                }
                case RoomType.WarriorQuarters:
                {
                    roomGo = Instantiate(Gamesystem.References.warriorPortalRoomPrefab, roomPrefabPos, Quaternion.identity);
                    break;
                }
                case RoomType.WorkerQuarters:
                {
                    roomGo = Instantiate(Gamesystem.References.workerPortalRoomPrefab, roomPrefabPos, Quaternion.identity);
                    break;
                }
                case RoomType.WoodcuttersHut:
                {
                    roomGo = Instantiate(Gamesystem.References.woodcuttersHutRoomPrefab, roomPrefabPos, Quaternion.identity);
                    break;
                }
                case RoomType.MinersHut:
                {
                    roomGo = Instantiate(Gamesystem.References.minersHutRoomPrefab, roomPrefabPos, Quaternion.identity);
                    break;
                }
            }

            if (roomGo == null) return null;

            var room = roomGo.GetComponent<Room>();

            room.Initialize(tiles.ToList());

            room.RegisterRoom();
            room.UpdateRoomCenter();

            AssignRoomEntityId(room, null);

            return roomGo;
        }

        public GameObject SpawnObject(Vector3 pos, GameObject prefab, Quaternion rotation, Action<GameObject> spawnTileOnSpawnAction, BuildMenuItem buildMenuItem, Entity entityToReplaceWhenBuilt=null)
        {
            var prefabEntity = prefab.GetEntity();

            GameObject go;
            if (prefabEntity.builtByWorker && !Constants.InstantBuild)
            {
                go = Utils.CreateConstructionItem(prefab, rotation, pos, buildMenuItem.priceItems, entityToReplaceWhenBuilt);

                roomBuildWizard?.AddConstructionEntity(go.GetConstructionEntity(), buildMenuItem);
            }
            else
            {
                go = Gamesystem.CreateObject(prefab, pos, rotation, true);
                
                if (entityToReplaceWhenBuilt != null && go.GetEntity() is Entity spawnedEntity && spawnedEntity != null)
                {
                    entityToReplaceWhenBuilt.ReplaceBy(spawnedEntity);
                }

                /*if (roomBuildWizard != null)
                {
                    throw new NotImplementedException("no support for this yet - only cEntities can go to room");
                }*/
            }

            if (spawnTileOnSpawnAction != null && go != null)
            {
                spawnTileOnSpawnAction(go);
            }

            return go;
        }

        public void RemoveTile(Vector3Int posInt, bool onlyConstructionEntities)
        {
            if (onlyConstructionEntities)
            {
                var structure = TilemapUtils.GetConstructionEntityAtTile(Gamesystem.Instance.GridInformation, posInt);
                if (structure != null)
                {
                    structure.Abort();

                    roomBuildWizard?.RemoveConstructionEntity(structure);
                }
            }
            else
            {
                var structure = TilemapUtils.GetStructureAtTile(Gamesystem.Instance.GridInformation, posInt);
                if (structure != null)
                {
                    structure.OnPlayerDestroy();
                    structure.DeleteMe();
                }
            }
        }

        public IEnumerator UpdatePathfinding(Bounds bounds)
        {
            yield return new WaitForEndOfFrame();
            //AstarPath.active.UpdateGraphs(bounds);
        }

        public IEnumerator UpdatePathfinding(List<Bounds> bounds)
        {
            yield return new WaitForEndOfFrame();

            /*foreach (Bounds bound in bounds)
            {
                AstarPath.active.UpdateGraphs(bound);
            }*/
        }

        public void DeletePlaceholders()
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

        public bool GetIfMousePositionChanged(Tilemap tilemap)
        {
            if (previousMouseTilePosition == null)
            {
                previousMouseTilePosition = tilemap.WorldToCell(Utils.GetMousePosition());
            }
            else
            {
                var mousePositionTile = tilemap.WorldToCell(Utils.GetMousePosition());
                if (mousePositionTile == previousMouseTilePosition)
                {
                    return false;
                }

                previousMouseTilePosition = mousePositionTile;
            }

            return true;
        }

        private Vector3Int? previousMouseTilePosition; // TODO implement this - set prefabs only if position is changed

        public void CreateAndUpdatePlaceholders(BuildMenuItem buildMenuItem, GameObject prefab, Vector3Int[] tiles, Tilemap tilemap, bool onlyIfTilesChanged, BuildMenuItem borderPrefab=null, bool deletePrevious=true)
        {
            if (onlyIfTilesChanged)
            {
                if (previousMouseTilePosition == null)
                {
                    previousMouseTilePosition = tilemap.WorldToCell(Utils.GetMousePosition());
                }
                else
                {
                    var mousePositionTile = tilemap.WorldToCell(Utils.GetMousePosition());
                    if (mousePositionTile == previousMouseTilePosition)
                    {
                        return;
                    }

                    previousMouseTilePosition = mousePositionTile;
                }
            }

            if (tiles.Length == 0)
            {
                DeletePlaceholders();
                return;
            }

            var gridInformation = Gamesystem.Instance.GridInformation;

            if (this.placeholders == null)
            {
                this.placeholders = new Dictionary<Vector3, GameObject>();
            }

            GameObject borderPrefabGo = null;
            if (borderPrefab != null)
            {
                if (borderPrefab.entity is TiledBuildEntity tile)
                {
                    borderPrefabGo = tile.prefab;
                }
                else
                {
                    throw new NotImplementedException("unsupported tile entity for surrounded by room");
                }
            }

            List<Vector3Int> borderTiles = null;
            if (borderPrefab != null)
            {
                borderTiles = TilemapUtils.GetRectangleBorderTilePositions(tiles).Where(t => !TilemapUtils.IsWallOrDoorOnTile(gridInformation, t)).ToList();
                tiles = tiles.Except(borderTiles).ToArray();
            }

            var tilesV3 = tiles.Select(t => TilemapUtils.TileCenter(t, tilemap)).Where(t => CanBuildAtPosition(buildMenuItem, t, false)).ToList();
            var borderTilesV3 = borderTiles != null ? borderTiles.Select(t => TilemapUtils.TileCenter(t, tilemap)).Where(t => CanBuildOn(borderPrefab, t) && CanBuildAtPosition(buildMenuItem, t, false)).ToList() : null;

            if (deletePrevious)
            {
                foreach (var kp in this.placeholders.ToList())
                {
                    bool delete = false;
                    if (tilesV3.Contains(kp.Key))
                    {
                        if (kp.Value.name != prefab.name)
                        {
                            delete = true;
                        }
                    }
                    else if (borderTilesV3 != null && borderTilesV3.Contains(kp.Key))
                    {
                        if (kp.Value.name != borderPrefabGo.name)
                        {
                            delete = true;
                        }
                    }
                    else
                    {
                        delete = true;
                    }

                    //if (!tilesV3.Contains(kp.Key) && (borderTilesV3 == null || !borderTilesV3.Contains(kp.Key)))
                    if (delete)
                    {
                        Destroy(kp.Value);
                        this.placeholders.Remove(kp.Key);
                    }
                }
            }

            if (borderTilesV3 != null)
            {
                foreach (var vector3Int in borderTilesV3)
                {
                    if (!this.placeholders.ContainsKey(vector3Int))
                    {
                        var newPlaceholder = CreatePlaceholder(borderPrefabGo);
                        this.placeholders.Add(vector3Int, newPlaceholder);

                        newPlaceholder.transform.position = vector3Int;
                    }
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

        public GameObject CreatePlaceholder(GameObject prefab)
        {
            return Utils.CreatePlaceholder(prefab, placeholderRotation);
        }

        public void Mark(GameObject obj)
        {
            if (marked.ContainsKey(obj)) return;

            var sr = obj.GetComponentInChildren<SpriteRenderer>();
            if (sr != null)
            {
                marked.Add(obj, sr.color);
                sr.color = new Color(sr.color.r * 0.5f, sr.color.g * 0.5f, sr.color.b * 0.5f, sr.color.a);
            }
        }

        public void Mark(Vector3Int posInt)
        {
            var structure = TilemapUtils.GetStructureGameobjectAtTile(Gamesystem.Instance.GridInformation, posInt);
            if (structure != null)
            {
                Mark(structure);
            }
        }

        public void UnmarkAll()
        {
            if (marked.Any())
            {
                foreach (var o in marked)
                {
                    if (o.Key == null) continue;
                    var sr = o.Key.GetComponentInChildren<SpriteRenderer>();
                    if (sr != null)
                    {
                        sr.color = o.Value;
                    }
                }

                marked.Clear();
            }
        }

        public bool CanBuildOn(BuildMenuItem item, Vector3 pos)
        {
            if (item.entity is TiledBuildEntity tiledItem)
            {
                var tilePos = Gamesystem.Instance.StructuresTilemap.WorldToCell(pos);

                var structure = TilemapUtils.GetStructureAtTile(Gamesystem.Instance.GridInformation, tilePos);
                if (structure != null && !structure.ActsAsGroundWhenBuilding())
                {
                    if (item.upgrades == null || !item.upgrades.Contains(structure.prefabId))
                    {
                        return false;
                    }
                }

                var constructionEntity = TilemapUtils.GetConstructionEntityAtTile(Gamesystem.Instance.GridInformation, tilePos);
                if (constructionEntity != null)
                {
                    return false;
                }

                if (!Utils.IsAreaWalkable(pos))
                {
                    return false;
                }

                if (!CheckIsBuildableArea(pos))
                {
                    return false;
                }
                
                if (!CheckIsBuildableTile(pos))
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

        public bool CheckIsBuildableTile(Vector3 worldPos)
        {
            var tilePos = Gamesystem.Instance.GroundTilemap.WorldToCell(worldPos);
            var tile = Gamesystem.Instance.GroundTilemap.GetTile(tilePos);

            if (Gamesystem.Instance.tileSettings.tiles.TryGetValue(tile, out var settings))
            {
                if (!settings.canBuildOn)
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

            this.activeBuildingCategory = buildMenus.First(w => w.label == "Walls");
            this.activeBuildingItem = this.activeBuildingCategory.items.First(i => i.label == "Destroy");
            isChangingTrigger = false;

            UpdateCursor();
            UpdateTimePause();
            UpdateOverlay();
        }

        public void UpdateTimePause()
        {
            if (activeBuildingItem == null)
            {
                ResumeTime();
                buildingModeIndicator.SetActive(false);
            }
            else
            {
                StopTime(true);
                buildingModeIndicator.SetActive(true);
            }
        }

        private void UpdateCursor()
        {
            if (activeBuildingItem == null)
            {
                CursorUtils.SetCursor(CorsorType.Normal);
            }
            else
            {
                CursorUtils.SetCursor(activeBuildingItem.cursorType);
            }
        }

        private void UpdateOverlay()
        {
            if (activeBuildingItem == null)
            {
                Gamesystem.Instance.TileNotifier.ToggleOverlay(false);
            }
            else
            {
                Gamesystem.Instance.TileNotifier.ToggleOverlay(true);
            }
        }

        private void SetPlaceholderPossibleToBuild(GameObject o, bool v)
        {
            var renderer = o.GetComponentInChildren<SpriteRenderer>();

            if (renderer != null)
            {
                if (!savedMaterials.ContainsKey(o))
                {
                    savedMaterials.Add(o, renderer.material);
                }

                if (!v)
                {
                    renderer.material = Gamesystem.References.unbuildableMaterial;
                }
                else
                {
                    renderer.material = savedMaterials[o];
                }
            }
        }

        public void UnsetRoomAtTiles(Vector3Int[] tiles)
        {
            if (roomBuildWizard != null)
            {
                tiles = tiles.Where(t => roomBuildWizard.RemoveRoomTile(t)).ToArray();
            }

            var existingRooms = tiles.Select(t => RoomUtils.GetRoomAtTile(t)).Where(r => r != null).Distinct().ToList();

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

        public void SetRoomAtTiles(BuildMenuItem buildMenuItem, Vector3Int[] tiles)
        {
            var buildingRoom = ((RoomDefineEntity) buildMenuItem.entity);

            // zjistit jestli vytvarim novou room nebo jestli extenduju jednu ze stavajicich

            bool openObjectsMenu = false;
            if (roomBuildWizard == null)
            {
                StartRoomWizard(buildMenuItem);
                openObjectsMenu = true;
            }

            bool success = SetRoomAtTiles(buildMenuItem, buildingRoom.roomType, tiles, true, buildingRoom.encloseWith);

            if (!success)
            {
                AbortRoomWizard();
                return;
            }

            if (openObjectsMenu)
            {
                OpenMenu("Buildings");
            }
        }

        private void StartRoomWizard(BuildMenuItem roomMenuItem)
        {
            roomBuildWizard = new RoomBuildWizard(buildWizard);

            roomBuildWizard.originalMenuItem = roomMenuItem;

            Time.timeScale = 0;

            ToggleRoomWizardUI(true);
        }

        private void ToggleRoomWizardUI(bool b)
        {
            buildWizard.SetActive(b);
            // TODO hide UI
        }

        public GameObject buildWizard = null;

        public void FinishRoomWizard()
        {
            if (roomBuildWizard == null) return;

            if (roomBuildWizard.Confirm())
            {
                ToggleRoomWizardUI(false);

                roomBuildWizard = null;
                ResumeTime();
            }
            else
            {
                Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("Room cannot be built.", false);
            }
        }

        public void AbortRoomWizard()
        {
            if (roomBuildWizard == null) return;

            roomBuildWizard.Abort();

            ToggleRoomWizardUI(false);

            roomBuildWizard = null;

            ResumeTime();
        }

        public bool SurroundWallsAtTiles(BuildMenuItem buildMenuItem, Vector3Int[] roomTiles, BuildMenuItem surroundWalls, bool onlyCheckIfCanBuy)
        {
            var wallTiles = roomTiles;

            /*if (surroundWalls != null)
            {
                wallTiles = TilemapUtils.GetRectangleBorderTilePositions(roomTiles);
            }*/

            if (wallTiles != null)
            {
                Dictionary<GameResource, ItemCost> costs = new Dictionary<GameResource, ItemCost>();
                List<Vector3Int> toBuildOn = new List<Vector3Int>();
                var tilemap = Gamesystem.Instance.StructuresTilemap;

                foreach (Vector3Int tile in wallTiles)
                {
                    var worldPos = TilemapUtils.TileCenter(tile, Gamesystem.Instance.StructuresTilemap);

                    if (CanBuildOn(surroundWalls, worldPos) && CanBuildAtPosition(buildMenuItem, worldPos, false) && !TilemapUtils.IsWallOrDoorOnTile(Gamesystem.Instance.GridInformation, tile))
                    {
                        foreach (ItemCost cost in surroundWalls.priceItems)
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
                    if (onlyCheckIfCanBuy)
                    {
                        return true;
                    }

                    //if (roomBuildWizard == null)
                    {
                        foreach (var kp in costs)
                        {
                            Buy(kp.Value.ammount, kp.Value.resource);
                        }
                    }

                    GameObject surroundPrefab = null;
                    if (surroundWalls.entity is TiledBuildEntity tile)
                    {
                        surroundPrefab = tile.prefab;
                    }
                    else
                    {
                        throw new NotImplementedException("only tiledbuildentity implemented for surrounded with");
                    }

                    GameObject lastGo = null;
                    foreach (Vector3Int vector3Int in toBuildOn)
                    {
                        lastGo = SpawnObject(TilemapUtils.TileCenter(vector3Int, tilemap), surroundPrefab, placeholder?.transform.rotation ?? Quaternion.identity, null, surroundWalls);
                    }

                    if (!lastGo?.GetEntity()?.PlayOnPlacedByPlayerSound() ?? false)
                    {
                        MasterAudio.PlaySoundAndForget(Gamesystem.References.buildSoundEffect);
                    }

                    return true;
                }
                else
                {
                    Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("Not enough resources", false);

                    MasterAudio.PlaySoundAndForget(Gamesystem.References.cannotBuildHereSoundEffect);
                    return false;
                }
            }

            return true;
        }

        public bool SetRoomAtTiles(BuildMenuItem buildMenuItem, RoomType roomType, Vector3Int[] roomTiles,
            bool sendMessage, BuildMenuItem surroundWalls)
        {
            foreach (var tile in roomTiles)
            {
                Debug.Log(tile);
            }

            // zjistit jestli vytvarim novou room nebo jestli extenduju jednu ze stavajicich

            bool canRoomBeOnWalls = false;
            List<Vector3Int> wallTiles = null;

            if (surroundWalls != null)
            {
                wallTiles = TilemapUtils.GetRectangleBorderTilePositions(roomTiles);
                roomTiles = roomTiles.Except(wallTiles).ToArray();
                canRoomBeOnWalls = true;
            }

            var gi = Gamesystem.Instance.GridInformation;
            foreach (Vector3Int tile in roomTiles)
            {
                if (!canRoomBeOnWalls && TilemapUtils.IsWallOnTile(gi, tile))
                {
                    if (sendMessage)
                    {
                        Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("Cannot place room on walls", false);
                    }

                    return false;
                }

                if (!Utils.IsAreaWalkable(Gamesystem.Instance.StructuresTilemap.CellToWorld(tile)))
                {
                    if (sendMessage)
                    {
                        Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("Cannot place room here.", false);
                    }
                    return false;
                }
            }

            if (wallTiles != null)
            {
                Dictionary<GameResource, ItemCost> costs = new Dictionary<GameResource, ItemCost>();
                List<Vector3Int> toBuildOn = new List<Vector3Int>();
                var tilemap = Gamesystem.Instance.StructuresTilemap;

                foreach (Vector3Int tile in wallTiles)
                {
                    var worldPos = TilemapUtils.TileCenter(tile, Gamesystem.Instance.StructuresTilemap);

                    if (CanBuildOn(surroundWalls, worldPos) && CanBuildAtPosition(buildMenuItem, worldPos, false) && !TilemapUtils.IsWallOrDoorOnTile(Gamesystem.Instance.GridInformation, tile))
                    {
                        foreach (ItemCost cost in surroundWalls.priceItems)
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
                    //if (roomBuildWizard == null)
                    {
                        foreach (var kp in costs)
                        {
                            Buy(kp.Value.ammount, kp.Value.resource);
                        }
                    }

                    GameObject surroundPrefab = null;
                    if (surroundWalls.entity is TiledBuildEntity tile)
                    {
                        surroundPrefab = tile.prefab;
                    }
                    else
                    {
                        throw new NotImplementedException("only tiledbuildentity implemented for surrounded with");
                    }

                    GameObject lastGo = null;
                    foreach (Vector3Int vector3Int in toBuildOn)
                    {
                        lastGo = SpawnObject(TilemapUtils.TileCenter(vector3Int, tilemap), surroundPrefab, placeholder?.transform.rotation ?? Quaternion.identity, null, surroundWalls);
                    }

                    if (!lastGo?.GetEntity()?.PlayOnPlacedByPlayerSound() ?? false)
                    {
                        MasterAudio.PlaySoundAndForget(Gamesystem.References.buildSoundEffect);
                    }
                }
                else
                {
                    Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("Not enough resources", false);

                    MasterAudio.PlaySoundAndForget(Gamesystem.References.cannotBuildHereSoundEffect);
                    return false;
                }
            }

            var borderTiles = TilemapUtils.GetRectangleNextToBorderTilePositions(roomTiles);

            var possibleExistingRooms = roomTiles.Union(borderTiles).Select(t => RoomUtils.GetRoomAtTile(t)).Where(r => r != null).Distinct().ToList();

            // mistnosti ktere se spoji do novhn
            var existingRoomsExtendingNewRoom = possibleExistingRooms.Where(r => r.GetRoomType() == roomType);

            // TODO find better position

            if (!existingRoomsExtendingNewRoom.Any())
            {
                var room = CreateNewRoom(roomType, roomTiles);

                if (roomBuildWizard != null && room != null)
                {
                    roomBuildWizard.SetRoom(room.GetRoom());

                    foreach (Vector3Int tile in roomTiles)
                    {
                        roomBuildWizard.AddRoomTile(tile);
                    }
                }
            }
            else
            {
                MergeRoomsOfSameType(existingRoomsExtendingNewRoom.ToList(), roomTiles.ToList());

                if (roomBuildWizard != null)
                {
                    foreach (Vector3Int tile in roomTiles)
                    {
                        roomBuildWizard.AddRoomTile(tile);
                    }
                }
            }

            return true;
        }

        public void ClaimRoomTiles(Room room, Vector3Int[] tiles)
        {
            foreach (Vector3Int tile in tiles)
            {
                Gamesystem.Instance.GridInformation.SetPositionProperty(tile, "Room", (Object) room);
                Gamesystem.Instance.CustomFloorsTilemap.SetTile(tile, room.GetDefaultRoomFloorTile());
            }

            Gamesystem.Instance.GameobjectHolder.rooms.Add(room);
        }

        public void AssignRoomEntityId(Room room, long? entityId)
        {
            if (entityId.HasValue)
            {
                room.SetEntityId(entityId.Value);
            }
            else
            {
                room.SetEntityId(Gamesystem.GetNextEntityId());
            }
        }

        //TODO move to room utils
        public void MergeRoomsOfSameType(List<Room> room, List<Vector3Int> newTiles)
        {
            var toKeepRoom = room.First();

            foreach (Room toRemote in room.Skip(1))
            {
                toRemote.UnregisterRoom();
                toKeepRoom.Extend(toRemote.tiles);
            }

            if (newTiles != null)
            {
                toKeepRoom.Extend(newTiles);
            }

            toKeepRoom.RegisterRoom();

            toKeepRoom.UpdateRoomCenter();
        }

        public void CloseActiveMenu(bool stopBuildingCompletely)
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
                UpdateCursor();
                UpdateOverlay();
                UpdateTimePause();

                DeletePlaceholder();

                UnmarkAll();
            }

            RefreshSpawnWaypointVisibility();
        }

        public void RefreshSpawnWaypointVisibility()
        {
            bool hide = true;
            Vector3? pos = null;

            var singleSelectedEntity = Gamesystem.Instance.GameobjectSelector.GetSingleSelectedEntity();
            if (singleSelectedEntity != null && singleSelectedEntity.HasSpawnWaypoint())
            {
                hide = false;
                pos = singleSelectedEntity.GetSpawnWaypoint();
            }
            else if (openedMenuCategory != null && (openedMenuCategory.setsWorkerWaypointOnRightClick || openedMenuCategory.setsWarriorWaypointOnRightClick))
            {
                hide = false;
                
                if (openedMenuCategory.setsWorkerWaypointOnRightClick)
                {
                    pos = Waypoints.workerWaypoint;
                }
                else if (openedMenuCategory.setsWarriorWaypointOnRightClick)
                {
                    pos = Waypoints.warriorWaypoint;
                }
            }

            ToggleSpawnWaypointVisibility(hide, pos);
        }

        public void ToggleSpawnWaypointVisibility(bool hide, Vector3? pos)
        {
            if (hide)
            {
                if (spawnWaypoint != null)
                {
                    Destroy(spawnWaypoint);
                    spawnWaypoint = null;
                }
            }
            else
            {
                if (pos.HasValue)
                {
                    if (spawnWaypoint == null)
                    {
                        spawnWaypoint = Instantiate(Gamesystem.Instance.references.waypointIndicator, pos.Value, Quaternion.identity);
                    }
                    else
                    {
                        spawnWaypoint.transform.position = pos.Value;
                    }
                }
            }
        }

        public void DeletePlaceholder()
        {
            if (placeholder != null)
            {
                Destroy(placeholder);
                this.placeholder = null;
            }
        }

        public void CallDestroyView()
        {
            Debug.Log("CallDestroyView() was called from MapEditor.cs");
            Gamesystem.Instance.damageView.DamageViewAction();
        }

        public void OpenMenu(string menuLabel)
        {
            var menu = buildMenus.First(m => m.label == menuLabel);

            if (openedMenuCategory != null)
            {
                if (menu == openedMenuCategory)
                {
                    MasterAudio.PlaySoundAndForget(Gamesystem.References.closeTabSoundEffect);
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

            MasterAudio.PlaySoundAndForget(Gamesystem.References.openTabSoundEffect);

            openedMenuCategory = menu;

            RefreshSpawnWaypointVisibility();

            CheckWhatCanBuy();

            UpdateRoomRequirements();

            if (roomBuildWizard != null)
            {
                HighlightRequiredItems();
            }
        }

        private void UpdateRoomRequirements()
        {
            foreach (var data in openedMenuCategory.items)
            {
                if (!data.priceItems.Any() && data.entity is RoomDefineEntity room)
                {
                    var requiredStructures = RoomUtils.GetMinimumRequiredStructuresForRoom(room.roomType);

                    Dictionary<GameResource, ItemCost> costs = new Dictionary<GameResource, ItemCost>();

                    foreach (var menu in buildMenus)
                    {
                        foreach (BuildMenuItem menuItem in menu.items)
                        {
                            if (requiredStructures.Contains(menuItem.id) && !IsFree(menuItem))
                            {
                                foreach (ItemCost itemCost in menuItem.priceItems)
                                {
                                    if (!costs.ContainsKey(itemCost.resource))
                                    {
                                        costs.Add(itemCost.resource, new ItemCost(itemCost.resource, itemCost.ammount));
                                    }
                                    else
                                    {
                                        costs[itemCost.resource].ammount += itemCost.ammount;
                                    }
                                }
                            }
                        }
                    }

                    if (costs.Any())
                    {
                        data.priceItems = costs.Values.ToArray();
                    }
                }
            }
        }

        private void BuildMenu(BuildMenuCategory menu)
        {
            var panel = GameObject.Instantiate(itemSelectorPanel, itemSelectorPanel.transform.parent);
            //panel.transform.SetSiblingIndex(itemSelectorPanel.transform.GetSiblingIndex() + 1);

            var panelTransform = panel.GetComponent<RectTransform>();
            panelTransform.SetSiblingIndex(itemSelectorPanel.transform.GetSiblingIndex() + 1);
            //panelTransform.SetAsFirstSibling();

            foreach (BuildMenuItem item in menu.items)
            {
                var itemGo = GameObject.Instantiate(itemTemplate, panelTransform);

                itemGo.SetActive(true);

                item.SetGameObject(itemGo);

                var text = itemGo.GetComponent<ButtonManagerBasic>();

                text.buttonText = $"{item.label}";

                var icon = item.icon;

                if (icon == null)
                {
                    icon = Gamesystem.Instance.visualSettings.GetPrefabIcon(item.id);
                }

                if (icon != null)
                {
                    itemGo.GetChildrenWithName("Icon").First().GetComponent<Image>().overrideSprite = icon;
                }

                if (item.material != null)
                {
                    var material = item.material;

                    itemGo.GetComponent<Image>().material = material;
                }

                var button = itemGo.GetComponent<Button>();
                button.onClick.AddListener(() =>
                {
                    MasterAudio.PlaySoundAndForget(Gamesystem.References.selectBuildItemSoundEffect);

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

                item.Init();
            }

            menu.buildPanel = panel;
            panel.SetActive(false);
        }

        private void OnBuildMenuItemSelected(BuildMenuItem menuItem, BuildMenuCategory category)
        {
            if (menuItem.builtWithoutPosition)
            {
                this.activeBuildingCategory = category;
                this.activeBuildingItem = menuItem;

                if (CanBuy(menuItem) && CanBuildAtPosition(activeBuildingItem, Utils.GetMousePosition(), false, true))
                {
                    bool canScheduleBuild = false;
                    if (activeBuildingItem.spawnAtWarriorPortal &&
                        GameobjectHolder.Instance.structures.ContainsKey(typeof(WarriorPortal)))
                    {
                        if (GetLimitBuildsQueueCount(ScheduledBuildType.Warrior) > GetScheduledBuildsCount())
                        {
                            canScheduleBuild = true;
                        }
                    }
                    else if (activeBuildingItem.spawnAtWorkerPortal && GameobjectHolder.Instance.structures.ContainsKey(typeof(BaseCenter)))
                    {
                        if (GetLimitBuildsQueueCount(ScheduledBuildType.Worker) > GetScheduledBuildsCount())
                        {
                            canScheduleBuild = true;
                        }
                    }

                    if (canScheduleBuild)
                    {
                        Buy(menuItem);

                        AddScheduledBuild(new ScheduledBuild()
                        {
                            owner = this,
                            menuItem = menuItem,
                            buildType = activeBuildingItem.spawnAtWarriorPortal ? ScheduledBuildType.Warrior : ScheduledBuildType.Worker
                        });
                    }
                    else
                    {
                        Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("Not enough build capacity", false);

                        MasterAudio.PlaySoundAndForget(Gamesystem.References.cannotBuildHereSoundEffect);
                    }
                }

                this.activeBuildingCategory = null;
                this.activeBuildingItem = null;

                UpdateCursor();
                UpdateOverlay();
                UpdateTimePause();
            }
            else
            {
                CloseActiveMenu(false);

                Gamesystem.Instance.GameobjectSelector.ClearSelected();

                this.activeBuildingCategory = category;
                this.activeBuildingItem = menuItem;
                this.isChangingTrigger = false;

                DeletePlaceholders();
                DeletePlaceholder();

                UpdateCursor();
                UpdateOverlay();
                UpdateTimePause();

                this.buildTooltip.SetActive(false);

                this.placeholderRotation = Quaternion.identity;
            }

            RefreshSpawnWaypointVisibility();
        }

        public bool Spawn(ScheduledBuildType buildType, BuildMenuItem menuItem)
        {
            if (buildType == ScheduledBuildType.Upgrade)
            {
                var upgradeEntity = menuItem.entity as UpgradeBuildEntity;

                if (upgradeEntity.upgrade.canBuyOnlyOneGlobally)
                {
                    if (!Gamestatus.Instance.CanAddGlobalUpgrade(upgradeEntity.upgrade))
                    {
                        return false;
                    }
                    
                    Gamestatus.Instance.AddGlobalUpgrade(upgradeEntity.upgrade);
                    
                    Gamestatus.Instance.ApplyUpgradeId(menuItem.purchasable);
                    
                    upgradeEntity.upgrade.Apply(null);
                    Gamesystem.Instance.GameobjectSelector.RedrawSelection();
                    return true;
                }
                
                Gamesystem.Instance.GameobjectSelector.RedrawSelection();
                return false;
            }
            else if (buildType == ScheduledBuildType.Unlock)
            {
                var upgradeEntity = menuItem.entity as UnlockBuildEntity;

                foreach (var unlock in upgradeEntity.unlocked)
                {
                    if (Gamestatus.Instance.IsLocked(unlock))
                    {
                        Gamestatus.Instance.Unlock(unlock);
                    }
                }
                
                Gamesystem.Instance.GameobjectSelector.RedrawSelection();
                Gamestatus.Instance.ApplyUpgradeId(menuItem.purchasable);

                return true;
                return false;
            }
            else
            {
                Structure spawner = null;
                Vector3? spawnAtPos = null;

                if (menuItem.spawnAtWarriorPortal)
                {
                    if (GameobjectHolder.Instance.structures.ContainsKey(typeof(WarriorPortal)))
                    {
                        var spawners = GameobjectHolder.Instance.structures[typeof(WarriorPortal)];

                        if (spawners.Any())
                        {
                            spawner = spawners.First();
                            spawnAtPos = spawner.GetPosition();
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
                else if (menuItem.spawnAtWorkerPortal)
                {
                    if (GameobjectHolder.Instance.structures.ContainsKey(typeof(BaseCenter)))
                    {
                        var spawners = GameobjectHolder.Instance.structures[typeof(BaseCenter)];

                        if (spawners.Any())
                        {
                            spawner = spawners.First();
                            spawnAtPos = spawner.GetPosition();
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
                else
                {
                    return false;
                }

                if (spawnAtPos.HasValue && spawner != null)
                {
                    var spawnEntity = menuItem.entity as SpawnBuildEntity;

                    var go = Gamesystem.Instance.MapEditor.SpawnObject(spawnAtPos.Value, spawnEntity.prefab, Quaternion.identity, spawnEntity.OnSpawned, menuItem);

                    var character = go.GetCharacter();

                    Vector3? position = null;

                    switch (buildType)
                    {
                        case ScheduledBuildType.Warrior:
                        {
                            position = Waypoints.warriorWaypoint;
                            break;
                        }
                        case ScheduledBuildType.Worker:
                        {
                            position = Waypoints.workerWaypoint;
                            break;
                        }
                    }

                    if (position == null)
                    {
                        position = Utils.GenerateRandomPositionAround(spawner.GetPosition(), 2f, 1f);
                    }

                    character.SetMoveTarget(() => position.Value);
                }

                return true;
            }
            return false;
        }

        private IEnumerator CanBuildCheckCoroutine()
        {
            var waiter = new WaitForSecondsRealtime(.5f);
            while (true)
            {
                if (openedMenuCategory != null)
                {
                    CheckWhatCanBuy();

                    if (roomBuildWizard != null)
                    {
                        HighlightRequiredItems();
                    }
                }
                    
                yield return waiter;
            }
        }

        private void HighlightRequiredItems()
        {
            foreach (var menuItem in openedMenuCategory.items)
            {
                if (roomBuildWizard.buildingRoom != null && roomBuildWizard.buildingRoom.GetAllowedStructures().Contains(menuItem.id))
                {
                    menuItem.SetHighlighted(true);
                }
                else
                {
                    menuItem.SetHighlighted(false);
                }
            }
        }

        private void CheckWhatCanBuy()
        {
            foreach (var menuItem in openedMenuCategory.items)
            {
                CheckCanBuy(menuItem);
            }
        }

        public void ResetBuildVisual(BuildMenuItem menuItem)
        {
            menuItem.SetBuildLocked(false);
            menuItem.SetBuildDisabled(false);
        }

        public void CheckCanBuy(BuildMenuItem menuItem)
        {
            bool disableBuild = false;
            bool buildLocked = false;
            var roomReq = menuItem.requiredRooms?.Any() ?? false;
            if (roomReq)
            {
                bool anyRoomExists = false;
                foreach (RoomType room in menuItem.requiredRooms)
                {
                    if (GameobjectHolder.Instance.rooms.Any(r => r.GetRoomType() == room))
                    {
                        anyRoomExists = true;
                        break;
                        
                    }
                }

                if (!anyRoomExists)
                {
                    disableBuild = true;
                }
            }

            if (!CanBuy(menuItem) && !noCostMode)
            {
                disableBuild = true;
            }

            if (Gamestatus.Instance.IsLocked(menuItem.id))
            {
                disableBuild = true;
                buildLocked = true;
            }

            if (menuItem.entity != null && menuItem.entity.canBuildFunc != null && !menuItem.entity.canBuildFunc(null))
            {
                disableBuild = true;
            }

            if (roomBuildWizard != null && roomBuildWizard.buildingRoom != null)
            {
                if (menuItem.entity is RoomDefineEntity roomItem && roomItem.roomType != roomBuildWizard.buildingRoom.GetRoomType())
                {
                    disableBuild = true;
                }

                if (menuItem.entity is TiledBuildEntity tiledItem && tiledItem.prefab != null && tiledItem.prefab.GetEntity() != null && !tiledItem.prefab.GetEntity().builtByWorker)
                {
                    disableBuild = true;
                }

                if (menuItem.entity is SpawnBuildEntity spawnItem && spawnItem.prefab != null && spawnItem.prefab.GetEntity() != null && !spawnItem.prefab.GetEntity().builtByWorker)
                {
                    disableBuild = true;
                }
            }

            if (menuItem.limitUnits > 0)
            {
                if (menuItem.entity is RoomDefineEntity)
                {
                    /*var existing = GameobjectHolder.Instance.rooms.Count(r => r.GetRoomType() == room.roomType);

                    if (existing >= menuItem.limitUnits)
                    {
                        disableBuild = true;
                    }*/
                }
                else if (menuItem.entity is SpawnBuildEntity spawnEntity)
                {
                    if (spawnEntity.prefab.GetEntity() is Soldier soldier)
                    {
                        var existing = GameobjectHolder.Instance.soldiers.Count(s => s.isAlive && s.prefabId == menuItem.id);

                        if (existing >= menuItem.limitUnits)
                        {
                            disableBuild = true;
                        }
                    }
                }
                else
                {
                    throw new NotImplementedException("limit not supporting for this build type atm");
                }
            }

            menuItem.SetBuildDisabled(disableBuild);
            
            menuItem.SetBuildLocked(buildLocked);    
        }

        private bool CheckIsBuildableArea(Vector3 pos)
        {
            if (Gamesystem.Instance.MapEditor.automaticContinousConstruction)
            {
                return Gamesystem.Instance.TileNotifier.CanBuildOn(Gamesystem.Instance.StructuresTilemap.WorldToCell(pos));
            }

            return true;
        }

        public bool CanBuildAtPosition(BuildMenuItem activeBuildingItem, Vector3 pos, bool isDeleting,
            bool sendMsg = false, bool forPlaceholder = false, ICanQueueBuild builder = null)
        {
            return CanBuildAtPositionDetailed(activeBuildingItem, pos, isDeleting, sendMsg, forPlaceholder, builder) == CanBuildAtPositionResult.Yes;
        }

        enum CanBuildAtPositionResult
        {
            Yes,
            No,
            AlreadyExistsThere,
            Poplimit,
            MonstersNearby
        }

        public bool IsUpgradingExistingEntity(BuildMenuItem activeBuildingItem, out Entity upgradingEntity,
            Vector3Int tilePosition)
        {
            bool isUpgradingExistingEntity = false;

            upgradingEntity = null;

            if (activeBuildingItem != null && activeBuildingItem.upgrades != null && activeBuildingItem.upgrades.Any())
            {
                List<Vector3Int> toCheck = new List<Vector3Int>();

                toCheck.Add(tilePosition);

                if (toCheck.Count != 1)
                {
                    Debug.LogError("Cannot use BuildMenuItem with entity thats bigger than one tile.");
                }
                else
                {
                    foreach (var tilePos in toCheck)
                    {
                        var structure = TilemapUtils.GetStructureGameobjectAtTile(Gamesystem.Instance.GridInformation, tilePos);
                        if (structure != null && structure.GetStructure() is Structure structureEntity && structureEntity.isAlive)
                        {
                            if (activeBuildingItem.upgrades.Contains(structureEntity.prefabId))
                            {
                                isUpgradingExistingEntity = true;
                                upgradingEntity = structureEntity;
                                break;
                            }
                        }
                    }
                }
            }

            return isUpgradingExistingEntity;
        }

        private int GetInProgressBuildsPopulationLimitSum(ICanQueueBuild builder)
        {
            int retValue = 0;
            var scheduled = builder.GetScheduledBuilds();
            if (scheduled != null)
            {
                foreach (ScheduledBuild scheduledBuild in scheduled)
                {
                    if (scheduledBuild.menuItem?.entity is SpawnBuildEntity spawnBuildEntity && spawnBuildEntity.prefab.GetEntity() is Player)
                    {
                        retValue++;
                    }
                }
            }
            
            /*var inProgress = builder.GetInProgressBuilds();
            if (inProgress != null)
            {
                foreach (ScheduledBuild scheduledBuild in inProgress)
                {
                    if (scheduledBuild.menuItem?.entity is SpawnBuildEntity spawnBuildEntity && spawnBuildEntity.prefab.GetEntity() is Player)
                    {
                        retValue++;
                    }
                }
            }*/

            return retValue;
        }

        private CanBuildAtPositionResult CanBuildAtPositionDetailed(BuildMenuItem activeBuildingItem, Vector3 pos, bool isDeleting, bool sendMsg=false, bool forPlaceholder=false, ICanQueueBuild builder = null)
        {
            if (activeBuildingItem != null && activeBuildingItem.ignoreBuildChecks) return CanBuildAtPositionResult.Yes;

            /*if (Gamesystem.Instance.FogOfWar.GetFogValue(pos) == 255) // TODO nechat takto? 
            {
                if (activeBuildingItem == null || activeBuildingItem.requiredStructures == null)
                {
                    return false;
                }
            }*/

            if (activeBuildingItem != null && !isDeleting)
            {
                if (activeBuildingItem.consumesPopulationLimit)
                {
                    int queuedCapacity = builder == null ? 0 : GetInProgressBuildsPopulationLimitSum(builder);
                    if (Gamestatus.Instance.GetFreePopulationLimit(queuedCapacity) <= 0)
                    {
                        if (sendMsg) Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("No population limit.", false);
                        return CanBuildAtPositionResult.Poplimit;
                    }
                }

                Entity buildingPrefabEntity = null;

                if (activeBuildingItem.entity != null)
                {
                    if (activeBuildingItem.entity is SpawnBuildEntity spawnEntity)
                    {
                        buildingPrefabEntity = spawnEntity.prefab.GetEntityIncludeParent();
                    }
                    else if (activeBuildingItem.entity is TiledBuildEntity tiledEntity)
                    {
                        buildingPrefabEntity = tiledEntity.prefab.GetEntityIncludeParent();
                    }
                }
                
                if (buildingPrefabEntity != null)
                {
                    if (buildingPrefabEntity.buildCapacityTokens > 0)
                    {
                        if (Gamestatus.Instance.GetFreeBuildCapacityTokens() < buildingPrefabEntity.buildCapacityTokens)
                        {
                            if (sendMsg) Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("No building capacity.", false);
                            return CanBuildAtPositionResult.Poplimit;
                        }
                    }
                }

                if (activeBuildingItem.spawnAtWarriorPortal)
                {
                    if (GameobjectHolder.Instance.structures.ContainsKey(typeof(WarriorPortal)))
                    {
                        var spawners = GameobjectHolder.Instance.structures[typeof(WarriorPortal)];

                        if (!spawners.Any())
                        {
                            if(sendMsg) Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("You have no Warrior Portal.", false);
                            return CanBuildAtPositionResult.No;
                        }
                    }
                    else
                    {
                        if (sendMsg) Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("You have no Warrior Portal.", false);
                        return CanBuildAtPositionResult.No;
                    }
                }

                if (activeBuildingItem.spawnAtWorkerPortal)
                {
                    if (GameobjectHolder.Instance.structures.ContainsKey(typeof(BaseCenter)))
                    {
                        var spawners = GameobjectHolder.Instance.structures[typeof(BaseCenter)];

                        if (!spawners.Any())
                        {
                            if (sendMsg) Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("You have no Worker Portal.", false);
                            return CanBuildAtPositionResult.No;
                        }
                    }
                    else
                    {
                        if (sendMsg) Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("You have no Worker Portal.", false);
                        return CanBuildAtPositionResult.No;
                    }
                }

                if (activeBuildingItem.requiredRooms.Count > 0 && !activeBuildingItem.builtWithoutPosition)
                {
                    if (!CheckIsBuildableArea(pos))
                    {
                        return CanBuildAtPositionResult.No;
                    }
                    
                    if (!CheckIsBuildableTile(pos))
                    {
                        return CanBuildAtPositionResult.No;
                    }

                    var room = RoomUtils.GetRoomAtPosition(pos);

                    if (room == null || !activeBuildingItem.requiredRooms.Contains(room.GetRoomType()))
                    {
                        return CanBuildAtPositionResult.No;
                    }

                    if (activeBuildingItem.maxPerRoom > 0)
                    {
                        var structures = room.GetStructuresInRoom(true);
                        var constructionStructures = room.GetConstructionStructuresInRoom(true);

                        int existingCount = structures.Count(s => s.prefabId == activeBuildingItem.id);
                        existingCount += constructionStructures.Count(s => s.prefabId == activeBuildingItem.id);

                        if (existingCount >= activeBuildingItem.maxPerRoom)
                        {
                            return CanBuildAtPositionResult.No;
                        }
                    }
                }

                var isUpgradingExistingEntity = IsUpgradingExistingEntity(activeBuildingItem, out _, Gamesystem.Tilemap.WorldToCell(pos));

                if (activeBuildingItem.buildOnGround && !activeBuildingItem.builtWithoutPosition && !isUpgradingExistingEntity) // check if there is no structure
                {
                    if (!CheckIsBuildableArea(pos))
                    {
                        return CanBuildAtPositionResult.No;
                    }
                    
                    if (!CheckIsBuildableTile(pos))
                    {
                        return CanBuildAtPositionResult.No;
                    }

                    if (!Utils.IsAreaWalkable(pos))
                    {
                        return CanBuildAtPositionResult.No;
                    }

                    Collider2D collider = null;
                    if (placeholder != null)
                    {
                        collider = placeholder.GetComponentInChildren<Collider2D>();
                    }

                    List<Vector3Int> toCheck = new List<Vector3Int>()
                        {Gamesystem.Instance.StructuresTilemap.WorldToCell(pos)};

                    if (collider != null)
                    {
                        toCheck.AddRange(TilemapUtils.GetTilePositionsFromBounds(collider.bounds, Gamesystem.Instance.StructuresTilemap));
                    }

                    foreach (var tilePos in toCheck)
                    {
                        var structure = TilemapUtils.GetStructureGameobjectAtTile(Gamesystem.Instance.GridInformation, tilePos);
                        if (structure != null && structure.GetStructure() is Structure structureEntity && !structureEntity.AllowTriggerOnTiles() && !structureEntity.ActsAsGroundWhenBuilding())
                        {
                            return CanBuildAtPositionResult.AlreadyExistsThere;
                        }

                        var constructionEntity = TilemapUtils.GetConstructionEntityAtTile(Gamesystem.Instance.GridInformation, tilePos);
                        if (constructionEntity != null && constructionEntity.prefab.GetStructure() is Structure constructionStructureEntity && !constructionStructureEntity.AllowTriggerOnTiles())
                        {
                            return CanBuildAtPositionResult.AlreadyExistsThere;
                        }
                    }
                }

                if (activeBuildingItem.buildOnWallSide && !activeBuildingItem.builtWithoutPosition)
                {
                    if (!CheckIsBuildableArea(pos))
                    {
                        return CanBuildAtPositionResult.No;
                    }
                    
                    if (!CheckIsBuildableTile(pos))
                    {
                        return CanBuildAtPositionResult.No;
                    }

                    var tilemap = Gamesystem.Instance.StructuresTilemap;

                    var tilePos = tilemap.WorldToCell(pos);

                    var structure = TilemapUtils.GetStructureGameobjectAtTile(Gamesystem.Instance.GridInformation, tilePos);
                    if (structure != null && structure.GetStructure() is Structure structureEntity && !structureEntity.AllowTriggerOnTiles())
                    {
                        return CanBuildAtPositionResult.No;
                    }

                    if (!Utils.IsAreaWalkable(pos))
                    {
                        return CanBuildAtPositionResult.No;
                    }

                    var constructionEntity = TilemapUtils.GetConstructionEntityAtTile(Gamesystem.Instance.GridInformation, tilePos);
                    if (constructionEntity != null && constructionEntity.prefab.GetStructure() is Structure constructionStructureEntity && !constructionStructureEntity.AllowTriggerOnTiles())
                    {
                        return CanBuildAtPositionResult.No;
                    }

                    var neighbourStructureTiles = TilemapUtils.GetSurroundingTiles(tilePos, tilemap);

                    if (neighbourStructureTiles.All(t => t == null))
                    {
                        return CanBuildAtPositionResult.No;
                    }
                }

                if (activeBuildingItem.requiredStructures.Count > 0 && !activeBuildingItem.builtWithoutPosition)
                {
                    if (!CheckIsBuildableArea(pos))
                    {
                        return CanBuildAtPositionResult.No;
                    }
                    
                    if (!CheckIsBuildableTile(pos))
                    {
                        return CanBuildAtPositionResult.No;
                    }

                    Collider2D collider = null;
                    if (placeholder != null)
                    {
                        collider = placeholder.GetComponentInChildren<Collider2D>();
                    }

                    List<Vector3Int> toCheck = new List<Vector3Int>()
                        {Gamesystem.Instance.StructuresTilemap.WorldToCell(pos)};

                    if (collider != null)
                    {
                        toCheck.AddRange(TilemapUtils.GetTilePositionsFromBounds(collider.bounds, Gamesystem.Instance.StructuresTilemap));
                    }

                    if (forPlaceholder && activeBuildingItem.placeWallBelowItem != null)
                    {
                        var belowCheck = CanBuildAtPositionDetailed(activeBuildingItem.placeWallBelowItem, pos, isDeleting);
                        if (belowCheck == CanBuildAtPositionResult.Yes)
                        {
                            // nothing?
                        }
                        else if (belowCheck != CanBuildAtPositionResult.AlreadyExistsThere)
                        {
                            return CanBuildAtPositionResult.No;
                        }
                    }
                    else
                    //if (activeBuildingItem.placeWallBelowItem == null)
                    {
                        foreach (var tilePos in toCheck)
                        {
                            var structure = TilemapUtils.GetStructureAtTile(Gamesystem.Instance.GridInformation, tilePos);

                            if (structure != null)
                            {
                                var childObjects = structure.GetChildObjects();
                                if (childObjects != null && childObjects.OfType<Trap>().Any())
                                {
                                    return CanBuildAtPositionResult.No;
                                }
                            }

                            if (structure == null || !activeBuildingItem.requiredStructures.Contains(structure.GetType()))
                            {
                                var constructionEntity = TilemapUtils.GetConstructionEntityAtTile(Gamesystem.Instance.GridInformation, tilePos);
                                if (constructionEntity == null || !activeBuildingItem.requiredStructures.Contains(constructionEntity.prefab.GetEntity().GetType()))
                                {
                                    return CanBuildAtPositionResult.No;
                                }
                            }
                        }
                    }
                }
            }

            if (!activeBuildingItem.ignoreNearbyMonstersChecks)
            {
                var count = Utils.GetObjectsAtPosition(pos, canBuildCheckBuffer, buildNoZombiesAreaRadius, 1 << Utils.ENEMIES_LAYER);

                bool monstersNearby = false;
                for (int i = 0; i < count; i++)
                {
                    var coll = canBuildCheckBuffer[i];
                
                    var entity = coll.GetEntity();
                    if (entity is Zombie zombie && zombie.isAlive && Utils.CanSee(zombie.GetPosition(), pos))
                    {
                        if(sendMsg) Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("Enemies are nearby.", false);

                        //if (Time.time > nextVisualiseHoverMonstersNearbyTime)
                        {
                            //nextVisualiseHoverMonstersNearbyTime = Time.time + nextVisualiseHoverMonstersNearbyTime;
                            ShapesDrawer.Draw(() => Shapes.Draw.LineDashed(pos, zombie.GetPosition(), new Color(1, 0, 0, 0.2f), new Color(1, 0, 0, 0.75f)), 0.1f, zombie.gameObject, false, nearbyMonstersLineVisualise + i);
                        }

                        monstersNearby = true;
                    }
                }
                
                if(monstersNearby) return CanBuildAtPositionResult.MonstersNearby;

            }

            return CanBuildAtPositionResult.Yes;
        }

        private string nearbyMonstersLineVisualise = "nearbymonsterslinevisualise";
        
        Collider2D[] canBuildCheckBuffer = new Collider2D[4096];

        public bool CanBuy(int price, GameResource resource)
        {
            if (noCostMode) return true;

            return Gamesystem.Instance.Status.HasResource(price, resource);
        }

        public bool IsFree(BuildMenuItem item)
        {
            if (item.freeUnits > 0)
            {
                if (item.id == PrefabIds.StorageBox || item.id == PrefabIds.CorpseStorageBox || item.id == PrefabIds.LargeCorpseStorageBox || item.id == PrefabIds.LargeStorageBox || item.id == PrefabIds.ResourceCollectorBasic || item.id == PrefabIds.ResourceCollectorAdvanced)
                {
                    int count = GameobjectHolder.Instance.storages.Count(s => s.prefabId == item.id);

                    count += GameobjectHolder.Instance.constructionEntities.Count(ce => ce.prefab.GetEntity().prefabId == item.id);

                    return count < item.freeUnits;
                }
                if (item.entity is SpawnBuildEntity sEntity && sEntity.prefab.GetEntity() is Trap trap)
                {
                    int count = 0;

                    if (trap is BlowupManTrap) // TODO workaround for shitty registering code // TODO change genericObjects key to prefabID
                    {
                        if (GameobjectHolder.Instance.genericObjects.ContainsKey(typeof(BlowupManTrap))) count = GameobjectHolder.Instance.genericObjects[typeof(BlowupManTrap)].Count(s => s.prefabId == item.id);
                    }
                    else if (trap is DecoyTrap)
                    {
                        if(GameobjectHolder.Instance.genericObjects.ContainsKey(typeof(DecoyTrap))) count = GameobjectHolder.Instance.genericObjects[typeof(DecoyTrap)].Count(s => s.prefabId == item.id);
                    }
                    else
                    {
                        count = GameobjectHolder.Instance.traps.Count(s => s.prefabId == item.id);
                    }

                    count += GameobjectHolder.Instance.constructionEntities.Count(ce => ce.prefab.GetEntity().prefabId == item.id);

                    return count < item.freeUnits;
                }
                else
                {
                    throw new NotSupportedException("free units only implemented for storage");
                }
            }

            return false;
        }

        public bool CanBuy(BuildMenuItem item)
        {
            if (noCostMode) return true;

            if (IsFree(item)) return true;

            foreach (ItemCost cost in item.priceItems)
            {
                if (!Gamesystem.Instance.Status.HasResource(cost.ammount, cost.resource))
                {
                    return false;
                }
            }

            return true;
        }

        public void Buy(BuildMenuItem item)
        {
            if (noCostMode) return;

            if (IsFree(item)) return;

            foreach (ItemCost cost in item.priceItems)
            {
                Gamesystem.Instance.Status.Pay(cost.ammount, false, cost.resource);
            }
        }

        public void Buy(int price, GameResource resource)
        {
            if (noCostMode) return;

            Gamesystem.Instance.Status.Pay(price, false, resource);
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
            
            var nameData = ContentDatabase.GetText(data.id);

            foreach (Transform child in buildCostPanel.transform)
            {
                if(child.gameObject != this.buildRowTemplate) GameObject.Destroy(child.gameObject);
            }

            foreach (Transform child in dailyCostPanel.transform)
            {
                if(child.gameObject != this.buildRowTemplate) GameObject.Destroy(child.gameObject);
            }

            buildTooltip.GetChildByNameRecursively("ItemTitle").GetComponent<TextMeshProUGUI>().text = $"{data.label}";

            var description = data.description;
            if (nameData != null && nameData.prefabId != PrefabIds.Unknown)
            {
                description = nameData.shortDescription;
            }

            buildTooltip.GetChildByNameRecursively("ItemBriefDescription").GetComponent<TextMeshProUGUI>().text = $"{(data.descriptionFunc != null ? data.descriptionFunc() : (description ?? ""))}";

            List<string> additionalDescription = null;
            if (data.additionalDescriptionFunc != null)
            {
                additionalDescription = data.additionalDescriptionFunc();
            }
            else if (data.additionalDescription.Count > 0)
            {
                additionalDescription = data.additionalDescription.ToList();
            }

            if (additionalDescription != null)
            {
                buildTooltip.GetChildByNameRecursively("ItemAdditionalDescription").SetActive(true);
                buildTooltip.GetChildByNameRecursively("ItemAdditionalDescription").GetComponent<TextMeshProUGUI>().text = string.Join($"\n", additionalDescription);
            }
            else
            {
                buildTooltip.GetChildByNameRecursively("ItemAdditionalDescription").SetActive(false);
            }

            if (data.priceItems.Any())
            {
                buildTooltip.GetChildByNameRecursively("ItemCostLabel").SetActive(true);
                buildTooltip.GetChildByNameRecursively("ItemCostLabel").SetActive(true);

                if (data.entity is RoomDefineEntity)
                {
                    buildTooltip.GetChildByNameRecursively("ItemCostLabel").GetComponent<TextMeshProUGUI>().text = "Minimum Build costs:";
                }
                else
                {
                    buildTooltip.GetChildByNameRecursively("ItemCostLabel").GetComponent<TextMeshProUGUI>().text = "Build costs:";
                }

                foreach (ItemCost cost in data.priceItems)
                {
                    var costRow = Instantiate(buildRowTemplate, buildCostPanel.transform);

                    var iconGo = costRow.GetChildrenWithName("Icon").First();
                    var ammountGo = costRow.GetChildrenWithName("Ammount").First();

                    var sprite = cost.resource.GetResourceIcon();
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

                    var sprite = cost.resource.GetResourceIcon();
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

        public void OpenResourcesTab()
        {
            if (!resourcesOpened)
            {
                TransparentResourcesTab(false);
                this.resourcesPanel.SetActive(true);

                resourcesOpened = true;

                MasterAudio.PlaySoundAndForget(Gamesystem.References.openTabSoundEffect);
            }
            else
            {
                this.resourcesPanel.SetActive(false);

                resourcesOpened = false;

                MasterAudio.PlaySoundAndForget(Gamesystem.References.closeTabSoundEffect);
            }
        }

        public void OpenZombieStorageTab()
        {
            if (!zombieStorageOpened)
            {
                TransparentZombieStorageTab(false);
                this.zombieStoragePanel.SetActive(true);

                zombieStorageOpened = true;

                MasterAudio.PlaySoundAndForget(Gamesystem.References.openTabSoundEffect);
            }
            else
            {
                this.zombieStoragePanel.SetActive(false);

                zombieStorageOpened = false;

                MasterAudio.PlaySoundAndForget(Gamesystem.References.closeTabSoundEffect);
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

        public GameObject attacksPanelWindow;
        public GameObject attacksPanelWindowItem;
        public GameObject attackWawesButton;
        
        public GameObject researchPanelWindow;
        public GameObject researchPanelWindowContent;

        public void PrepareAttacksWindow()
        {
            attacksPanelWindow.SetActive(false);

            attacksPanelWindowItem.SetActive(false);
            var attacks = Gamesystem.Instance.AttackSettings.continousAttacks;
            foreach (ContinousAttacksEnemyClass enemyClass in Enum.GetValues(typeof(ContinousAttacksEnemyClass)))
            {
                var newItem = Instantiate(attacksPanelWindowItem, attacksPanelWindowItem.transform.parent);
                newItem.SetActive(true);

                if (attacks.settings.Any(m => m.monsterClass == enemyClass))
                {
                    var countPerMinute = attacks.settings.First(m => m.monsterClass == enemyClass).countPerMinute;
                    newItem.GetComponentInChildren<Slider>().value = countPerMinute;
                    newItem.transform.Find("Amount").GetComponent<TextMeshProUGUI>().text = $"{countPerMinute} / min";
                }

                var sliderEvent = new Slider.SliderEvent();
                sliderEvent.RemoveAllListeners();
                sliderEvent.AddListener(val =>
                {
                    if (attacks.settings.Any(m => m.monsterClass == enemyClass) == false)
                    {
                        attacks.settings.Add(new ContinousAttackSettingsType()
                        {
                            monsterClass = enemyClass,
                            countPerMinute = 0
                        });
                    }

                    attacks.settings.First(m => m.monsterClass == enemyClass).countPerMinute = val;
                    attacks.settings.First(m => m.monsterClass == enemyClass).countPerMinuteFixed = true;
                    attacks.settings.First(m => m.monsterClass == enemyClass).Recalculate();
                    newItem.transform.Find("Amount").GetComponent<TextMeshProUGUI>().text = $"{val} / min";
                });

                newItem.GetComponentInChildren<Slider>().onValueChanged = sliderEvent;

                newItem.transform.Find("Title").GetComponent<TextMeshProUGUI>().text = enemyClass.ToString();

                var increaseEvent = new Button.ButtonClickedEvent();
                increaseEvent.AddListener(() =>
                {
                    if (attacks.settings.Any(m => m.monsterClass == enemyClass) == false)
                    {
                        attacks.settings.Add(new ContinousAttackSettingsType()
                        {
                            monsterClass = enemyClass,
                            countPerMinute = 0
                        });
                    }

                    var val = attacks.settings.First(m => m.monsterClass == enemyClass).countPerMinute + 1;

                    attacks.settings.First(m => m.monsterClass == enemyClass).countPerMinute = val;
                    attacks.settings.First(m => m.monsterClass == enemyClass).countPerMinuteFixed = true;
                    attacks.settings.First(m => m.monsterClass == enemyClass).Recalculate();
                    newItem.transform.Find("Amount").GetComponent<TextMeshProUGUI>().text = $"{val} / min";

                    newItem.GetComponentInChildren<Slider>().value = val;
                });
                var decreaseEvent = new Button.ButtonClickedEvent();
                decreaseEvent.AddListener(() =>
                {
                    if (attacks.settings.Any(m => m.monsterClass == enemyClass) == false)
                    {
                        attacks.settings.Add(new ContinousAttackSettingsType()
                        {
                            monsterClass = enemyClass,
                            countPerMinute = 0
                        });
                    }

                    var val = attacks.settings.First(m => m.monsterClass == enemyClass).countPerMinute - 1;

                    attacks.settings.First(m => m.monsterClass == enemyClass).countPerMinute = val;
                    attacks.settings.First(m => m.monsterClass == enemyClass).countPerMinuteFixed = true;
                    attacks.settings.First(m => m.monsterClass == enemyClass).Recalculate();
                    newItem.transform.Find("Amount").GetComponent<TextMeshProUGUI>().text = $"{val} / min";

                    newItem.GetComponentInChildren<Slider>().value = val;
                });

                newItem.transform.Find("IncreaseButton").GetComponent<Button>().onClick = increaseEvent;
                newItem.transform.Find("DecreaseButton").GetComponent<Button>().onClick = decreaseEvent;
            }

            attackWawesButton.SetActive(false);

            foreach (AttackWave wave in Gamesystem.Instance.AttackSettings.attackWaves.Where(w => w.isWaweTemplate))
            {
                var newItem = Object.Instantiate(attackWawesButton, attackWawesButton.transform.parent);

                newItem.SetActive(true);

                var ev = new Button.ButtonClickedEvent();
                ev.AddListener(() =>
                {
                    wave.Spawn();
                });
                newItem.GetComponentInChildren<Button>().onClick = ev;
                newItem.GetComponentInChildren<TextMeshProUGUI>().text = wave.waveName;
            }
        }

        public void InitializeResearchWindow()
        {
            researchPanelWindow.SetActive(false);

            foreach (Transform child in researchPanelWindowContent.transform)
            {
                if (child.name == "ResearchItem")
                {
                    var item = child.gameObject.GetComponent<ResearchItem>();
                    researchManager.items.Add(item);
                    item.Initialize();
                }
            }
            
            researchManager.UpdateAllVisuals();
        }

        [Command("attacks")]
        public void ToggleAttacksWindow()
        {
            attacksPanelWindow.SetActive(!attacksPanelWindow.activeInHierarchy);
        }
        
        public void ToggleResearchWindow()
        {
            if (researchPanelWindow.activeInHierarchy)
            {
                CloseResearchWindow();
            }
            else
            {
                OpenResearchWindow();
            }
        }

        public void OpenResearchWindow()
        {
            StopTime(true);
            
            researchPanelWindow.SetActive(true);
        }

        public void CloseResearchWindow()
        {
            ResumeTime();
            
            researchPanelWindow.SetActive(false);
        }

        [Command("unlockall")]
        public void UnlockAll()
        {
            foreach (PrefabIds ids in Enum.GetValues(typeof(PrefabIds)))
            {
                if (Gamestatus.Instance.IsLocked(ids))
                {
                    Gamestatus.Instance.Unlock(ids);
                }
            }
        }

        public void OpenCodex()
        {
            StopTime(true);
            
            codexWindow.SetActive(true);
        }

        public void CloseCodex()
        {
            ResumeTime();
            
            codexWindow.SetActive(false);
        }

        public void OpenPopupPage(PageDef page)
        {
            StopTime(true);

            var headerGo = popupPage.GetChildByNameRecursively("PopupPageHeadlineText").GetComponent<TextMeshProUGUI>();
            var child = popupPage.GetChildByNameRecursively("PopupPageContentPanel");
            
            page.Render(headerGo, child);
            
            popupPage.SetActive(true);
        }

        public void ClosePopupPage()
        {
            popupPage.SetActive(false);
            ResumeTime();
        }

        public void CloseAttacksWindow()
        {
            attacksPanelWindow.SetActive(false);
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

        [Command("fow")]
        public void FogOfWarButton()
        {
            Gamesystem.Instance.FogOfWar.SetFullyRevealed(!Gamesystem.Instance.FogOfWar.isFullyRevealed);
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

        public void AddScheduledBuild(ScheduledBuild build)
        {
            build.buildStart = Time.time;
            build.buildEnd = Time.time + build.menuItem.GetBuildDuration();

            scheduledBuilds.Add(build);

            UpdateInProgressBuilds();
        }

        public void OnSelectedByPlayer(bool selected)
        {
            
        }
        
        public bool BuildQueueDisplayNotifications()
        {
            return true;
        }

        public bool IsAlreadyScheduled(BuildMenuItem item)
        {
            return scheduledBuilds.Any(sb => sb.menuItem == item);
        }

        public bool CanScheduleBuild(BuildMenuItem item)
        {
            if (item.entity is UpgradeBuildEntity upgradeItem && !upgradeItem.upgrade.canBuyOnlyOneGlobally)
            {
                throw new Exception("cannot buy non-global upgrade from MapEditor");
            }

            return true;
        }

        public void TogglePathVisualisers()
        {
            pathIndicatorsEnabled = !pathIndicatorsEnabled;
            
            foreach (PathVisualiser visualiser in pathVisualisers)
            {
                visualiser.OnPathVisualisationSettingsChange();
            }
            
            if (GameobjectHolder.Instance.structures.ContainsKey(typeof(PathBait)))
            {
                var pathBaitStructures = GameobjectHolder.Instance.structures[typeof(PathBait)];

                foreach (var structure in pathBaitStructures)
                {
                    var pathBait = (PathBait) structure;
                    pathBait.CheckIsEnabled();
                }
            }
        }

        public void RefreshPathVisualisers()
        {
            foreach (PathVisualiser visualiser in pathVisualisers)
            {
                visualiser.RefreshPathVisualiser();
            }
        }

        [NonSerialized]
        public Dictionary<MonsterClass, bool> pathVisualisersPerClass = new Dictionary<MonsterClass, bool>();

        [NonSerialized] public List<PathVisualiser> pathVisualisers = new List<PathVisualiser>();

        public void TogglePathVisualiser(MonsterClass monsterClass, bool b)
        {
            pathVisualisersPerClass[monsterClass] = b;

            foreach (PathVisualiser visualiser in pathVisualisers)
            {
                visualiser.OnPathVisualisationSettingsChange();
            }
            
            if (GameobjectHolder.Instance.structures.ContainsKey(typeof(PathBait)))
            {
                var pathBaitStructures = GameobjectHolder.Instance.structures[typeof(PathBait)];

                foreach (var structure in pathBaitStructures)
                {
                    var pathBait = (PathBait) structure;
                    pathBait.CheckIsEnabled();
                }
            }
        }
        
        public void TogglePathVisualiser(MonsterClass monsterClass)
        {
            pathVisualisersPerClass[monsterClass] = !pathVisualisersPerClass[monsterClass];
            
            foreach (PathVisualiser visualiser in pathVisualisers)
            {
                visualiser.OnPathVisualisationSettingsChange();
            }
            
            if (GameobjectHolder.Instance.structures.ContainsKey(typeof(PathBait)))
            {
                var pathBaitStructures = GameobjectHolder.Instance.structures[typeof(PathBait)];

                foreach (var structure in pathBaitStructures)
                {
                    var pathBait = (PathBait) structure;
                    pathBait.CheckIsEnabled();
                }
            }
        }

        public bool IsPathVisualiserEnabled(MonsterClass monsterClass)
        {
            if (!pathIndicatorsEnabled) return false;

            if (!pathVisualisersPerClass.ContainsKey(monsterClass))
            {
                pathVisualisersPerClass.Add(monsterClass, true);
            }

            return pathVisualisersPerClass[monsterClass];
        }

        public void UpdateInProgressBuilds()
        {
            foreach (ScheduledBuildType scheduledBuildType in Enum.GetValues(typeof(ScheduledBuildType)))
            {
                int freeLimit = GetLimitBuildsInProgressCount(scheduledBuildType);
                int currentBuilding = inProgressBuilds.Count(b => b.buildType == scheduledBuildType && !b.aborted);

                while (freeLimit > currentBuilding)
                {
                    var newBuildingItem = scheduledBuilds.FirstOrDefault(sb => !sb.aborted && !sb.inProgress && sb.buildType == scheduledBuildType);
                    if (newBuildingItem != null)
                    {
                        newBuildingItem.buildStart = Time.time;
                        newBuildingItem.buildEnd = Time.time + newBuildingItem.menuItem.GetBuildDuration();

                        inProgressBuilds.Add(newBuildingItem);
                        newBuildingItem.inProgress = true;

                        currentBuilding = inProgressBuilds.Count(b => b.buildType == scheduledBuildType);
                    }
                    else break;
                }
            }
        }

        public int GetLimitBuildsQueueCount(BuildMenuItem item)
        {
            ScheduledBuildType type;
            if (item.spawnAtWarriorPortal &&
                GameobjectHolder.Instance.structures.ContainsKey(typeof(WarriorPortal)))
            {
                type = ScheduledBuildType.Warrior;
            }
            else if (item.spawnAtWorkerPortal &&
                     GameobjectHolder.Instance.structures.ContainsKey(typeof(BaseCenter)))
            {
                type = ScheduledBuildType.Worker;
            }
            else
            {
                throw new Exception("unknown build type");
            }

            return GetLimitBuildsQueueCount(type);
        }
        
        public int GetLimitBuildsQueueCount(ScheduledBuildType type)
        {
            switch (type)
            {
                case ScheduledBuildType.Worker:
                    if (!GameobjectHolder.Instance.structures.ContainsKey(typeof(BaseCenter))) return 0;
                    return GameobjectHolder.Instance.structures[typeof(BaseCenter)].Sum(w => ((BaseCenter)w).buildUnitsQueueSize);
                case ScheduledBuildType.Warrior:
                    if (!GameobjectHolder.Instance.structures.ContainsKey(typeof(WarriorPortal))) return 0;
                    return GameobjectHolder.Instance.structures[typeof(WarriorPortal)].Sum(w => ((WarriorPortal)w).buildUnitsQueueSize);
                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, null);
            }
        }

        public int GetLimitBuildsInProgressCount(BuildMenuItem item)
        {
            ScheduledBuildType type;
            if (item.spawnAtWarriorPortal &&
                GameobjectHolder.Instance.structures.ContainsKey(typeof(WarriorPortal)))
            {
                type = ScheduledBuildType.Warrior;
            }
            else if (item.spawnAtWorkerPortal &&
                     GameobjectHolder.Instance.structures.ContainsKey(typeof(BaseCenter)))
            {
                type = ScheduledBuildType.Worker;
            }
            else
            {
                throw new Exception("unknown build type");
            }

            return GetLimitBuildsInProgressCount(type);
        }
        
        public int GetLimitBuildsInProgressCount(ScheduledBuildType type)
        {
            switch (type)
            {
                case ScheduledBuildType.Worker:
                    if (!GameobjectHolder.Instance.structures.ContainsKey(typeof(BaseCenter))) return 0;
                    return GameobjectHolder.Instance.structures[typeof(BaseCenter)].Count;
                case ScheduledBuildType.Warrior:
                    if (!GameobjectHolder.Instance.structures.ContainsKey(typeof(WarriorPortal))) return 0;
                    return GameobjectHolder.Instance.structures[typeof(WarriorPortal)].Count;
                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, null);
            }
        }

        public int GetScheduledBuildsCount()
        {
            return scheduledBuilds.Count;
        }
        
        public List<ScheduledBuild> GetScheduledBuilds()
        {
            return scheduledBuilds;
        }

        public List<ScheduledBuild> GetInProgressBuilds()
        {
            return inProgressBuilds;
        }

        public List<ScheduledBuild> scheduledBuilds = new List<ScheduledBuild>();
        public List<ScheduledBuild> inProgressBuilds = new List<ScheduledBuild>();

        public void OnMinimapPointerEnter()
        {
            Debug.Log("enter");
        }

        public void OnMinimapPointerExit()
        {
            Debug.Log("exit");
        }
    }
}
