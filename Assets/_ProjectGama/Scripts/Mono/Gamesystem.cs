using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data.Ai.Orchestrator;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Item;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Movement.ZP;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Assets._ProjectGama.Scripts.Mono.Scenarios;
using Assets._ProjectGama.Scripts.Scriptable;
using Assets._ProjectGama.Scripts.Util.Animation;
using Assets._ProjectGama.Scripts.Util;
using DarkTonic.MasterAudio;
using FoW;
using Shapes;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Assets._ProjectGama.Scripts.Mono
{
    /// <summary>
    /// links all game modules together. Contains references to other managers.
    /// contains prefab references
    /// handles registration of new gameobjects
    /// </summary>
    [ExecuteInEditMode]
    public class Gamesystem : MonoBehaviour
    {
        public static Gamesystem Instance;

        [Required]
        public Scenarios.LevelSettings currentLevelSettings;

        [Required]
        public BuildingSettings buildingSettings;
        [Required]
        public CombatSettings combatSettings;
        [Required]
        public TradeSettings tradeSettings;
        [Required]
        public VisualSettings visualSettings;
        [Required]
        public References references; // TODO move all prefab and other references here

        [Required] [FoldoutGroup("Icons")]public Sprite genericIcon;

        [Required] [FoldoutGroup("Icons")]public Sprite rotateLeftIcon;
        [Required] [FoldoutGroup("Icons")]public Sprite rotateRightIcon;
        [Required] [FoldoutGroup("Icons")]public Sprite killIcon;
        [Required] [FoldoutGroup("Icons")]public Sprite deleteIcon;
        [Required] [FoldoutGroup("Icons")]public Sprite openIcon;
        [Required] [FoldoutGroup("Icons")]public Sprite closeIcon;
        [Required] [FoldoutGroup("Icons")]public Sprite autoOpenIcon;
        [Required] [FoldoutGroup("Icons")]public Sprite changeTriggerIcon;
        [Required] [FoldoutGroup("Icons")]public Sprite enableDisableIcon;

        [Required] [FoldoutGroup("Icons")]public Sprite resourceMoneyIcon;
        [Required] [FoldoutGroup("Icons")]public Sprite resourceWoodIcon;
        [Required] [FoldoutGroup("Icons")]public Sprite resourceFoodIcon;
        [Required] [FoldoutGroup("Icons")]public Sprite resourceDemonEssenceIcon;
        [Required] [FoldoutGroup("Icons")]public Sprite resourceWheatIcon;
        [Required] [FoldoutGroup("Icons")]public Sprite resourceStoneIcon;
        [Required] [FoldoutGroup("Icons")]public Sprite resourceSulfurIcon;
        [Required] [FoldoutGroup("Icons")]public Sprite resourceArrowsIcon;
        [Required] [FoldoutGroup("Icons")]public Sprite resourceAmmoIcon;
        [Required] [FoldoutGroup("Icons")]public Sprite resourceShotgunAmmoIcon;

        [Required] [FoldoutGroup("Icons")] public Sprite zombieDeadBodyIcon;

        [Required] [FoldoutGroup("Icons")]public Sprite orderAiFireIcon;
        [Required] [FoldoutGroup("Icons")]public Sprite orderAutoFireIcon;
        [Required] [FoldoutGroup("Icons")]public Sprite orderBurstFireIcon;
        [Required] [FoldoutGroup("Icons")]public Sprite orderContinueWorkIcon;
        [Required] [FoldoutGroup("Icons")]public Sprite orderStopIcon;
        [Required] [FoldoutGroup("Icons")]public Sprite orderGuardIcon;
        [Required] [FoldoutGroup("Icons")]public Sprite orderHoldFireIcon;
        [Required] [FoldoutGroup("Icons")]public Sprite orderPauseWorkIcon;
        [Required] [FoldoutGroup("Icons")]public Sprite orderResumeFireIcon;
        [Required] [FoldoutGroup("Icons")]public Sprite orderSingleFireIcon;
        [Required] [FoldoutGroup("Icons")]public Sprite orderStopGuardIcon;

        // prefabs
        [FoldoutGroup("Prefabs Structures")]public GameObject woodenWallPrefab;
        [FoldoutGroup("Prefabs Structures")]public GameObject thinWoodenWall;
        [FoldoutGroup("Prefabs Structures")] public GameObject woodenBarricade;
        [FoldoutGroup("Prefabs Structures")]public GameObject stoneWallPrefab;
        [FoldoutGroup("Prefabs Structures")]public GameObject woodenDoor;
        [FoldoutGroup("Prefabs Structures")]public GameObject treePrefab;
        [FoldoutGroup("Prefabs Structures")]public GameObject fruitBushPrefab;
        [FoldoutGroup("Prefabs Structures")]public GameObject stoneRockPrefab;
        [FoldoutGroup("Prefabs Structures")]public GameObject sulfurRockPrefab;
        [FoldoutGroup("Prefabs Structures")]public GameObject lampPrefab;
        [FoldoutGroup("Prefabs Structures")]public GameObject ammoBox;
        [FoldoutGroup("Prefabs Structures")]public GameObject storageBox;
        [FoldoutGroup("Prefabs Structures")]public GameObject largeStorageBox;
        [FoldoutGroup("Prefabs Structures")]public GameObject largeWoodStorageBox;
        [FoldoutGroup("Prefabs Structures")]public GameObject largeCorpseStorageBox;
        [FoldoutGroup("Prefabs Structures")]public GameObject corpseStorageBox;
        [FoldoutGroup("Prefabs Structures")]public GameObject cctv;
        [FoldoutGroup("Prefabs Structures")]public GameObject cctvSmall;
        [FoldoutGroup("Prefabs Structures")]public GameObject workshopBench;
        [FoldoutGroup("Prefabs Structures")]public GameObject bed;
        [FoldoutGroup("Prefabs Structures")]public GameObject oven;
        [FoldoutGroup("Prefabs Structures")]public GameObject soldierSpawner;
        [FoldoutGroup("Prefabs Structures")]public GameObject cropField;


        [Required] [FoldoutGroup("Prefabs Traps")]public GameObject arrowTrapPrefab;
        [Required] [FoldoutGroup("Prefabs Traps")]public GameObject spreadArrowTrap;
        [Required] [FoldoutGroup("Prefabs Traps")]public GameObject mudTrap;
        [Required] [FoldoutGroup("Prefabs Traps")]public GameObject wallSpikesTrap;
        [Required] [FoldoutGroup("Prefabs Traps")]public GameObject pushTrap;
        [Required] [FoldoutGroup("Prefabs Traps")]public GameObject zombieSpawnerPrefab;
        [Required] [FoldoutGroup("Prefabs Traps")]public GameObject zombieBaitPrefab;
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject werewolfBaitPrefab;
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject skeletonBaitPrefab;
        [Required] [FoldoutGroup("Prefabs Traps")]public GameObject rotateChainTrap;
        [Required] [FoldoutGroup("Prefabs Traps")]public GameObject gunTrap;
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject blowupManTrap;
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject decoyTrap;

        [Required] [FoldoutGroup("Prefabs Characters")]public GameObject soldierPrefab;
        [Required] [FoldoutGroup("Prefabs Characters")]public GameObject soldierSpearmanPrefab;
        [Required] [FoldoutGroup("Prefabs Characters")]public GameObject soldierKnightPrefab;
        [Required] [FoldoutGroup("Prefabs Characters")]public GameObject soldierBlunderbussPrefab;
        [Required] [FoldoutGroup("Prefabs Characters")]public GameObject soldierSmgPrefab;
        [Required] [FoldoutGroup("Prefabs Characters")]public GameObject soldierRiflePrefab;
        [Required] [FoldoutGroup("Prefabs Characters")]public GameObject soldierCrossbowPrefab;
        [Required] [FoldoutGroup("Prefabs Characters")]public GameObject soldierBowPrefab;
        [Required] [FoldoutGroup("Prefabs Characters")]public GameObject soldierMagePrefab;
        [Required] [FoldoutGroup("Prefabs Characters")]public GameObject workerPrefab;

        [Required] [FoldoutGroup("Prefabs Characters")]public GameObject soldierSpineTestPrefab;

        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject zombieWeakPrefab;
        [Required] [FoldoutGroup("Prefabs Characters")]public GameObject zombieEnhancedPrefab;
        [Required] [FoldoutGroup("Prefabs Characters")]public GameObject zombiePrefab;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject zombieFatPrefab;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject zombieSkinnyPrefab;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject werewolfPrefab;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject skeletonPrefab;
        [Required] [FoldoutGroup("Prefabs Characters")]public GameObject shootingTargetPrefab;

        [Required] [FoldoutGroup("Prefabs ResourceObjects")]public GameObject woodResource;
        [Required] [FoldoutGroup("Prefabs ResourceObjects")] public GameObject wheatResource;
        [Required] [FoldoutGroup("Prefabs ResourceObjects")] public GameObject foodResource;
        [Required] [FoldoutGroup("Prefabs ResourceObjects")] public GameObject demonEssenceResource;
        [Required] [FoldoutGroup("Prefabs ResourceObjects")] public GameObject stoneResource;
        [Required] [FoldoutGroup("Prefabs ResourceObjects")] public GameObject sulfurResource;
        [Required] [FoldoutGroup("Prefabs ResourceObjects")]public GameObject arrowResource;
        [Required] [FoldoutGroup("Prefabs ResourceObjects")] public GameObject stoneBulletResource;

        [Required] [FoldoutGroup("Prefabs Rooms")]public GameObject baracksRoomPrefab;
        [Required] [FoldoutGroup("Prefabs Rooms")]public GameObject zombieStorageRoomPrefab;
        [Required] [FoldoutGroup("Prefabs Rooms")]public GameObject resourceStorageRoomPrefab;
        [Required] [FoldoutGroup("Prefabs Rooms")]public GameObject workshopRoomPrefab;
        [Required] [FoldoutGroup("Prefabs Rooms")]public GameObject farmRoomPrefab;
        [Required] [FoldoutGroup("Prefabs Rooms")]public GameObject portalRoomPrefab;


        [Required] [FoldoutGroup("Prefabs Misc")]public GameObject blockedPathPrefab;
        [Required] [FoldoutGroup("Prefabs Misc")]public GameObject[] bloodPrefabs;
        [Required] [FoldoutGroup("Prefabs Misc")]public GameObject roomPlaceholder;
        [Required] [FoldoutGroup("Prefabs Misc")]public GameObject roomDeletePlaceholder;
        [Required] [FoldoutGroup("Prefabs Misc")]public GameObject lineDefault;
        [Required] [FoldoutGroup("Prefabs Misc")]public GameObject trapTriggerChild;
        [Required] [FoldoutGroup("Prefabs Misc")]public GameObject trapTriggerCollider;
        [Required] [FoldoutGroup("Prefabs Misc")]public GameObject trapTriggersParent;
        [Required] [FoldoutGroup("Prefabs Misc")]public GameObject debugTextInfo;
        [Required] [FoldoutGroup("Prefabs Misc")] public GameObject markKillIndicator;
        [Required] [FoldoutGroup("Prefabs Misc")] public GameObject moveToIndicator;


        [Required] [FoldoutGroup("Prefabs Effects")] public GameObject projectileHitEffect;
        [Required] [FoldoutGroup("Prefabs Effects")] public GameObject hitEffect;

        [Required] [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string moveToSoundEffect;
        [Required] [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string genericOrderSoundEffect;
        [Required] [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string uiClickSoundEffect;
        [Required] [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string openTabSoundEffect;
        [Required] [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string closeTabSoundEffect;
        [Required] [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string deleteSoundEffect;
        [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string deleteLivingSoundEffect;
        [Required] [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string cannotBuildHereSoundEffect;
        [Required] [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string drawRoomSoundEffect;
        [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string removeRoomSoundEffect;
        [Required] [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string buildSoundEffect;
        [Required] [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string drawTileSoundEffect;
        [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string removeTileSoundEffect;
        [Required] [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string contextMenuOpenSoundEffect;
        [Required] [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string buyUpgradeSoundEffect;
        [Required] [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string contextMenuActionSoundEffect;
        [Required] [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string categoryCollapseSoundEffect;
        [Required] [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string selectBuildItemSoundEffect;
        [Required] [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string onSellZombieSoundEffect;
        [Required] [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string onBuyResourceSoundEffect;

        [Required] [FoldoutGroup("Prefabs Tiles")]public Tile grassTile;
        [Required] [FoldoutGroup("Prefabs Tiles")]public Tile defaultRoomFloorTile;
        [Required] [FoldoutGroup("Prefabs Tiles")]public Tile woodenFloorTile;
        [Required] [FoldoutGroup("Prefabs Tiles")]public Tile sandPathFloorTile;
        [Required] [FoldoutGroup("Prefabs Tiles")]public Tile stonePathFloorTile;
        [Required] [FoldoutGroup("Prefabs Tiles")]public Tile concreteFloorTile;

        [Required] [FoldoutGroup("Materials")]public Material selectedMaterial;
        [Required] [FoldoutGroup("Materials")]public Material unbuildableMaterial;
        [Required] [FoldoutGroup("Materials")]public Material hoverSelectedMaterial;
        [Required] [FoldoutGroup("Materials")]public Material deadMaterial;
        [Required] [FoldoutGroup("Materials")]public Material lineMaterial;
        [Required] [FoldoutGroup("Materials")]public Material trapGreenUiMaterial;
        [Required] [FoldoutGroup("Materials")]public Material trapBlueUiMaterial;
        [Required] [FoldoutGroup("Materials")] public Material unbuildableMenuItemMaterial;
        [Required] [FoldoutGroup("Materials")] public Material unbuildableMenuItemBgMaterial;
        [Required] [FoldoutGroup("Materials")] public Material highlightedMenuItemMaterial;
        [Required] [FoldoutGroup("Materials")] public Material highlightedMenuItemBgMaterial;

        // other
        [FoldoutGroup("References")]public GamespaceCanvas GamespaceCanvas;
        [FoldoutGroup("References")]public ContextMenuManager ContextMenuManager;
        [FoldoutGroup("References")]public GameobjectSelector GameobjectSelector;
        [FoldoutGroup("References")]public MapEditor MapEditor;
        [FoldoutGroup("References")]public Gamestatus Status;
        [FoldoutGroup("References")]public Gamesaver Gamesaver;
        [FoldoutGroup("References")]public ActivityOrchestrator ActivityOrchestrator;
        [FoldoutGroup("References")]public FogOfWarTeam FogOfWar;
        [FoldoutGroup("References")]public DayNightManager DayNightManager;
        [FoldoutGroup("References")]public HoverSelectorManager HoverSelectorManager;
        [FoldoutGroup("References")]public GameobjectHolder GameobjectHolder;
        [FoldoutGroup("References")] public LightingManager2D LightingManager;
        [FoldoutGroup("References")] public NotificationSystem NotificationSystem;
        //[FoldoutGroup("References")]public MMFeedback MMFeedback;

        [FoldoutGroup("References")]public Grid Grid;
        //public Tilemap TrapsTilemap; // tiles on top of structures - no colliders
        [FoldoutGroup("References")]public Tilemap StructuresTilemap; // structures that cannot be walked on - eg. walls
        [FoldoutGroup("References")]public Tilemap GroundTilemap; // walkable (grass, path, etc.)
        [FoldoutGroup("References")]public Tilemap TerrainTilemap; // terrain elements that cannot be walked on - eg. rocks, tree
        [FoldoutGroup("References")]public Tilemap CustomFloorsTilemap;

        [FoldoutGroup("References")]public GridInformation GridInformation;

        [FoldoutGroup("UI")]public Dropdown gameactionDropdown;

        [FoldoutGroup("Settings")] public int numberOfBackgroundEntityChecksPerFrame = 1;

        [HideInInspector]public ZombieTraversalProvider ZombieTraversalProvider;
        [HideInInspector]public SoldierTraversalProvider SoldierTraversalProvider;

        private Dictionary<Vector3Int, BlockedPath> blockedPathsByPosition = new Dictionary<Vector3Int, BlockedPath>();

        private GameObject[] allPrefabs;
        private bool initialEntitiesRegistered = false;

        public void OnEnable()
        {
            Instance = this;

            ZombieTraversalProvider = new ZombieTraversalProvider();
            SoldierTraversalProvider = new SoldierTraversalProvider();

            GamespaceCanvas = GameObject.Find("GamespaceCanvas").GetComponent<GamespaceCanvas>();
            ContextMenuManager = GameObject.Find("ContextMenuManager").GetComponent<ContextMenuManager>();
            GameobjectSelector = GameObject.Find("GameobjectSelector").GetComponent<GameobjectSelector>();
            MapEditor = GameObject.Find("MapEditor").GetComponent<MapEditor>();
            Status = GameObject.Find("Gamestatus").GetComponent<Gamestatus>();
            Gamesaver = GameObject.Find("Gamesaver").GetComponent<Gamesaver>();
            ActivityOrchestrator = GameObject.Find("ActivityOrchestrator").GetComponent<ActivityOrchestrator>();
            FogOfWar = GameObject.Find("FogOfWar").GetComponent<FogOfWarTeam>();
            DayNightManager = GameObject.Find("DayNightManager").GetComponent<DayNightManager>();
            HoverSelectorManager = GameObject.Find("HoverSelectorManager").GetComponent<HoverSelectorManager>();
            GameobjectHolder = GameObject.Find("GameobjectHolder").GetComponent<GameobjectHolder>();
            LightingManager = GameObject.Find("Lighting Manager 2D").GetComponent<LightingManager2D>();

            Grid = GameObject.Find("Grid").GetComponent<Grid>();
            StructuresTilemap = GameObject.Find("Structures").GetComponent<Tilemap>();
            //TrapsTilemap = GameObject.Find("Traps").GetComponent<Tilemap>();
            GroundTilemap = GameObject.Find("Ground").GetComponent<Tilemap>();
            TerrainTilemap = GameObject.Find("Terrain").GetComponent<Tilemap>();
            CustomFloorsTilemap = GameObject.Find("CustomFloors").GetComponent<Tilemap>();
            GridInformation = GameObject.Find("Grid").GetComponent<GridInformation>();
            NotificationSystem = GameObject.Find("NotificationSystem").GetComponent<NotificationSystem>();

            SceneManager.sceneLoaded += SceneManagerOnsceneLoaded;

            //TODO replace with a more robust solution
            allPrefabs = new GameObject[]
            {
                woodenWallPrefab, arrowTrapPrefab, zombieSpawnerPrefab, 
                zombiePrefab, soldierPrefab, workerPrefab, 
                zombieBaitPrefab, woodenDoor, treePrefab, lampPrefab, rotateChainTrap,
                shootingTargetPrefab, ammoBox, storageBox, largeStorageBox, largeWoodStorageBox, largeCorpseStorageBox,
                woodResource, cctv, blockedPathPrefab, spreadArrowTrap, mudTrap, wallSpikesTrap, pushTrap,
                workshopBench, arrowResource, thinWoodenWall,
                stoneRockPrefab, sulfurRockPrefab,
                stoneWallPrefab,
                corpseStorageBox,
                werewolfBaitPrefab,
                skeletonBaitPrefab,
                zombieWeakPrefab,

                bed, soldierSpawner, oven, cctvSmall,
                fruitBushPrefab,
                cropField,
                gunTrap,
                blowupManTrap,
                decoyTrap,
                woodenBarricade,

                soldierMagePrefab,

                werewolfPrefab, skeletonPrefab, foodResource, demonEssenceResource,

                stoneResource, stoneBulletResource, sulfurResource, wheatResource
            };

            prefabsById = new Dictionary<int, GameObject>();

            foreach (GameObject prefab in allPrefabs)
            {
                if (prefab.GetEntity() == null)
                {
                    Debug.LogWarning($"prefab {prefab} has null entity");
                    continue;
                }

                prefabsById.Add((int)prefab.GetEntity().prefabId, prefab);
            }

            tilesById = new Dictionary<int, Tile>();
            tilesById.Add((int)TileIds.Grass, grassTile);
            tilesById.Add((int)TileIds.DefaultRoomTile, defaultRoomFloorTile);
            tilesById.Add((int)TileIds.WoodenFloor, woodenFloorTile);
            tilesById.Add((int)TileIds.SandPathFloor, sandPathFloorTile);
            tilesById.Add((int)TileIds.StonePathFloor, stonePathFloorTile);
            tilesById.Add((int)TileIds.ConcreteFloor, concreteFloorTile);
        }

        public void Start()
        {
            Draw.LineGeometry = LineGeometry.Flat2D;
            Draw.Color = new Color(0.53f, 0.36f, 0.38f, 0.5f);
            Draw.LineDashStyle = new DashStyle(4, 2);
            Draw.LineEndCaps = LineEndCap.Round;
            //PolygonTriangulation = PolygonTriangulation.EarClipping;
            //PolygonShapeFill = ShapeFill.
            Draw.PolylineGeometry = PolylineGeometry.Flat2D;
            Draw.PolylineJoins = PolylineJoins.Round;

            // disc
            Draw.DiscGeometry = DiscGeometry.Flat2D;
            Draw.RingThickness = 0.1f;
            Draw.RingThicknessSpace = ThicknessSpace.Meters;
            Draw.DiscRadiusSpace = ThicknessSpace.Meters;
            Draw.RingDashStyle = new DashStyle(4, 2);

            // regular polygon
            //RegularPolygonRadius = 1f;
            //RegularPolygonSideCount = 6;
            Draw.RegularPolygonGeometry = RegularPolygonGeometry.Flat2D;
            //RegularPolygonThickness = 0.05f;
            //RegularPolygonThicknessSpace = ThicknessSpace.Meters;
            //RegularPolygonRadiusSpace = ThicknessSpace.Meters;
            //RegularPolygonShapeFill = new ShapeFill();

            //SphereRadius = 1f;
            //SphereRadiusSpace = ThicknessSpace.Meters;
            //CuboidSizeSpace = ThicknessSpace.Meters;
            //TorusThicknessSpace = ThicknessSpace.Meters;
            //TorusRadiusSpace = ThicknessSpace.Meters;
            //ConeSizeSpace = ThicknessSpace.Meters;
            //Font = ShapesAssets.Instance.defaultFont;
            //FontSize = 1f;
            //TextAlign = TextAlign.Center;

            // wheyn started from editor, there might be some objects that weren't registered before
            if (!initialEntitiesRegistered)
            {
                foreach (var entity in GameobjectHolder.soldiers)
                    RegisterObject(entity.gameObject, null);

                foreach (var entity in GameobjectHolder.workers)
                    RegisterObject(entity.gameObject, null);

                foreach (var entity in GameobjectHolder.zombies)
                    RegisterObject(entity.gameObject, null);

                foreach (var entity in GameobjectHolder.genericObjects.SelectMany(s => s.Value))
                    RegisterObject(entity.gameObject, null);

                foreach (var entity in GameobjectHolder.traps)
                    RegisterObject(entity.gameObject, null);

                foreach (var entity in GameobjectHolder.structures.SelectMany(s => s.Value))
                    RegisterObject(entity.gameObject, null);

                initialEntitiesRegistered = true;
            }

            if (Application.isPlaying)
            {
                currentLevelSettings?.ApplyOnStart();
                Invoke("ApplyLevelSettingsPostStart", 1f);

                //TODO zprovoznit
                //VectorLine.canvas.sortingOrder = 1000;
                //VectorLine.SetCanvasCamera(Camera.main);

                StartCoroutine(RunChecks());
            }
        }

        public void ApplyLevelSettingsPostStart()
        {
            currentLevelSettings?.ApplyPostStart();

            //StructuresTilemap.gameObject.GetComponent<LightTilemapCollider2D>().Update();
        }

        private Dictionary<int, GameObject> prefabsById;
        public GameObject GetPrefabById(int id)
        {
            prefabsById.TryGetValue(id, out var prefab);
            return prefab;
        }

        private Dictionary<int, Tile> tilesById;
        public Tile GetTileById(int id)
        {
            tilesById.TryGetValue(id, out var tile);
            return tile;
        }

        public int GetTileId(Tile tile)
        {
            return tilesById.First(t => t.Value == tile).Key;
        }

        /// <summary>
        /// returns true if mouse is currently over any UI elements
        /// </summary>
        public bool MouseOverUi()
        {
            if (ContextMenuManager.menuShown)
            {
                if (ContextMenuManager.mouseInsideUi)
                {
                    return true;
                }
            }

            /*if (EventSystem.current.currentSelectedGameObject != null)
            {
                return true;
            }*/

            if (EventSystem.current?.IsPointerOverGameObject() ?? false)
            {
                return true;
            }

            return false;
        }

        private static long lastEntityId = 0;
        public static long GetNextEntityId()
        {
            Interlocked.Increment(ref lastEntityId);
            return lastEntityId;
        }

        /// <summary>
        /// spawn and register object by cloning a prefab
        /// </summary>
        /// <param name="prefab">prefab to clone</param>
        /// <param name="position">position where to spawn the new prefab clone</param>
        /// <param name="rotation">rotation new object should have</param>
        /// <param name="register">register reference to the new object. Should be true for most objects.</param>
        /// <param name="entityId">give a specific entity ID to the new object. Used when restoring game from a saved file.</param>
        /// <returns></returns>
        public static GameObject CreateObject(GameObject prefab, Vector3 position, Quaternion rotation, bool register, long? entityId=null)
        {
            var go = Instantiate(prefab, position, rotation);

            if (register)
            {
                RegisterObject(go, entityId);
            }

            return go;
        }

        /// <summary>
        /// spawn and register object by cloning a prefab
        /// </summary>
        /// <param name="prefab">prefab to clone</param>
        /// <param name="position">position where to spawn the new prefab clone</param>
        /// <param name="register">register reference to the new object. Should be true for most objects.</param>
        /// <param name="entityId">give a specific entity ID to the new object. Used when restoring game from a saved file.</param>
        /// <returns></returns>
        public static GameObject CreateObject(GameObject prefab, Vector3 position, bool register, long? entityId=null)
        {
            var go = Instantiate(prefab, position, Quaternion.identity);

            if (register)
            {
                RegisterObject(go, entityId);
            }

            return go;
        }

        /// <summary>
        /// spawn and register object by cloning a prefab
        /// </summary>
        /// <param name="prefab">prefab to clone</param>
        /// <param name="register">register reference to the new object. Should be true for most objects.</param>
        /// <param name="entityId">give a specific entity ID to the new object. Used when restoring game from a saved file.</param>
        /// <returns></returns>
        public static GameObject CreateObject(GameObject prefab, bool register, long? entityId=null)
        {
            var go = Instantiate(prefab);

            if (register)
            {
                RegisterObject(go, entityId);
            }

            return go;
        }

        /// <summary>
        /// register reference to a GameObject.
        /// </summary>
        private static void RegisterObject(GameObject go, long? entityId)
        {
            var entity = go.GetEntity();
            if (entity != null)
            {
                if (entity.CanRegisterObject())
                {
                    if (entityId.HasValue)
                    {
                        entity.SetEntityId(entityId.Value);
                    }
                    else
                    {
                        entity.SetEntityId(GetNextEntityId());
                    }

                    if (lastEntityId < entity.GetEntityId())
                    {
                        lastEntityId = entity.GetEntityId();
                    }

                    Instance.GameobjectHolder.references.Add(entity.GetEntityId(), entity);
                }
            }
        }

        /// <summary>
        /// returns entity by entity ID (if the entity was registered)
        /// </summary>
        public Entity GetEntityById(long entityId)
        {
            var retValue = GameobjectHolder.references[entityId];
            if (retValue == null)
            {
                return null;
            }

            return retValue;
        }

        /// <summary>
        /// counts dead bodies from a list of colliders
        /// </summary>
        /// <param name="objects">list of objects to count dead bodies from</param>
        /// <param name="onlyUncarriedBodies">if true, only dead bodies that are not currently carried by someone</param>
        /// <param name="blockedPath">if this is not null, only dead bodies belonging to this blocked path are counted</param>
        /// <returns></returns>
        public List<Character> CountDeadBodies(Vector3Int cellPos, Collider2D[] objects, bool onlyUncarriedBodies, BlockedPath blockedPath)
        {
            List<Character> dead = new List<Character>();
            foreach (var o in objects)
            {
                var entity = o.gameObject.GetEntity();

                if (entity != null && entity is Character character)
                {
                    if (!character.isAlive && (character.carriedBy == null && character.drawnById == null) && (blockedPath == null || character.linkedPathBlockId == 0 || character.linkedPathBlockId == blockedPath.GetEntityId()))
                    {
                        var charCellPos = StructuresTilemap.WorldToCell(character.GetPosition());

                        if (charCellPos == cellPos)
                        {
                            dead.Add(character);
                        }
                    }
                }
            }

            return dead;
        }

        public void RemovePathBlock(BlockedPath pathBlock)
        {
            blockedPathsByPosition.Remove(pathBlock.cellPos);
        }

        public void CreatePathBlock(BlockedPath pathBlock)
        {
            if (!blockedPathsByPosition.ContainsKey(pathBlock.cellPos))
            {
                blockedPathsByPosition.Add(pathBlock.cellPos, pathBlock);
            }
        }

        /// <summary>
        /// checks if there are enought dead bodies near a position to create a BlockedPath object. 
        /// BlockedPath either applies slow down to nearby objects, or blocks pathfinding completely.
        /// BlockedPath also applies penalty to Pathfinding nodes visible only to smart entities (workers, soldiers), so they can avoid positions with BlockedPath. 
        /// </summary>
        /// <param name="position"></param>
        public void RecalculateBlockedPathAtPosition(Vector3 position, Character character, bool isRegisteringDeadBody)
        {
            BlockedPath existingPathBlockAtPosition = null;

            var cellPos = StructuresTilemap.WorldToCell(position);
            bool pathBlockCanBeDeleted = false;

            if (blockedPathsByPosition.ContainsKey(cellPos))
            {
                existingPathBlockAtPosition = blockedPathsByPosition[cellPos];
            }

            if (isRegisteringDeadBody)
            {
                if (character.linkedPathBlockId > 0)
                {
                    if (existingPathBlockAtPosition != null && existingPathBlockAtPosition.GetEntityId() != character.linkedPathBlockId)
                    {
                        var differentPathBlockLinkedOnCharacter = GetEntityById(character.linkedPathBlockId) as BlockedPath;
                        if (differentPathBlockLinkedOnCharacter != null)
                        {
                            differentPathBlockLinkedOnCharacter.UnregisterCharacterInPathblock(character, out var differentPathBlockCanBeDeleted);
                            if (differentPathBlockCanBeDeleted)
                            {
                                differentPathBlockLinkedOnCharacter.DeleteMe();
                            }
                        }
                    }
                }

                if (existingPathBlockAtPosition == null)
                {
                    var tileCenterPos = StructuresTilemap.CellToWorld(cellPos);

                    var go = CreateObject(blockedPathPrefab, new Vector3(tileCenterPos.x + .5f, tileCenterPos.y + .5f), Quaternion.identity, true);
                    var blockedPath = ((BlockedPath) go.GetEntity());

                    blockedPath.RegisterCharacterInPathblock(character, out pathBlockCanBeDeleted);
                }
                else
                {
                    existingPathBlockAtPosition.RegisterCharacterInPathblock(character, out pathBlockCanBeDeleted);
                }
            }
            else
            {
                if (existingPathBlockAtPosition != null)
                {
                    // na pozici existuje PathBlock, ale character je nalinkovany k jinému - nejspis se fyzicky jeho mrtvola presunula aniz by se zupdatoval PathBlock
                    if (character.linkedPathBlockId > 0 && character.linkedPathBlockId != existingPathBlockAtPosition.GetEntityId())
                    {
                        Debug.LogWarning("Character was on tile with different PathBlock than PathBlock it was linked with");

                        var differentPathBlockLinkedOnCharacter = GetEntityById(character.linkedPathBlockId) as BlockedPath;
                        if (differentPathBlockLinkedOnCharacter != null)
                        {
                            differentPathBlockLinkedOnCharacter.UnregisterCharacterInPathblock(character, out var differentPathBlockCanBeDeleted);

                            if (differentPathBlockCanBeDeleted)
                            {
                                differentPathBlockLinkedOnCharacter.DeleteMe();
                            }
                        }
                    }

                    existingPathBlockAtPosition.UnregisterCharacterInPathblock(character, out pathBlockCanBeDeleted);
                }
                else
                {
                    if (character.linkedPathBlockId > 0)
                    {
                        var differentPathBlockLinkedOnCharacter = GetEntityById(character.linkedPathBlockId) as BlockedPath;
                        if (differentPathBlockLinkedOnCharacter != null)
                        {
                            differentPathBlockLinkedOnCharacter.UnregisterCharacterInPathblock(character, out var differentPathBlockCanBeDeleted);

                            if (differentPathBlockCanBeDeleted)
                            {
                                differentPathBlockLinkedOnCharacter.DeleteMe();
                            }
                        }
                    }
                }
            }

            if (pathBlockCanBeDeleted && existingPathBlockAtPosition != null)
            {
                existingPathBlockAtPosition.DeleteMe();
            }
        }

        public void RemoveAllBlockedPaths()
        {
            foreach (var pair in blockedPathsByPosition)
            {
                if(pair.Value != null)
                {
                    pair.Value.DeleteMe();
                }
            }

            blockedPathsByPosition.Clear();
        }

        /// <summary>
        /// game action from the quick UI dropdown in the top right corner
        /// </summary>
        /// <param name="index">dropdown choice selected</param>
        public void GameAction(int index)
        {
            switch (index)
            {
                case 1:
                    ResetScene(null);
                    break;
                case 2:
                    break;
                case 3:
                    Gamesaver.Save("default");
                    break;
                case 4:

                    //ResetScene(() => Gamesaver.Load("default")); // TODO reset
                    Gamesaver.Load("default"); // todo replace this with above

                    break;
                case 5:
                    //MapEditor.DeleteAllTiles();
                    //TODO replace with delete all structures?

                    break;
                case 6:
                    Gamesystem.Instance.Status.AddResource(10000, GameResource.Money, true);

                    break;
                case 7:
                    Gamesystem.Instance.LightingManager.GetComponent<LightingManager2D>().enabled = !Gamesystem.Instance.LightingManager.GetComponent<LightingManager2D>().enabled;

                    break;
            }

            gameactionDropdown.value = 0;
        }

        public void Animate(string name)
        {
            foreach (Character character in GameobjectSelector.GetSelectedCharacters())
            {
                if (character.animator is GamaSpineAnimator anim)
                {
                    anim.RunCustomAnimation(name);
                }
            }
        }

        private System.Action callOnSceneLoaded;
        public void ResetScene(System.Action callOnSceneLoaded)
        {
            this.callOnSceneLoaded = callOnSceneLoaded;

            SceneManager.LoadScene(SceneManager.GetActiveScene().name, LoadSceneMode.Single);
        }

        private void SceneManagerOnsceneLoaded(Scene arg0, LoadSceneMode arg1)
        {
            if (this.callOnSceneLoaded != null)
            {
                this.callOnSceneLoaded();
                this.callOnSceneLoaded = null;
            }
        }

        private void CheckCollection(Character[] chars, ref int index, int count)
        {
            if (index < chars.Length)
            {
                int counter = 0;
                for (int i = index; i < chars.Length; i++)
                {
                    index++;
                    counter++;

                    chars[i].DoAnyBackgroundCheck();

                    if (counter >= count)
                    {
                        return;
                    }
                }
            }
        }

        private IEnumerator RunChecks()
        {
            var fixedUpdate = new WaitForFixedUpdate();

            int count = 0;
            while (true)
            {
                foreach (Player player in GameobjectHolder.Instance.players.ToArray())
                {
                    if (player == null || !player.isAlive) continue;
                    player.DoAnyBackgroundCheck();
                    count++;

                    if (count >= numberOfBackgroundEntityChecksPerFrame)
                    {
                        count = 0;
                        yield return fixedUpdate;
                    }
                }

                foreach (Zombie zombie in GameobjectHolder.Instance.zombies.ToArray())
                {
                    if (zombie == null || !zombie.isAlive) continue;
                    zombie.DoAnyBackgroundCheck();
                    count++;

                    if (count >= numberOfBackgroundEntityChecksPerFrame)
                    {
                        count = 0;
                        yield return fixedUpdate;
                    }
                }
            }
        }

        private void DoCharacterCheck(Character entity)
        {
            entity.DoAnyBackgroundCheck();
        }
    }
}
