using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Scriptable;
using Assets._ProjectGama.Scripts.Util;
using Pathfinding;
using Shapes;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono
{
    public class PathVisualiser : Entity
    {
        public MonsterClass simulatedMonsterClass;

        public GameObject linePrefab;
        [NonSerialized] public List<LineRenderer> lines;

        public Material materialLine;
        public Material materialLineWhenThroughWalls;

        public Color colorTopPriority;
        public Color colorLowPriority;
        public Color colorTopPriorityWhenThroughWalls;
        public Color colorLowPriorityWhenThroughWalls;

        public GameObject indicatorPrefab;
        public List<GameObject> spawnedIndicators;

        public const bool disableIndicators = true;
        public int totalCountOfVisualisers = 10;
        
        private bool enabled;

        public override void Awake()
        {
            enabled = PathVisualiserEnabled();
            Gamesystem.Instance.MapEditor.pathVisualisers.Add(this);

            lines = new List<LineRenderer>();
            var line = linePrefab.GetComponent<LineRenderer>();
            line.startColor = colorTopPriority;
            line.endColor = colorTopPriority;
            line.material = materialLine;
            lines.Add(line);
            for (int i = 1; i <= totalCountOfVisualisers-1; i++)
            {
                var go = Instantiate(linePrefab, Vector3.zero, Quaternion.identity, this.transform).gameObject
                    .GetComponent<LineRenderer>();

                go.startColor = GetColor(i);
                go.endColor = GetColor(i);
                go.material = materialLine;
                
                lines.Add(go);
            }
        }

        private Color GetColor(int lineIndex)
        {
            return Color.Lerp(colorTopPriority, colorLowPriority, lineIndex / (float) totalCountOfVisualisers);
        }
        
        private Color GetColorWhenThroughWalls(int lineIndex)
        {
            return Color.Lerp(colorTopPriorityWhenThroughWalls, colorLowPriorityWhenThroughWalls, lineIndex / (float) totalCountOfVisualisers);
        }

        public override void Start()
        {
            if (disableIndicators)
            {
                StartCoroutine(ShowPathCoroutine());    
            }
            else
            {
                UpdatePaths();
            }
        }

        private IEnumerator ShowPathCoroutine()
        {
            yield return new WaitForSecondsRealtime(1f);
            
            var waiter = new WaitForSecondsRealtime(5f); // TOOD set to 5
            while (this != null)
            {
                UpdatePaths();
                
                yield return waiter;
            }
        }

        private bool refreshPathAfterFinishedLookingPaths;

        private void UpdatePaths()
        {
            if (lookingForPaths)
            {
                refreshPathAfterFinishedLookingPaths = true;
                return;
            }
            
            foreach (ABPath path in paths)
            {
                PathUnclaim(path);
            }
            paths.Clear();

            if (!PathVisualiserEnabled())
            {
                Disable();
                return;
            }

            var target = GetTarget();
            if (target == null) return;
            var targetPosition = target.GetPosition();

            lookingForPaths = true;

            StartCoroutine(DrawLines(targetPosition));
        }

        public override void RegisterObject(GameObject prefab)
        {
        }

        public override void UnregisterObject()
        {
        }

        public override void OnDestroy()
        {
            base.OnDestroy();
            
            Disable();
            
            Gamesystem.Instance.MapEditor.pathVisualisers.Remove(this);
        }

        public void OnPathVisualisationSettingsChange()
        {
            if (enabled == PathVisualiserEnabled()) return;

            enabled = PathVisualiserEnabled();
            
            if (!enabled)
            {
                Disable();
            }
            else
            {
                UpdatePaths();
            }
        }

        public void RefreshPathVisualiser()
        {
            UpdatePaths();
        }

        private Entity GetTarget()
        {
            return Utils.GetAttackPlayerEntity(transform.position, simulatedMonsterClass);
        }

        private bool PathVisualiserEnabled()
        {
            if(Gamesystem.Instance.MapEditor.pathIndicatorsEnabled)
            
            if (!Gamesystem.Instance.MapEditor.IsPathVisualiserEnabled(simulatedMonsterClass))
            {
                return false;
            }

            return true;
        }

        private void Disable()
        {
            foreach (LineRenderer line in lines)
            {
                line.enabled = false;
            }
            foreach (var gameObject in spawnedIndicators.ToArray())
            {
                Destroy(gameObject);
                spawnedIndicators.Clear();
            }

            foreach (var path in paths)
            {
                PathUnclaim(path);
            }
            paths.Clear();
        }

        [NonSerialized] private bool lookingForPaths = false;

        [NonSerialized] private List<ABPath> paths = new List<ABPath>();

        private IEnumerator DrawLines(Vector3 targetPosition)
        {
            var seeker = this.GetComponent<Seeker>();

            for (int i = 0; i < totalCountOfVisualisers; i++)
            {
                var lineRenderer = lines[i];
                yield return StartCoroutine(Utils.FindEnemyInfoPath(this, seeker, transform.position, targetPosition, path =>
                {
                    if (!PathVisualiserEnabled())
                    {
                        lineRenderer.enabled = false;
                        return;
                    }
                    
                    if (this.GetComponent<RaycastModifier>().enabled)
                    {
                        this.GetComponent<RaycastModifier>().Apply(path);
                    }
                    
                    if(paths.Any(p => p.vectorPath.SequenceEqual(path.vectorPath)))
                    {
                        // path already shown
                        lineRenderer.enabled = false;
                        return;
                    }

                    if (path.path.Any(t => TilemapUtils.GetStructureAtTile
                    (Gamesystem.Instance.GridInformation, Gamesystem.Tilemap.WorldToCell((Vector3) t.position)) is Wall
                    ))
                    {
                        lineRenderer.startColor = GetColorWhenThroughWalls(i);
                        lineRenderer.endColor = GetColorWhenThroughWalls(i);
                        lineRenderer.material = materialLineWhenThroughWalls;
                    }
                    else
                    {
                        lineRenderer.startColor = GetColor(i);
                        lineRenderer.endColor = GetColor(i);
                        lineRenderer.material = materialLine;
                    }
                    
                    paths.Add(path);
                    PathClaim(path);
                    
                    SendIndicators(path);
                
                    //TODO better handling of indicators

                    lineRenderer.enabled = true;
                    lineRenderer.positionCount = path.vectorPath.Count;
                    lineRenderer.SetPositions(path.vectorPath.ToArray());
                }, lineRenderer.GetHashCode()));

                yield return new WaitForSecondsRealtime(0.1f);
            }
            
            lookingForPaths = false;

            if (refreshPathAfterFinishedLookingPaths)
            {
                refreshPathAfterFinishedLookingPaths = false;
                
                UpdatePaths();
            }
        }

        private void SendIndicators(ABPath abPath)
        {
            if (disableIndicators) return;
            
            /*var indicator = Instantiate(indicatorPrefab, this.transform.position, Quaternion.identity, this.transform);
            indicator.GetComponent<PathIndicator>().path = abPath;
            indicator.GetComponent<PathIndicator>().pathFinishedCallback = (path) =>
            {
                paths.Remove(path);
                if (paths.Count == 0)
                {
                    DoUpdatePath();
                    spawnedIndicators.Clear();
                }
                PathUnclaim(path);
            };
            spawnedIndicators.Add(indicator);*/
        }
        
        private Dictionary<long, List<GraphNode>> claimedPathfindingNodesDict = new Dictionary<long, List<GraphNode>>();

        private void PathUnclaim(Path p)
        {
            var key = p.GetHashCode();

            //TODO se unclaimují se
            if (claimedPathfindingNodesDict.ContainsKey(key))
            {
                var claimedPathfindingNodes = claimedPathfindingNodesDict[key];
            
                for (var index = 0; index < claimedPathfindingNodes.Count; index++)
                {
                    var node = claimedPathfindingNodes[index];
                    ((GridNode) node).RemoveClaimedPathVisualiser(this.GetEntityId(), PathfindingSettings.penaltyPerClaimedNodeStatic);
                }

                claimedPathfindingNodesDict.Remove(key);
            }
            
            p.Release(this);
        }
        
        public void PathClaim(Path p)
        {
            p.Claim(this);

            if (claimedPathfindingNodesDict.ContainsKey(p.GetHashCode()))
            {
                claimedPathfindingNodesDict.Remove(p.GetHashCode());
            }
            
            var claimedPathfindingNodes = new List<GraphNode>();
            claimedPathfindingNodesDict.Add(p.GetHashCode(), claimedPathfindingNodes);

            for (var index = 0; index < p.path.Count; index++)
            {
                var node = p.path[index];

                ((GridNode) node).AddClaimedPathVisualiser(this.GetEntityId(), PathfindingSettings.penaltyPerClaimedNodeStatic);
                claimedPathfindingNodes.Add(node);
            }
        }
        
        public override bool CanReceiveGlobalUpgrade()
        {
            return false;
        }
    }
}
