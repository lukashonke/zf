using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.PrefabVariants;
using Assets._ProjectGama.Scripts.Util;
using InsaneScatterbrain.ScriptGraph;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets._ProjectGama.Scripts.Mono.Scenarios
{
    public class MapgenSceneSettings : MonoBehaviour
    {
        public ScriptGraphRunner mapGenGraphRunner;

        public bool generateOnStart;
        
        public void GenerateMapGenTilemap()
        {
            if (mapGenGraphRunner != null)
            {
                mapGenGraphRunner.Run();
            }
        }
        
        public bool processOnStart = false;
        
        public bool hideTilemapOnStart = false;
        
        private List<GameObject> spawnedObjects = new List<GameObject>();

        public void Awake()
        {
            if (generateOnStart)
            {
                GenerateMapGenTilemap();
            }
            
            if (processOnStart)
            {
                ProcessMapGenTilemap();
                ClearMapGenTilemap();
            }

            if (hideTilemapOnStart)
            {
                Gamesystem.Instance.MapGenTilemap.gameObject.GetComponent<TilemapRenderer>().enabled = false;
            }

            Gamesystem.Instance.MapGenTilemap.enabled = false;
        }

        public void ProcessMapGenTilemap()
        {
            spawnedObjects = MapGenUtils.ProcessTilemap(Gamesystem.Instance.MapGenTilemap);
        }
        
        public void ToggleMapGenTilemap()
        {
            Gamesystem.Instance.MapGenTilemap.gameObject.GetComponent<TilemapRenderer>().enabled =
                !Gamesystem.Instance.MapGenTilemap.gameObject.GetComponent<TilemapRenderer>().enabled;
        }

        public void ClearGeneratedGameobjects()
        {
            if (spawnedObjects == null) return;
            
            foreach (GameObject spawnedObject in spawnedObjects)
            {
                GameObject.DestroyImmediate(spawnedObject);
            }

            var all = new List<Transform>();
            foreach (Transform t in Gamesystem.Instance.WorldGenerated.transform)
                all.Add(t);

            foreach (Transform child in all)
            {
                GameObject.DestroyImmediate(child.gameObject);
            }
        }
        
        public void ClearMapGenTilemap()
        {
            Gamesystem.Instance.MapGenTilemap.ClearAllTiles();
        }

        public void ToggleMonsters()
        {
            foreach (Transform child in Gamesystem.Instance.World.transform)
            {
                if (child.gameObject.GetComponent<PrefabVariant>() != null)
                {
                    child.gameObject.SetActive(!child.gameObject.activeSelf);
                }
            }
        }
        
        public void RandomRotateObjects()
        {
            if (spawnedObjects == null) return;
            
            foreach (Transform child in Gamesystem.Instance.WorldGenerated.transform)
            {
                if (child.gameObject.GetEntity() is Zombie zombie)
                {
                    zombie.transform.rotation = Utils.RandomRotation();
                }
                
                if (child.gameObject.GetEntity() is Player player)
                {
                    player.transform.rotation = Utils.RandomRotation();
                }
            }
            
            foreach (Transform child in Gamesystem.Instance.World.transform)
            {
                if (child.gameObject.GetEntity() is Zombie zombie)
                {
                    zombie.transform.rotation = Utils.RandomRotation();
                }
                
                if (child.gameObject.GetEntity() is Player player)
                {
                    player.transform.rotation = Utils.RandomRotation();
                }

                if (child.gameObject.GetComponent<PrefabVariant>() != null)
                {
                    foreach (Transform child2 in child.transform)
                    {
                        if (child2.gameObject.GetEntity() is Zombie zombie2)
                        {
                            zombie2.transform.rotation = Utils.RandomRotation();
                        }
                
                        if (child2.gameObject.GetEntity() is Player player2)
                        {
                            player2.transform.rotation = Utils.RandomRotation();
                        }
                    }
                }
            }
        }
    }
}