using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Content;
using Assets._ProjectGama.Scripts.Data.Ai.Orchestrator;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Item;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Movement.ZP;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Assets._ProjectGama.Scripts.Mono.Scenarios;
using Assets._ProjectGama.Scripts.Mono.UI.Views;
using Assets._ProjectGama.Scripts.Scriptable;
using Assets._ProjectGama.Scripts.Util.Animation;
using Assets._ProjectGama.Scripts.Util;
using DarkTonic.MasterAudio;
using FoW;
using FunkyCode;
using Guirao.UltimateTextDamage;
using Shapes;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
using Object = UnityEngine.Object;
using Tree = Assets._ProjectGama.Scripts.Mono.Entities.Environment.Tree;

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

        public static References References;

        public static Tilemap Tilemap => Instance.StructuresTilemap;
        
        [Required]
        public Scenarios.AttackSettings AttackSettings;
        
        [Required]
        public Scenarios.StartSettings StartSettings;
        
        [FormerlySerializedAs("MessageSettings")] [Required]
        public Scenarios.ScenarioSettings scenarioSettings;

        [Required]
        public BuildingSettings buildingSettings;
        [FormerlySerializedAs("combatSettings")] [Required]
        public CombatAnimationSettings combatAnimationSettings;
        [FormerlySerializedAs("tradeSettings")] [Required]
        public ResourceSettings resourceSettings;
        [Required]
        public VisualSettings visualSettings;
        [Required]
        public References references;
        [Required]
        public DamageSettings damageSettings;
        [Required]
        public ProgressSettings progressSettings;
        [Required]
        public PriceSettings priceSettings;
        [Required]
        public MapGenSettings mapgenSettings;
        [Required]
        public TileSettings tileSettings;
        [Required]
        public PathfindingSettings pathfindingSettings;
        [Required]
        public PerformanceSettings performanceSettings;
        [Required]
        public NameSettings nameSettings;
        [Required]
        public PagesSettings pageSettings;

        public UpgradableConstants upgradableConstants;
        
        [Required] 
        public SkillSystem SkillSystem;
        
        // other
        [FoldoutGroup("References")]public GamespaceCanvas GamespaceCanvas;
        [FoldoutGroup("References")]public ContextMenuManager ContextMenuManager;
        [FoldoutGroup("References")]public GameobjectSelector GameobjectSelector;
        [FoldoutGroup("References")]public MapEditor MapEditor;
        [FoldoutGroup("References")]public Gamestatus Status;
        [FoldoutGroup("References")]public Gamesaver Gamesaver;
        [FoldoutGroup("References")]public ActivityOrchestrator ActivityOrchestrator;
        [FoldoutGroup("References")]public FogOfWarTeam FogOfWar;
        [FormerlySerializedAs("DayNightManager")] [FoldoutGroup("References")]public TimeManager timeManager;
        [FoldoutGroup("References")]public HoverSelectorManager HoverSelectorManager;
        [FoldoutGroup("References")]public GameobjectHolder GameobjectHolder;
        [FoldoutGroup("References")] public LightingManager2D LightingManager;
        [FoldoutGroup("References")] public NotificationSystem NotificationSystem;
        [FoldoutGroup("References")] public TileNotifier TileNotifier;
        [FoldoutGroup("References")] public UltimateTextDamageManager TextManager;
        [FoldoutGroup("References")] public MapgenSceneSettings MapGenSceneSettings;
        [FoldoutGroup("References")] public MinimapController MinimapController;
        [FoldoutGroup("References")] public GameObject CameraHolder;

        [HideInInspector] public AiOrchestrator aiOrchestrator;
        
        [Required]
        public GameObject World;
        [Required]
        public GameObject WorldGenerated;

        //[FoldoutGroup("References")]public MMFeedback MMFeedback;

        [FoldoutGroup("References")]public Grid Grid;
        //public Tilemap TrapsTilemap; // tiles on top of structures - no colliders
        [FoldoutGroup("References")]public Tilemap StructuresTilemap; // structures that cannot be walked on - eg. walls
        [FoldoutGroup("References")]public Tilemap GroundTilemap; // walkable (grass, path, etc.)
        [FoldoutGroup("References")]public Tilemap TerrainTilemap; // terrain elements that cannot be walked on - eg. rocks, tree
        [FoldoutGroup("References")]public Tilemap CustomFloorsTilemap;
        [FoldoutGroup("References")]public Tilemap InvisibleObstaclesTilemap;
        [FoldoutGroup("References")]public Tilemap MapGenTilemap;


        [FoldoutGroup("References")] public DamageStateView damageView;

        [FoldoutGroup("References")]public GridInformation GridInformation;

        [Required] [FoldoutGroup("References")] public GameObject trapTriggersParent;

        [FoldoutGroup("UI")]public Dropdown gameactionDropdown;

        [FoldoutGroup("Settings")] public int numberOfHighPriorityBackgroundEntityChecksPerFrame = 1;
        [FoldoutGroup("Settings")] public int numberOfMediumPriorityBackgroundEntityChecksPerFrame = 1;
        [FoldoutGroup("Settings")] public int numberOfLowPriorityBackgroundEntityChecksPerFrame = 1;

        [HideInInspector]public ZombieTraversalProvider ZombieTraversalProvider;
        [HideInInspector]public PlayerTraversalProvider playerTraversalProvider;
        [HideInInspector] public PathVisualiserTraversalProvider pathVisualiserTraversalProvider;

        private Dictionary<Vector3Int, BlockedPath> blockedPathsByPosition = new Dictionary<Vector3Int, BlockedPath>();

        private GameObject[] allPrefabs;
        private bool initialEntitiesRegistered = false;

        public void OnEnable()
        {
            Instance = this;
            References = references;
            
            ZombieTraversalProvider = new ZombieTraversalProvider();
            playerTraversalProvider = new PlayerTraversalProvider();
            pathVisualiserTraversalProvider = new PathVisualiserTraversalProvider();

            GamespaceCanvas = GameObject.Find("GamespaceCanvas").GetComponent<GamespaceCanvas>();
            ContextMenuManager = GameObject.Find("ContextMenuManager").GetComponent<ContextMenuManager>();
            GameobjectSelector = GameObject.Find("GameobjectSelector").GetComponent<GameobjectSelector>();
            MapEditor = GameObject.Find("MapEditor").GetComponent<MapEditor>();
            Status = GameObject.Find("Gamestatus").GetComponent<Gamestatus>();
            Gamesaver = GameObject.Find("Gamesaver").GetComponent<Gamesaver>();
            ActivityOrchestrator = GameObject.Find("ActivityOrchestrator").GetComponent<ActivityOrchestrator>();
            FogOfWar = GameObject.Find("FogOfWar").GetComponent<FogOfWarTeam>();
            timeManager = GameObject.Find("TimeManager").GetComponent<TimeManager>();
            HoverSelectorManager = GameObject.Find("HoverSelectorManager").GetComponent<HoverSelectorManager>();
            GameobjectHolder = GameObject.Find("GameobjectHolder").GetComponent<GameobjectHolder>();
            LightingManager = GameObject.Find("Lighting Manager 2D").GetComponent<LightingManager2D>();
            TileNotifier = GameObject.Find("TileNotifier").GetComponent<TileNotifier>();
            TextManager = GameObject.Find("TextDamageManager").GetComponent<UltimateTextDamageManager>();
            AttackSettings = GameObject.Find("Level").GetComponent<AttackSettings>();
            StartSettings = GameObject.Find("Level").GetComponent<StartSettings>();
            MapGenSceneSettings = GameObject.Find("Level").GetComponent<MapgenSceneSettings>();
            World = GameObject.Find("World");
            WorldGenerated = GameObject.Find("World_Generated");
            MinimapController = GameObject.Find("MinimapCamera").GetComponent<MinimapController>();
            CameraHolder = GameObject.Find("CameraHolder");

            if (MapGenSceneSettings == null)
            {
                GameObject.Find("Level").AddComponent<MapgenSceneSettings>();
            }
            
            trapTriggersParent = GameObject.Find("TrapTriggers");

            Grid = GameObject.Find("Grid").GetComponent<Grid>();
            StructuresTilemap = GameObject.Find("Structures").GetComponent<Tilemap>();
            //TrapsTilemap = GameObject.Find("Traps").GetComponent<Tilemap>();
            GroundTilemap = GameObject.Find("Ground").GetComponent<Tilemap>();
            TerrainTilemap = GameObject.Find("Terrain").GetComponent<Tilemap>();
            InvisibleObstaclesTilemap = GameObject.Find("InvisibleObstacles").GetComponent<Tilemap>();
            MapGenTilemap = GameObject.Find("MapGen").GetComponent<Tilemap>();
            CustomFloorsTilemap = GameObject.Find("CustomFloors").GetComponent<Tilemap>();
            GridInformation = GameObject.Find("Grid").GetComponent<GridInformation>();
            NotificationSystem = GameObject.Find("NotificationSystem").GetComponent<NotificationSystem>();

            SceneManager.sceneLoaded += SceneManagerOnsceneLoaded;

            //TODO replace with a more robust solution
            allPrefabs = new GameObject[]
            {
                references.woodenWallPrefab, references.woodenBarricadeSeeThroughPrefab, references.arrowTrapPrefab, references.rotatingArrowTrapPrefab, references.rotatingGunTrap, references.zombieSpawnerPrefab,
                references.zombiePrefab, references.soldierBowPrefab, references.workerPrefab,
                references.zombieBaitPrefab, references.rotatingStunTrap, references.woodenDoor, references.stoneDoor, references.treePrefab, references.lampPrefab, references.rotateChainTrap,
                references.shootingTargetPrefab, references.ammoBox, references.storageBox, references.largeStorageBox, references.largeWoodStorageBox, references.largeCorpseStorageBox,
                references.woodResource, references.cctv, references.blockedPathPrefab, references.mudTrap, references.wallSpikesTrap, references.pushTrap,
                references.workshopBench, references.defaultArrowResource, references.thinWoodenWall, references.piercingArrowResource, references.piercingStoneBulletResource,
                references.stoneRockPrefab, references.explosiumRockPrefab,
                references.soldierMachinegunPrefab,
                references.miniObelisk,
                references.ballistaTrap,
                references.flamethrowerTrap,
                references.soldierBlunderbussPrefab,
                references.soldierKnightPrefab,
                references.soldierSpearmanPrefab,
                references.heroVanDinci,
                references.stoneWallPrefab,
                references.corpseStorageBox,
                references.werewolfBaitPrefab,
                references.skeletonBaitPrefab,
                references.zombieWeakPrefab,
                references.zombieCrippledPrefab, references.zombieCrippledFatPrefab, references.zombieCrippledSkinnyPrefab,
                references.bed, references.warriorPortal, references.oven, references.cctvSmall, references.workerPortal,
                references.fruitBushPrefab,
                references.cropField,
                references.gunTrap,
                references.solarBurnerTrap,
                references.shipCannonTrap,
                references.blowupManTrap,
                references.decoyTrap,
                //references.woodenBarricade,
                references.soldierMagePrefab,
                references.leshyPrefab, references.vodyanoyPrefab, references.vodyanoyMiniBossPrefab,
                references.werewolfPrefab, references.armoredSkeleton, references.foodResource, references.demonEssenceResource,
                references.stoneResource, references.defaultStoneBulletResource, references.explosiumResource, references.wheatResource,
                references.monsterExtractor,
                references.corpseResource,
                references.zombieRepulsor, references.werewolfRepulsor, references.skeletonRepulsor, references.vampireRepulsor, references.woodDemonRepulsor,
                references.corpsePullTrap,
                references.obelisk,
                references.zombieHouse,
                references.zombieHouseStrong,
                references.zombieHouseVeryStrong,  
                references.stairs,
                references.woodenBunker,
                references.thinStoneWall,
                references.treasureChest,
                references.tree2Prefab,
                references.deadTreePrefab,
                references.ironResource,
                references.bloaterZombie, references.wolf, references.vampire, references.skeleton, references.dryad, references.ironRockPrefab, references.lycanSpreader,
                references.bloaterZombieWeak,
                references.cottage,
                references.centralStorage, references.forge, references.heroPub, references.resourceCollectorBasic, references.resourceCollectorAdvanced,
                references.machinegunTrap,
                references.shotgunTrap,
                
                references.zombiePathBaitTileTrap,
                references.zombiePathBaitTrap,
                references.werewolfPathBaitTileTrap,
                references.werewolfPathBaitTrap,
                references.skeletonPathBaitTileTrap,
                references.skeletonPathBaitTrap,
                references.vampirePathBaitTileTrap,
                references.vampirePathBaitTrap,
                references.woodDemonPathBaitTileTrap,
                references.woodDemonPathBaitTrap,
            };
            
            prefabsById = new Dictionary<int, GameObject>();
            prefabsByInstanceId = new Dictionary<string, GameObject>();

            foreach (GameObject prefab in allPrefabs)
            {
                if (prefab.GetEntity() == null)
                {
                    Debug.LogWarning($"prefab {prefab} has null entity");
                    continue;
                }

                if (prefabsById.ContainsKey((int) prefab.GetEntity().prefabId))
                {
                    Debug.LogError("duplicate prefab ID: " + prefab.name);
                }

                try
                {
                    prefabsByInstanceId.Add(prefab.GetEntity() + prefab.name, prefab);
                    prefabsById.Add((int)prefab.GetEntity().prefabId, prefab);
                }
                catch (Exception e)
                {
                    Debug.LogError($"Error adding prefab " + prefab.name);
                    throw;
                }
            }

            tilesById = new Dictionary<int, Tile>();
            tilesById.Add((int)TileIds.Grass, references.grassTile);
            tilesById.Add((int)TileIds.DefaultRoomTile, references.defaultRoomFloorTile);
            tilesById.Add((int)TileIds.WoodenFloor, references.woodenFloorTile);
            tilesById.Add((int)TileIds.SandPathFloor, references.sandPathFloorTile);
            tilesById.Add((int)TileIds.StonePathFloor, references.stonePathFloorTile);
            tilesById.Add((int)TileIds.ConcreteFloor, references.stoneBricksFloorTile);
        }

        public void Awake()
        {
            upgradableConstants = new UpgradableConstants();
            
            pathfindingSettings.Init();
            
            aiOrchestrator = new AiOrchestrator(this);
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
                if (damageView != null)
                {
                    damageView.gameObject.SetActive(false);
                }

                AttackSettings?.ApplyOnStart();
                Invoke("ApplyLevelSettingsPostStart", 1f);

                //TODO zprovoznit
                //VectorLine.canvas.sortingOrder = 1000;
                //VectorLine.SetCanvasCamera(Camera.main);

                StartCoroutine(RunLowPriorityChecks());
                StartCoroutine(RunMediumPriorityChecks());
                StartCoroutine(RunHighPriorityChecks());
                
                damageSettings.Initialize();
                priceSettings.Initialize();
                // Read Content/ fresh each session: statics survive play mode when domain reload is off.
                ContentDatabase.Reload();
                tileSettings.Initialize();
                
                SkillSystem.Initialize();
                progressSettings.Initialize();

                aiOrchestrator.Start();
                
                pageSettings.Initialize();
            }
        }

        public void ApplyLevelSettingsPostStart()
        {
            AttackSettings?.ApplyPostStart();

            //StructuresTilemap.gameObject.GetComponent<LightTilemapCollider2D>().Update();
        }

        private Dictionary<int, GameObject> prefabsById;
        private Dictionary<string, GameObject> prefabsByInstanceId;
        
        public GameObject GetPrefabById(int id)
        {
            prefabsById.TryGetValue(id, out var prefab);
            return prefab;
        }
        
        public GameObject GetPrefabByInstanceId(string id)
        {
            prefabsByInstanceId.TryGetValue(id, out var prefab);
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

        public Zombie GetZombiePrefab(PrefabIds prefabId)
        {
            var prefab = GetPrefabById((int) prefabId);
            if (prefab.GetZombie() is Zombie zombie)
            {
                return zombie;
            }

            return null;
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
                    //entity.SetSavePrefabId(entity.prefabId + "_" + prefab.name);
                    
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
                    
                    Gamestatus.Instance.OnSpawn(entity);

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

                    var go = CreateObject(references.blockedPathPrefab, new Vector3(tileCenterPos.x + .5f, tileCenterPos.y + .5f), Quaternion.identity, true);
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
                case 8:

                    Gamestatus.Instance.UnlockAll();
                    break;
            }

            gameactionDropdown.value = 0;
        }

        public void Animate(string name)
        {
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

        public GameObject[] GetAllPrefabs()
        {
            return allPrefabs;
        }

        /*private void CheckCollection(Character[] chars, ref int index, int count)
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
        }*/

        private IEnumerator RunHighPriorityChecks()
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

                    if (count >= numberOfHighPriorityBackgroundEntityChecksPerFrame)
                    {
                        count = 0;
                        yield return fixedUpdate;
                    }
                }
                yield return fixedUpdate;
            }
        }
        
        private IEnumerator RunMediumPriorityChecks()
        {
            var fixedUpdate = new WaitForFixedUpdate();

            int count = 0;
            while (true)
            {
                foreach (Zombie zombie in GameobjectHolder.Instance.zombies.ToArray())
                {
                    if (zombie == null || !zombie.isAlive) continue;
                    zombie.DoAnyBackgroundCheck();
                    count++;

                    if (count >= numberOfMediumPriorityBackgroundEntityChecksPerFrame)
                    {
                        count = 0;
                        yield return fixedUpdate;
                    }
                }
                yield return fixedUpdate;
            }
        }

        private IEnumerator RunLowPriorityChecks()
        {
            var fixedUpdate = new WaitForFixedUpdate();

            int count = 0;
            while (true)
            {
                if (GameobjectHolder.Instance.genericObjects.ContainsKey(typeof(Tree)))
                {
                    foreach (var treeEntity in GameobjectHolder.Instance.genericObjects[typeof(Tree)].ToArray())
                    {
                        if (treeEntity == null || !treeEntity.isAlive) continue;

                        if (treeEntity is Entities.Environment.Tree tree)
                        {
                            tree.DoAnyBackgroundCheck();
                            count++;

                            if (count >= numberOfLowPriorityBackgroundEntityChecksPerFrame)
                            {
                                count = 0;
                                yield return fixedUpdate;
                            }
                        }
                    }
                }
                
                yield return fixedUpdate;
            }
        }

        private void DoCharacterCheck(Character entity)
        {
            entity.DoAnyBackgroundCheck();
        }
    }
}
