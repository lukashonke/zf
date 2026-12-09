using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common.Attributes;
using Assets._ProjectGama.Scripts.Data.Upgrades.ArrowTrap;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Util;
using FoW;
using FunkyCode;
using Newtonsoft.Json;
using Pathfinding;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Environment
{
    [JsonObject(MemberSerialization.OptIn)]
    public class Cctv : Structure
    {
        [FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("TODO")]
        public int visibilityRangeTiles = 10;
        
        private List<Vector3Int> circleTilesBuffer = new List<Vector3Int>();
        private List<Vector3Int> buildableTiles = new List<Vector3Int>();

        [ReadOnly]public HashSet<Vector3Int> circleTiles = new HashSet<Vector3Int>();
        //[ReadOnly]public List<GridNode> circleNodes = new List<GridNode>();
        [ReadOnly]public HashSet<Entity> spotted = new HashSet<Entity>();
        
        private List<GridNode> circleNodesBuffer = new List<GridNode>();


        public bool buildAreaIsBaseCenter = false;

        private bool anySpotted = false;

        public bool lightWithEnemiesNearby = false;

        public override void Start()
        {
            base.Start();

            StartCoroutine(RefreshVisibleTiles());

            if (lightWithEnemiesNearby && GetComponent<Light2D>() != null)
            {
                GetComponent<Light2D>().enabled = false;
            }

            if (Constants.cctvSpotUsingRaycast)
            {
                StartCoroutine(UpdateVisibleZombies());
            }
            else
            {
                StartCoroutine(UpdateSpottedZombies());
            }
        }

        public override void Awake()
        {
            base.Awake();

            if (isBuildingPlaceholder)
            {
                //Gamesystem.Instance.TileNotifier.AddTemporaryBuildingIndicators(this);
            }
        }

        public override void OnDestroy()
        {
            base.OnDestroy();

            if (isBuildingPlaceholder)
            {
                //Gamesystem.Instance.TileNotifier.RemoveTemporaryBuildingIndicator(this);
            }
        }

        public void NotifyZombieOnTile(Zombie zombie, Vector3Int tile)
        {
            if (circleTiles.Contains(tile))
            {
                spotted.Add(zombie);
            }
        }

        private IEnumerator UpdateSpottedZombies()
        {
            var waiter = new WaitForSeconds(.5f);
            while (isAlive)
            {
                if (spotted.Any())
                {
                    spotted.RemoveWhere(z => z == null || !z.isAlive || !circleTiles.Contains(((Character)z).positionInt));

                    var newAnySpotted = spotted.Any();

                    if (anySpotted != newAnySpotted)
                    {
                        anySpotted = newAnySpotted;
                        UpdateSpottedEnemies();
                    }
                }
                else
                {
                    if (anySpotted != false)
                    {
                        anySpotted = false;
                        UpdateSpottedEnemies();

                    }
                }

                yield return waiter;
            }
        }

        public bool IsTileSafe(Vector3Int tile)
        {
            if (anySpotted)
            {
                return false;
            }

            return true;

            /*var pos = Gamesystem.Instance.StructuresTilemap.CellToWorld(tile);
            foreach (Entity entity in spotted)
            {
                if (Utils.CanSee(entity.GetPosition(), pos))
                {
                    Debug.DrawLine(entity.GetPosition(), pos, Color.red, 5f);

                    return false;
                }
            }

            return true;*/
        }

        public override void OnPlaceholderStart()
        {
            base.OnPlaceholderStart();
        }

        public override void OnPlaceholderUpdate(Vector3 position)
        {
            base.OnPlaceholderUpdate(position);
        }

        public override void OnPlaceholderEnd()
        {
            base.OnPlaceholderEnd();
        }

        public override void DeleteMe()
        {
            base.DeleteMe();

            foreach (var tile in circleTiles)
            {
                Gamesystem.Instance.TileNotifier.UnregisterWatchedTile(tile, this);
            }

            foreach (var tile in GetEffectingTiles(GetPosition()))
            {
                Gamesystem.Instance.TileNotifier.UnregisterBuildableTile(tile, this);
            }
        }

        public override void UpdatePlaceholderUpdater(PlaceholderUpdater updater)
        {
            base.UpdatePlaceholderUpdater(updater);

            updater.effectingTilesFunc = GetEffectingTiles;
        }

        public Vector3Int[] GetEffectingTiles(Vector3 pos)
        {
            var tilemap = Gamesystem.Instance.StructuresTilemap;
            var posInt = tilemap.WorldToCell(pos);

            var bottomLeft = posInt - new Vector3Int(visibilityRangeTiles, visibilityRangeTiles, 0);
            var topRight = posInt + new Vector3Int(visibilityRangeTiles, visibilityRangeTiles, 0);
            
            Debug.DrawLine(pos, pos + new Vector3(0.3f, 0.3f), Color.blue, 10f);

            return TilemapUtils.GetTilePositionsFromCenter(posInt, buildAreaIsBaseCenter ? Gamesystem.Instance.tileSettings.baseCenterTiles : Gamesystem.Instance.tileSettings.obeliskTiles);
        }

        private const int updatesPerFrame = 10;

        private IEnumerator RefreshVisibleTiles()
        {
            var waiter = new WaitForSecondsRealtime(.5f);
            while (isAlive)
            {
                circleTilesBuffer.Clear();
                circleNodesBuffer.Clear();

                var pos = GetPosition();
                var tilemap = Gamesystem.Instance.StructuresTilemap;

                Vector3Int[] squareTiles = GetEffectingTiles(pos);

                var range2 = visibilityRangeTiles * visibilityRangeTiles;
                int updates = 0;

                foreach (Vector3Int tile in squareTiles)
                {
                    Gamesystem.Instance.TileNotifier.RegisterBuildableTile(tile, this);

                    var center = TilemapUtils.TileCenter(tile, tilemap);
                    if (Utils.Dist2(pos, center) <= range2)
                    {
                        if (Utils.CanSee(pos, center))
                        {
                            Gamesystem.Instance.TileNotifier.RegisterWatchedTile(tile, this);

                            circleTilesBuffer.Add(tile);

                            var n = AstarPath.active.GetNearest(center);
                            if (n.node is GridNode gNode)
                            {
                                circleNodesBuffer.Add(gNode);
                            }
                        }
                        else
                        {
                            Gamesystem.Instance.TileNotifier.UnregisterWatchedTile(tile, this);
                        }
                    }

                    updates++;
                    if (updates >= updatesPerFrame)
                    {
                        updates = 0;
                        yield return null;
                    }
                }

                circleTiles.Clear();
                //circleNodes.Clear();

                foreach (var circleTile in circleTilesBuffer)
                {
                    circleTiles.Add(circleTile);
                }

                /*foreach (var circleNode in circleNodes)
                {
                    circleNodes.Add(circleNode);
                }*/

                yield return waiter;
            }
        }

        private IEnumerator UpdateVisibleZombies()
        {
            var waiter = new WaitForSeconds(1f);
            while (isAlive)
            {
                SpotEnemies();

                yield return waiter;
            }
        }

        private Collider2D[] buffer = new Collider2D[2048];

        private void SpotEnemies()
        {
            //spotted.Clear();

            anySpotted = false;

            var collidersCount = Physics2D.OverlapCircle(GetPosition(), visibilityRangeTiles, Utils.LegacyContactFilter(Utils.seeLayerMask), buffer);

            for (int i = 0; i < collidersCount; i++)
            {
                Collider2D colllider = buffer[i];

                if (colllider.gameObject == null)
                {
                    continue;
                }

                Entity targetEntity = colllider.gameObject.GetEntity();

                if (targetEntity == null || targetEntity == this || !targetEntity.isAlive || !targetEntity.IsVisibleInFogOfWar())
                {
                    continue;
                }

                if (!(targetEntity is Zombie))
                {
                    continue;
                }

                if (!Utils.CanSee(targetEntity.GetPosition(), GetPosition()))
                {
                    continue;
                }

                //var tilePosition = Gamesystem.Instance.StructuresTilemap.WorldToCell(targetEntity.GetPosition());

                anySpotted = true;
                //spotted.Add(targetEntity);
                break;
            }

            UpdateSpottedEnemies();

            //anySpotted = spotted.Any();
        }

        private void UpdateSpottedEnemies()
        {
            if (lightWithEnemiesNearby)
            {
                if (anySpotted)
                {
                    if (GetComponent<Light2D>() != null)
                    {
                        GetComponent<Light2D>().enabled = true;
                    }
                }
                else
                {
                    if (GetComponent<Light2D>() != null)
                    {
                        GetComponent<Light2D>().enabled = false;
                    }
                }
            }

            /*foreach (GridNode node in circleNodes)
            {
                node.SetIsDangerous(anySpotted);
            }*/
        }
    }
}
