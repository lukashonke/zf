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
        public static uint penaltyPerClaimedNodeStatic;
        public static uint penaltyPerClaimedNodePathVisualiserStatic;
        public static uint penaltyPerDeadBodyStatic;
        public static uint defaultTilePenaltyStatic;
        public static int corpsesCountBeforeUnwalkableStatic;
        public static float maxDistanceToClaimNodeStatic;
        public static int pathfindingDefaultPenaltyIgnoreTagStatic;

        public void Init()
        {
            penaltyPerClaimedNodeStatic = penaltyPerClaimedNode;
            penaltyPerDeadBodyStatic = penaltyPerDeadBody;
            defaultTilePenaltyStatic = defaultTilePenalty;
            corpsesCountBeforeUnwalkableStatic = corpsesCountBeforeUnwalkable;
            maxDistanceToClaimNodeStatic = maxDistanceToClaimNode2;
            pathfindingDefaultPenaltyIgnoreTagStatic = pathfindingDefaultPenaltyIgnoreTag;
            penaltyPerClaimedNodePathVisualiserStatic = penaltyPerClaimedNodePathVisualiser;
        }
        
        //TODO overit ze se volaji jen static promenny vsude
        
        [Title("The higher value")]
        public uint penaltyPerClaimedNode = 100;
        
        public uint penaltyPerClaimedNodePathVisualiser;
        
        [Title("The higher the value, the more will monsters avoid tiles with dead bodies")]
        public uint penaltyPerDeadBody = 400;
        
        public uint defaultTilePenalty = 4000;
        
        [Title("How many corpses must be on one tile before it becomes unwallkable.")]
        public int corpsesCountBeforeUnwalkable = 10;
        
        public float maxDistanceToClaimNode2 = 6 * 6f;
        
        public const int walkableWallLayer = 7;
        public const int stairsLayer = 8;

        public int pathfindingDefaultPenaltyIgnoreTag;

        // 0-1
        public float rvoControllerFlow;

        public float minStuckedInGroupDurationToAttackNearbyStructure = 0.7f;


        //public uint PenaltyReducePerClaimed = 100 * 10;
        //public int unwalkableWallLayer = 2;
        //public int defaultWallPenalty = 20000;
    }
}
