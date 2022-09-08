using System;
using System.Collections.Generic;
using _ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.PrefabVariants;
using Assets._ProjectGama.Scripts.Util;
using InsaneScatterbrain.ScriptGraph;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets._ProjectGama.Scripts.Mono.Scenarios
{
    public class MapgenSceneSettings : SerializedMonoBehaviour
    {
        [BoxGroup("Generate Map")]
        public ScriptGraphRunner mapGenGraphRunner;

        [BoxGroup("Generate Map")][Sirenix.OdinInspector.ShowIf("mapGenGraphRunner")]
        public bool generateOnStart;
        
        [BoxGroup("Generate Map")]
        [Button(ButtonSizes.Gigantic), GUIColor(0.2f, 0.3f, 0.9f)]
        [Sirenix.OdinInspector.ShowIf("mapGenGraphRunner")]
        public void GenerateMapGenTilemap()
        {
            if (mapGenGraphRunner != null)
            {
                mapGenGraphRunner.Run();
            }
        }
        
        [BoxGroup("Process Map")]
        public bool processOnStart = false;
        
        [BoxGroup("Process Map")]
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

        [BoxGroup("Process Map")]
        [Button(ButtonSizes.Gigantic), GUIColor(0.2f, 0.9f, 0.3f)]
        public void ProcessMapGenTilemap()
        {
            spawnedObjects = MapGenUtils.ProcessTilemap(Gamesystem.Instance.MapGenTilemap);
        }
        
        [BoxGroup("Process Map")]
        [ButtonGroup("Process Map/Process Map Buttons")]
        [Button("$ToggleMapGenTilemapLabel", ButtonSizes.Large)]
        public void ToggleMapGenTilemap()
        {
            Gamesystem.Instance.MapGenTilemap.gameObject.GetComponent<TilemapRenderer>().enabled =
                !Gamesystem.Instance.MapGenTilemap.gameObject.GetComponent<TilemapRenderer>().enabled;
        }

        private string ToggleMapGenTilemapLabel()
        {
            if (Gamesystem.Instance.MapGenTilemap.gameObject.GetComponent<TilemapRenderer>().enabled)
                return "Hide MapGen Tilemap";
            return "Show MapGen Tilemap";
        }

        [BoxGroup("Process Map")]
        [ButtonGroup("Process Map/Process Map Buttons")]
        [Button(ButtonSizes.Large)]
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
        
        [BoxGroup("Process Map")]
        [ButtonGroup("Process Map/Process Map Buttons")]
        [Button(ButtonSizes.Large), GUIColor(1, 0, 0)]
        public void ClearMapGenTilemap()
        {
            Gamesystem.Instance.MapGenTilemap.ClearAllTiles();
        }

        [BoxGroup("Utilities")]
        [ButtonGroup("Utilities/Buttons")]
        [Button(ButtonSizes.Large)]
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
        
        [BoxGroup("Utilities")]
        [ButtonGroup("Utilities/Buttons")]
        [Button(ButtonSizes.Large)]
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