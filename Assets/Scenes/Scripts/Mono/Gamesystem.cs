using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Traps;
using Assets.Scenes.Scripts.Mono.Movement.ZP;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;

namespace Assets.Scenes.Scripts.Mono
{
    /// <summary>
    /// links to other objects
    /// holds all traps
    /// some constants
    /// </summary>
    public class Gamesystem : MonoBehaviour
    {
        public static Gamesystem Instance;

        public uint PenaltyPerClaimedNode = 100; // TODO DELETE and use a const for perf reason
        public uint PenaltyReducePerClaimed = 100 * 10;

        public GamespaceCanvas GamespaceCanvas;
        public ContextMenuManager ContextMenuManager;
        public GameobjectSelector GameobjectSelector;
        public MapEditor MapEditor;
        public Gamestatus Status;

        public Tilemap TrapsTilemap; // tiles on top of structures - no colliders
        public Tilemap StructuresTilemap; // structures that cannot be walked on - eg. walls
        public Tilemap GroundTilemap; // walkable (grass, path, etc.)
        public Tilemap TerrainTilemap; // terrain elements that cannot be walked on - eg. rocks, tree

        public GridInformation GridInformation;

        public ZombieTraversalProvider ZombieTraversalProvider;
        public SoldierTraversalProvider SoldierTraversalProvider;

        public HashSet<Trap> Traps = new HashSet<Trap>();
        public Queue<QueueJob> Queue = new Queue<QueueJob>();

        public void Awake()
        {
            Instance = this;

            ZombieTraversalProvider = new ZombieTraversalProvider();
            SoldierTraversalProvider = new SoldierTraversalProvider();

            GamespaceCanvas = GameObject.Find("GamespaceCanvas").GetComponent<GamespaceCanvas>();
            ContextMenuManager = GameObject.Find("ContextMenuManager").GetComponent<ContextMenuManager>();
            GameobjectSelector = GameObject.Find("GameobjectSelector").GetComponent<GameobjectSelector>();
            MapEditor = GameObject.Find("MapEditor").GetComponent<MapEditor>();
            Status = GameObject.Find("Gamestatus").GetComponent<Gamestatus>();

            StructuresTilemap = GameObject.Find("Structures").GetComponent<Tilemap>();
            TrapsTilemap = GameObject.Find("Traps").GetComponent<Tilemap>();
            GroundTilemap = GameObject.Find("Ground").GetComponent<Tilemap>();
            TerrainTilemap = GameObject.Find("Terrain").GetComponent<Tilemap>();
            GridInformation = GameObject.Find("Grid").GetComponent<GridInformation>();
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

            if (EventSystem.current.currentSelectedGameObject != null)
            {
                return true;
            }

            return false;
        }

        public void Start()
        {

        }

        private bool hasWork = false;

        public void Update()
        {
            if (Queue.Any() && !hasWork)
            {
                var cor = Queue.Dequeue();

                hasWork = true;

                cor.Owner.StartCoroutine(Wrap(cor.Owner, cor.Coroutine));
            }
        }

        private IEnumerator Wrap(MonoBehaviour startObject, IEnumerator coroutine)
        {
            yield return startObject.StartCoroutine(coroutine);

            hasWork = false;
        }
    }

    public struct QueueJob
    {
        public MonoBehaviour Owner { get; set; }
        public IEnumerator Coroutine { get; set; }
    }
}
