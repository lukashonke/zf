using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Structures;
using Assets.Scenes.Scripts.Mono.Entities.Traps;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;
using Entity = Assets.Scenes.Scripts.Mono.Entities.Entity;

namespace Assets.Scenes.Scripts.Mono
{
    public struct SavedTile
    {
        public Vector3Int pos;
        public TileType TileType;
        public Matrix4x4 matrix;
        //public Quaternion rotation;
    }

    /// <summary>
    /// handles saving and loading
    /// </summary>
    public class Gamesaver : MonoBehaviour
    {
        public static Gamesaver Instance;

        public void OnEnable()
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
                    var buildType = mapEditor.tileTypes.FirstOrDefault(m => m.tile == tilebase);
                    if (buildType != null) // can be built - save it
                    {
                        tiles.Add(new SavedTile
                        {
                            pos = localPlace, TileType = buildType, matrix = tilemap.GetTransformMatrix(pos)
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
                tilemap.SetTile(savedTile.pos, savedTile.TileType.tile);
                tilemap.SetTransformMatrix(savedTile.pos, savedTile.matrix);
            }
        }

        private void SaveObjects(ES3Settings settings, string groupName, IEnumerable list)
        {
            List<long> ids = new List<long>();

            foreach (object o in list)
            {
                var entity = (Entity) o;
                var key = entity.GetSavedEntityId();

                if (key == 0)
                {
                    Debug.LogError($"{o} has entity id 0. Why? Skipping save.");
                    continue;
                }

                ids.Add(key);

                ES3.Save($"{key}-pos", entity.gameObject.transform.position, settings);
                ES3.Save($"{key}-rot", entity.gameObject.transform.rotation, settings);
                ES3.Save($"{key}-prefabId", entity.prefabId, settings);
                ES3.Save($"{key}-data", o, settings);
            }

            ES3.Save(groupName, ids);
        }

        public void Save(string name)
        {
            var path = Path.Combine(Application.persistentDataPath, "Saves", $"{name}.dat");

            var selector = GameobjectSelector.Instance;
            var mapEditor = Gamesystem.Instance.MapEditor;

            var settings = new ES3Settings(ES3.Location.Cache);

            // tilemaps
            var grid = Gamesystem.Instance.Grid;

            SaveReferences(selector.structures);
            SaveReferences(selector.players);
            SaveReferences(selector.zombies);
            SaveReferences(selector.traps);
            SaveReferences(selector.genericObjects);

            //TODO save structures as prefabs, with HP, etc. - not as tiles
            SaveTilemap(Gamesystem.Instance.TerrainTilemap, "terrain", settings);
            SaveTilemap(Gamesystem.Instance.GroundTilemap, "ground", settings);

            SaveObjects(settings, "structures", selector.structures.ToList());
            SaveObjects(settings, "soldiers", selector.players.Where(p => p is Soldier).ToList());
            SaveObjects(settings, "workers", selector.players.Where(p => p is Worker).ToList());
            SaveObjects(settings, "zombies", selector.zombies.ToList());
            SaveObjects(settings, "traps", selector.traps.ToList());
            SaveObjects(settings, "other", selector.genericObjects.ToList());

            ES3.StoreCachedFile(settings);
        }

        private void LoadObjects<T>(ES3Settings settings, string groupName)
        {
            var ids = ES3.Load<System.Collections.Generic.List<long>>(groupName);

            foreach (long id in ids)
            {
                var prefabId = ES3.Load<int>($"{id}-prefabId", settings);
                var prefab = Gamesystem.Instance.GetPrefabById(prefabId);

                var go = Gamesystem.CreateObject(prefab, true, id);

                go.transform.position = ES3.Load<Vector3>($"{id}-pos", settings);
                go.transform.rotation = ES3.Load<Quaternion>($"{id}-rot", settings);
                ES3.LoadInto($"{id}-data", go.GetComponent<T>(), settings);
            }
        }

        private void ClearLevel()
        {
            var selector = GameobjectSelector.Instance;

            foreach (var structure in selector.structures.ToArray())
            {
                structure.DeleteMe();
            }
            selector.structures.Clear();

            foreach (var player in selector.players.ToArray())
            {
                player.DeleteMe();
            }
            selector.players.Clear();

            foreach (var obj in selector.zombies.ToArray())
            {
                obj.DeleteMe();
            }
            selector.zombies.Clear();

            foreach (var obj in selector.traps.ToArray())
            {
                obj.DeleteMe();
            }
            selector.traps.Clear();

            foreach (var obj in selector.genericObjects.ToArray())
            {
                obj.DeleteMe();
            }
            selector.genericObjects.Clear();

            Gamesystem.Instance.GameobjectSelector.references.Clear();
        }

        public void Load(string name)
        {
            ES3.CacheFile("SaveFile.es3");
            var settings = new ES3Settings(ES3.Location.Cache);

            var selector = GameobjectSelector.Instance;

            var path = Path.Combine(Application.persistentDataPath, "Saves", $"{name}.dat");

            ClearLevel();

            //Gamesystem.Instance.MapEditor.DeleteAllTiles(Gamesystem.Instance.StructuresTilemap);
            LoadTilemap(Gamesystem.Instance.TerrainTilemap, "terrain", settings);
            LoadTilemap(Gamesystem.Instance.GroundTilemap, "ground", settings);

            LoadObjects<Structure>(settings, "structures");
            LoadObjects<Soldier>(settings, "soldiers");
            LoadObjects<Worker>(settings, "workers");
            LoadObjects<Zombie>(settings, "zombies");
            LoadObjects<Trap>(settings, "traps");
            LoadObjects<Entity>(settings, "other");

            RestoreReferences(selector.structures);
            RestoreReferences(selector.players);
            RestoreReferences(selector.zombies);
            RestoreReferences(selector.traps);
            RestoreReferences(selector.genericObjects);
        }

        private void SaveReferences(IEnumerable objects)
        {
            foreach (var obj in objects)
            {
                (obj as Entity)?.SaveReferences();
            }
        }

        private void RestoreReferences(IEnumerable objects)
        {
            foreach (var obj in objects)
            {
                (obj as Entity)?.RestoreReferences();
            }
        }
    }
}
