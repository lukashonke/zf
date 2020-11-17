using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data.Ai.Orchestrator;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Movement.ZP;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Assets._ProjectGama.Scripts.Mono.Scenarios;
using Assets._ProjectGama.Scripts.Scriptable;
using Assets._ProjectGama.Scripts.Util;
using FoW;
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

        public IScenario currentScenario;

        public BuildingSettings buildingSettings;
        public CombatSettings combatSettings;
        public LevelSettings levelSettings;

        [FoldoutGroup("Icons")]public Sprite genericIcon;

        [FoldoutGroup("Icons")]public Sprite rotateLeftIcon;
        [FoldoutGroup("Icons")]public Sprite rotateRightIcon;
        [FoldoutGroup("Icons")]public Sprite killIcon;
        [FoldoutGroup("Icons")]public Sprite deleteIcon;
        [FoldoutGroup("Icons")]public Sprite openIcon;
        [FoldoutGroup("Icons")]public Sprite closeIcon;
        [FoldoutGroup("Icons")]public Sprite autoOpenIcon;
        [FoldoutGroup("Icons")]public Sprite changeTriggerIcon;
        [FoldoutGroup("Icons")]public Sprite enableDisableIcon;

        [FoldoutGroup("Icons")]public Sprite resourceMoneyIcon;
        [FoldoutGroup("Icons")]public Sprite resourceWoodIcon;
        [FoldoutGroup("Icons")]public Sprite resourceStoneIcon;
        [FoldoutGroup("Icons")]public Sprite resourceArrowsIcon;
        [FoldoutGroup("Icons")]public Sprite resourceAmmoIcon;
        [FoldoutGroup("Icons")]public Sprite resourceShotgunAmmoIcon;

        [FoldoutGroup("Icons")]public Sprite orderAiFireIcon;
        [FoldoutGroup("Icons")]public Sprite orderAutoFireIcon;
        [FoldoutGroup("Icons")]public Sprite orderBurstFireIcon;
        [FoldoutGroup("Icons")]public Sprite orderContinueWorkIcon;
        [FoldoutGroup("Icons")]public Sprite orderStopIcon;
        [FoldoutGroup("Icons")]public Sprite orderGuardIcon;
        [FoldoutGroup("Icons")]public Sprite orderHoldFireIcon;
        [FoldoutGroup("Icons")]public Sprite orderPauseWorkIcon;
        [FoldoutGroup("Icons")]public Sprite orderResumeFireIcon;
        [FoldoutGroup("Icons")]public Sprite orderSingleFireIcon;
        [FoldoutGroup("Icons")]public Sprite orderStopGuardIcon;

        // prefabs
        [FoldoutGroup("Prefabs Structures")]public GameObject woodenWallPrefab;
        [FoldoutGroup("Prefabs Structures")]public GameObject woodenDoor;
        [FoldoutGroup("Prefabs Structures")]public GameObject treePrefab;
        [FoldoutGroup("Prefabs Structures")]public GameObject lampPrefab;
        [FoldoutGroup("Prefabs Structures")]public GameObject ammoBox;
        [FoldoutGroup("Prefabs Structures")]public GameObject storageBox;
        [FoldoutGroup("Prefabs Structures")]public GameObject largeStorageBox;
        [FoldoutGroup("Prefabs Structures")]public GameObject largeWoodStorageBox;
        [FoldoutGroup("Prefabs Structures")]public GameObject largeCorpseStorageBox;
        [FoldoutGroup("Prefabs Structures")]public GameObject cctv;

        [FoldoutGroup("Prefabs Traps")]public GameObject arrowTrapPrefab;
        [FoldoutGroup("Prefabs Traps")]public GameObject spreadArrowTrap;
        [FoldoutGroup("Prefabs Traps")]public GameObject mudTrap;
        [FoldoutGroup("Prefabs Traps")]public GameObject wallSpikesTrap;
        [FoldoutGroup("Prefabs Traps")]public GameObject pushTrap;
        [FoldoutGroup("Prefabs Traps")]public GameObject zombieSpawnerPrefab;
        [FoldoutGroup("Prefabs Traps")]public GameObject zombieBaitPrefab;
        [FoldoutGroup("Prefabs Traps")]public GameObject rotateChainTrap; 

        [FoldoutGroup("Prefabs Characters")]public GameObject soldierPrefab;
        [FoldoutGroup("Prefabs Characters")]public GameObject soldierSpearmanPrefab;
        [FoldoutGroup("Prefabs Characters")]public GameObject soldierKnightPrefab;
        [FoldoutGroup("Prefabs Characters")]public GameObject soldierBlunderbussPrefab;
        [FoldoutGroup("Prefabs Characters")]public GameObject soldierSmgPrefab;
        [FoldoutGroup("Prefabs Characters")]public GameObject soldierRiflePrefab;
        [FoldoutGroup("Prefabs Characters")]public GameObject soldierCrossbowPrefab;
        [FoldoutGroup("Prefabs Characters")]public GameObject soldierBowPrefab;
        [FoldoutGroup("Prefabs Characters")]public GameObject workerPrefab;

        [FoldoutGroup("Prefabs Characters")]public GameObject soldierSpineTestPrefab;
        
        [FoldoutGroup("Prefabs Characters")]public GameObject zombiePrefab;
        [FoldoutGroup("Prefabs Characters")]public GameObject infectedPrefab;
        [FoldoutGroup("Prefabs Characters")]public GameObject infectedRunnerPrefab;
        [FoldoutGroup("Prefabs Characters")]public GameObject infectedArmoredPrefab;
        [FoldoutGroup("Prefabs Characters")]public GameObject possessedPrefab;
        [FoldoutGroup("Prefabs Characters")]public GameObject shootingTargetPrefab;

        [FoldoutGroup("Prefabs ResourceObjects")]public GameObject woodResource;

        [FoldoutGroup("Prefabs Rooms")]public GameObject baracksRoomPrefab;
        [FoldoutGroup("Prefabs Rooms")]public GameObject zombieStorageRoomPrefab;
        [FoldoutGroup("Prefabs Rooms")]public GameObject resourceStorageRoomPrefab;

        [FoldoutGroup("Prefabs Misc")]public GameObject blockedPathPrefab;
        [FoldoutGroup("Prefabs Misc")]public GameObject[] bloodPrefabs;
        [FoldoutGroup("Prefabs Misc")]public GameObject roomPlaceholder;
        [FoldoutGroup("Prefabs Misc")]public GameObject roomDeletePlaceholder;
        [FoldoutGroup("Prefabs Misc")]public GameObject lineDefault;
        [FoldoutGroup("Prefabs Misc")]public GameObject trapTriggerChild;
        [FoldoutGroup("Prefabs Misc")]public GameObject trapTriggerCollider;
        [FoldoutGroup("Prefabs Misc")]public GameObject trapTriggersParent;

        [FoldoutGroup("Prefabs Tiles")]public Tile grassTile;
        [FoldoutGroup("Prefabs Tiles")]public Tile defaultRoomFloorTile;
        [FoldoutGroup("Prefabs Tiles")]public Tile woodenFloorTile;
        [FoldoutGroup("Prefabs Tiles")]public Tile sandPathFloorTile;
        [FoldoutGroup("Prefabs Tiles")]public Tile stonePathFloorTile;
        [FoldoutGroup("Prefabs Tiles")]public Tile concreteFloorTile;

        [FoldoutGroup("Materials")]public Material spriteMaterial;
        [FoldoutGroup("Materials")]public Material selectedMaterial;
        [FoldoutGroup("Materials")]public Material unbuildableMaterial;
        [FoldoutGroup("Materials")]public Material hoverSelectedMaterial;
        [FoldoutGroup("Materials")]public Material deadMaterial;
        [FoldoutGroup("Materials")]public Material lineMaterial;
        [FoldoutGroup("Materials")]public Material trapGreenUiMaterial;
        [FoldoutGroup("Materials")]public Material trapBlueUiMaterial;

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
        //[FoldoutGroup("References")]public MMFeedback MMFeedback;

        [FoldoutGroup("References")]public Grid Grid;
        //public Tilemap TrapsTilemap; // tiles on top of structures - no colliders
        [FoldoutGroup("References")]public Tilemap StructuresTilemap; // structures that cannot be walked on - eg. walls
        [FoldoutGroup("References")]public Tilemap GroundTilemap; // walkable (grass, path, etc.)
        [FoldoutGroup("References")]public Tilemap TerrainTilemap; // terrain elements that cannot be walked on - eg. rocks, tree
        [FoldoutGroup("References")]public Tilemap CustomFloorsTilemap;

        [FoldoutGroup("References")]public GridInformation GridInformation;

        [FoldoutGroup("UI")]public Dropdown gameactionDropdown;

        [HideInInspector]public ZombieTraversalProvider ZombieTraversalProvider;
        [HideInInspector]public SoldierTraversalProvider SoldierTraversalProvider;

        private Dictionary<Vector3Int, BlockedPath> blockedPaths = new Dictionary<Vector3Int, BlockedPath>();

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

            Grid = GameObject.Find("Grid").GetComponent<Grid>();
            StructuresTilemap = GameObject.Find("Structures").GetComponent<Tilemap>();
            //TrapsTilemap = GameObject.Find("Traps").GetComponent<Tilemap>();
            GroundTilemap = GameObject.Find("Ground").GetComponent<Tilemap>();
            TerrainTilemap = GameObject.Find("Terrain").GetComponent<Tilemap>();
            CustomFloorsTilemap = GameObject.Find("CustomFloors").GetComponent<Tilemap>();
            GridInformation = GameObject.Find("Grid").GetComponent<GridInformation>();

            SceneManager.sceneLoaded += SceneManagerOnsceneLoaded;

            //TODO replace with a more robust solution
            allPrefabs = new GameObject[]
            {
                woodenWallPrefab, arrowTrapPrefab, zombieSpawnerPrefab, 
                zombiePrefab, soldierPrefab, workerPrefab, 
                zombieBaitPrefab, possessedPrefab, woodenDoor, treePrefab, lampPrefab, rotateChainTrap,
                shootingTargetPrefab, ammoBox, infectedPrefab, infectedRunnerPrefab, infectedArmoredPrefab, storageBox, largeStorageBox, largeWoodStorageBox, largeCorpseStorageBox,
                woodResource, cctv, blockedPathPrefab, spreadArrowTrap, mudTrap, wallSpikesTrap, pushTrap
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
            // when started from editor, there might be some objects that weren't registered before
            if (!initialEntitiesRegistered)
            {
                foreach (var entity in GameobjectHolder.players)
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
                levelSettings?.ApplyOnStart();
            }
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
        public List<Character> CountDeadBodies(Collider2D[] objects, bool onlyUncarriedBodies, BlockedPath blockedPath)
        {
            List<Character> dead = new List<Character>();
            foreach (var o in objects)
            {
                var entity = o.gameObject.GetEntity();

                if (entity != null && entity is Character character)
                {
                    if (!character.isAlive && (!onlyUncarriedBodies || character.carriedBy == null) && (blockedPath == null || character.blockedPathLinkedWithEntityId == 0 || character.blockedPathLinkedWithEntityId == blockedPath.GetEntityId()))
                    {
                        dead.Add(character);
                    }
                }
            }

            return dead;
        }

        /// <summary>
        /// checks if there are enought dead bodies near a position to create a BlockedPath object. 
        /// BlockedPath either applies slow down to nearby objects, or blocks pathfinding completely.
        /// BlockedPath also applies penalty to Pathfinding nodes visible only to smart entities (workers, soldiers), so they can avoid positions with BlockedPath. 
        /// </summary>
        /// <param name="position"></param>
        public void RecalculateBlockedPathAtPosition(Vector3 position)
        {
            var cellPos = StructuresTilemap.WorldToCell(position);
            var tilePos = StructuresTilemap.CellToWorld(cellPos);

            Collider2D[] objectsAtTile = Utils.GetObjectsAtSquare(tilePos, 1f, 1f);

            var existingPathblock = GetPathBlockFromObjects(objectsAtTile);
            var deadBodies = CountDeadBodies(objectsAtTile, true, existingPathblock);

            if (deadBodies.Any())
            {
                if (existingPathblock == null)
                {
                    var go = CreateObject(blockedPathPrefab, new Vector3(tilePos.x + .5f, tilePos.y + .5f), Quaternion.identity, true);
                    ((BlockedPath)go.GetEntity()).SetCorpses(deadBodies);
                    blockedPaths.Add(cellPos, (BlockedPath) go.GetEntity());
                }
                else
                {
                    existingPathblock.SetCorpses(deadBodies);
                }
            }
            else
            {
                if (existingPathblock != null)
                {
                    existingPathblock.DeleteMe();
                    blockedPaths.Remove(cellPos);
                }
            }
        }

        public void RemoveAllBlockedPaths()
        {
            foreach (var pair in blockedPaths)
            {
                if(pair.Value != null)
                {
                    pair.Value.DeleteMe();
                }
            }

            blockedPaths.Clear();
        }

        private BlockedPath GetPathBlockFromObjects(Collider2D[] objects)
        {
            foreach (var o in objects)
            {
                var entity = o.gameObject.GetEntity();

                if (entity is BlockedPath path)
                {
                    return path;
                }
            }

            return null;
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
            }

            gameactionDropdown.value = 0;
        }

        public void OnWaveChange(string s)
        {
            currentScenario.OnCommand(s);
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
    }
}
