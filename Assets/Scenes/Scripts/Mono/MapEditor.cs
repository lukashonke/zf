using System;
using System.Collections;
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
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

namespace Assets.Scenes.Scripts.Mono
{
    public class BuildType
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
        private bool IsBuildEnabled = false;
        private bool IsSpawnEnabled = false;

        private int buildType;
        private int spawnType;

        public BuildType[] buildsTypes;
        public SpawnType[] spawnTypes;

        public Dropdown spawnDropdown;
        public Dropdown buildDropdown;

        void Awake()
        {
            
        }

        private void Start()
        {
            spawnTypes = new SpawnType[]
            {
                new SpawnType{ order = 0, name = "Zombie", prefab = Gamesystem.Instance.zombiePrefab },
                new SpawnType{ order = 1, name = "Soldier", prefab = Gamesystem.Instance.soldierPrefab },
                new SpawnType{ order = 2, name = "Zombie Bait", prefab = Gamesystem.Instance.zombieBaitPrefab },
                new SpawnType{ order = 3, name = "Worker", prefab = Gamesystem.Instance.workerPrefab },
                new SpawnType{ order = 4, name = "Possessed", prefab = Gamesystem.Instance.possessedPrefab },
            };

            buildsTypes = new BuildType[]
            {
                new BuildType{ order = 0, name = "Stone wall", tile = Gamesystem.Instance.stoneWallTile, tilemap = Gamesystem.Instance.StructuresTilemap },
                new BuildType{ order = 1, name = "Wood wall", tile = Gamesystem.Instance.woodenWallTile, tilemap = Gamesystem.Instance.StructuresTilemap},
                new BuildType{ order = 2, name = "Arrow trap", tile = Gamesystem.Instance.arrowTrapTile, tilemap = Gamesystem.Instance.TrapsTilemap },
                new BuildType{ order = 3, name = "Zombie hole", tile = Gamesystem.Instance.zombieSpawnerTile, tilemap = Gamesystem.Instance.StructuresTilemap },
            };

            if (spawnDropdown != null)
            {
                spawnDropdown.options = spawnTypes.Select(s => new Dropdown.OptionData(s.name)).ToList();
            }

            if (buildDropdown != null)
            {
                buildDropdown.options = buildsTypes.Select(s => new Dropdown.OptionData(s.name)).ToList();
            }
        }

        /*private void UpdatePathfinding(Tilemap tilemap, Vector3Int posInt)
        {
            var xpos = tilemap.CellToWorld(posInt);
            var bounds = new Bounds(xpos, new Vector3(2, 2));

            Debug.DrawLine(xpos, xpos + new Vector3(2, 2));

            AstarPath.active.UpdateGraphs(bounds);
        }*/

        private void PlaceTile(Tilemap tilemap, Tile tile, Vector3Int posInt)
        {
            tilemap.SetTile(posInt, tile);

            //UpdatePathfinding(tilemap, posInt);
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

        private void RemoveTile(Vector3Int posInt, Tilemap tilemap)
        {
            tilemap.SetTile(posInt, null);
        }

        public void Update()
        {
            if (Gamesystem.Instance.MouseOverUi()) return;

            if (IsSpawnEnabled)
            {
                var toSpawn = spawnTypes.First(s => s.order == spawnType);
                var pos = Utils.GetMousePosition();

                if (Input.GetMouseButtonDown(0))
                {
                    SpawnObject(pos, toSpawn.prefab);
                }
                else if (Input.GetMouseButtonDown(1))
                {
                    var colliders = Physics2D.OverlapCircleAll(pos, .5f);

                    foreach (Collider2D collider1 in colliders)
                    {
                        var entity = collider1.gameObject.GetEntity();

                        if (entity is Character && !(entity is Trap))
                        {
                            entity.DeleteMe();
                        }
                    }
                }
            }
            else if (IsBuildEnabled)
            {
                var build = buildsTypes.First(t => t.order == buildType);

                var tilemap = build.tilemap;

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
                    PlaceTile(tilemap, build.tile, posInt);
                    update = true;
                }
                else if (Input.GetMouseButtonDown(1))
                {
                    RemoveTile(posInt, tilemap);
                    update = true;
                }

                if (update)
                {
                    var xpos = tilemap.CellToWorld(posInt);
                    var bounds = new Bounds(xpos, new Vector3(1, 1));

                    
                    //var newTile = currentTilemap.GetTile(posInt) as Tile;
                    StartCoroutine(UpdatePathfinding(bounds));
                }
            }
        }

        private IEnumerator UpdatePathfinding(Bounds bounds)
        {
            yield return new WaitForEndOfFrame();
            AstarPath.active.UpdateGraphs(bounds);
        }

        public void OnSpawnTypeChanged(int value)
        {
            spawnType = value;
        }

        public void OnSpawnChange(bool value)
        {
            IsSpawnEnabled = value;

            if (IsBuildEnabled)
            {
                GameObject.Find("BuildModeToggle").GetComponent<Toggle>().isOn = false;
                IsBuildEnabled = false;
            }

            if (IsSpawnEnabled)
            {
                Time.timeScale = 0;
            }
            else
            {
                Time.timeScale = 1;
            }
        }

        public void SelectZombieChange(bool val)
        {
            Gamesystem.Instance.GameobjectSelector.ClearSelected();
            Gamesystem.Instance.GameobjectSelector.isSelectingZombies = val;
        }

        public void OnBuildTypeChanged(int value)
        {
            buildType = value;
        }

        public void OnBuildChange(bool value)
        {
            IsBuildEnabled = value;

            if (IsSpawnEnabled)
            {
                GameObject.Find("SpawnModeToggle").GetComponent<Toggle>().isOn = false;
                IsSpawnEnabled = false;
            }

            if (IsBuildEnabled)
            {
                Time.timeScale = 0;
            }
            else
            {
                Time.timeScale = 1;
            }
        }

        public bool IsEnabled()
        {
            return IsBuildEnabled || IsSpawnEnabled;
        }

        public void DeleteAllTiles()
        {
            DeleteAllTiles(Gamesystem.Instance.TrapsTilemap);
            DeleteAllTiles(Gamesystem.Instance.StructuresTilemap);
        }

        public void DeleteAllTiles(Tilemap tilemap)
        {
            foreach (var pos in tilemap.cellBounds.allPositionsWithin)
            {   
                Vector3Int localPlace = new Vector3Int(pos.x, pos.y, pos.z);
                var tilebase = tilemap.GetTile(localPlace);
                if (tilebase != null)
                {
                    tilemap.SetTile(localPlace, null);
                }
            }
        }
    }
}
