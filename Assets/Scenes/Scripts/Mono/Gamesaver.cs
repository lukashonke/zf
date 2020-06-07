using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Traps;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets.Scenes.Scripts.Mono
{
    public struct SavedTile
    {
        public Vector3Int pos;
        public BuildType buildType;
        public Matrix4x4 matrix;
        //public Quaternion rotation;
    }

    /// <summary>
    /// handles saving and loading
    /// </summary>
    public class Gamesaver : MonoBehaviour
    {
        public static Gamesaver Instance;

        void Awake()
        {
            Instance = this;
        }

        private void SaveTilemap(Tilemap tilemap, string name, ES3Settings settings)
        {
            var mapEditor = Gamesystem.Instance.MapEditor;

            List<SavedTile> tiles = new List<SavedTile>();

            foreach (var pos in tilemap.cellBounds.allPositionsWithin)
            {   
                Vector3Int localPlace = new Vector3Int(pos.x, pos.y, pos.z);
                var tilebase = tilemap.GetTile(localPlace);
                if (tilebase != null)
                {
                    var buildType = mapEditor.buildsTypes.FirstOrDefault(m => m.tile == tilebase);
                    if (buildType != null) // can be built - save it
                    {
                        tiles.Add(new SavedTile
                        {
                            pos = localPlace, buildType = buildType, matrix = tilemap.GetTransformMatrix(pos)
                        });
                    }
                }
            }

            ES3.Save($"tilemap-{name}", tiles, settings);
        }

        private void LoadTilemap(Tilemap tilemap, string name, ES3Settings settings)
        {
            List<SavedTile> tiles = ES3.Load<List<SavedTile>>($"tilemap-{name}", settings);

            foreach (SavedTile savedTile in tiles)
            {
                tilemap.SetTile(savedTile.pos, savedTile.buildType.tile);
                tilemap.SetTransformMatrix(savedTile.pos, savedTile.matrix);
            }
        }

        public void Save(string name)
        {
            var path = Path.Combine(Application.persistentDataPath, "Saves", $"{name}.dat");

            var selector = GameobjectSelector.Instance;
            var mapEditor = Gamesystem.Instance.MapEditor;

            var settings = new ES3Settings(ES3.Location.Cache);

            // tilemaps
            var grid = Gamesystem.Instance.Grid;

            SaveTilemap(Gamesystem.Instance.StructuresTilemap, "structures", settings);
            SaveTilemap(Gamesystem.Instance.TrapsTilemap, "traps", settings);
            SaveTilemap(Gamesystem.Instance.TerrainTilemap, "terrain", settings);
            //SaveTilemap(Gamesystem.Instance.GroundTilemap, "ground", settings);

            //HOW To save trap rotations? TODO

            // soldiers
            var soldierIds = selector.players.Where(p => p is Soldier).Select(p => p.GetSaveId()).ToList();
            ES3.Save("soldiers", soldierIds);
            foreach (var soldier in selector.players.Where(p => p is Soldier).Cast<Soldier>())
            {
                var key = soldier.GetSaveId().ToString();

                ES3.Save($"{key}-pos", soldier.gameObject.transform.position, settings);
                ES3.Save($"{key}-rot", soldier.gameObject.transform.rotation, settings);
                ES3.Save($"{key}-data", soldier, settings);
            }

            // workers
            var workerIds = selector.players.Where(p => p is Worker).Select(p => p.GetSaveId()).ToList();
            ES3.Save("workers", workerIds);
            foreach (var worker in selector.players.Where(p => p is Worker).Cast<Worker>())
            {
                var key = worker.GetSaveId().ToString();

                ES3.Save($"{key}-pos", worker.gameObject.transform.position, settings);
                ES3.Save($"{key}-rot", worker.gameObject.transform.rotation, settings);
                ES3.Save($"{key}-data", worker, settings);
            }

            // zombies
            var zombieIds = selector.zombies.Where(p => p is Zombie).Select(p => p.GetSaveId()).ToList();
            ES3.Save("zombies", zombieIds);
            foreach (var zombie in selector.zombies.Where(p => p is Zombie).Cast<Zombie>())
            {
                var key = zombie.GetSaveId().ToString();

                ES3.Save($"{key}-pos", zombie.gameObject.transform.position, settings);
                ES3.Save($"{key}-rot", zombie.gameObject.transform.rotation, settings);
                ES3.Save($"{key}-data", zombie, settings);
            }

            // traps
            var trapIds = selector.Traps.Where(t => t is Trap).Select(t => t.GetSaveId()).ToList();
            ES3.Save("traps", trapIds);
            foreach (Trap trap in selector.Traps.Where(t => t is Trap))
            {
                var key = trap.GetSaveId().ToString();

                ES3.Save($"{key}-pos", trap.gameObject.transform.position, settings);
                ES3.Save($"{key}-rot", trap.gameObject.transform.rotation, settings);
                ES3.Save($"{key}-data", trap, settings);
            }

            ES3.StoreCachedFile(settings);
        }

        public void Load(string name)
        {
            ES3.CacheFile("SaveFile.es3");
            var settings = new ES3Settings(ES3.Location.Cache);

            var path = Path.Combine(Application.persistentDataPath, "Saves", $"{name}.dat");

            LoadTilemap(Gamesystem.Instance.StructuresTilemap, "structures", settings);
            LoadTilemap(Gamesystem.Instance.TrapsTilemap, "traps", settings);
            LoadTilemap(Gamesystem.Instance.TerrainTilemap, "terrain", settings);
            //LoadTilemap(Gamesystem.Instance.GroundTilemap, "ground", settings);

            // soldiers
            var soldierIds = ES3.Load<System.Collections.Generic.List<int>>("soldiers");
            foreach (var key in soldierIds)
            {
                var soldierGo = Instantiate(Gamesystem.Instance.soldierPrefab);
                soldierGo.transform.position = ES3.Load<Vector3>($"{key}-pos", settings);
                soldierGo.transform.rotation = ES3.Load<Quaternion>($"{key}-rot", settings);
                ES3.LoadInto($"{key}-data", soldierGo.GetComponent<Soldier>(), settings);
            }

            //worker
            var workerIds = ES3.Load<System.Collections.Generic.List<int>>("workers");
            foreach (var key in workerIds)
            {
                var workerGo = Instantiate(Gamesystem.Instance.workerPrefab);
                workerGo.transform.position = ES3.Load<Vector3>($"{key}-pos", settings);
                workerGo.transform.rotation = ES3.Load<Quaternion>($"{key}-rot", settings);
                ES3.LoadInto($"{key}-data", workerGo.GetComponent<Worker>(), settings);

                var workerData = workerGo.GetComponent<Worker>();


            }

            // zombies
            var zombieIds = ES3.Load<System.Collections.Generic.List<int>>("zombies");
            foreach (var key in zombieIds)
            {
                var zombieGo = Instantiate(Gamesystem.Instance.zombiePrefab);
                zombieGo.transform.position = ES3.Load<Vector3>($"{key}-pos", settings);
                zombieGo.transform.rotation = ES3.Load<Quaternion>($"{key}-rot", settings);
                ES3.LoadInto($"{key}-data", zombieGo.GetComponent<Zombie>(), settings);

                var data = zombieGo.GetComponent<Zombie>();
            }

            var trapIds = ES3.Load<System.Collections.Generic.List<int>>("traps");
            foreach (var key in trapIds)
            {
                //TODO restore traps as gameobjects, not tiles?
            }
        }
    }
}
