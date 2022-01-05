using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Util;
using Pathfinding;
using Shapes;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono
{
    public class PathVisualiser : Entity
    {
        public MonsterClass simulatedMonsterClass;

        public Color linePathColor;

        public GameObject indicatorPrefab;
        public List<GameObject> spawnedIndicators;

        private LineRenderer lineRenderer;

        public bool disableLineRenderer = false;

        public bool disableIndicators = false;

        public void Awake()
        {
            lineRenderer = GetComponent<LineRenderer>();
        }

        public void Start()
        {
            //StartCoroutine(ShowPathCoroutine());
            
            UpdatePath();
        }

        public override void RegisterObject(GameObject prefab)
        {
        }

        public override void UnregisterObject()
        {
        }

        public IEnumerator ShowPathCoroutine()
        {
            var waiter = new WaitForSecondsRealtime(5f);
            while (true)
            {
                UpdatePath();

                yield return waiter;
            }
        }

        private Entity GetTarget()
        {
            return Utils.GetAttackPlayerEntity(transform.position, simulatedMonsterClass);
        }

        private bool lookingForPath = false;

        private void UpdatePath()
        {
            var target = GetTarget();

            if (target == null) return;

            if (currentPathId != null && lineRenderer == null)
            {
                ShapesDrawer.Remove(currentPathId, false);
            }

            if (!disableLineRenderer != lineRenderer.enabled)
            {
                lineRenderer.enabled = !disableLineRenderer;
            }

            var seeker = this.GetComponent<Seeker>();

            var targetPosition = Utils.GenerateRandomPositionAround(target.transform.position, 0.1f, 0f);

            lookingForPath = true;

            StartCoroutine(Utils.FindEnemyInfoPath(this, seeker, transform.position, targetPosition, path =>
            {
                if (this.GetComponent<RaycastModifier>().enabled)
                {
                    this.GetComponent<RaycastModifier>().Apply(path);
                }
                
                SendIndicators(path);
                
                /*for (var index = 0; index < path.path.Count; index++)
                {
                    var node = path.path[index];
                    var nodePos = (Vector3)node.position;

                    var tile = TilemapUtils.TileCenter(Gamesystem.Instance.StructuresTilemap.WorldToCell(nodePos), Gamesystem.Instance.StructuresTilemap);
                    
                    ShapesDrawer.Draw(() => Shapes.Draw.Rectangle(new Rect(tile + new Vector3(0.5f, 0.5f), new Vector2(1f, 1f)), .1f, new Color(0.75f, 0.1f, 0.1f, 0.2f)), 3f, this.gameObject, false);
                }*/

                lookingForPath = false;

                currentPathId = Guid.NewGuid().ToString();

                if (lineRenderer != null && !disableLineRenderer)
                {
                    lineRenderer.positionCount = path.vectorPath.Count;
                    lineRenderer.SetPositions(path.vectorPath.ToArray());
                }
                else
                {
                    PolylinePath polylinePath = new PolylinePath();
                    polylinePath.AddPoints(path.vectorPath);
                    ShapesDrawer.Draw(() => Shapes.Draw.Polyline(polylinePath, linePathColor), 120f, this.gameObject, false, currentPathId.ToString());
                }
            }));

            //Destroy(newPlaceholder);
        }

        private string currentPathId;

        private void SendIndicators(ABPath abPath)
        {
            if (disableIndicators) return;
            
            var indicator = Instantiate(indicatorPrefab, this.transform.position, Quaternion.identity, this.transform);
            indicator.GetComponent<PathIndicator>().path = abPath;
            indicator.GetComponent<PathIndicator>().pathFinishedCallback = () =>
            {
                UpdatePath();
                spawnedIndicators.Clear();
            };
            spawnedIndicators.Add(indicator);
        }
        
        public override bool CanReceiveGlobalUpgrade()
        {
            return false;
        }
    }
}
