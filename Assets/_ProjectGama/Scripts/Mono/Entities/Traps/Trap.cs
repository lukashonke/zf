using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Content;
using Assets._ProjectGama.Scripts.Common.Attributes;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Interfaces;
using Assets._ProjectGama.Scripts.Mono.Actions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters.Combat;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Scriptable;
using Assets._ProjectGama.Scripts.Scriptable.Upgrade;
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
        
        [FoldoutGroup("References")]
        public GameObject workerAccessPoint;

        [FoldoutGroup("Trap")] [ReadOnly] public Vector3Int[] tiles;

        [FoldoutGroup("References")]
        public ReloadIndicator reloadIndicator;

        [HideInInspector]
        public ReloadIndicator.TrapIndicatorState forcedIndicatorState = ReloadIndicator.TrapIndicatorState.Default;

        [FoldoutGroup("Trap")][Tooltip("List of tiles where this trap can be triggered.")]
        public List<Vector3Int> triggerTiles = new List<Vector3Int>();

        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("How long it takes a worker to reload this trap.")]
        public float reloadTrapSpeed = 2f;

        public float reloadTrapSpeedMul = 1f;
        
        public float reloadTrapSpeedAdd = 0f;
        
        [FoldoutGroup("Trap")][Tooltip("List of workers that are assigned to handle or reload this trap.")]
        public List<Character> assignedWorkers = new List<Character>();

        [JsonProperty][FoldoutGroup("Trap")][PropertyTooltip("If true, this trap is currently triggered.")]
        public bool IsTriggered { get; set; }

        [FoldoutGroup("Trap")][Tooltip("List of 2D colliders that are currently triggering this trap.")]
        public List<Collider2D> triggeredBy = new List<Collider2D>();

        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("Max distance from this trap in which player can still draw/specify a trigger. This is to not have triggers too far away from this trap.")]
        public int maxTriggerDistanceFromTrap = 10;

        [JsonProperty][FoldoutGroup("Trap")][Tooltip("If true, this trap is being reloaded")]
        public bool isReloading = false;

        [JsonProperty][FoldoutGroup("Trap")][Tooltip("If true, this trap can be activated even by friendly entities. (which can be fatal to them)")]
        public bool canBeActivatedByFriendly = true;

        [JsonProperty][FoldoutGroup("Trap")][Tooltip("Thickness of trigger")][OnValueChanged("RedrawTrigger")]
        public float triggerThickness = 0.5f;
        
        public Worker operatedBy;

        protected bool parentInitialized = false;

        protected bool isTriggerCheckCoroutineActive = false;
        protected float triggerValidityCheckInterval = .3f;

        private bool forceTriggerShown = false;
        
        protected int width = 1;
        protected int height = 1;

        protected Quaternion originalRotation;

        public Trap()
        {
            this.team = Team.Player;
        }

        public override void Awake()
        {
            base.Awake();

            this.originalRotation = transform.rotation;

            forcedIndicatorState = ReloadIndicator.TrapIndicatorState.Default;
            if (reloadIndicator != null)
            {
                reloadIndicator.UpdateState(forcedIndicatorState);
            }

            if (trapTrigger == null)
            {
                trapTrigger = GetComponentInChildren<TrapTrigger.TrapTrigger>();
            }

            if (reloadIndicator == null)
            {
                reloadIndicator = GetComponentInChildren<ReloadIndicator>();

                if (reloadIndicator != null)
                {
                    reloadIndicator.UnhookPosition();
                }
            }

            combat = new NoCombat(this);
        }

        public override void Start()
        {
            base.Start();

            if (trapTrigger != null)
            {
                trapTrigger.SetThickness(triggerThickness);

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

            RunDelayedStart();

            this.tiles = GetTiles();
        }

        /// <summary>
        /// initialize default tiles on which this trap can be triggered
        /// </summary>
        public void InitDefaultTrapTiles()
        {
            if(this.triggerTiles.Any())
                trapTrigger.RemoveTiles(this.triggerTiles.ToArray());
            trapTrigger.SetTiles(GetDefaultTriggerTiles().ToArray());

            ShowTrigger(false);
        }

        public override Func<Vector3, Vector3, List<Vector3Int>> GetPlaceholderVisualiseTilesArea()
        {
            return GetDefaultTriggerTilesFunc();
        }

        public virtual Func<Vector3, Vector3, List<Vector3Int>> GetDefaultTriggerTilesFunc()
        {
            int maxTriggerDistanceFromTrap = this.maxTriggerDistanceFromTrap;

            return (trapPosition, heading) =>
            {
                TilemapUtils.FirstTileInDirection(trapPosition, TilemapUtils.Cast(heading), Gamesystem.Instance.StructuresTilemap,
                    out List<Vector3Int> tiles, maxTriggerDistanceFromTrap,
                    tile =>
                    {
                        return Utils.CanBuildTrapTrigger(tile, Gamesystem.Instance.StructuresTilemap.WorldToCell(trapPosition), maxTriggerDistanceFromTrap);
                    });

                return tiles;
            };
        }

        /// <summary>
        /// get list of tiles, if something steps on them, this trap will be triggered
        /// </summary>
        public List<Vector3Int> GetDefaultTriggerTiles()
        {
            return GetDefaultTriggerTilesFunc()(GetPosition(), Utils.GetHeading(GetTransform()));
        }
        
        public override Vector3Int[] GetMultipleTilePositions()
        {
            return tiles;
        }

        /// <summary>
        /// true if this trap can be reloaded by worker or automatically
        /// </summary>
        /// <returns></returns>
        public virtual bool CanReload()
        {
            return false;
        }
        
        public virtual float GetTrapReloadSpeed()
        {
            return (reloadTrapSpeed * reloadTrapSpeedMul) + reloadTrapSpeedAdd;
        }

        public virtual bool HasResourcesToReload(bool createNotification)
        {
            return true;
        }

        /// <summary>
        /// start reloading of this trap
        /// </summary>
        /// <param name="reloadDuration">trap reload duration will be multiplied by this value</param>
        public virtual void StartReloading(float reloadDuration)
        {
            isReloading = true;
        }

        /// <summary>
        /// stop reloading this trap
        /// </summary>
        public virtual void StopReloading()
        {
            isReloading = false;
        }

        /// <summary>
        /// called when trap finished reloading successfully
        /// </summary>
        /// <param name="sendMsg">if true, visual message can be shown that the trap was reloaded</param>
        public virtual void Reload(bool sendMsg)
        {
            isReloading = false;
        }

        /// <summary>
        /// can be called to refresh all sorts of stuff after for example rotating the trap.
        /// </summary>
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

        public void RefreshTrigger()
        {
            //TODO pada
            Invoke("InitDefaultTrapTiles", .25f);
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
            //TODO proc se to zaseklo?

            if (collider.gameObject != null && collider.gameObject.GetEntity() is Character character && (canBeActivatedByFriendly || !character.IsFriendly(this)))
            {
                if (character.isAlive)
                {
                    return true;
                }
            }

            return false;
        }

        protected override void DelayedStart()
        {
            InitializeParentEntity();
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
                    this.parentEntityEntity = objectAtTile.GetEntity();

                    var objectAtTileStructure = objectAtTile.GetStructure();
                    if (objectAtTileStructure != null)
                    {
                        objectAtTileStructure.AddChildObject(this);
                    }
                }
            }

            parentInitialized = true;
        }
        
        private Vector3Int[] GetTiles()
        {
            if (width == 1 && height == 1)
            {
                return new Vector3Int[] {GetTilePosition(Gamesystem.Instance.StructuresTilemap)};
            }
            else
            {
                Debug.DrawRay(GetPosition(), GetForwardVector(), Color.yellow, 60f);

                var newTiles = TilemapUtils.GetTilePositionsFromBounds(triggerCollider.bounds, Gamesystem.Instance.StructuresTilemap);

                return newTiles;
            }
        }

        public override bool CanGenerateAggressionInOthers()
        {
            return false;
        }

        public override void DeleteMe()
        {
            base.DeleteMe();

            if (trapTrigger != null)
            {
                trapTrigger.DeleteMe();
            }

            if (reloadIndicator != null)
            {
                reloadIndicator.DeleteMe();
            }

            if (this.parentEntity != null)
            {
                if (this.parentEntity.GetEntity() is Structure s)
                {
                    s.RemoveChildObject(this);
                }
            }
        }

        public override void OnDrawGizmos()
        {
            base.OnDrawGizmos();

            if (tiles != null)
            {
                foreach (Vector3Int tile in tiles)
                {
                    Gizmos.color = new Color(.25f, .75f, .25f, 0.25f);
                    Gizmos.DrawCube(TilemapUtils.TileCenter(tile, Gamesystem.Instance.StructuresTilemap), new Vector3(1, 1, 1));
                }
            }
        }

        public override void RegisterObject(GameObject prefab)
        {
            GameobjectHolder.Instance.traps.Add(this);
        }

        public override void UnregisterObject()
        {
            GameobjectHolder.Instance.traps.Remove(this);
        }
        
        public static Vector3Int? GetWorkerAccessPoint(Quaternion originalRotation, Vector3Int tilePosition)
        {
            const bool onlyFromBehind = false;

            var direction = Utils.GetHeading(originalRotation);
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

        /// <summary>
        /// return tile position near this trap.
        /// This position is the 'access' point to working with this trap - if someone wants to do something with this trap - eg. reload it, this is the position he must go to.
        /// </summary>
        public Vector3Int? GetWorkerAccessPoint()
        {
            const bool onlyFromBehind = false;

            if (this.workerAccessPoint != null)
            {
                return Gamesystem.Instance.GroundTilemap.WorldToCell(this.workerAccessPoint.transform.position);
            }

            var tilePosition = GetTilePosition(Gamesystem.Instance.GroundTilemap);

            return GetWorkerAccessPoint(originalRotation, tilePosition);
            
            /*var direction = Utils.GetHeading(originalRotation);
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

            return posFound;*/
        }

        public void SetBeingOperatedBy(Worker worker)
        {
            this.operatedBy = worker;
        }

        /// <summary>
        /// return position near this trap.
        /// This position is the 'access' point to working with this trap - if someone wants to do something with this trap - eg. reload it, this is the position he must go to.
        /// </summary>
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

        /// <summary>
        /// called when trap triggering this trap were updated (for example by player)
        /// </summary>
        /// <param name="tiles">tiles added to the list of already existing tiles. Might contain duplicates</param>
        /// <param name="add">if true, tiles are added. If false, tiles are removed</param>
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

        public void ForceShowTrigger(bool show)
        {
            forceTriggerShown = show;

            ShowTrigger(show);
        }

        public void ShowTrigger(bool show)
        {
            trapTrigger.SetShown(show);
        }

        /// <summary>
        /// start coroutine which is checking if entities triggering this trap are still triggering it
        /// </summary>
        public virtual void StartCheckTriggerValidityCoroutine()
        {
            if (isTriggerCheckCoroutineActive) return;

            isTriggerCheckCoroutineActive = true;

            StartCoroutine(TriggerValidityCheckCoroutine());
        }

        public void RedrawTrigger()
        {
            if (trapTrigger != null)
            {
                trapTrigger.Redraw();
            }
        }

        /// <summary>
        /// return true if this entity can still trigger this trap (is in the right position on the trigger, etc)
        /// </summary>
        public virtual bool IsStillTriggeringThisTrap(Collider2D collider)
        {
            var entity = collider.gameObject.GetEntity();
            if (entity == null) return false;

            if (!entity.isAlive) return false;

            if (this.trapTrigger.trapTriggerCollider == null) return false;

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

        public virtual bool CanDoAnyCustomAiAction(Worker worker)
        {
            return false;
        }

        public enum WorkerCustomActionResult
        {
            None,
            AbortReloadTrapsActivity
        }

        public virtual WorkerCustomActionResult DoAnyAiCustomAction(Worker worker)
        {
            return WorkerCustomActionResult.None;
        }

        public virtual bool CanBeAttacked()
        {
            return false;
        }
        
        public override bool WhenBuiltOnWallOccupiesFullWall()
        {
            return true;
        }

        public override bool BuyAndApplyUpgrade(PurchasableOfferDef upgrade, bool payCost = true)
        {
            var retValue = base.BuyAndApplyUpgrade(upgrade, payCost);

            if (upgrade.Purchasable is EntityUpgradeDef trapUpgrade)
            {
                switch (trapUpgrade.upgradeBranch)
                {
                    case UpgradeBranch.Branch1:
                        forcedIndicatorState = ReloadIndicator.TrapIndicatorState.Upgrade1;
                        break;
                    case UpgradeBranch.Branch2:
                        forcedIndicatorState = ReloadIndicator.TrapIndicatorState.Upgrade2;
                        break;
                }
                
                if (reloadIndicator != null)
                {
                    reloadIndicator.UpdateState(forcedIndicatorState);
                }
            }

            return retValue;
        }

        public override bool EditorCheckCanExistHere(params GameObject[] ignore)
        {
            var thisTilePos = GetTilePosition(Gamesystem.Instance.StructuresTilemap);
            
            foreach (Collider2D around in Utils.GetObjectsAtPosition(GetPosition(), 6f))
            {
                var entity = around.gameObject.GetEntity();

                if (entity == this || ignore.Contains(around.gameObject)) continue;
                
                if (entity != null && entity is Trap)
                {
                    if (entity.GetTilePosition(Gamesystem.Instance.StructuresTilemap) == thisTilePos)
                    {
                        return false;
                    }
                }
            }

            return true;
        }
        
        private static void OnSell(List<Entity> obj, int val)
        {
            foreach (Trap structure in obj.Where(o => o is Trap))
            {
                structure.OnPlayerDestroy();
                structure.DeleteMe();
            }
        }
        
        private static PlayerOrder[] actions;
        public static List<PlayerOrder> GetActions()
        {
            if (actions == null)
            {
                actions = new PlayerOrder[]
                {
                    new PlayerOrder
                    {
                        preferedSlotIndex = 11,
                        defaultLabel = "Sell",
                        onClick = OnSell,
                        icon = Gamesystem.References.orderStopIcon
                    },
                };
            }

            return actions.ToList();
        }
    }
}
