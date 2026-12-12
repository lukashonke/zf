using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Interfaces;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.TrapTrigger
{
    /// <summary>
    /// main object for trap trigger. Contains list of tiles if someone steps on, the trap is triggered
    /// This object creates physical child trigger objects that contains Unity Colliders using relatively complex algorithm
    /// </summary>
    public class TrapTrigger : MonoBehaviour
    {
        /// <summary>
        /// tiles that trigger the trap
        /// </summary>
        protected List<Vector3Int> tiles = new List<Vector3Int>();

        /// <summary>
        /// gameobjects that create the physical trigger with Colliders 
        /// </summary>
        public List<GameObject> childs = new List<GameObject>();

        public PolygonCollider2D trapTriggerCollider;

        /// <summary>
        /// how thick borders of trigger are. Borders are areas that are not part of the trigger
        /// </summary>
        private float borderThickness;

        public void Awake()
        {
            
        }

        public void Start()
        {
        }

        public void SetThickness(float thickness)
        {
            borderThickness = (1 - thickness)/2f;
        }

        /// <summary>
        /// add tiles that trigger the trap
        /// </summary>
        public void AddTiles(Vector3Int[] tiles)
        {
            this.tiles = this.tiles.Union(tiles).Distinct().ToList();

            Redraw();
        }

        public void SetTiles(Vector3Int[] tiles)
        {
            this.tiles = tiles.Distinct().ToList();

            Redraw();
        }

        /// <summary>
        /// remove tiles that trigger the trap
        /// </summary>
        public void RemoveTiles(Vector3Int[] tiles)
        {
            this.tiles = this.tiles.Except(tiles).Distinct().ToList();

            Redraw();
        }

        public void DeleteMe()
        {
            foreach (GameObject child in childs)
            {
                Destroy(child);
            }

            Destroy(this);
        }

        /// <summary>
        /// destroy and redraw physical triggers with Colliders
        /// </summary>
        public void Redraw()
        {
            foreach (Transform child in transform)
            {
                Destroy(child.gameObject);
            }

            foreach (GameObject child in childs)
            {
                Destroy(child);
            }

            childs.Clear();

            List<Shape> shapes = new List<Shape>();

            var sorted = tiles.OrderBy(t => t.y).ThenBy(t => t.x).ToList();

            Shape currentShape = null;

            int limit = 1000;

            while (sorted.Any() && --limit>0)
            {
                currentShape = new Shape();
                shapes.Add(currentShape);

                FillShape(currentShape, sorted);
            }

            foreach (var shape in shapes)
            {
                var objects = Draw(shape);

                List<List<Vector2>> pointsOfPoints = new List<List<Vector2>>();

                foreach (var go in objects)
                {
                    List<Vector2> points = new List<Vector2>();

                    var x = go.transform.position.x - go.transform.localScale.x / 2f;
                    var y = go.transform.position.y - go.transform.localScale.y / 2f;

                    points.Add(new Vector2(x, y + go.transform.localScale.y));
                    points.Add(new Vector2(x + go.transform.localScale.x, y + go.transform.localScale.y));
                    points.Add(new Vector2(x + go.transform.localScale.x, y));
                    points.Add(new Vector2(x, y));

                    pointsOfPoints.Add(points);
                }

                var singlePolygon = ColliderUtils.UniteCollisionPolygons(pointsOfPoints);
                singlePolygon = ColliderUtils.RemoveClosePointsInPolygons(singlePolygon);

                var trapTriggerColliderGo = Instantiate(Gamesystem.References.trapTriggerCollider, Gamesystem.Instance.trapTriggersParent.transform);
                trapTriggerColliderGo.GetComponent<TrapTriggerChild>().SetTriggerTarget(GetComponentInParent<ITriggerable>());
                childs.Add(trapTriggerColliderGo);
                trapTriggerColliderGo.transform.position = Vector3.zero;

                ColliderUtils.CreateCollider(trapTriggerColliderGo, singlePolygon, isTrigger: true);

                trapTriggerCollider = trapTriggerColliderGo.GetComponent<PolygonCollider2D>();
            }
        }

        private List<GameObject> Draw(Shape shape)
        {
            var dict = shape.tiles.ToDictionary(t => (t.x, t.y), t => t);

            var parentTriggertable = GetComponentInParent<ITriggerable>();

            var tilemap = Gamesystem.Instance.StructuresTilemap;

            var retValue = new List<GameObject>();

            foreach (var tile in shape.tiles)
            {
                var newChild = Instantiate(Gamesystem.References.trapTriggerChild, Gamesystem.Instance.trapTriggersParent.transform);
                childs.Add(newChild);
                newChild.GetComponent<TrapTriggerChild>().SetTriggerTarget(parentTriggertable);
                newChild.transform.position = tilemap.CellToWorld(tile) + new Vector3(.5f, .5f);

                bool rightHasTile = false;
                bool leftHasTile = false;
                bool upHasTile = false;
                bool downHasTile = false;

                if (dict.ContainsKey((tile.x + 1, tile.y)))
                {
                    rightHasTile = true;
                }

                if(dict.ContainsKey((tile.x - 1, tile.y)))
                {
                    leftHasTile = true;
                }

                if(dict.ContainsKey((tile.x, tile.y + 1)))
                {
                    upHasTile = true;
                }

                if(dict.ContainsKey((tile.x, tile.y - 1)))
                {
                    downHasTile = true;
                }

                bool horizontal = rightHasTile && leftHasTile;
                bool vertical = upHasTile && downHasTile;

                if (horizontal && vertical)
                {
                    newChild.transform.localScale = new Vector3(1, 1, 1);
                }
                else if (horizontal)
                {
                    if (upHasTile)
                    {
                        var height = 1 - borderThickness;
                        newChild.transform.position += new Vector3(0, borderThickness/2f);
                        newChild.transform.localScale = new Vector3(1, height);
                    }
                    else if (downHasTile)
                    {
                        var height = 1 - borderThickness;
                        newChild.transform.position += new Vector3(0, -borderThickness/2f);
                        newChild.transform.localScale = new Vector3(1, height);
                    }
                    else
                    {
                        var height = 1 - borderThickness*2;
                        newChild.transform.localScale = new Vector3(1, height);
                    }
                }
                else if (vertical)
                {
                    if (rightHasTile)
                    {
                        var width = 1 - borderThickness;
                        newChild.transform.position += new Vector3(borderThickness/2f, 0);
                        newChild.transform.localScale = new Vector3(width, 1);
                    }
                    else if (leftHasTile)
                    {
                        var width = 1 - borderThickness;
                        newChild.transform.position += new Vector3(-borderThickness/2f, 0);
                        newChild.transform.localScale = new Vector3(width, 1);
                    }
                    else
                    {
                        var width = 1 - borderThickness*2;
                        newChild.transform.localScale = new Vector3(width, 1);
                    }
                }
                else if (!leftHasTile && !rightHasTile && !upHasTile && !downHasTile)
                {
                    var width = 1 - borderThickness*2;
                    var height = 1 - borderThickness*2;
                    newChild.transform.localScale = new Vector3(width, height);
                }
                else
                {
                    var height = 1f;
                    var width = 1f;
                    var center = newChild.transform.position;

                    if (upHasTile)
                    {
                        height -= borderThickness;

                        if (!rightHasTile && !leftHasTile)
                        {
                            width -= borderThickness * 2;
                        }

                        center += new Vector3(0, borderThickness/2f);
                    }

                    if (downHasTile)
                    {
                        height -= borderThickness;
                        if (!rightHasTile && !leftHasTile)
                        {
                            width -= borderThickness * 2;
                        }
                        center += new Vector3(0, -borderThickness/2f);
                    }

                    if (rightHasTile)
                    {
                        width -= borderThickness;
                        if (!upHasTile && !downHasTile)
                        {
                            height -= borderThickness * 2;
                        }
                        center += new Vector3(borderThickness/2f, 0);
                    }

                    if (leftHasTile)
                    {
                        width -= borderThickness;
                        if (!upHasTile && !downHasTile)
                        {
                            height -= borderThickness * 2;
                        }
                        center += new Vector3(-borderThickness/2f, 0);
                    }

                    newChild.transform.localScale = new Vector3(width, height);
                    newChild.transform.position = center;
                }

                retValue.Add(newChild);
            }

            return retValue;
        }

        private void SetEdgeColliderPoints(EdgeCollider2D collider, Shape shape)
        {
            var dict = shape.tiles.ToDictionary(t => (t.x, t.y), t => t);

            var borderLeftTiles = new List<Vector3Int>();
            var borderUpTiles = new List<Vector3Int>();
            var borderRightTiles = new List<Vector3Int>();
            var borderDownTiles = new List<Vector3Int>();

            foreach (var tile in shape.tiles)
            {
                if (!dict.ContainsKey((tile.x + 1, tile.y)))
                {
                    borderRightTiles.Add(tile);
                    continue;
                }

                if(dict.ContainsKey((tile.x - 1, tile.y))) 
                {
                    borderLeftTiles.Add(tile);
                    continue;
                }

                if(dict.ContainsKey((tile.x, tile.y + 1))) 
                {
                    borderUpTiles.Add(tile);
                    continue;
                }

                if(dict.ContainsKey((tile.x, tile.y - 1))) 
                {
                    borderDownTiles.Add(tile);
                    continue;
                }
            }

            foreach (Vector3Int tile in borderLeftTiles)
            {
                
            }
        }

        private void FillShape(Shape shape, List<Vector3Int> tiles)
        {
            var dict = tiles.ToDictionary(t => (t.x, t.y), t => t);

            Queue<Vector3Int> queue = new Queue<Vector3Int>();
            queue.Enqueue(tiles.First());

            var queued = new List<Vector3Int>();

            int limit = 10000;

            while (queue.Any() && --limit > 0)
            {
                var tile = queue.Dequeue();

                if (queued.Contains(tile))
                    continue;

                queued.Add(tile);

                if(dict.ContainsKey((tile.x + 1, tile.y))) queue.Enqueue(dict[(tile.x + 1, tile.y)]);
                if(dict.ContainsKey((tile.x - 1, tile.y))) queue.Enqueue(dict[(tile.x - 1, tile.y)]);
                if(dict.ContainsKey((tile.x, tile.y + 1))) queue.Enqueue(dict[(tile.x, tile.y + 1)]);
                if(dict.ContainsKey((tile.x, tile.y - 1))) queue.Enqueue(dict[(tile.x, tile.y - 1)]);

                shape.tiles.Add(tile);
            }

            foreach (var t in shape.tiles)
            {
                tiles.Remove(t);
            }
        }

        public void RefreshScale()
        {

        }

        public void SetShown(bool val)
        {
            foreach (GameObject child in childs)
            {
                // A level unload destroys the tiles in no set order, and hovering the trap may show them after that.
                if (child == null) continue;
                var spriteRenderer = child.GetComponent<SpriteRenderer>();
                if(spriteRenderer != null)
                    spriteRenderer.enabled = val;
            }
        }

        class Shape
        {
            public List<Vector3Int> tiles = new List<Vector3Int>();
        }
    }
}
