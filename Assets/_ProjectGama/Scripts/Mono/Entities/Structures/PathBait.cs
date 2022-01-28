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
        public List<MonsterClass> affectedMonsterClass;
        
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
                var newTiles = Utils.GetFloodedWalkableTiles(posInt, tilesFlooded, tilesFloodedMaxDistance, GetFloodableIgnoreTiles(GetPosition()), tilesFloodedOnlyLineOfSight);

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
                            tileTrap.GetComponent<PathBaitTileTrap>().DeleteMe();
                        }
                    }
                
                    tileObjects.Clear();
                    tilePositions.Clear();
                }
            }

            CheckIsEnabled();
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

        public override void DeleteMe()
        {
            base.DeleteMe();
            
            NotifyNearbyEntities(Utils.seeEntitesSoldiersMask);
        }

        public void ToggleEnabled(bool b)
        {
            foreach (var gameObject in tileObjects)
            {
                gameObject.GetComponent<SpriteRenderer>().enabled = b;
            }
        }

        public void CheckIsEnabled()
        {
            if (!Gamesystem.Instance.MapEditor.pathIndicatorsEnabled)
            {
                ToggleEnabled(false);
            }
                
            if (affectedMonsterClass.Any(c => !Gamesystem.Instance.MapEditor.IsPathVisualiserEnabled(c)))
            {
                ToggleEnabled(false);
            }
            else
            {
                ToggleEnabled(true);
            }
        }

        private HashSet<Vector3Int> GetFloodableIgnoreTiles(Vector3 pos)
        {
            HashSet<Vector3Int> retValue = new HashSet<Vector3Int>();
            
            var buffer = new Collider2D[4096];
            var count = Utils.GetObjectsAtPosition(pos, buffer, tilesFloodedMaxDistance * 2);
            for (int i = 0; i < count; i++)
            {
                var coll = buffer[i];
                if (coll != null)
                {
                    var entity = coll.GetEntity();
                    if (entity != null && entity is PathBaitTileTrap tile && tile.parentPathBait != this && tile.parentPathBait.affectedMonsterClass.SequenceEqual(this.affectedMonsterClass)) // TODO podminka bued mit true jen kdyz bued stejnej monsterClass
                    {
                        retValue.Add(Gamesystem.Instance.StructuresTilemap.WorldToCell(tile.GetPosition()));
                    }
                }
            }

            return retValue;
        }

        /*private Func<Vector3Int, bool> GetFloodableFilterFunc()
        {
            return (tile) =>
            {
                var pos = Gamesystem.Instance.StructuresTilemap.CellToWorld(tile);
                
                
                
                return true;
            };
        }*/

        public override Color? GetPlaceholderVisualiseTilesColor()
        {
            return new Color(0.43f, 0.21f, 0.63f, 0.4039216f);
        }

        public override bool AllowTriggerOnTiles()
        {
            return true;
        }

        private Func<Vector3, Vector3, List<Vector3Int>> GetDefaultTriggerTilesFunc()
        {
            return (trapPosition, heading) =>
            {
                var posInt = Gamesystem.Instance.StructuresTilemap.WorldToCell(trapPosition);
                return Utils.GetFloodedWalkableTiles(posInt, tilesFlooded, tilesFloodedMaxDistance, GetFloodableIgnoreTiles(trapPosition), tilesFloodedOnlyLineOfSight);
            };
        }
    }
}