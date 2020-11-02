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

        [FoldoutGroup("Prefabs Characters")]public GameObject soldierPrefab;
        [FoldoutGroup("Prefabs Characters")]public GameObject soldierSmgPrefab;
        [FoldoutGroup("Prefabs Characters")]public GameObject soldierRiflePrefab;
        [FoldoutGroup("Prefabs Characters")]public GameObject soldierCrossbowPrefab;
        [FoldoutGroup("Prefabs Characters")]public GameObject workerPrefab;
        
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

        private Dictionary<Vector3Int, BlockedPath> pathBlockedPrefabs = new Dictionary<Vector3Int, BlockedPath>();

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
                zombieBaitPrefab, possessedPrefab, woodenDoor, treePrefab, lampPrefab,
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

        public void Start()
        {
            // when started from editor, there might be some objects that weren't registered before
            if (!initialEntitiesRegistered)
            {
                foreach (var entity in GameobjectHolder.players)
                    RegisterObject(entity.gameObject, null, null);

                foreach (var entity in GameobjectHolder.zombies)
                    RegisterObject(entity.gameObject, null, null);

                foreach (var entity in GameobjectHolder.genericObjects.SelectMany(s => s.Value))
                    RegisterObject(entity.gameObject, null, null);

                foreach (var entity in GameobjectHolder.traps)
                    RegisterObject(entity.gameObject, null, null);

                foreach (var entity in GameobjectHolder.structures.SelectMany(s => s.Value))
                    RegisterObject(entity.gameObject, null, null);

                initialEntitiesRegistered = true;
            }
        }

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

        private static long lastEntityId = 0;
        public static long GetNextEntityId()
        {
            Interlocked.Increment(ref lastEntityId);
            return lastEntityId;
        }

        public static GameObject CreateObject(GameObject prefab, Vector3 position, Quaternion rotation, bool register, long? entityId=null)
        {
            var go = Instantiate(prefab, position, rotation);

            if (register)
            {
                RegisterObject(go, prefab, entityId);
            }

            return go;
        }

        public static GameObject CreateObject(GameObject prefab, Vector3 position, bool register, long? entityId=null)
        {
            var go = Instantiate(prefab, position, Quaternion.identity);

            if (register)
            {
                RegisterObject(go, prefab, entityId);
            }

            return go;
        }

        public static GameObject CreateObject(GameObject prefab, bool register, long? entityId=null)
        {
            var go = Instantiate(prefab);

            if (register)
            {
                RegisterObject(go, prefab, entityId);
            }

            return go;
        }

        private static void RegisterObject(GameObject go, GameObject prefab, long? entityId)
        {
            if (prefab != null)
            { // TODO delete
                var preEntity = prefab.GetEntity();
            }

            var entity = go.GetEntity();
            if (entity != null)
            {
                if (entity.CanRegisterObject())
                {
                    if (entityId.HasValue)
                    {
                        entity.SetSavedEntityId(entityId.Value);
                    }
                    else
                    {
                        entity.SetSavedEntityId(GetNextEntityId());
                    }

                    if (lastEntityId < entity.GetSavedEntityId())
                    {
                        lastEntityId = entity.GetSavedEntityId();
                    }

                    Instance.GameobjectHolder.references.Add(entity.GetSavedEntityId(), entity);
                }
            }
        }

        public Entity GetEntityById(long entityId)
        {
            var retValue = GameobjectHolder.references[entityId];
            if (retValue == null)
            {
                return null;
            }

            return retValue;
        }

        public Room GetRoomAtTile(Vector3Int tile)
        {
            return GridInformation.GetPositionProperty(tile, "Room", (Object) null) as Room;
        }

        public void ClaimRoomTiles(Room room, Vector3Int[] tiles)
        {
            foreach (Vector3Int tile in tiles)
            {
                GridInformation.SetPositionProperty(tile, "Room", (Object) room);
                CustomFloorsTilemap.SetTile(tile, defaultRoomFloorTile);
            }

            GameobjectHolder.rooms.Add(room);
        }

        public void AssignRoomEntityId(Room room, long? entityId)
        {
            if (entityId.HasValue)
            {
                room.SetEntityId(entityId.Value);
            }
            else
            {
                room.SetEntityId(GetNextEntityId());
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

        public BlockedPath GetPathBlock(Collider2D[] objects)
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

        public List<Character> CountDeadBodies(Collider2D[] objects, bool uncarried, BlockedPath path)
        {
            List<Character> dead = new List<Character>();
            foreach (var o in objects)
            {
                var entity = o.gameObject.GetEntity();

                if (entity != null && entity is Character character)
                {
                    if (!character.isAlive && (!uncarried || character.carriedBy == null) && (path == null || character.blockedPathLinkedWithEntityId == 0 || character.blockedPathLinkedWithEntityId == path.GetSavedEntityId()))
                    {
                        dead.Add(character);
                    }
                }
            }

            return dead;
        }

        public void RefreshDeadBodyPile(Vector3 position)
        {
            var cellPos = StructuresTilemap.WorldToCell(position);
            var tilePos = StructuresTilemap.CellToWorld(cellPos);

            Collider2D[] objectsAtTile = Utils.GetObjectsAtSquare(tilePos, 1f, 1f);

            var existingPathblock = GetPathBlock(objectsAtTile);
            var deadBodies = CountDeadBodies(objectsAtTile, true, existingPathblock);

            if (deadBodies.Any())
            {
                if (existingPathblock == null)
                {
                    var go = CreateObject(blockedPathPrefab, new Vector3(tilePos.x + .5f, tilePos.y + .5f), Quaternion.identity, true);
                    ((BlockedPath)go.GetEntity()).SetCorpses(deadBodies);
                    pathBlockedPrefabs.Add(cellPos, (BlockedPath) go.GetEntity());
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
                    pathBlockedPrefabs.Remove(cellPos);
                }
            }
        }

        public void RemovePathfindingDeadBodyMarks()
        {
            foreach (var pair in pathBlockedPrefabs)
            {
                if(pair.Value != null)
                {
                    pair.Value.DeleteMe();
                }
            }

            pathBlockedPrefabs.Clear();
        }

        public void OnWaveChange(string s)
        {
            currentScenario.OnCommand(s);
        }
    }
}
