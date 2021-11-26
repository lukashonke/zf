using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets._ProjectGama.Scripts.Scriptable
{
    [CreateAssetMenu(fileName = "Pathfinding Settings", menuName = "Gama/Configuration/Pathfinding Settings")]
    public class PathfindingSettings : SerializedScriptableObject
    {
        public uint PenaltyPerClaimedNode = 100;
        public uint PenaltyReducePerClaimed = 100 * 10;

        public uint penaltyPerDeadBody = 300;

        public int corpsesCountBeforeUnwalkable = 10;

        public float maxDistanceToClaimNode2 = 6 * 6f;

        public int unwalkableWallLayer = 2;
        public int walkableWallLayer = 7;
        public int stairsLayer = 8;

        public int defaultWallPenalty = 20000;

        public uint defaultTilePenalty = 2000;
    }
}
