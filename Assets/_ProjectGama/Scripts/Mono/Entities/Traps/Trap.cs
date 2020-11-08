using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Interfaces;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Traps
{
    /// <summary>
    /// Represents player buildable trap
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public abstract class Trap : Character, ITriggerable
    {
        [FoldoutGroup("References")]
        public TrapTrigger.TrapTrigger trapTrigger;

        [FoldoutGroup("Trap")][PropertyTooltip("List of tiles where this trap can be triggered.")]
        public List<Vector3Int> triggerTiles = new List<Vector3Int>();

        [JsonProperty][FoldoutGroup("Trap")][PropertyTooltip("How long it takes a worker to reload this trap.")]
        public float reloadTrapSpeed = 2f;

        [FoldoutGroup("Trap")][PropertyTooltip("List of workers that are assigned to handle or reload this trap.")]
        public List<Character> assignedWorkers = new List<Character>();

        [JsonProperty][FoldoutGroup("Trap")][PropertyTooltip("If true, this trap is currently triggered.")]
        public bool IsTriggered { get; set; }

        [FoldoutGroup("Trap")][PropertyTooltip("List of 2D colliders that are currently triggering this trap.")]
        public List<Collider2D> triggeredBy = new List<Collider2D>();

        [JsonProperty][FoldoutGroup("Trap")][PropertyTooltip("Max distance from this trap in which player can still draw/specify a trigger. This is to not have triggers too far away from this trap.")]
        public int maxTriggerDistanceFromTrap = 10;

        [JsonProperty][FoldoutGroup("Trap")][PropertyTooltip("If true, this trap is being reloaded")]
        public bool isReloading = false;

        [JsonProperty][FoldoutGroup("Trap")][PropertyTooltip("If true, this trap can be activated even by friendly entities. (which can be fatal to them)")]
        public bool canBeActivatedByFriendly = true;

        protected bool parentInitialized = false;

        public Trap()
        {
            this.team = Team.Player;
        }

        public override void Awake()
        {
            base.Awake();

            if (trapTrigger == null)
            {
                trapTrigger = GetComponentInChildren<TrapTrigger.TrapTrigger>();
            }
        }

        public override void Start()
        {
            base.Start();

            if (trapTrigger != null)
            {
                if (this.triggerTiles.Any())
                {
                    trapTrigger.AddTiles(this.triggerTiles.ToArray());
                }
                else
                {
                    //InitDefaultTrapTiles();
                    Invoke("InitDefaultTrapTiles", .5f);
                }
            }
        }

        public void InitDefaultTrapTiles()
        {
            if(this.triggerTiles.Any())
                trapTrigger.RemoveTiles(this.triggerTiles.ToArray());
            trapTrigger.AddTiles(GetDefaultTriggerTiles().ToArray());

            ShowTrigger(false);
        }

        public virtual List<Vector3Int> GetDefaultTriggerTiles()
        {
            var heading = Utils.GetHeading(GetTransform());

            var tilemaps = new Tilemap[]
            {
                Gamesystem.Instance.StructuresTilemap, 
                Gamesystem.Instance.TerrainTilemap,
                //Gamesystem.Instance.TrapsTilemap
            };

            List<List<Vector3Int>> tilesOfTilemaps = new List<List<Vector3Int>>();

            foreach (var tilemap in tilemaps)
            {
                TilemapUtils.FirstTileInDirection(GetPosition(), TilemapUtils.Cast(heading), tilemap, out List<Vector3Int> tiles);

                tilesOfTilemaps.Add(tiles);
            }

            return tilesOfTilemaps.OrderBy(t => t.Count).First();
        }

        public virtual bool CanReload()
        {
            return false;
        }

        public virtual void StartReloading(float workerReloadTrapSpeedMul)
        {
            isReloading = true;
        }

        public virtual void StopReloading()
        {
            isReloading = false;
        }

        public virtual void Reload(bool sendMsg)
        {
            isReloading = false;
        }

        public virtual void Refresh()
        {
            if (isBuildingPlaceholder) return;

            if (trapTrigger != null)
            {
                trapTrigger.RefreshScale();
            }

            Gamestatus.Instance.RefreshTrapWorkers();
        }

        public bool IsPlaceholder()
        {
            return isBuildingPlaceholder;
        }

        public override void OnCollisionEnter2D(Collision2D collision)
        {
            base.OnCollisionEnter2D(collision);
        }

        public override void OnCollisionExit2D(Collision2D collision)
        {
            base.OnCollisionExit2D(collision);
        }

        public override void OnCollisionStay2D(Collision2D collision)
        {
            base.OnCollisionStay2D(collision);
        }

        public override void OnTriggerEnter2D(Collider2D collider)
        {
            base.OnTriggerEnter2D(collider);

            // check if collision was triggered by the child triggerer object
            if (trapTrigger != null)
            {
                if (CanTrigger(collider))
                {
                    IsTriggered = true;
                    triggeredBy.Add(collider);
                    StartCheckTriggerValidityCoroutine();
                }

                if (collider?.gameObject?.GetEntity() is Structure structure)
                {
                    if (!structure.isBuildingPlaceholder)
                    {
                        Refresh();
                    }
                }
            }
        }

        public override void OnTriggerExit2D(Collider2D collider)
        {
            base.OnTriggerExit2D(collider);

            // check if collision was triggered by the child triggerer object
            if (trapTrigger != null)
            {
                if (CanTrigger(collider))
                {
                    IsTriggered = false;
                    triggeredBy.Remove(collider);
                }
            }
        }

        public override void OnTriggerStay2D(Collider2D collider)
        {
            base.OnTriggerStay2D(collider);

            // check if collision was triggered by the child triggerer object
            if (!IsTriggered && trapTrigger != null)
            {
                if (CanTrigger(collider))
                { 
                    IsTriggered = true;
                }
            }
        }

        private bool CanTrigger(Collider2D collider)
        {
            //proc se to zaseklo

            if (collider.gameObject != null && collider.gameObject.GetEntity() is Character character && (canBeActivatedByFriendly || character.team != this.team))
            {
                if (character.isAlive)
                {
                    return true;
                }
            }

            return false;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
        }

        // Update is called once per frame
        public override void Update()
        {
            base.Update();

            if (!parentInitialized)
            {
                InitializeParentEntity();
            }
        }

        private void InitializeParentEntity()
        {
            if (this.parentEntity == null)
            {
                GridInformation gridInformation = Gamesystem.Instance.GridInformation;
                var tilemap = Gamesystem.Instance.StructuresTilemap;
                var posInt = GetTilePosition(tilemap);

                var objectAtTile = TilemapUtils.GetStructureGameobjectAtTile(gridInformation, posInt);
                if (objectAtTile != null)
                {
                    this.parentEntity = objectAtTile;

                    var objectAtTileStructure = objectAtTile.GetStructure();
                    if (objectAtTileStructure != null)
                    {
                        objectAtTileStructure.AddChildObject(this);
                    }
                }
            }

            parentInitialized = true;
        }

        public override bool CanGenerateAggressionInOthers()
        {
            return false;
        }

        public override void DeleteMe()
        {
            base.DeleteMe();

            /*if (isInTilemap)
            {
                var tilemap = Gamesystem.Instance.TrapsTilemap;
                var posInt = GetTilePosition(tilemap);

                tilemap.SetTile(posInt, null);
            }*/
        }

        public override void RegisterObject(GameObject prefab)
        {
            GameobjectHolder.Instance.traps.Add(this);
        }

        public override void UnregisterObject()
        {
            GameobjectHolder.Instance.traps.Remove(this);
        }

        public Vector3Int? GetWorkerAccessPoint()
        {
            const bool onlyFromBehind = false;

            var tilePosition = GetTilePosition(Gamesystem.Instance.GroundTilemap);
            var direction = GetForwardVector();
            var directionInt = TilemapUtils.Cast(direction);

            Vector3Int? posFound = null;
            while (!posFound.HasValue)
            {
                var tilemaps = new Tilemap[] {Gamesystem.Instance.StructuresTilemap, Gamesystem.Instance.TerrainTilemap};

                // behind heading
                var positionToSeek = tilePosition - directionInt;

                TileBase[] tiles = TilemapUtils.GetTilesAtPosition(positionToSeek, tilemaps);
                if (!tiles.Any())
                {
                    posFound = positionToSeek;
                    break;
                }

                if (!onlyFromBehind)
                {
                    // next to heading from left
                    positionToSeek = tilePosition + new Vector3Int(1, 0, 0);
                    tiles = TilemapUtils.GetTilesAtPosition(positionToSeek, tilemaps);
                    if (!tiles.Any())
                    {
                        posFound = positionToSeek;
                        break;
                    }

                    // next to heading from right
                    positionToSeek = tilePosition + new Vector3Int(-1, 0, 0);
                    tiles = TilemapUtils.GetTilesAtPosition(positionToSeek, tilemaps);
                    if (!tiles.Any())
                    {
                        posFound = positionToSeek;
                        break;
                    }
                }

                break;
            }

            return posFound;
        }

        public Vector3? GetWorkerAccessPointWorldPos()
        {
            var posInt = GetWorkerAccessPoint();

            if (posInt.HasValue)
            {
                return TilemapUtils.TileCenter(posInt.Value, Gamesystem.Instance.GroundTilemap);
            }

            return null;
        }

        public override IEnumerable<string> GetAdminInfoPanel()
        {
            return base.GetAdminInfoPanel().Union(new[]
            {
                $"HasAccessPoint: {GetWorkerAccessPoint().HasValue}"
            });
        }

        public override void OnDealDamage(Entity targetEntity, int damage)
        {
            base.OnDealDamage(targetEntity, damage);

            if(GetComponent<LightingCollider2D>() != null)
                GetComponent<LightingCollider2D>().enabled = false;

            if(GetComponent<DayLightingCollider2D>())
                GetComponent<DayLightingCollider2D>().enabled = true;
        }

        public override void OnNight()
        {
            base.OnNight();

            if(GetComponent<LightingCollider2D>() != null) 
                GetComponent<LightingCollider2D>().enabled = true;

            if(GetComponent<DayLightingCollider2D>())
                GetComponent<DayLightingCollider2D>().enabled = false;
        }

        public virtual void OnTrapTriggerUpdate(Vector3Int[] tiles, bool add)
        {
            if (add)
            {
                this.triggerTiles = this.triggerTiles.Union(tiles).Distinct().ToList();
                trapTrigger.AddTiles(tiles);
            }
            else
            {
                this.triggerTiles = this.triggerTiles.Except(tiles).Distinct().ToList();
                trapTrigger.RemoveTiles(tiles);
            }
        }

        public override void OnSelectedByPlayer(bool selected)
        {
            base.OnSelectedByPlayer(selected);

            if (!forceTriggerShown)
            {
                ShowTrigger(selected);
            }
        }

        public override void OnMouseHovered(bool selected)
        {
            base.OnMouseHovered(selected);

            if (!forceTriggerShown)
            {
                ShowTrigger(selected);
            }
        }

        private bool forceTriggerShown = false;
        public void ForceShowTrigger(bool show)
        {
            forceTriggerShown = show;

            ShowTrigger(show);
        }

        public void ShowTrigger(bool show)
        {
            trapTrigger.SetShown(show);
        }

        protected bool isTriggerCheckCoroutineActive = false;
        protected float triggerValidityCheckInterval = .3f;

        public virtual void StartCheckTriggerValidityCoroutine()
        {
            if (isTriggerCheckCoroutineActive) return;

            isTriggerCheckCoroutineActive = true;

            StartCoroutine(TriggerValidityCheckCoroutine());
        }

        public virtual bool IsStillTriggeringThisTrap(Collider2D collider)
        {
            var entity = collider.gameObject.GetEntity();
            if (entity == null) return false;

            if (!entity.isAlive) return false;

            bool isInside = false;

            if (this.trapTrigger.trapTriggerCollider.OverlapPoint(entity.GetPosition()))
            {
                isInside = true;
            }
            else if (this.trapTrigger.trapTriggerCollider.IsTouching(entity.GetPhysicsCollider()))
            {
                isInside = true;
            }

            if (isInside)
            {
                return true;
            }

            return false;
        }

        private IEnumerator TriggerValidityCheckCoroutine()
        {
            if (triggeredBy != null)
            {
                while (triggeredBy.Count > 0)
                {
                    bool wait = true;
                    foreach (var entity in triggeredBy)
                    {
                        if (!IsStillTriggeringThisTrap(entity))
                        {
                            triggeredBy.Remove(entity);
                            wait = false;
                            break;
                        }
                    }

                    if (wait)
                    {
                        yield return new WaitForSeconds(triggerValidityCheckInterval);
                    }
                }

                IsTriggered = false;
            }

            isTriggerCheckCoroutineActive = false;
        }
    }
}
