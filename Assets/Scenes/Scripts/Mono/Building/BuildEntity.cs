using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono.Rooms;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets.Scenes.Scripts.Mono.Building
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
