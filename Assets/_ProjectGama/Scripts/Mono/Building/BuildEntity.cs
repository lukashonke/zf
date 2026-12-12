using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Content;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Assets._ProjectGama.Scripts.Mono.Scenarios;
using Assets._ProjectGama.Scripts.Scriptable.Upgrade;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Tilemaps;
using Random = UnityEngine.Random;
using Assets._ProjectGama.Scripts.Common.Attributes;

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
        [NonSerialized] public Func<List<Entity>, bool> canBuildFunc = null;
        
        [NonSerialized] public Func<List<Entity>, bool> isVisibleFunc = null;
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

        [JsonConverter(typeof(BuildMenuItemIdConverter))]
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

        [JsonConverter(typeof(BuildMenuItemIdConverter))]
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

        /// <summary>
        /// soldiers: the type the spawned soldier gets; Unknown keeps the prefab's
        /// </summary>
        public SoldierType soldierType;

        /// <summary>
        /// admin hordes: how many more enemies spawn around the first one
        /// </summary>
        public int hordeSize;

        /// <summary>
        /// the prefabs each horde member is picked from at random; empty means the item's prefab
        /// </summary>
        public List<GameObject> hordePrefabs = new List<GameObject>();

        /// <summary>
        /// the first enemy and its horde walk to the player's base
        /// </summary>
        public bool hordeMovesToPlayer;

        public void OnSpawned(GameObject go)
        {
            if (soldierType != SoldierType.Unknown)
            {
                go.GetComponent<Soldier>().SetSoldierType(soldierType);
            }

            if (hordeMovesToPlayer)
            {
                MoveToPlayer(go);
            }

            var prefabs = hordePrefabs.Count > 0 ? hordePrefabs : new List<GameObject> { prefab };
            for (int i = 0; i < hordeSize; i++)
            {
                var pos = Utils.GenerateRandomPositionAround(go.transform.position, 1f, 0.1f);
                var member = Gamesystem.CreateObject(prefabs[Random.Range(0, prefabs.Count)], pos, Quaternion.Euler(0, 0, Random.Range(0, 360)), true);
                if (hordeMovesToPlayer)
                {
                    MoveToPlayer(member);
                }
            }
        }

        private static void MoveToPlayer(GameObject go) =>
            go.GetZombie().SetScriptedBehaviour(new AttackWaveGroupBehaviourStep { behaviour = AttackWaveGroupBehaviour.MoveToPlayer });
    }

    public class UpgradeBuildEntity : BuildEntity
    {
        [NonSerialized] public UpgradeDef upgrade;
    }

    public class UnlockBuildEntity : BuildEntity
    {
        [PrefabId] public List<string> unlocked;
    }
}
