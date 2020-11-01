using System;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets._ProjectGama.Scripts.Mono.Building
{
    public abstract class BuildEntity
    {
        public bool snapToTileCenter;
    }

    public class TiledBuildEntity : BuildEntity
    {
        public GameObject prefab;
    }

    public class TileBuildEntity : BuildEntity
    {
        public GameObject placeholder;
        public Tile tile;
        public Tilemap tilemap;
    }

    public class RoomDefineEntity : BuildEntity
    {
        public RoomType roomType;
        public GameObject placeholder;
        public GameObject deletePlaceholder;
    }

    public class SpawnBuildEntity : BuildEntity
    {
        public GameObject prefab;
        public Action<GameObject> onSpawnAction;
    }
}
