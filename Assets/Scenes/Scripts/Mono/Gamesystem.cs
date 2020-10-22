using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Data.Ai.Orchestrator;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Structures;
using Assets.Scenes.Scripts.Mono.Entities.Traps;
using Assets.Scenes.Scripts.Mono.Levels;
using Assets.Scenes.Scripts.Mono.Movement.ZP;
using Assets.Scenes.Scripts.Mono.Rooms;
using Assets.Scenes.Scripts.Util;
using FoW;
using Pathfinding;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Assets.Scenes.Scripts.Mono
{
    /// <summary>
    /// links to other objects
    /// </summary>
    public class Gamesystem : MonoBehaviour
    {
        public static Gamesystem Instance;

        public ILevel currentLevel;

        public GameObject commandMenu;

        public GameObject trapTriggersParent;

        // prefabs
        public GameObject woodenWallPrefab;
        public GameObject woodenDoor;
        public GameObject treePrefab;
        public GameObject lampPrefab;

        public GameObject arrowTrapPrefab;
        public GameObject spreadArrowTrap;
        public GameObject mudTrap;
        public GameObject wallSpikesTrap;
        public GameObject pushTrap;
        public GameObject zombieSpawnerPrefab;

        public GameObject zombiePrefab;
        public GameObject soldierPrefab;
        public GameObject soldierSmgPrefab;
        public GameObject soldierRiflePrefab;
        public GameObject soldierCrossbowPrefab;
        public GameObject workerPrefab;
        public GameObject zombieBaitPrefab;
        public GameObject infectedPrefab;
        public GameObject infectedRunnerPrefab;
        public GameObject infectedArmoredPrefab;
        public GameObject possessedPrefab;
        public GameObject shootingTargetPrefab;
        public GameObject ammoBox;
        public GameObject storageBox;
        public GameObject largeStorageBox;
        public GameObject largeWoodStorageBox;
        public GameObject largeCorpseStorageBox;
        public GameObject cctv;

        public GameObject woodResource;

        public GameObject blockedPathPrefab;

        public GameObject baracksRoomPrefab;
        public GameObject zombieStorageRoomPrefab;
        public GameObject resourceStorageRoomPrefab;

        private GameObject[] allPrefabs;
        public GameObject[] bloodPrefabs;

        public GameObject roomPlaceholder;
        public GameObject roomDeletePlaceholder;

        public GameObject lineDefault;

        public Tile grassTile;
        public Tile defaultRoomFloorTile;
        public Tile woodenFloorTile;
        public Tile sandPathFloorTile;
        public Tile stonePathFloorTile;
        public Tile concreteFloorTile;

        public Material spriteMaterial;
        public Material selectedMaterial;
        public Material unbuildableMaterial;
        public Material hoverSelectedMaterial;
        public Material deadMaterial;
        public Material lineMaterial;

        public GameObject trapTrigger;
        public GameObject trapTriggerChild;
        public GameObject trapTriggerCollider;

        // other
        public GamespaceCanvas GamespaceCanvas;
        public ContextMenuManager ContextMenuManager;
        public GameobjectSelector GameobjectSelector;
        public MapEditor MapEditor;
        public Gamestatus Status;
        public Gamesaver Gamesaver;
        public Gamesettings Gamesettings;
        public SoldierHolder SoldierHolder;
        public ActivityOrchestrator ActivityOrchestrator;
        public FogOfWarTeam FogOfWar;

        public Grid Grid;
        //public Tilemap TrapsTilemap; // tiles on top of structures - no colliders
        public Tilemap StructuresTilemap; // structures that cannot be walked on - eg. walls
        public Tilemap GroundTilemap; // walkable (grass, path, etc.)
        public Tilemap TerrainTilemap; // terrain elements that cannot be walked on - eg. rocks, tree
        public Tilemap CustomFloorsTilemap;

        public GridInformation GridInformation;

        public ZombieTraversalProvider ZombieTraversalProvider;
        public SoldierTraversalProvider SoldierTraversalProvider;

        public Queue<QueueJob> JobQueue = new Queue<QueueJob>();

        private Dictionary<Vector3Int, BlockedPath> pathBlockedPrefabs = new Dictionary<Vector3Int, BlockedPath>();
        public int maxDeadBodyCountBeforePathBlocked = 3;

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
            Gamesettings = GameObject.Find("Gamesettings").GetComponent<Gamesettings>();
            SoldierHolder = GetComponent<SoldierHolder>();
            ActivityOrchestrator = GameObject.Find("ActivityOrchestrator").GetComponent<ActivityOrchestrator>();
            FogOfWar = GameObject.Find("FogOfWar").GetComponent<FogOfWarTeam>();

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

                prefabsById.Add(prefab.GetEntity().prefabId, prefab);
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

        private bool initialEntitiesRegistered = false;

        public void Start()
        {
            // when started from editor, there might be some objects that weren't registered before
            if (!initialEntitiesRegistered)
            {
                foreach (var entity in GameobjectSelector.players)
                    RegisterObject(entity.gameObject, null, null);

                foreach (var entity in GameobjectSelector.zombies)
                    RegisterObject(entity.gameObject, null, null);

                foreach (var entity in GameobjectSelector.genericObjects.SelectMany(s => s.Value))
                    RegisterObject(entity.gameObject, null, null);

                foreach (var entity in GameobjectSelector.traps)
                    RegisterObject(entity.gameObject, null, null);

                foreach (var entity in GameobjectSelector.structures.SelectMany(s => s.Value))
                    RegisterObject(entity.gameObject, null, null);

                initialEntitiesRegistered = true;
            }
        }

        private bool hasWork = false;

        //TODO not used atm
        /*public void Update()
        {
            if (JobQueue.Any() && !hasWork)
            {
                var cor = JobQueue.Dequeue();

                hasWork = true;

                cor.Owner.StartCoroutine(Wrap(cor.Owner, cor.Coroutine));
            }
        }*/

        private IEnumerator Wrap(MonoBehaviour startObject, IEnumerator coroutine)
        {
            yield return startObject.StartCoroutine(coroutine);

            hasWork = false;
        }

        public Dropdown gameactionDropdown;

        public void GameAction(int index)
        {
            switch (index)
            {
                case 1:
                    ResetScene(null);
                    break;
                case 2:
                    Gamesettings.Load();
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

                    Instance.GameobjectSelector.references.Add(entity.GetSavedEntityId(), entity);
                }
            }
        }

        public Entity GetEntityById(long entityId)
        {
            var retValue = GameobjectSelector.references[entityId];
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

            GameobjectSelector.rooms.Add(room);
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
            currentLevel.OnCommand(s);
        }
    }

    public struct QueueJob
    {
        public MonoBehaviour Owner { get; set; }
        public IEnumerator Coroutine { get; set; }
    }

    public enum TileIds
    {
        Grass = 0,
        DefaultRoomTile = 1,
        WoodenFloor = 2,
        SandPathFloor = 3,
        StonePathFloor = 4,
        ConcreteFloor = 5
    }

    // evidence of IDs for setting
    public enum PrefabIds
    {
        WoodenWall = 1,
        ArrowTrap = 2,

        ZombieSpawner = 3,

        Zombie = 4,
        Possessed = 5,

        Soldier = 6,
        Worker = 7,

        Zombiebait = 8,
        WoodenDoor = 9,

        Tree = 10,
        Lamp = 11,

        ShootingTarget = 12,
        AmmoBox = 13,

        Infected = 14,
        InfectedRunner = 15,
        InfectedArmored = 16,

        StorageBox = 17,
        LargeStorageBox = 18,

        TreeResource = 19,
        StoneResource = 20,

        LargeWoodStorageBox = 21,
        LargeCorpseStorageBox = 22,

        Cctv = 23,
        BlockedPath = 24,

        SpreadArrowTrap = 25,
        MudTrap = 26,
        WallSpikesTrap = 27,
        PushTrap = 28
    }
}
