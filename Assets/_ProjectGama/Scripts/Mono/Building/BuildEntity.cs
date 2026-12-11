using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Content;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Assets._ProjectGama.Scripts.Scriptable.Upgrade;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets._ProjectGama.Scripts.Mono.Building
{
    /// <summary>
    /// defines what exactly is built when clicking in UI on a build item
    /// </summary>
    public abstract class BuildEntity
    {
        /// <summary>
        /// true to snap the item to tile center. False to free build anywhere
        /// </summary>
        public bool snapToTileCenter;

        // list is list of selected entities; null if building from MapEditor
        public Func<List<Entity>, bool> canBuildFunc = null;
        
        public Func<List<Entity>, bool> isVisibleFunc = null;
    }

    /// <summary>
    /// when built - draw a tile to a tilemap
    /// </summary>
    public class TileBuildEntity : BuildEntity
    {
        /// <summary>
        /// object shown when 'drawing' where to built (some semi transparent box)
        /// </summary>
        public GameObject placeholder;

        public Tile tile;
        public TileType tileType;
    }

    public class PassageBuildEntity : BuildEntity
    {
        public GameObject passagePrefab;

        public GameObject placeholder;
        public Tile tile;
        public TileType tileType;

        public BuildMenuItem encloseWith;
    }

    public enum TileType
    {
        CustomFloor
    }

    /// <summary>
    /// when built - draw a room
    /// </summary>
    public class RoomDefineEntity : BuildEntity
    {
        public RoomType roomType;

        /// <summary>
        /// object shown when 'drawing' where to built (some semi transparent box)
        /// </summary>
        public GameObject placeholder;

        /// <summary>
        /// object shown when 'drawing' and 'deleting' existing room (some red semi transparent box)
        /// </summary>
        public GameObject deletePlaceholder;

        public BuildMenuItem encloseWith;
    }

    /// <summary>
    /// when built - spawn structure
    /// TODO rename to StructureBuildEntity
    /// </summary>
    public class TiledBuildEntity : BuildEntity
    {
        public GameObject prefab;
    }

    /// <summary>
    /// when built - spawn any entity
    /// </summary>
    public class SpawnBuildEntity : BuildEntity
    {
        public GameObject prefab;
        public Action<GameObject> onSpawnAction;
    }

    public class UpgradeBuildEntity : BuildEntity
    {
        [NonSerialized] public UpgradeDef upgrade;
    }

    public class UnlockBuildEntity : BuildEntity
    {
        public List<PrefabIds> unlocked;
    }
}
