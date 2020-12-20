using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using Pathfinding;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.Tilemaps;
using Vectrosity;
using Object = UnityEngine.Object;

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
    public abstract class Structure : Entity
    {
        //TODO Tile dat pryc u Structures a pouzivat jen GridInformation na ulozeni infa o tom kde je Structure
        [FoldoutGroup("Structure")] public Tile tile;

        protected Vector3Int startPosition;
        protected Vector3Int[] tilesPositions;
        protected int width = 1;
        protected int height = 1;

        /// <summary>
        /// objects built on this structure, eg. traps built upon this structure 
        /// </summary>
        protected List<Entity> childObjects = null;

        protected GameObject permanentInfo;

        public const float structureBoundsIncrease = .125f;

        public override void Awake()
        {
            base.Awake();

            this.permanentInfo = this.transform.Find("PermanentInfo")?.gameObject;
        }

        public override void Start()
        {
            base.Start();

            if (CanRegisterObject())
            {
                var tilemap = Gamesystem.Instance.StructuresTilemap;
                startPosition = tilemap.WorldToCell(GetPosition());

                //TODO bug claims one tile to the right apparently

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
                    Debug.DrawLine(GetPosition(), tilePos, Color.yellow, 60f);
                    gridInformation.SetPositionProperty(tilePos, "Structure", (Object) this.gameObject);
                }

                UpdatePathfindingGraph(GetPathfindingBounds(), false);

                RefreshTrapTriggers();

                Gamesystem.Instance.FogOfWar.SetFog(GetPosition(), 0);

                UpdateNeighbours();
            }
        }

        public override void Update()
        {
            base.Update();

            if (!isAlive) // TODO je tohle potreba?
            {
                DeleteMe();
            }

            //Gamesystem.Instance.FogOfWar.SetFog(GetPosition(), 0);
            //this works but might not be needed
        }

        protected void UpdateNeighbours()
        {
            var tilemap = Gamesystem.Instance.StructuresTilemap;
            var tilePosition = tilemap.WorldToCell(GetPosition());

            (GetNeighbourWall(new Vector3Int(tilePosition.x - 1, tilePosition.y, tilePosition.z)) as DynamicSpriteWall)?.UpdateCurrentSprite();
            (GetNeighbourWall(new Vector3Int(tilePosition.x + 1, tilePosition.y, tilePosition.z)) as DynamicSpriteWall)?.UpdateCurrentSprite();
            (GetNeighbourWall(new Vector3Int(tilePosition.x, tilePosition.y + 1, tilePosition.z)) as DynamicSpriteWall)?.UpdateCurrentSprite();
            (GetNeighbourWall(new Vector3Int(tilePosition.x, tilePosition.y - 1, tilePosition.z)) as DynamicSpriteWall)?.UpdateCurrentSprite();
        }

        private void RefreshTrapTriggers()
        {
            var objectsAtPos = Utils.GetObjectsAtPosition(GetPosition(), 1f);
            foreach (Collider2D po in objectsAtPos)
            {
                if (po.gameObject != null)
                {
                    //TODO refresh trigger on this position

                    /*var trigger = po.gameObject.GetComponent<TriggerParent>();
                    if (trigger != null)
                    {
                        trigger.RefreshScale();
                    }*/
                }
            }
        }

        public override void UpdatePathfindingGraph(Bounds bounds, bool destroying)
        {
            var update = new GraphUpdateObject(GetPathfindingBounds());

            if (!destroying)
            {
                update.modifyTag = true;
                update.setTag = 2;
            }
            else
            {
                update.modifyTag = true;
                update.setTag = 0;
            }

            AstarPath.active.UpdateGraphs(update, Single.MinValue);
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

            PlaySound(onDieSound);
        }

        public override void DeleteMe()
        {
            var bounds = GetPathfindingBounds();

            base.DeleteMe();

            if (tile != null && CanRegisterObject())
            {
                foreach (Vector3Int tilePos in this.tilesPositions)
                {
                    Gamesystem.Instance.StructuresTilemap.SetTile(tilePos, null);
                }
            }

            if (tilesPositions != null)
            {
                foreach (Vector3Int tilePos in this.tilesPositions)
                {
                    Gamesystem.Instance.GridInformation.ErasePositionProperty(tilePos, "Structure");
                }
            }

            if (childObjects != null)
            {
                foreach (Entity o in childObjects)
                {
                    o.DeleteMe();
                }
            }

            UpdateNeighbours();

            //AstarPath.active.UpdateGraphs(bounds, 0.25f);

            UpdatePathfindingGraph(bounds, true);

            RefreshTrapTriggers();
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
        public void AddChildObject(Entity obj)
        {
            if(childObjects == null) childObjects = new List<Entity>();

            childObjects.Add(obj);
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
            /*if (HasBoundsBox())
            {
                try
                {
                    var b = GetBoundsBox();
                    Gizmos.DrawWireCube(b.center, b.size);
                }
                catch (Exception)
                {
                    // ignore
                }
            }*/
        }

        public override bool HasBoundsBox()
        {
            return true;
        }

        public override void RegisterObject(GameObject prefab)
        {
            GameobjectHolder.Instance.AddStructure(this);
        }

        public override void UnregisterObject()
        {
            GameobjectHolder.Instance.RemoveStructure(this);
        }

        public override void OnDay()
        {
            base.OnDay();

            /*if(GetComponent<LightCollider2D>() != null)
                GetComponent<LightCollider2D>().enabled = false;

            if(GetComponent<DayLightCollider2D>())
                GetComponent<DayLightCollider2D>().enabled = true;*/
        }

        public override void OnNight()
        {
            base.OnNight();

            /*if (GetComponent<LightCollider2D>() != null)
                GetComponent<LightCollider2D>().enabled = true;

            if (GetComponent<DayLightCollider2D>())
                GetComponent<DayLightCollider2D>().enabled = false;*/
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
            return StructureMaterial.Wood;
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

        [Button("Debug Tiles")]
        public void DebugTile()
        {
            List<VectorLine> lines = new List<VectorLine>();

            foreach (Vector3Int tile in GetTiles())
            {
                var rectLine = new VectorLine("Rectangle", new List<Vector2>(8), 0.1f);
                //rectLine.capLength = 8.0f;

                var tilemap = Gamesystem.Instance.StructuresTilemap;

                var min = tilemap.CellToWorld(tile);
                //var max = min + tilemap.layoutGrid.cellSize;

                rectLine.MakeRect (new Rect(new Vector2(min.x, min.y), new Vector2(1, 1)));
                rectLine.Draw();

                lines.Add(rectLine);
            }

            StartCoroutine(HideDebug(lines, 4f));
        }

        private IEnumerator HideDebug(List<VectorLine> lines, float delay)
        {
            yield return new WaitForSeconds(delay);

            VectorLine.Destroy(lines);
        }
    }
}
