using System;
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
    public class Trap : Character, ITriggerable
    {
        protected TriggerParent triggerParent;

        [JsonProperty] public float reloadTrapSpeed = 2f;

        protected bool parentInitialized = false;

        [ES3NonSerializable][JsonIgnore] public List<Character> assignedWorkers = new List<Character>();

        public bool IsTriggered { get; set; }

        public float triggerAutoResetInterval = .75f;
        public float nextTriggerResetTime = 0f;

        public bool isReloading = false;

        public Trap()
        {
            this.team = Team.Settlers;
        }

        public override void Awake()
        {
            base.Awake();

            if (triggerParent == null)
            {
                triggerParent = GetComponentInChildren<TriggerParent>();
            }

            if (triggerParent == null)
            {
                IsTriggered = false;
            }
        }

        public override void Start()
        {
            base.Start();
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

            if (triggerParent != null)
            {
                triggerParent.RefreshScale();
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
            if (triggerParent != null)
            {
                if (CanTrigger(collider))
                {
                    IsTriggered = true;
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
            if (triggerParent != null)
            {
                if (CanTrigger(collider))
                {
                    IsTriggered = false;
                }
            }
        }

        public override void OnTriggerStay2D(Collider2D collider)
        {
            base.OnTriggerStay2D(collider);

            // check if collision was triggered by the child triggerer object
            if (!IsTriggered && triggerParent != null)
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
            if (collider.gameObject != null && collider.gameObject.GetEntity() is Character character)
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
    }
}
