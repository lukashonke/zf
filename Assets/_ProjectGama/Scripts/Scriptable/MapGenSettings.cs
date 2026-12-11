using System;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.Tilemaps;

namespace Assets._ProjectGama.Scripts.Scriptable
{
    [CreateAssetMenu(fileName = "MapGen Settings", menuName = "Gama/Configuration/MapGen Settings")]
    public class MapGenSettings : ScriptableObject
    {
        [TableList, FormerlySerializedAs("settingsNative")]
        public List<MapGenReplaceSettings> settings = new List<MapGenReplaceSettings>();
    }

    [Serializable]
    public class MapGenReplaceSettings
    {
        [TableColumnWidth(180, false)]
        public Tile tile;

        [TableList]
        public List<MapGenReplaceSettingsItem> items = new List<MapGenReplaceSettingsItem>();

        public bool ContainsRectItems()
        {
            return items.Any(i => i.rectSize.x > 1 || i.rectSize.y > 1);
        }
    }

    [Serializable]
    public class MapGenReplaceSettingsItem
    {
        public Vector2Int rectSize;
        public GameObject prefab;
        
        [TableColumnWidth(100, false)]
        public int chance = 100;
        
        [TableColumnWidth(100, false)]
        public int priority;

        public Vector2 randomPosition;
    }
}