using System;
using System.Collections.Generic;
using System.Linq;
using _ProjectGama.Scripts.Editor;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.PrefabVariants;
using Assets._ProjectGama.Scripts.Util;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using UnityEditor;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Scriptable.PrefabSpawners
{
    [CreateAssetMenu(fileName = "Prefab Spawner", menuName = "Gama/Configuration/Prefab Spawner Group")]
    public class PrefabSpawner : SerializedScriptableObject
    {
        [TableList(AlwaysExpanded = true)]
        public List<PrefabSpawnerItem> prefabs = new List<PrefabSpawnerItem>();
        
        //TODO serializable class here so it can be combined

        [FoldoutGroup("Special Variants - customize default behaviour")]
        [TableList(AlwaysExpanded = true)]
        public List<PrefabVariantItem> variants = new List<PrefabVariantItem>();
    }

    [Serializable]
    public class PrefabVariantItem
    {
        /*[TableColumnWidth(130, Resizable = false)]
        [VerticalGroup("Title")]
        [HideLabel]
        public string variantName;*/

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
        
        [TableColumnWidth(170, Resizable = false)]
        [VerticalGroup("Variant")]
        [HideLabel]
        public PrefabVariant variant;

        [Multiline(2)]
        public string description;

        [Button("Select", ButtonSizes.Large)]
        [HideIf("IsSelected")]
        [VerticalGroup("Actions")]
        [TableColumnWidth(80, Resizable = false)]
        public void SelectInactive()
        {
            SelectInternal();
        }
        
        [Button("Select", ButtonSizes.Large), GUIColor(0, 1, 0)]
        [ShowIf("IsSelected")]
        [VerticalGroup("Actions")]
        [TableColumnWidth(80, Resizable = false)]
        public void SelectActive()
        {
            SelectInternal();
        }

        private void SelectInternal()
        {
#if UNITY_EDITOR
            if(PrefabSpawnerWindow.Current == null) PrefabSpawnerWindow.ShowWindow();
            PrefabSpawnerWindow.Current.SelectPrefabVariant(this);
#endif
        }

        public bool IsSelected()
        {
#if UNITY_EDITOR
            if(PrefabSpawnerWindow.Current == null) PrefabSpawnerWindow.ShowWindow();
            return PrefabSpawnerWindow.Current.variant == this;
#endif
            return false;
        }
    }

    [Serializable]
    public class PrefabSpawnerItem
    {
        [AssetsOnly]
        [HideLabel][PreviewField(ObjectFieldAlignment.Left)]
        [TableColumnWidth(56, Resizable = false)]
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
                return $"[{entity.GetType().GetNiceName()}]";
            }

            return "";
        }

        [Title("$PrefabName", horizontalLine: false)]
        [Tooltip("$PrefabName")]
        [VerticalGroup("Settings")]
        //[TableColumnWidth(200, Resizable = true)]
        public SpawnSettings settings = new SpawnSettings();

        [Button("Select", ButtonSizes.Gigantic)]
        [HideIf("IsSelected")]
        [VerticalGroup("Actions")]
        [TableColumnWidth(80, Resizable = false)]
        public void SelectInactive()
        {
            SelectInternal();
        }
        
        [Button("Select", ButtonSizes.Gigantic), GUIColor(0, 1, 0)]
        [ShowIf("IsSelected")]
        [VerticalGroup("Actions")]
        [TableColumnWidth(80, Resizable = false)]
        public void SelectActive()
        {
            SelectInternal();
        }

        private void SelectInternal()
        {
#if UNITY_EDITOR
            if(PrefabSpawnerWindow.Current == null) PrefabSpawnerWindow.ShowWindow();
            PrefabSpawnerWindow.Current.SelectPrefab(this);
#endif
        }

        public bool IsSelected()
        {
#if UNITY_EDITOR
            if(PrefabSpawnerWindow.Current == null) PrefabSpawnerWindow.ShowWindow();
            return PrefabSpawnerWindow.Current.item == this;
#endif
            return false;
        }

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
        [EnumToggleButtons]
        public PrefabSpawnerItemPlacement snapToGrid;

        public bool enableRotation = false;

        public float defaultRotation = 0;
        
        public float rotationStep = 45;

        public string customTitle;

        [AssetsOnly] public List<GameObject> variations;
    }

    public enum PrefabSpawnerItemPlacement
    {
        None = 0,
        Grid = 1,
        GridCenter = 2,
    }
}