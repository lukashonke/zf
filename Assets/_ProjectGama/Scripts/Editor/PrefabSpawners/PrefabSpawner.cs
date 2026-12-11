using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.PrefabVariants;
using Assets._ProjectGama.Scripts.Util;
using UnityEditor;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Scriptable.PrefabSpawners
{
    [CreateAssetMenu(fileName = "Prefab Spawner", menuName = "Gama/Configuration/Prefab Spawner Group")]
    public class PrefabSpawner : ScriptableObject
    {
        public List<PrefabSpawnerItem> prefabs = new List<PrefabSpawnerItem>();
        
        //TODO serializable class here so it can be combined

        public List<PrefabVariantItem> variants = new List<PrefabVariantItem>();
    }

    [Serializable]
    public class PrefabVariantItem
    {
        public GameObject GetGoInScene()
        {
            var world = GameObject.Find("World");
            var tr = world.transform.Find("MonsterVariant_" + variant.gameObject.name);
            if (tr == null)
            {
                tr = (PrefabUtility.InstantiatePrefab(variant.gameObject) as GameObject).transform; // spawn variant GO
                tr.gameObject.name = "MonsterVariant_" + tr.gameObject.name;
                tr.transform.parent = world.transform;
                tr.transform.position = Vector3.zero;
            }

            return tr.gameObject;
        }
        
        public PrefabVariant variant;

        [Multiline(2)]
        public string description;
    }

    [Serializable]
    public class PrefabSpawnerItem
    {
        public GameObject prefab;
        
        public string PrefabName
        {
            get
            {
                if (!string.IsNullOrEmpty(settings.customTitle)) return settings.customTitle;
                return prefab != null ? (prefab.name + "  " + PrefabType(prefab)) : "";
            }
        }

        public string PrefabType(GameObject obj)
        {
            var entity = obj.GetEntity();
            if (entity != null)
            {
                return $"[{entity.GetType().Name}]";
            }

            return "";
        }

        public SpawnSettings settings = new SpawnSettings();


        public GameObject GetPrefabToSpawn()
        {
            if (settings.variations != null && settings.variations.Any())
            {
                return settings.variations[Random.Range(0, settings.variations.Count)];
            }
            return prefab;
        }
    }

    [Serializable]
    public class SpawnSettings
    {
        public PrefabSpawnerItemPlacement snapToGrid;

        public bool enableRotation = false;

        public float defaultRotation = 0;
        
        public float rotationStep = 45;

        public string customTitle;

        public List<GameObject> variations;
    }

    public enum PrefabSpawnerItemPlacement
    {
        None = 0,
        Grid = 1,
        GridCenter = 2,
    }
}