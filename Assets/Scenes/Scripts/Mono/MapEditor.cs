using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Traps;
using Assets.Scenes.Scripts.Util;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;

namespace Assets.Scenes.Scripts.Mono
{
    public class MapEditor : MonoBehaviour
    {
        private static bool IsBuildEnabled = false;
        private static bool IsSpawnEnabled = false;

        public Tile stoneWallTile;
        public Tile woodenWallTile;
        public Tile arrowTile;
        public Tile monsterSpawnerTile;

        public GameObject zombieTest;
        public GameObject playerTest;

        private int buildType;
        private int spawnType;

        public Tilemap structuresTilemap;
        public Tilemap terrainTilemap;
        public Tilemap trapTilemap;

        enum BuildType
        {
            StoneWall = 0,
            WoodenWall = 1,
            ArrowTrap = 2,
            ZombieSpawner = 3
        }

        enum SpawnType
        {
            ZombieTest = 0,
            PlayerTest = 1
        }

        private void Start()
        {
            if (structuresTilemap == null)
            {
                terrainTilemap = GameObject.Find("Terrain").GetComponent<Tilemap>();
                structuresTilemap = GameObject.Find("Structures").GetComponent<Tilemap>();
                trapTilemap = GameObject.Find("Traps").GetComponent<Tilemap>();
            }
        }

        private void PlaceTile(Tilemap tilemap, Tile tile, Vector3Int posInt)
        {
            tilemap.SetTile(posInt, tile);
        }

        private void SpawnObject(Vector3 pos, GameObject prefab)
        {
            Instantiate(prefab, pos, Quaternion.identity);
        }

        private void PlaceTrap(Tilemap tilemap, Vector3Int posInt, Tile tile)
        {
            // TODO can only place on player constructed
            tilemap.SetTile(posInt, tile);
        }

        private void RemoveTile(Vector3Int posInt)
        {
            structuresTilemap.SetTile(posInt, null);
            trapTilemap.SetTile(posInt, null);
            terrainTilemap.SetTile(posInt, null);
        }

        private Tilemap GetTilemap(int tileType)
        {
            switch (tileType)
            {
                case (int)BuildType.StoneWall:
                    return terrainTilemap;
                case (int)BuildType.WoodenWall:
                    return structuresTilemap;
                case (int)BuildType.ArrowTrap:
                    return trapTilemap;
                case (int)BuildType.ZombieSpawner:
                    return structuresTilemap;
                default:
                    return null;
            }
        }

        public void Update()
        {
            if (Gamesystem.Instance.MouseOverUi()) return;

            if (IsSpawnEnabled)
            {
                var pos = Utils.GetMousePosition();

                if (Input.GetMouseButtonDown(0))
                {
                    switch (spawnType)
                    {
                        case (int)SpawnType.ZombieTest:
                            SpawnObject(pos, zombieTest);
                            break;
                        case (int)SpawnType.PlayerTest:
                            SpawnObject(pos, playerTest);
                            break; 
                    }
                }
                else if (Input.GetMouseButtonDown(1))
                {
                    var colliders = Physics2D.OverlapCircleAll(pos, 1f);

                    foreach (Collider2D collider1 in colliders)
                    {
                        var entity = collider1.gameObject.GetEntity();

                        if (entity is Character && !(entity is Trap))
                        {
                            GameObject.Destroy(entity.gameObject);
                        }
                    }
                }
            }
            else if (IsBuildEnabled)
            {
                var tilemap = GetTilemap(buildType);

                var pos = Utils.GetMousePosition();
                var posInt = tilemap.WorldToCell(pos);

                var tile = tilemap.GetTile(posInt) as Tile;

                var information = tilemap.layoutGrid.gameObject.GetComponent<GridInformation>();

                if (tile != null)
                {
                    /*
                     information.SetPositionProperty(posInt, "color", Color.blue);
                    //tile.color = Color.blue;
                    tilemap.SetTileFlags(posInt, TileFlags.None);
                    tilemap.SetTile(posInt, tile);
                    var obj = tilemap.GetInstantiatedObject(posInt);
                    */
                }

                bool update = false;

                if (Input.GetMouseButtonDown(0))
                {
                    switch (buildType)
                    {
                        case (int)BuildType.StoneWall:
                            PlaceTile(tilemap, stoneWallTile, posInt);
                            update = true;
                            break;
                        case (int)BuildType.WoodenWall:
                            PlaceTile(tilemap, woodenWallTile, posInt);
                            update = true;
                            break;
                        case (int)BuildType.ArrowTrap:
                            PlaceTrap(tilemap, posInt, arrowTile);
                            update = true;
                            break;
                        case (int)BuildType.ZombieSpawner:
                            PlaceTrap(tilemap, posInt, monsterSpawnerTile);
                            update = true;
                            break;
                    }
                }
                else if (Input.GetMouseButtonDown(1))
                {
                    RemoveTile(posInt);
                    update = true;
                }

                if (update)
                {
                    var xpos = tilemap.CellToWorld(posInt);
                    var bounds = new Bounds(xpos, new Vector3(1, 1));

                    //var newTile = currentTilemap.GetTile(posInt) as Tile;
                    AstarPath.active.UpdateGraphs(bounds);
                }
            }
        }

        public void OnSpawnTypeChanged(int value)
        {
            spawnType = value;
        }

        public void OnSpawnChange(bool value)
        {
            IsSpawnEnabled = value;

            if (IsSpawnEnabled)
            {
                Time.timeScale = 0;
            }
            else
            {
                Time.timeScale = 1;
            }
        }

        public void OnBuildTypeChanged(int value)
        {
            buildType = value;
        }

        public void OnBuildChange(bool value)
        {
            IsBuildEnabled = value;

            if (IsBuildEnabled)
            {
                Time.timeScale = 0;
            }
            else
            {
                Time.timeScale = 1;
            }
        }

        public static bool IsEnabled()
        {
            return IsBuildEnabled || IsSpawnEnabled;
        }
    }
}
