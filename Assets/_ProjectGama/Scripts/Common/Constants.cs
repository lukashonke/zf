using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Common
{
    public static class Constants
    {
        public const float timeScaleStart = 1f;

        public static bool InstantBuild = false;

        public const bool ShowDebugState = true;

        public const int aiOrchestratorFps = 30;
        public const float aiOrchestratorWaitInOneSecond = 1000f / (float) aiOrchestratorFps / 1000f;

        public const int aiEntityFps = 30;
        public const float aiEntityWaitInOneSecond = 1000f / (float) aiEntityFps / 1000f;

        public const float hoverSelectorTickInterval = 0.3f;
        
        public const int buildDiagonalPenalty = 2;
        public const int buildDistance2Penalty = 4;

        public const float collisionDamageMultiplier = 2f;

        public const bool cctvSpotUsingRaycast = false;

        public const int activityPointsPerSecond = 1;

        public const float hitResourceBecomeTransparentMinDuration = 3f;

        public const bool soldiersGenerateAggressionWhenOnWalls = false;

        public static Vector3Int[] cctvTiles;
        public static Vector3Int[] mapTilesCenter;
        
        public const bool disableAmmoEffects = true;

        public const bool workerAutofindNearbytraps = true;

        public const string balancePrefabTabName = "BALANCE";
        
        static Constants()
        {
            string[] map = new string[]
            {
                "00001111111110000",
                "00011111111111000",
                "00111111111111100",
                "01111111111111110",
                "11111111111111111",
                "11111111111111111",
                "11111111111111111",
                "11111111111111111",
                "11111111C11111111",
                "11111111111111111",
                "11111111111111111",
                "11111111111111111",
                "11111111111111111",
                "01111111111111110",
                "00111111111111100",
                "00011111111111000",
                "00001111111110000", // TODO increase
            };
            
            string[] mapBaseCenter = new string[]
            {
                "111111111111111111111",
                "111111111111111111111",
                "111111111111111111111",
                "111111111111111111111",
                "111111111111111111111",
                "111111111111111111111",
                "111111111111111111111",
                "111111111111111111111",
                "111111111111111111111",
                "111111111111111111111",
                "1111111111C1111111111",
                "111111111111111111111",
                "111111111111111111111",
                "111111111111111111111",
                "111111111111111111111",
                "111111111111111111111",
                "111111111111111111111",
                "111111111111111111111",
                "111111111111111111111",
                "111111111111111111111",
                "111111111111111111111",
            };

            cctvTiles = MapToTileArray(map);
            mapTilesCenter = MapToTileArray(mapBaseCenter);
        }

        private static Vector3Int[] MapToTileArray(string[] map)
        {
            var tiles = new List<Vector3Int>();

            int centerY = 0;

            Vector3Int centerPos = new Vector3Int(0, 0, 0);

            for (int i = 0; i < map.Length; i++)
            {
                int centerX = 0;
                foreach (char c in map[i])
                {
                    if (c == 'C')
                    {
                        centerPos = new Vector3Int(centerX, centerY, 0);
                    }

                    centerX++;
                }
                centerY++;
            }
            
            var fromInt = new Vector3Int(-centerPos.x, -centerPos.y, 0);
            var toInt = new Vector3Int(centerPos.x, centerPos.y, 0);
            
            int fromX = Math.Min(fromInt.x, toInt.x);
            int targetX = Math.Max(fromInt.x, toInt.x);

            int fromY = Math.Min(fromInt.y, toInt.y);
            int targetY = Math.Max(fromInt.y, toInt.y);
            
            for (int x = fromX; x <= targetX; x++)
            {
                for (int y = fromY; y <= targetY; y++)
                {
                    var v = new Vector3Int(x, y, fromInt.z);
                    
                    if (map[y+centerPos.y][x+centerPos.x] == '1')
                    {
                        tiles.Add(v);
                    }
                }
            }

            return tiles.ToArray();
        }
    }
}
