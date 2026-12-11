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
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.Tilemaps;

namespace Assets._ProjectGama.Scripts.Scriptable
{
    [CreateAssetMenu(fileName = "Tile Settings", menuName = "Gama/Configuration/Tile Settings")]
    public class TileSettings : ScriptableObject
    {
        [ListDrawerSettings(NumberOfItemsPerPage = 50)]
        public string[] baseCenterBuildableTileMatrix;

        [ListDrawerSettings(NumberOfItemsPerPage = 50)]
        public string[] obeliskBuildableTileMatrix;
        
        [ReadOnly]
        public Vector3Int[] baseCenterTiles;
        
        [ReadOnly]
        public Vector3Int[] obeliskTiles;

        [FormerlySerializedAs("tilesNative")]
        public SerializableDictionary<TileBase, TileSettingsItem> tiles = new SerializableDictionary<TileBase, TileSettingsItem>();

        [Button]
        public void Initialize()
        {
            obeliskTiles = MapToTileArray(obeliskBuildableTileMatrix);
            baseCenterTiles = MapToTileArray(baseCenterBuildableTileMatrix);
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
                        centerPos = new Vector3Int(centerX, centerY, 0); // 2;2
                        break;
                    }

                    centerX++;
                }
                centerY++;
            }

            int rows = map.Length;
            int columns = map.Select(row => row.Length).Max();

            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    char character;
                    try
                    {
                        character = map[row][column];
                    }
                    catch (Exception e)
                    {
                        Debug.LogError("A TileSettings map is not a rectangle, some of its rows have different number of chars.");
                        throw;
                    }

                    if (character == '1')
                    {
                        int rowShift = -centerPos.y;
                        int columnShift = -centerPos.x;
                        
                        var tile = new Vector3Int(columnShift + column, (rowShift + row) * -1, 0);
                        tiles.Add(tile);
                    }
                    
                    
                }
            }

            return tiles.ToArray();
        }
    }

    [Serializable]
    public class TileSettingsItem
    {
        public bool canBuildOn = true;
    }
}
