using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common.Attributes;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Newtonsoft.Json;
using UnityEngine;
using Entity = Assets._ProjectGama.Scripts.Mono.Entities.Entity;

namespace Assets._ProjectGama.Scripts.Mono
{
    /// <summary>
    /// handles saving and loading of game
    /// </summary>
    public class Gamesaver : MonoBehaviour
    {
        public static Gamesaver Instance;

        private JsonSerializerSettings jsonSettings = new JsonSerializerSettings
        {
            TypeNameHandling = TypeNameHandling.All,
        };

        public void OnEnable()
        {
            Instance = this;
        }

        /// <summary>
        /// save game to file
        /// </summary>
        public void Save(string name)
        {
            var path = Path.Combine(Application.persistentDataPath, "Saves", $"{name}.dat");

            var selector = GameobjectHolder.Instance;
            var mapEditor = Gamesystem.Instance.MapEditor;
            var grid = Gamesystem.Instance.Grid;

            var settings = new ES3Settings(ES3.Location.Cache);

            // save references - all object references are stored as ID (long) references
            SaveReferences(selector.structures.SelectMany(s => s.Value));
            SaveReferences(selector.soldiers);
            SaveReferences(selector.workers);
            SaveReferences(selector.zombies);
            SaveReferences(selector.traps);
            SaveReferences(selector.genericObjects.SelectMany(s => s.Value));
            SaveReferences(selector.rooms);
            SaveReferences(selector.constructionEntities);

            //TODO SAVE resourceEntities collection
            //SaveTilemap(Gamesystem.Instance.TerrainTilemap, "terrain", settings);
            //SaveTilemap(Gamesystem.Instance.GroundTilemap, "ground", settings);
            
            //TODO vyuzit Object.GetInstanceId kde Object je prefab pro ulozeni presne reference na prefab?

            SaveObjects(settings, "structures", selector.structures.SelectMany(s => s.Value).ToList());
            SaveObjects(settings, "soldiers", selector.soldiers.Where(p => p is Soldier).ToList());
            SaveObjects(settings, "workers", selector.workers.Where(p => p is Worker).ToList());
            SaveObjects(settings, "zombies", selector.zombies.ToList());
            SaveObjects(settings, "traps", selector.traps.ToList());
            SaveObjects(settings, "other", selector.genericObjects.SelectMany(s => s.Value).ToList());
            SaveRooms(settings, selector.rooms.ToList());
            SaveCustomFloors(settings);

            foreach (var kp in Gamesystem.Instance.Status.resources)
            {
                ES3.Save(kp.Key.ToString(), kp.Value, settings);
            }

            ES3.StoreCachedFile(settings);
        }

        /// <summary>
        /// load game from file
        /// </summary>
        public void Load(string name)
        {
            ES3.CacheFile("SaveFile.es3");
            var settings = new ES3Settings(ES3.Location.Cache);

            var selector = GameobjectHolder.Instance;

            var path = Path.Combine(Application.persistentDataPath, "Saves", $"{name}.dat");

            ClearLevel();

            //TODO znicit graf a prekreslit odznovu

            //Gamesystem.Instance.MapEditor.DeleteAllTiles(Gamesystem.Instance.StructuresTilemap);
            //LoadTilemap(Gamesystem.Instance.TerrainTilemap, "terrain", settings);
            //LoadTilemap(Gamesystem.Instance.GroundTilemap, "ground", settings);

            LoadObjects<Structure>(settings, "structures");
            LoadObjects<Soldier>(settings, "soldiers");
            LoadObjects<Worker>(settings, "workers");
            LoadObjects<Zombie>(settings, "zombies");
            LoadObjects<Trap>(settings, "traps");
            LoadObjects<Entity>(settings, "other");
            LoadRooms(settings);
            LoadCustomFloors(settings);

            foreach (Entity val in GameobjectHolder.Instance.references.Values)
            {
                RestoreProperty(val);
            }

            RestoreReferences(selector.structures);
            RestoreReferences(selector.soldiers);
            RestoreReferences(selector.workers);
            RestoreReferences(selector.zombies);
            RestoreReferences(selector.traps);
            RestoreReferences(selector.genericObjects);
            RestoreReferences(selector.rooms);
            RestoreReferences(selector.constructionEntities);

            // TODO are gridnodes refreshed?
            AstarPath.active.Scan();

            Gamesystem.Instance.Status.InitializeReferences();

            foreach (GameResource value in Enum.GetValues(typeof(GameResource)))
            {
                Gamesystem.Instance.Status.resources[value] = ES3.Load<int>(value.ToString(), settings);
            }
        }

        private void SaveRooms(ES3Settings settings, List<Room> rooms)
        {
            List<long> ids = new List<long>();

            foreach (Room room in rooms)
            {
                var key = room.GetEntityId();

                ES3.Save($"{key}-pos", room.gameObject.transform.position, settings);
                ES3.Save($"{key}-roomType", (int)room.GetRoomType(), settings);

                // serialize main object into json
                var json = JsonConvert.SerializeObject(room, jsonSettings);
                ES3.Save($"{key}-data", json, settings);

                ids.Add(key);
            }

            ES3.Save("rooms", ids);
        }

        private void SaveObjects(ES3Settings settings, string groupName, IEnumerable list)
        {
            List<long> ids = new List<long>();

            foreach (object o in list)
            {
                var entity = (Entity) o;
                var key = entity.GetEntityId();


                if (key == 0)
                {
                    Debug.LogError($"{o} has entity id 0. Why? Skipping save.");
                    continue;
                }

                SaveProperty(o);

                ids.Add(key);

                ES3.Save($"{key}-pos", entity.gameObject.transform.position, settings);
                ES3.Save($"{key}-rot", entity.gameObject.transform.rotation, settings);
                ES3.Save($"{key}-prefabId", (int)entity.prefabId, settings);

                // serialize main object into json
                var json = JsonConvert.SerializeObject(o, jsonSettings);
                ES3.Save($"{key}-data", json, settings);
            }

            ES3.Save(groupName, ids);
        }

        private void SaveCustomFloors(ES3Settings settings)
        {
            ES3.Save("customfloor", Gamesystem.Instance.GameobjectHolder.customFloors, settings);
        }

        private void LoadCustomFloors(ES3Settings settings)
        {
            Dictionary<Vector3Int, int> ids = ES3.Load<Dictionary<Vector3Int, int>>("customfloor");

            var tilemap = Gamesystem.Instance.CustomFloorsTilemap;
            foreach (var grouping in ids.GroupBy(t => t.Value))
            {
                var tile = Gamesystem.Instance.GetTileById(grouping.Key);

                foreach (var kp in grouping)
                {
                    tilemap.SetTile(kp.Key, tile);    
                }
            }
        }

        private void LoadRooms(ES3Settings settings)
        {
            List<long> ids = ES3.Load<List<long>>("rooms");

            foreach (long id in ids)
            {
                var roomType = (RoomType)ES3.Load<int>($"{id}-roomType", settings);

                var go = Gamesystem.Instance.MapEditor.CreateNewRoom(roomType, new Vector3Int[0]);

                if (go != null)
                {
                    ES3.Save($"{id}-pos", go.gameObject.transform.position, settings);

                    var json = ES3.Load<string>($"{id}-data", settings);
                    JsonConvert.PopulateObject(json, go.GetComponent<Room>(), jsonSettings);

                    go.GetComponent<Room>().Reinitialize();
                }
            }
        }

        private void LoadObjects<T>(ES3Settings settings, string groupName)
        {
            var ids = ES3.Load<System.Collections.Generic.List<long>>(groupName);

            foreach (long id in ids)
            {
                var prefabId = ES3.Load<int>($"{id}-prefabId", settings);
                
                //TODO use GetPrefabByInstanceId?
                var prefab = Gamesystem.Instance.GetPrefabById(prefabId);

                var go = Gamesystem.CreateObject(prefab, true, id);

                go.transform.position = ES3.Load<Vector3>($"{id}-pos", settings);
                go.transform.rotation = ES3.Load<Quaternion>($"{id}-rot", settings);

                var json = ES3.Load<string>($"{id}-data", settings);

                var comp = go.GetComponentInChildren<T>();
                JsonConvert.PopulateObject(json, comp, jsonSettings);
            }
        }

        private void SaveProperty(object owner)
        {
            var fields = owner.GetType().GetFields().ToList();
            //var types = owner.GetType().Assembly.GetTypes().Where(t => t.IsSubclassOf(owner.GetType())).ToList();
            //var allProperties = owner.GetType().Assembly.GetTypes().Where(t => t.IsSubclassOf(owner.GetType())).SelectMany(t => t.GetFields()).ToList();
            var properties = fields.Where(prop => Attribute.IsDefined(prop, typeof(StoreEntityReferenceUsingAttribute)));

            foreach (var property in properties)
            {
                var entityValue = property.GetValue(owner) as Entity;

                if (entityValue != null)
                {
                    var entityValueId = entityValue.entityId;

                    var referencePropertyName = ((StoreEntityReferenceUsingAttribute) Attribute.GetCustomAttribute(property, typeof(StoreEntityReferenceUsingAttribute))).referencePropertyName;
                    var referenceProperty = owner.GetType().GetField(referencePropertyName);

                    if (referenceProperty.FieldType == typeof(long))
                    {
                        referenceProperty.SetValue(owner, entityValueId);
                    }
                    //TODO support for collections
                }
            }
        }

        private void RestoreProperty(object owner)
        {
            var properties = owner.GetType().GetFields().Where(prop => Attribute.IsDefined(prop, typeof(StoreEntityReferenceUsingAttribute)));

            foreach (var property in properties)
            {
                var referencePropertyName = ((StoreEntityReferenceUsingAttribute) Attribute.GetCustomAttribute(property, typeof(StoreEntityReferenceUsingAttribute))).referencePropertyName;
                var referenceProperty = owner.GetType().GetField(referencePropertyName);

                if (referenceProperty.FieldType == typeof(long))
                {
                    long value = (long) referenceProperty.GetValue(owner);

                    if (value > 0)
                    {
                        property.SetValue(owner, Gamesystem.Instance.GetEntityById(value));
                    }
                    //TODO support for collections
                }
            }
        }

        private void ClearLevel()
        {
            var selector = GameobjectHolder.Instance;

            foreach (var structure in selector.structures.SelectMany(s => s.Value).ToArray())
            {
                structure.DeleteMe();
            }
            selector.structures.Clear();

            foreach (var player in selector.soldiers.ToArray())
            {
                player.DeleteMe();
            }
            selector.soldiers.Clear();

            foreach (var player in selector.workers.ToArray())
            {
                player.DeleteMe();
            }
            selector.workers.Clear();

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

            foreach (var obj in selector.genericObjects.SelectMany(s =>s.Value).ToArray())
            {
                obj.DeleteMe();
            }
            selector.genericObjects.Clear();

            foreach (var room in selector.rooms.ToArray())
            {
                room.UnregisterRoom();
            }
            selector.rooms.Clear();

            foreach (var kp in selector.customFloors.ToArray())
            {
                Gamesystem.Instance.CustomFloorsTilemap.SetTile(kp.Key, null);
            }
            selector.customFloors.Clear();

            Gamesystem.Instance.RemoveAllBlockedPaths();

            Gamesystem.Instance.GameobjectHolder.references.Clear();
        }

        private void SaveReferences(IEnumerable objects)
        {
            foreach (var obj in objects)
            {
                if (obj is Entity entity)
                {
                    entity.SaveReferences();
                }
                else if(obj is Room room)
                {
                    room.SaveReferences();
                }
                else if (obj is ConstructionEntity eEntity)
                {
                    eEntity.SaveReferences();
                }
            }
        }

        private void RestoreReferences(IEnumerable objects)
        {
            foreach (var obj in objects)
            {
                if (obj is Entity entity)
                {
                    entity.RestoreReferences();
                }
                else if (obj is Room room)
                {
                    room.RestoreReferences();
                }
                else if (obj is ConstructionEntity eEntity)
                {
                    eEntity.RestoreReferences();
                }
            }
        }

        /*[Obsolete("saving tilemaps was replaced by saving and restoring gameobjects")]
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

        [Obsolete("saving tilemaps was replaced by saving and restoring gameobjects")]
        private void LoadTilemap(Tilemap tilemap, string name, ES3Settings settings)
        {
            List<SavedTile> tiles = ES3.Load<List<SavedTile>>($"tilemap-{name}", settings);

            foreach (SavedTile savedTile in tiles)
            {
                tilemap.SetTile(savedTile.pos, savedTile.TileType.tile);
                tilemap.SetTransformMatrix(savedTile.pos, savedTile.matrix);
            }
        }*/
    }
}
