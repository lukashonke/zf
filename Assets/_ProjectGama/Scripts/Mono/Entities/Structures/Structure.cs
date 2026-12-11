using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Content;
using Assets._ProjectGama.Scripts.Common.Attributes;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Actions;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Mono.MapEditors;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Assets._ProjectGama.Scripts.Scriptable;
using Assets._ProjectGama.Scripts.Scriptable.Upgrade;
using Assets._ProjectGama.Scripts.Util;
using FoW;
using Newtonsoft.Json;
using Pathfinding;
using Shapes;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.Tilemaps;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Structures
{
    public enum StructureType
    {
        Door,
        Wall
    }

    /// <summary>
    /// represents a static structure, eg. piece of wall, that is usually built by player
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public abstract class Structure : Entity, ICanQueueBuild
    {
        [FoldoutGroup("References")] 
        public GameObject spawnUnitPosition;
        
        //TODO Tile dat pryc u Structures a pouzivat jen GridInformation na ulozeni infa o tom kde je Structure
        [ReadOnly][FoldoutGroup("Structure")] public Tile tile;

        [FoldoutGroup("Structure")] 
        public SpriteRenderer damageOverlay;
        [FoldoutGroup("Structure")] 
        public SpriteMask damageOverlayMask;
        [FoldoutGroup("Structure")] 
        public DamageOverlayType damageOverlayType = DamageOverlayType.Unknown;

        [FoldoutGroup("Structure")] 
        public GameObject leftOverWhenKilled;

        [ReadOnly][FoldoutGroup("Structure")] 
        public Vector3Int startPosition;
        [ReadOnly][FoldoutGroup("Structure")] 
        public Vector3Int[] tilesPositions;
        
        public int width = 1;
        public int height = 1;

        [FoldoutGroup(Constants.balancePrefabTabName)][Upgradable] 
        public int regenerateHpAmount = 10;
        [FoldoutGroup(Constants.balancePrefabTabName)][Upgradable] 
        public float regenerateHpIntervalSec = 1f;
        
        [FoldoutGroup(Constants.balancePrefabTabName)][Upgradable] 
        public float delayToRegenerateHpSinceReceivedDamage = 10f;

        /// <summary>
        /// objects built on this structure, eg. traps built upon this structure 
        /// </summary>
        protected List<Entity> childObjects = null;

        protected GameObject permanentInfo;

        [FoldoutGroup("Structure")]
        public const float structureBoundsIncrease = .125f;

        private bool leftOverSpawned = false;

        [FoldoutGroup("Structure")]
        public bool canBeAttackedWhenSeen = false;

        [FoldoutGroup("Structure")]
        public bool unmaskFow = false;
        
        [FoldoutGroup("Structure")]
        public Vector2Int unmaskFowSize = Vector2Int.zero;

        [FoldoutGroup("References")]
        public CompositeStructure parentStructure;

        [FoldoutGroup("Structure")]
        public int buildUnitsQueueSize = 5;
        
        [FoldoutGroup("Structure")]
        public int buildUnitsInProgressCount = 1;

        [ReadOnly][FoldoutGroup("Structure")]
        public Vector3? spawnUnitWaypoint;
        
        [JsonProperty][FoldoutGroup("Upgrades")][Tooltip("List of upgrades owned by this entity.")][ReadOnly] 
        public HashSet<string> upgrades = new HashSet<string>();

        [FoldoutGroup("Structure")]
        public float buildDurationMul = 1.0f;
        
        [ReadOnly]public List<ScheduledBuild> scheduledBuilds = null;
        [ReadOnly]public List<ScheduledBuild> inProgressBuilds = null;
        
        public bool isWalkable = true;
        
        [FoldoutGroup("Main")][Upgradable][Tooltip("How much building speed is boosted. 0 = no boost, 0.5 = 50% boost.")]
        public float buildingBoost = 0;

        public StructureMaterial material = StructureMaterial.Wood;
        
        [FoldoutGroup(Constants.balancePrefabTabName)][Upgradable] [Tooltip("TODO")]
        public int experienceAwarded = 0;

        [FoldoutGroup(Constants.balancePrefabTabName)][Upgradable] [Tooltip("If 0, experience is only awarded if the soldier deals any damage to this zombie. If > 0, experience is given to all soldiers near the zombie in this distance.")]
        public float experienceAwardedRadius = 20f;

        public override void Awake()
        {
            base.Awake();

            this.permanentInfo = this.transform.Find("PermanentInfo")?.gameObject;

            parentStructure = GetComponentInParent<CompositeStructure>();
            
            if (upgrades == null)
            {
                upgrades = new HashSet<string>();
            }
        }

        public override void Start()
        {
            base.Start();

            if (CanRegisterObject())
            {
                var tilemap = Gamesystem.Instance.StructuresTilemap;
                startPosition = tilemap.WorldToCell(GetPosition());

                this.tilesPositions = GetTiles().ToArray();
                if (tile != null)
                {
                    foreach (Vector3Int tilePos in tilesPositions)
                    {
                        tilemap.SetTile(tilePos, this.tile);
                    }
                }

                GridInformation gridInformation = Gamesystem.Instance.GridInformation;

                foreach (Vector3Int tilePos in tilesPositions)
                {
                    if (RegisterStructureToTile(GetPosition()))
                    {
                        //Debug.DrawLine(GetPosition(), tilePos, Color.yellow, 60f);
                        gridInformation.SetPositionProperty(tilePos, "Structure", (Object)this.gameObject);
                    }

                    if (!AllowRoomOnTiles())
                    {
                        var room = RoomUtils.GetRoomAtTile(tilePos);
                        if (room != null)
                        {
                            Gamesystem.Instance.MapEditor.UnsetRoomAtTiles(new Vector3Int[] { tilePos });
                        }
                    }
                }

                UpdatePathfindingGraph(GetPathfindingBounds(), false);

                RefreshTrapTriggers();

                Gamesystem.Instance.FogOfWar.SetFog(GetPosition(), 0);

                UpdateNeighbours();
                
                StartCoroutine(RegenerateHpCoroutine());
                
                Gamesystem.Instance.MapEditor.RefreshPathVisualisers();
            }
        }

        public virtual int GetStructurePathfindingTag()
        {
            return Utils.pathfindingBuildingTag;
        }

        public override void UpdatePathfindingGraph(Bounds bounds, bool destroying)
        {
            if (isBuilding)
            {
                Utils.UpdatePathfindingGraph(physicsCollider.bounds, (node) => node.Tag = (uint) (destroying ? 0 : GetStructurePathfindingTag()));
                
                /*var update = new GraphUpdateObject(physicsCollider.bounds);
                
                if (!destroying)
                {
                    update.modifyTag = true;
                    update.setTag = Utils.pathfindingBuildingTag;
                }
                else
                {
                    update.modifyTag = true;
                    update.setTag = 0;
                }

                AstarPath.active.UpdateGraphs(update, Single.MinValue);*/
            }
            else
            {
                base.UpdatePathfindingGraph(bounds, destroying);
            }
        }

        public bool isBuilding = false;
        
        public override ReceiveDamageResult ReceiveDamage(int damage, Entity dealer, bool isCritical, Vector3 damageLocation, AttackType attackType)
        {
            lastReceivedDamage = Time.time;

            var retValue = base.ReceiveDamage(damage, dealer, isCritical, damageLocation, attackType);

            UpdateDamageOverlay();

            if (!isAlive)
            {
                if (leftOverWhenKilled != null && !leftOverSpawned)
                {
                    leftOverSpawned = true;
                    Object.Instantiate(leftOverWhenKilled, GetPosition(), Quaternion.identity);
                }
            }

            return retValue;
        }

        public void UpdateDamageOverlay()
        {
            if (damageOverlay != null)
            {
                if (damageOverlayMask != null)
                {
                    damageOverlayMask.sprite = this.spriteRenderer.sprite;
                }

                var overlays = Gamesystem.Instance.visualSettings.damageOverlay[damageOverlayType];

                var step = maxHp / (float)(overlays.Count + 1);

                var overlayIndex = overlays.Count - (int)Math.Ceiling(hp / (float)step);

                if (overlayIndex == -1) return;

                try
                {
                    damageOverlay.sprite = overlays[overlayIndex];
                }
                catch (Exception e)
                {
                    Debug.LogError($"Wrong overlayIndex {overlayIndex} - only has {overlays.Count}");
                }
            }
        }

        private float lastReceivedDamage;
        

        protected virtual IEnumerator RegenerateHpCoroutine()
        {
            var waiter = new WaitForSeconds(Random.Range(0, regenerateHpIntervalSec));
            
            yield return waiter;
            
            waiter = new WaitForSeconds(regenerateHpIntervalSec);

            while (isAlive)
            {
                if (hp < maxHp)
                {
                    if (lastReceivedDamage + delayToRegenerateHpSinceReceivedDamage < Time.time)
                    {
                        hp += regenerateHpAmount;
                        if (hp > maxHp)
                        {
                            hp = maxHp;
                        }
                        
                        UpdateHealthBar();

                        UpdateDamageOverlay();
                    }
                }

                yield return waiter;
            }
        }

        protected void UpdateNeighbours()
        {
            var tilemap = Gamesystem.Instance.StructuresTilemap;
            var tilePosition = tilemap.WorldToCell(GetPosition());

            (GetNeighbourWall(new Vector3Int(tilePosition.x - 1, tilePosition.y, tilePosition.z)) as DynamicSpriteWall)?.UpdateCurrentSprite();
            (GetNeighbourWall(new Vector3Int(tilePosition.x + 1, tilePosition.y, tilePosition.z)) as DynamicSpriteWall)?.UpdateCurrentSprite();
            (GetNeighbourWall(new Vector3Int(tilePosition.x, tilePosition.y + 1, tilePosition.z)) as DynamicSpriteWall)?.UpdateCurrentSprite();
            (GetNeighbourWall(new Vector3Int(tilePosition.x, tilePosition.y - 1, tilePosition.z)) as DynamicSpriteWall)?.UpdateCurrentSprite();

            NotifyNearbyEntities(Utils.seeEntitesSoldiersMask);
        }

        private void RefreshTrapTriggers()
        {
            if (AllowTriggerOnTiles()) return;

            var objectsAtPos = Utils.GetObjectsAtPosition(GetPosition(), 1f);
            foreach (Collider2D po in objectsAtPos)
            {
                if (po.gameObject != null)
                {
                    var trigger = po.gameObject.GetComponent<TrapTrigger.TrapTriggerChild>();
                    if (trigger != null)
                    {
                        trigger.RefreshParent();
                        //trigger.RefreshScale();
                    }
                }
            }
        }

        /// <summary>
        /// return list of tiles this structure is positioned on
        /// </summary>
        private IEnumerable<Vector3Int> GetTiles()
        {
            if (width == 1 && height == 1)
            {
                return new Vector3Int[] {this.startPosition};
            }
            else
            {
                Debug.DrawRay(GetPosition(), GetForwardVector(), Color.yellow, 60f);

                //var heading = GetForwardVector();

                /*List<Vector3Int> tiles = new List<Vector3Int>();
                for (int x = 0; x < width; x++)
                {
                    for (int y = 0; y < height; y++)
                    {
                        var addWidth = new Vector3(heading.x, heading.y) * x;

                        //tiles.Add(new Vector3Int(startPosition.x + x, startPosition.y + y, startPosition.z));
                        tiles.Add(new Vector3Int( (startPosition.x + (int)addWidth.x), (startPosition.y + (int)addWidth.y), startPosition.z));
                    }
                }*/

                var newTiles = TilemapUtils.GetTilePositionsFromBounds(triggerCollider.bounds, Gamesystem.Instance.StructuresTilemap);

                return newTiles;
            }
        }

        public override Vector3 GetForwardVector()
        {
            float angleRad = (transform.rotation.eulerAngles.z) * Mathf.Deg2Rad;
            return new Vector3(Mathf.Cos(angleRad), Mathf.Sin(angleRad), 0);
        }

        public override void OnDie(Entity killer)
        {
            base.OnDie(killer);
            
            if (experienceAwarded > 0)
            {
                if (experienceAwardedRadius > 0)
                {
                    Collider2D[] buffer = new Collider2D[512];

                    var count = Utils.GetObjectsAtPosition(GetPosition(), buffer, experienceAwardedRadius, 1 << Utils.SOLDIERS_LAYER);
                    for (int i = 0; i < count; i++)
                    {
                        var collider = buffer[i];

                        var entity = collider.gameObject.GetEntity();
                        if (entity is Character ch && !ch.IsFriendly(this))
                        {
                            ch.AddXp(experienceAwarded);
                        }
                    }
                }
            }
            
            if (DeleteOnDie())
            {
                DeleteMe();
            }

            PlaySound(onDieSound);
        }

        public virtual bool DeleteOnDie()
        {
            return true;
        }

        public override Vector3Int[] GetMultipleTilePositions()
        {
            return tilesPositions;
        }

        public override void DeleteMe()
        {
            var bounds = GetPathfindingBounds();

            if (isBuilding)
            {
                bounds = physicsCollider.bounds;
            }

            DespawnAttachedPooledObjects();

            if (tile != null && CanRegisterObject())
            {
                foreach (Vector3Int tilePos in this.tilesPositions)
                {
                    Gamesystem.Instance.StructuresTilemap.SetTile(tilePos, null);
                }
            }

            if (tilesPositions != null && RegisterStructureToTile(GetPosition()))
            {
                foreach (Vector3Int tilePos in this.tilesPositions)
                {
                    Gamesystem.Instance.GridInformation.ErasePositionProperty(tilePos, "Structure");
                }
            }

            if (childObjects != null)
            {
                foreach (Entity o in childObjects.ToList())
                {
                    if(o != null) o.DeleteMe();
                }
            }

            if (scheduledBuilds != null)
            {
                foreach (ScheduledBuild build in scheduledBuilds)
                {
                    build.Abort();
                }
            }

            if (inProgressBuilds != null)
            {
                foreach (ScheduledBuild build in inProgressBuilds)
                {
                    build.Abort();
                }
            }

            

            UpdateNeighbours();

            //AstarPath.active.UpdateGraphs(bounds, 0.25f);

            UpdatePathfindingGraph(bounds, true);

            RefreshTrapTriggers();
            
            Gamesystem.Instance.MapEditor.RefreshPathVisualisers();
            
            base.DeleteMe();
        }

        protected Structure GetNeighbourWall(Vector3Int pos)
        {
            GridInformation gridInformation = Gamesystem.Instance.GridInformation;

            var structure = TilemapUtils.GetStructureAtTile(gridInformation, pos);
            if (structure != null && (structure is Wall || structure is Door))
            {
                return structure;
            }

            return null;
        }

        protected bool IsNeighbourWallAt(Vector3Int pos)
        {
            return GetNeighbourWall(pos) != null;
        }

        /// <summary>
        /// add child object to this structure - object that cannot live without this structure.
        /// Example: trap built upon wall
        /// </summary>
        public virtual void AddChildObject(Entity obj)
        {
            if(childObjects == null) childObjects = new List<Entity>();

            childObjects.Add(obj);
        }
        
        public virtual void RemoveChildObject(Entity obj)
        {
            if (childObjects != null)
            {
                childObjects.Remove(obj);
            }
        }

        public virtual List<Entity> GetChildObjects()
        {
            return childObjects;
        }

        /// <summary>
        /// returns Bounds that represent rectangle which is slightly wider and longer than this structure
        /// </summary>
        public override Bounds GetBoundsBox()
        {
            //TODO !!! cache this and refresh when neighbour structures change

            var neighbourStructures = TilemapUtils.GetSurroundingTiles(startPosition, Gamesystem.Instance.StructuresTilemap);
            var neighbourTerrain = TilemapUtils.GetSurroundingTiles(startPosition, Gamesystem.Instance.TerrainTilemap);

            var rightHasTile = neighbourStructures[0] != null || neighbourTerrain[0] != null;
            var leftHasTile = neighbourStructures[1] != null || neighbourTerrain[1] != null;
            var upHasTile = neighbourStructures[2] != null || neighbourTerrain[2] != null;
            var downHasTile = neighbourStructures[3] != null || neighbourTerrain[3] != null;

            bool horizontal = rightHasTile && leftHasTile;
            bool vertical = upHasTile && downHasTile;

            var center = GetPosition();

            if (horizontal && vertical)
            {
                // surrounded by structures completely
                return new Bounds(GetPosition(), this.transform.localScale);
            }
            else if (horizontal) // 2-3 sides
            {
                if (upHasTile)
                {
                    // jen dolu zvys
                    var height = transform.localScale.y * (1+structureBoundsIncrease);
                    center = new Vector3(center.x, center.y - structureBoundsIncrease/2f);
                    return new Bounds(center, new Vector3(transform.localScale.x, height));
                }
                else if (downHasTile)
                {
                    // jen nahoru zvys
                    var height = transform.localScale.y * (1+structureBoundsIncrease);
                    center = new Vector3(center.x, center.y + structureBoundsIncrease/2f);
                    return new Bounds(center, new Vector3(transform.localScale.x, height));                    
                    
                }
                else
                {
                    return new Bounds(GetPosition(), new Vector3(transform.localScale.x, transform.localScale.y * (1 + structureBoundsIncrease * 2)));
                }
            }
            else if(vertical) // 2-3 sides
            {
                if (rightHasTile)
                {
                    // posun doleva
                    var width = transform.localScale.x * (1+structureBoundsIncrease);
                    center = new Vector3(center.x - structureBoundsIncrease/2f, center.y);
                    return new Bounds(center, new Vector3(width, transform.localScale.y));
                }
                else if(leftHasTile)
                {
                    // posun doprava
                    var width = transform.localScale.x * (1+structureBoundsIncrease);
                    center = new Vector3(center.x + structureBoundsIncrease/2f, center.y);
                    return new Bounds(center, new Vector3(width, transform.localScale.y));
                }
                else
                {
                    return new Bounds(GetPosition(), new Vector3(transform.localScale.x * (1 + structureBoundsIncrease * 2), transform.localScale.y));
                }
            }
            else if (!leftHasTile && !rightHasTile && !upHasTile && !downHasTile)
            {
                return new Bounds(GetPosition(), new Vector3(transform.localScale.x * (1 + structureBoundsIncrease * 2), transform.localScale.y * (1 + structureBoundsIncrease * 2)));
            }
            else // one side
            {
                var width = transform.localScale.x;
                var height = transform.localScale.y;

                if (upHasTile)
                {
                    // posun dolu
                    center = new Vector3(center.x, center.y - structureBoundsIncrease/2f);
                    height += structureBoundsIncrease;

                    if (!rightHasTile && !leftHasTile)
                    {
                        width += structureBoundsIncrease * 2;
                    }
                }
                if (downHasTile)
                {
                    // posun nahoru
                    center = new Vector3(center.x, center.y + structureBoundsIncrease/2f);
                    height += structureBoundsIncrease;

                    if (!rightHasTile && !leftHasTile)
                    {
                        width += structureBoundsIncrease * 2;
                    }
                }
                if (rightHasTile)
                {
                    center = new Vector3(center.x - structureBoundsIncrease/2f, center.y);
                    width += structureBoundsIncrease;

                    if (!upHasTile && !downHasTile)
                    {
                        height += structureBoundsIncrease * 2;
                    }
                }
                if(leftHasTile)
                {
                    center = new Vector3(center.x + structureBoundsIncrease/2f, center.y);
                    width += structureBoundsIncrease;

                    if (!upHasTile && !downHasTile)
                    {
                        height += structureBoundsIncrease * 2;
                    }
                }

                return new Bounds(center, new Vector3(width, height));
            }
        }
        
        public override void OnDrawGizmos()
        {
            base.OnDrawGizmos();

            foreach (Vector3Int tile in tilesPositions)
            {
                Gizmos.color = new Color(.25f, .25f, .75f, 0.25f);
                Gizmos.DrawCube(TilemapUtils.TileCenter(tile, Gamesystem.Instance.StructuresTilemap), new Vector3(1, 1, 1));
            }
        }

        public override bool HasBoundsBox()
        {
            return true;
        }

        private FowUnmask fowUnmask;
        public override void RegisterObject(GameObject prefab)
        {
            GameobjectHolder.Instance.AddStructure(this);

            if (isBuilding)
            {
                GameobjectHolder.Instance.buildings.Add(this);
            }

            if (unmaskFow)
            {
                this.fowUnmask = FowUnmask.Create(gameObject, unmaskFowSize.x, unmaskFowSize.y, Gamesystem.Instance.FogOfWar);
                GameobjectHolder.Instance.fowDrawInfos.Add(this.fowUnmask);
            }
        }

        public override void UnregisterObject()
        {
            GameobjectHolder.Instance.RemoveStructure(this);

            if (isBuilding)
            {
                GameobjectHolder.Instance.buildings.Remove(this);
            }

            if (unmaskFow)
            {
                GameobjectHolder.Instance.fowDrawInfos.Remove(fowUnmask);
            }
        }

        public virtual string GetPermanentTextInfo()
        {
            return null;
        }

        public virtual void UpdatePermanentTextInfo()
        {
            if (this.permanentInfo != null)
            {
                var text = GetPermanentTextInfo();

                if (text != null) this.permanentInfo.GetComponent<TextMeshPro>().text = text;
            }
        }

        public override bool CanGenerateAggressionInOthers()
        {
            return false;
        }

        /// <summary>
        /// return point near this structure.
        /// This point is the 'access' point to working with this structure - if someone wants to do something with this structure, this is the position he must go to.
        /// </summary>
        public Vector3? GetAccessPointWorldPos()
        {
            var posInt = GetAccessPoint();

            if (posInt.HasValue)
            {
                return TilemapUtils.TileCenter(posInt.Value, Gamesystem.Instance.GroundTilemap);
            }

            return null;
        }

        public virtual StructureMaterial GetMaterial()
        {
            return material;
        }

        /// <summary>
        /// return point near this structure in tilemap position
        /// This point is the 'access' point to working with this structure - if someone wants to do something with this structure, this is the position he must go to 
        /// </summary>
        public Vector3Int? GetAccessPoint()
        {
            Vector3Int? posFound = null;

            foreach (Vector3Int tilePosition in tilesPositions)
            {
                var direction = GetForwardVector();
                var directionInt = TilemapUtils.Cast(direction);
                
                var tilemaps = new Tilemap[] {Gamesystem.Instance.StructuresTilemap, Gamesystem.Instance.TerrainTilemap};

                // in front of heading
                var positionToSeek = tilePosition + directionInt;

                TileBase[] tiles = TilemapUtils.GetTilesAtPosition(positionToSeek, tilemaps);
                if (!tiles.Any())
                {
                    posFound = positionToSeek;
                    break;
                }

                // behind
                positionToSeek = tilePosition - directionInt;

                tiles = TilemapUtils.GetTilesAtPosition(positionToSeek, tilemaps);
                if (!tiles.Any())
                {
                    posFound = positionToSeek;
                    break;
                }
            }

            return posFound;
        }

        protected bool drawingDebugInfo = false;

        public override void DrawShapes(Camera camera)
        {
            base.DrawShapes(camera);

            if (drawingDebugInfo)
            {
                foreach (Vector3Int tile in GetTiles())
                {
                    TilemapUtils.DebugTile(tile, new Color(0, 0, 1, 0.5f));
                }
            }
        }

        public virtual bool AllowRoomOnTiles()
        {
            return true;
        }

        public virtual bool AllowTriggerOnTiles()
        {
            return false;
        }

        public virtual bool ActsAsGroundWhenBuilding()
        {
            return false;
        }

        public virtual bool RegisterStructureToTile(Vector3 position)
        {
            return true;
        }

        public virtual bool CanBeAttacked()
        {
            return canBeAttackedWhenSeen;
        }

        [Button("Debug Tiles")]
        public void DebugTile()
        {
            drawingDebugInfo = !drawingDebugInfo;
        }

        public Room GetRoom()
        {
            var tilePosition = Gamesystem.Instance.StructuresTilemap.WorldToCell(GetPosition());

            return Gamesystem.Instance.GridInformation.GetPositionProperty(tilePosition, "Room", (Object)null) as Room;
        }
        
        private static void OnSell(List<Entity> obj, int val)
        {
            foreach (Structure structure in obj.Where(o => o is Structure))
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
        
        public override bool CanBurn()
        {
            return material == StructureMaterial.Wood;
        }

        public override IEnumerable<ContextAction> GetContextMenuActions()
        {
            return base.GetContextMenuActions().Union(new List<ContextAction>());
        }

        public void AddScheduledBuild(ScheduledBuild build)
        {
            if (scheduledBuilds == null)
            {
                scheduledBuilds = new List<ScheduledBuild>();
            }
            
            if (inProgressBuilds == null)
            {
                inProgressBuilds = new List<ScheduledBuild>();
            }
            
            build.buildStart = Time.time;
            build.buildEnd = Time.time + (build.menuItem.GetBuildDuration() * buildDurationMul * (1 - buildingBoost));

            scheduledBuilds.Add(build);
            
            //TODO UI support when selected

            UpdateInProgressBuilds();

            if (!updateScheduleBuildCoroutineRunning)
            {
                StartCoroutine(UpdateScheduleBuildCoroutine());
            }
        }

        public List<ScheduledBuild> GetScheduledBuilds()
        {
            return scheduledBuilds;
        }

        public List<ScheduledBuild> GetInProgressBuilds()
        {
            return inProgressBuilds;
        }

        public bool BuildQueueDisplayNotifications()
        {
            return false;
        }

        public bool IsAlreadyScheduled(BuildMenuItem item)
        {
            if (scheduledBuilds == null)
            {
                scheduledBuilds = new List<ScheduledBuild>();
            }
            
            return scheduledBuilds.Any(sb => sb.menuItem == item);
        }

        public bool CanScheduleBuild(BuildMenuItem item)
        {
            if (item.entity is UpgradeBuildEntity upgradeItem)
            {
                if (upgrades.Contains(upgradeItem.upgrade.id))
                {
                    return false;
                }
            }

            return true;
        }

        private bool updateScheduleBuildCoroutineRunning = false;

        private IEnumerator UpdateScheduleBuildCoroutine()
        {
            updateScheduleBuildCoroutineRunning = true;

            while(scheduledBuilds.Count > 0)
            {
                foreach (ScheduledBuild build in scheduledBuilds)
                {
                    if (build.aborted)
                    {
                        scheduledBuilds.Remove(build);
                        inProgressBuilds.Remove(build);
                        break;
                    }

                    build.OnUpdateInProgress();
                }

                yield return null;
            }

            updateScheduleBuildCoroutineRunning = false;
        }
        
        public void UpdateInProgressBuilds()
        {
            int freeLimit = GetLimitBuildsInProgressCount(null);
            int currentBuilding = inProgressBuilds.Count(b => !b.aborted);

            while (freeLimit > currentBuilding)
            {
                var newBuildingItem = scheduledBuilds.FirstOrDefault(sb => !sb.aborted && !sb.inProgress);
                if (newBuildingItem != null)
                {
                    newBuildingItem.buildStart = Time.time;
                    newBuildingItem.buildEnd = Time.time + newBuildingItem.menuItem.GetBuildDuration();

                    inProgressBuilds.Add(newBuildingItem);
                    newBuildingItem.inProgress = true;

                    currentBuilding = inProgressBuilds.Count();
                }
                else break;
            }
        }

        public int GetScheduledBuildsCount()
        {
            return scheduledBuilds?.Count ?? 0;
        }

        public int GetLimitBuildsQueueCount(BuildMenuItem item)
        {
            return buildUnitsQueueSize;
        }

        public int GetLimitBuildsInProgressCount(BuildMenuItem item)
        {
            return buildUnitsInProgressCount;
        }

        public override void OnSelectedByPlayer(bool selected)
        {
            base.OnSelectedByPlayer(selected);
            
            var inProgress = GetInProgressBuilds() ?? Enumerable.Empty<ScheduledBuild>();
            var scheduled = GetScheduledBuilds() ?? Enumerable.Empty<ScheduledBuild>();

            foreach (ScheduledBuild builds in inProgress.Union(scheduled))
            {
                builds.SetVisible(selected);
            }
        }

        public override Vector3? GetSpawnWaypoint()
        {
            return spawnUnitWaypoint;
        }

        public override void SetSpawnWaypoint(Vector3? waypoint)
        {
            spawnUnitWaypoint = waypoint;
        }
        
        public override bool BuyAndApplyUpgrade(PurchasableOfferDef upgrade, bool payCost=true)
        {
            if (base.BuyAndApplyUpgrade(upgrade, payCost))
            {
                if (upgrade.Purchasable is UpgradeDef scriptableUpgrade)
                {
                    if (!scriptableUpgrade.canBuyOnlyOneGlobally)
                    {
                        upgrades.Add(upgrade.purchasable);
                    }
                }
                
                return true;
            }

            return false;
        }
        
        public override HashSet<string> GetUpgrades()
        {
            return upgrades;
        }
        
        public override bool CanWalkOnThisEntity()
        {
            return isWalkable;
        }

        public bool Spawn(ScheduledBuildType buildType, BuildMenuItem menuItem)
        {
            if (buildType == ScheduledBuildType.Upgrade)
            {
                var upgradeEntity = menuItem.entity as UpgradeBuildEntity;

                if (upgradeEntity.upgrade.canBuyOnlyOneGlobally)
                {
                    if (!Gamestatus.Instance.CanAddGlobalUpgrade(upgradeEntity.upgrade))
                    {
                        return false;
                    }
                    
                    Gamestatus.Instance.AddGlobalUpgrade(upgradeEntity.upgrade, true, this);
                }
                
                Gamesystem.Instance.GameobjectSelector.RedrawSelection();
                Gamestatus.Instance.ApplyUpgradeId(menuItem.purchasable);

                upgradeEntity.upgrade.Apply(this);

                return true;
            }
            else if(buildType == ScheduledBuildType.Unlock)
            {
                var upgradeEntity = menuItem.entity as UnlockBuildEntity;

                foreach (var unlock in upgradeEntity.unlocked)
                {
                    if (Gamestatus.Instance.IsLocked(unlock))
                    {
                        Gamestatus.Instance.Unlock(unlock);
                    }
                }
                Gamesystem.Instance.GameobjectSelector.RedrawSelection();
                Gamestatus.Instance.ApplyUpgradeId(menuItem.purchasable);
                
                return true;
            }
            else if (buildType == ScheduledBuildType.Warrior || buildType == ScheduledBuildType.Worker)
            {
                var spawnEntity = menuItem.entity as SpawnBuildEntity;

                Vector3 spawnPosition;
                if (spawnUnitPosition != null)
                {
                    spawnPosition = spawnUnitPosition.transform.position;
                }
                else
                {
                    spawnPosition = GetPosition();
                }

                var go = Gamesystem.Instance.MapEditor.SpawnObject(spawnPosition, spawnEntity.prefab, Quaternion.identity, spawnEntity.onSpawnAction, menuItem);

                var character = go.GetCharacter();

                Vector3? position = spawnUnitWaypoint;

                if (position != null)
                {
                    //position = Utils.GenerateRandomPositionAround(GetPosition(), 2f, 1f);
                    character.SetMoveTarget(() => position.Value);
                }

                return true;
            }

            return false;
        }

        public virtual bool IsPlayersStructure()
        {
            return true;
        }

        public virtual Type GetRepresentingTypeForGameobjectHolder()
        {
            return this.GetType();
        }

        public override void OnEntityCreated()
        {
            base.OnEntityCreated();
            
            GameobjectHolder.Instance.AddEntity(this);
        }

        public override void OnEntityDestroyed()
        {
            base.OnEntityDestroyed();
            
            GameobjectHolder.Instance.RemoveEntity(this);
        }

        public override bool EditorCheckCanExistHere(params GameObject[] ignore)
        {
            var thisTilePos = GetTilePosition(Gamesystem.Instance.StructuresTilemap);
            
            foreach (Collider2D around in Utils.GetObjectsAtPosition(GetPosition(), 6f))
            {
                var entity = around.gameObject.GetEntity();

                if (entity == this || ignore.Contains(around.gameObject)) continue;

                if (ignore.Any())
                {
                    bool ignoreThis = false;
                    
                    foreach (GameObject o in ignore)
                    {
                        if (around.gameObject.transform.IsChildOf(o.transform))
                        {
                            ignoreThis = true;
                            continue;
                        }

                        if (o.transform.IsChildOf(around.gameObject.transform))
                        {
                            ignoreThis = true;
                            continue;
                        }
                    }

                    if (ignoreThis) continue;
                }
                
                if (entity != null && entity is Structure)
                {
                    if (entity.GetTilePosition(Gamesystem.Instance.StructuresTilemap) == thisTilePos)
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }
}
