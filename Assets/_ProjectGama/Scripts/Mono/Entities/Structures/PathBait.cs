using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using Pathfinding;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Structures
{
    [JsonObject(MemberSerialization.OptIn)]
    public class PathBait : Structure
    {
        public int tilesFlooded = 20;
        public int tilesFloodedMaxDistance = 5;
        public bool tilesFloodedOnlyLineOfSight = true;
        public GameObject tileFloodPrefab;

        public override void Awake()
        {
            base.Awake();
        }

        public override void Start()
        {
            base.Start();
        }

        private List<GameObject> tileObjects = new List<GameObject>();
        private List<Vector3Int> tilePositions = new List<Vector3Int>();

        public void ToggleFloodedTiles(bool on)
        {
            var posInt = Gamesystem.Instance.StructuresTilemap.WorldToCell(GetPosition());
            
            if (on)
            {
                var newTiles = Utils.GetFloodedWalkableTiles(posInt, tilesFlooded, tilesFloodedMaxDistance, tilesFloodedOnlyLineOfSight);

                var toDelete = tilePositions.Except(newTiles).ToList();
                foreach (Vector3Int tile in toDelete)
                {
                    var index = tilePositions.IndexOf(tile);
                    tilePositions.Remove(tile);
                    var goToDelete = tileObjects[index];
                    Destroy(goToDelete);
                    tileObjects.Remove(goToDelete);
                }

                var toAdd = newTiles.Except(tilePositions).ToList();
                foreach (var tile in toAdd)
                {
                    var created = Gamesystem.CreateObject(tileFloodPrefab, TilemapUtils.TileCenter(tile, Gamesystem.Instance.StructuresTilemap), false);
                    
                    var pathBaitTileTrap = created.GetEntity() as PathBaitTileTrap;
                    if (pathBaitTileTrap != null)
                    {
                        pathBaitTileTrap.parentPathBait = this;
                    }
                    
                    tilePositions.Add(tile);
                    tileObjects.Add(created);
                }
            }
            else
            {
                if (tileObjects.Any())
                {
                    foreach (var tileTrap in tileObjects)
                    {
                        if (tileTrap != null)
                        {
                            Destroy(tileTrap);
                        }
                    }
                
                    tileObjects.Clear();
                    tilePositions.Clear();
                }
            }
        }
        
        public override void UpdatePathfindingGraph(Bounds bounds, bool destroying)
        {
            base.UpdatePathfindingGraph(bounds, destroying);
            ToggleFloodedTiles(!destroying);
        }

        public override void NotifyNearbyStructureChanged(Entity e)
        {
            ToggleFloodedTiles(true);
        }
        
        public override Func<Vector3, Vector3, List<Vector3Int>> GetPlaceholderVisualiseTilesArea()
        {
            return GetDefaultTriggerTilesFunc();
        }

        public override Color? GetPlaceholderVisualiseTilesColor()
        {
            return new Color(0.43f, 0.21f, 0.63f, 0.4039216f);
        }

        private Func<Vector3, Vector3, List<Vector3Int>> GetDefaultTriggerTilesFunc()
        {
            return (trapPosition, heading) =>
            {
                var posInt = Gamesystem.Instance.StructuresTilemap.WorldToCell(trapPosition);
                return Utils.GetFloodedWalkableTiles(posInt, tilesFlooded, tilesFloodedMaxDistance, tilesFloodedOnlyLineOfSight);
            };
        }
    }
}