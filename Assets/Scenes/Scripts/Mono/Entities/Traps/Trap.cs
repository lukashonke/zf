using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Data.Ai;
using Assets.Scenes.Scripts.Data.Ai.Modules;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Interfaces;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Structures;
using Assets.Scenes.Scripts.Util;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Tilemaps;
using Object = UnityEngine.Object;

namespace Assets.Scenes.Scripts.Mono.Entities.Traps
{
    [JsonObject(MemberSerialization.OptIn)]
    public abstract class Trap : Character, ITriggerable
    {
        protected TrapTrigger.TrapTrigger trapTrigger;

        [JsonProperty] public List<Vector3Int> tiles = new List<Vector3Int>();
        [JsonProperty] public float reloadTrapSpeed = 2f;

        protected bool parentInitialized = false;

        [ES3NonSerializable][JsonIgnore] public List<Character> assignedWorkers = new List<Character>();

        public bool IsTriggered { get; set; }
        public List<Collider2D> triggeredBy = new List<Collider2D>();

        public float triggerAutoResetInterval = .75f; // TODO obsolete remove
        public float nextTriggerResetTime = 0f;

        public int maxTriggerDistanceFromTrap = 10;

        public bool isReloading = false;

        public bool canBeActivatedByFriendly = true;

        public Trap()
        {
            this.team = Team.Settlers;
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
                if (this.tiles.Any())
                {
                    trapTrigger.AddTiles(this.tiles.ToArray());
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
            if(this.tiles.Any())
                trapTrigger.RemoveTiles(this.tiles.ToArray());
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
            if (isPlaceholder) return;

            if (trapTrigger != null)
            {
                trapTrigger.RefreshScale();
            }

            Gamestatus.Instance.RefreshTrapWorkers();
        }

        public bool IsPlaceholder()
        {
            return isPlaceholder;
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
                    nextTriggerResetTime = Time.time + triggerAutoResetInterval;
                }

                if (collider?.gameObject?.GetEntity() is Structure structure)
                {
                    if (!structure.isPlaceholder)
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
                    nextTriggerResetTime = Time.time + triggerAutoResetInterval;
                }
            }
        }

        private bool CanTrigger(Collider2D collider)
        {
            //proc se to zaseklo

            if (collider.gameObject != null && collider.gameObject.GetEntity() is Character character && (canBeActivatedByFriendly || character.team != this.team))
            {
                if (character.isAlive && !(character is Structure))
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
            return true;
        }

        public override void DeleteMe(bool destroyGameobject=true)
        {
            base.DeleteMe(destroyGameobject);

            /*if (isInTilemap)
            {
                var tilemap = Gamesystem.Instance.TrapsTilemap;
                var posInt = GetTilePosition(tilemap);

                tilemap.SetTile(posInt, null);
            }*/
        }

        public override void RegisterObject(GameObject prefab)
        {
            GameobjectSelector.Instance.traps.Add(this);
        }

        public override void UnregisterObject()
        {
            GameobjectSelector.Instance.traps.Remove(this);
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
                this.tiles = this.tiles.Union(tiles).Distinct().ToList();
                trapTrigger.AddTiles(tiles);
            }
            else
            {
                this.tiles = this.tiles.Except(tiles).Distinct().ToList();
                trapTrigger.RemoveTiles(tiles);
            }
        }

        public override void OnSelected(bool selected)
        {
            base.OnSelected(selected);

            if (!forceTriggerShown)
            {
                ShowTrigger(selected);
            }
        }

        public override void OnHoverSelected(bool selected)
        {
            base.OnHoverSelected(selected);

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
