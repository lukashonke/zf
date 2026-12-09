using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Environment;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Assets._ProjectGama.Scripts.Mono.Scenarios;
using Assets._ProjectGama.Scripts.Scriptable;
using FoW;
using FunkyCode;
using Pathfinding;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Util
{
    /// <summary>
    /// utility methods for all kinds of usages
    /// </summary>
    public static class Utils
    {
        // Note: 
        // << is bitshift operator
        // '1 << 5' means: 00000000001 -> 00000100000
        // so in terms of Unity Layers, '1 << 2' means 'select only layer 2' (000000010)
        // '1 << 2 | 1 << 3' means 'select layers 2 or 3'

        public const int wallLayerTag = 1 << 2;
        public const int doorLayerTag = 1 << 1;
        public const int groundLayerTags = 1 << 0 | 1 << 1;

        public const int UNWALKABLE_LAYER = 8;
        public const int UNWALKABLE_SEE_THROUGH_LAYER = 26;
        public const int DOOR_LAYER = 13;
        public const int REPULSOR_LAYER = 24;
        public const int TRIGGER_TRAP_LAYER = 12;
        public const int ENEMIES_LAYER = 10;
        public const int SOLDIERS_LAYER = 11;
        public const int DEADBODY_LAYER = 20;
        public const int DEFAULT_LAYER = 0;
        public const int GROUNDTRAP_LAYER = 16;
        public const int COLLIDER_WITH_WALLS_LAYER = 19;
        public const int ROCKS_LAYER = 14;
        public const int TREE_LAYER = 21;
        public const int BUILDINGS_LAYER = 25;

        public const int pathfindingBuildingTag = 8;

        public static int seeLayerMask = 1 << Utils.SOLDIERS_LAYER | 1 << Utils.ENEMIES_LAYER | 1 << Utils.DOOR_LAYER | 1 << Utils.GROUNDTRAP_LAYER | 1 << Utils.UNWALKABLE_LAYER;
        public static int seeLayerIncludingBuildingMask = 1 << Utils.SOLDIERS_LAYER | 1 << Utils.ENEMIES_LAYER | 1 << Utils.DOOR_LAYER | 1 << Utils.GROUNDTRAP_LAYER | 1 << Utils.UNWALKABLE_LAYER | 1 << BUILDINGS_LAYER;
        
        public static int zombiesSeeLayerIncludingBuildingMask = 1 << Utils.SOLDIERS_LAYER | 1 << Utils.DOOR_LAYER | 1 << Utils.GROUNDTRAP_LAYER | 1 << Utils.UNWALKABLE_LAYER | 1 << BUILDINGS_LAYER;
        public static int playerSeeLayerIncludingBuildingMask = 1 << Utils.ENEMIES_LAYER | 1 << Utils.DOOR_LAYER | 1 << Utils.GROUNDTRAP_LAYER | 1 << Utils.UNWALKABLE_LAYER | 1 << BUILDINGS_LAYER;
        
        
        public static int seeEntitesMask = 1 << Utils.SOLDIERS_LAYER | 1 << Utils.ENEMIES_LAYER;
        public static int seeEntitesSoldiersMask = 1 << Utils.SOLDIERS_LAYER;
        public static int seeLayerDeadBodyMask = 1 << Utils.DEADBODY_LAYER;
        public static int seeLayerDeadBodyAndAliveMask = seeLayerMask | seeLayerDeadBodyMask;
        public static int resourcesLayer = 1 << Utils.ROCKS_LAYER | 1 << Utils.TREE_LAYER;

        public static int livingLayerMask = 1 << Utils.SOLDIERS_LAYER | 1 << Utils.ENEMIES_LAYER | 1 << Utils.DEADBODY_LAYER;
        
        public static List<int> hotKeys;
        static Utils()
        {
            hotKeys = new List<int>();
            foreach (Hotkeys keys in Enum.GetValues(typeof(Hotkeys)))
            {
                hotKeys.Add((int)keys);
            }
        }


        /// <summary>
        /// Get a list of all colliders that fall within a circular area.
        /// </summary>
        public static Collider2D[] GetObjectsAtPosition(Vector3 pos, float radius=0.2f)
        {
            return Physics2D.OverlapCircleAll(pos, radius);
        }

        /// <summary>
        /// The filter the removed Physics2D *NonAlloc queries applied: the given layers, any depth,
        /// and triggers only while Physics2D.queriesHitTriggers is on.
        /// </summary>
        public static ContactFilter2D LegacyContactFilter(int layerMask = Physics2D.DefaultRaycastLayers)
        {
            var filter = new ContactFilter2D { useTriggers = Physics2D.queriesHitTriggers };
            filter.SetLayerMask(layerMask);
            filter.SetDepth(float.NegativeInfinity, float.PositiveInfinity);
            return filter;
        }

        public static int GetObjectsAtPosition(Vector3 pos, Collider2D[] buffer, float radius=0.2f)
        {
            return Physics2D.OverlapCircle(pos, radius, LegacyContactFilter(), buffer);
        }

        public static int GetObjectsAtPosition(Vector3 pos, Collider2D[] buffer, float radius, int layerMask)
        {
            return Physics2D.OverlapCircle(pos, radius, LegacyContactFilter(layerMask), buffer);
        }

        /// <summary>
        /// get a list of all colliders within a squared area.
        /// </summary>
        /// <param name="pos">bottom left corner of the square</param>
        /// <param name="sizeX">size in x direction</param>
        /// <param name="sizeY">size in y direction</param>
        /// <returns></returns>
        public static Collider2D[] GetObjectsAtSquare(Vector3 pos, float sizeX, float sizeY)
        {
            return Physics2D.OverlapAreaAll(new Vector2(pos.x, pos.y), new Vector2(pos.x + sizeX, pos.y + sizeY));
        }

        public static int GetObjectsAtSquare(Vector3 pos, Collider2D[] buffer, float sizeX, float sizeY)
        {
            return Physics2D.OverlapArea(new Vector2(pos.x, pos.y), new Vector2(pos.x + sizeX, pos.y + sizeY), LegacyContactFilter(), buffer);
        }

        /// <summary>
        /// returns a collider that falls within a circular area
        /// </summary>
        public static Collider2D GetFirstObjectAtPosition(Vector3 pos, float radius)
        {
            return Physics2D.OverlapCircle(pos, radius);
        }

        /// <summary>
        /// returns an object that is in a mouse position.
        /// (there can be many objects at that position so this method is usually useless)
        /// </summary>
        /// <returns></returns>
        public static GameObject GetObjectAtMousePosition()
        {
            RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero);

            if (hit.transform == null) return null;

            return hit.transform.gameObject;
        }

        /// <summary>
        /// returns an object at a position (by raycasting)
        /// </summary>
        public static GameObject GetObjectAtPosition(Vector3 pos)
        {
            RaycastHit2D hit = Physics2D.Raycast(pos, Vector2.zero);

            return hit.transform.gameObject;
        }

        /// <summary>
        /// returns position in world where mouse is currently at
        /// </summary>
        /// <returns></returns>
        public static Vector3 GetMousePosition()
        {
            var v = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            return new Vector3(v.x, v.y);
        }

        public static Vector3 ScreenToWorldPos(Vector3 pos)
        {
            var v = Camera.main.ScreenToWorldPoint(pos);
            return new Vector3(v.x, v.y);
        }

        public static Quaternion RandomRotation()
        {
            return Quaternion.Euler(0, 0, Random.Range(0, 360));
        }

        /// <summary>
        /// distance between x and y. 
        /// - faster - vrati druhou mocninu
        /// </summary>
        public static float Dist2(Vector3 x, Vector3 y)
        {
            return (x - y).sqrMagnitude;
        }

        /// <summary>
        /// vypocita presnout vzdalenost (vyuziva odmocninu, tato metoda je vyrazne pomalejsi nez dist2)
        /// </summary>
        public static float Dist1(Vector3 x, Vector3 y)
        {
            return (x - y).magnitude;
        }

        /// <summary>
        /// calculates rotation difference in degrees from a certain position of already existing rotation... to a target position
        /// </summary>
        public static float AngleToTarget(Quaternion fromRotation, Vector3 from, Vector3 target)
        {
            Quaternion newRotation = Quaternion.LookRotation(from - target, Vector3.forward);
            newRotation.x = 0;
            newRotation.y = 0;

            return Utils.RotationAngleDiff(fromRotation, newRotation);
        }

        /// <summary>
        /// returns difference in degrees between two rotations
        /// </summary>
        public static float RotationAngleDiff(Quaternion a, Quaternion b)
        {
            float angleA = a.eulerAngles.z;
            float angleB = b.eulerAngles.z;
            return Mathf.DeltaAngle(angleA, angleB);
        }

        /// <summary>
        /// does a random chance check
        /// </summary>
        /// <returns>true if chance check passed, otherwise false</returns>
        public static bool ChanceCheck(int chancePercent, int maxChance=100)
        {
            if (chancePercent >= maxChance) return true;
            if (chancePercent <= 0) return false;
            return Random.Range(0, maxChance) < chancePercent;
        }

        /// <summary>
        /// casts a list between two points and returns all objects between them as Raycast hits
        /// </summary>
        /// <param name="filterObstaclesLayerOnly">ignore all objects that are not on Obstacles layer</param>
        /// <returns></returns>
        public static RaycastHit2D[] LinecastAll(Vector3 x, Vector3 y, bool filterObstaclesLayerOnly)
        {
            if (filterObstaclesLayerOnly)
            {
                return Physics2D.LinecastAll(x, y, 1 << UNWALKABLE_LAYER);
            }
            else
            {
                return Physics2D.LinecastAll(x, y);
            }
        }

        /// <summary>
        /// casts a circle in a point with some radius and returns all colliders that fall within that area
        /// </summary>
        /// <param name="filterObstaclesLayerOnly">ignore all objects that are not on Obstacles layer</param>
        /// <returns></returns>
        public static Collider2D[] OverlapCircleAll(Vector3 x, float radius, bool filterObstaclesLayerOnly)
        {
            if (filterObstaclesLayerOnly)
            {
                return Physics2D.OverlapCircleAll(x, radius, 1 << UNWALKABLE_LAYER);
            }
            else
            {
                return Physics2D.OverlapCircleAll(x, radius);
            }
        }

        /// <summary>
        /// returns heading of Transform - direction where that Transform is rotated
        /// </summary>
        /// <param name="transform"></param>
        /// <returns></returns>
        public static Vector3 GetHeading(Transform transform)
        {
            float angleRad = (transform.rotation.eulerAngles.z + 90) * Mathf.Deg2Rad;
            return new Vector3(Mathf.Cos(angleRad), Mathf.Sin(angleRad), 0);
        }

        public static Vector3 GetHeading(Vector3 heading, float angle)
        {
            return Quaternion.Euler(new Vector3(0, 0, angle)) * heading;
        }

        public static Vector3 GetHeading(Quaternion rotation, float angle)
        {
            return Quaternion.Euler(new Vector3(0, 0, angle)) * GetHeading(rotation);
        }

        public static Vector3 GetHeading(Quaternion rotation)
        {
            float angleRad = (rotation.eulerAngles.z + 90) * Mathf.Deg2Rad;
            return new Vector3(Mathf.Cos(angleRad), Mathf.Sin(angleRad), 0);
        }

        public static Vector3 GetLocalHeading(Transform transform)
        {
            float angleRad = (transform.localRotation.eulerAngles.z + 90) * Mathf.Deg2Rad;
            return new Vector3(Mathf.Cos(angleRad), Mathf.Sin(angleRad), 0);
        }

        /// <summary>
        /// calculates direction vector from one position to another
        /// </summary>
        public static Vector3 GetDirectionVector(Vector3 from, Vector3 to)
        {
            return from - to;
        }

        public static Quaternion LookRotation(Vector3 fromPosition, Vector3 toPosition)
        {
            Quaternion newRotation = Quaternion.LookRotation(fromPosition - toPosition, Vector3.forward);
            newRotation.x = 0;
            newRotation.y = 0;

            return newRotation;
        }
        
        public static Quaternion LookRotationAlternative(Vector3 target, Vector3 source)
        {
            var angle = LookRotationAngle(target, source);
            return Quaternion.AngleAxis(angle, Vector3.forward);
        }

        public static float LookRotationAngle(Vector3 target, Vector3 source)
        {
            Vector3 vectorToTarget = target - source;
            return Mathf.Atan2(vectorToTarget.y, vectorToTarget.x) * Mathf.Rad2Deg + -90;
        }

        public static Vector2[] TransformLocalToWorldPoint(Vector3 position, Quaternion rotation, Vector3 scale, Vector2[] localPoints)
        {
            Matrix4x4 m = Matrix4x4.TRS(position, rotation, scale);

            return localPoints.Select(p => m.MultiplyPoint3x4(p)).Select(p => (Vector2)p).ToArray();
        }

        /// <summary>
        /// returns true if two points in game can see one another. There must be no walls or door between them
        /// </summary>
        public static bool CanSee(Vector3 source, Vector3 target, bool visionAlsoBlockedByDoor=true, GameObject objectToIgnore=null)
        {
            if (visionAlsoBlockedByDoor)
            {
                Physics2D.queriesHitTriggers = false;

                var hit = Physics2D.Linecast(source, target, 1 << UNWALKABLE_LAYER | 1 << DOOR_LAYER);

                Physics2D.queriesHitTriggers = true;

                // find if there is any object between two positions on layer DOOR and OBSTACLES
                if (hit && hit.transform.gameObject != objectToIgnore)
                    return false;
            }
            else
            {
                Physics2D.queriesHitTriggers = false;

                var hit = Physics2D.Linecast(source, target, 1 << UNWALKABLE_LAYER);

                Physics2D.queriesHitTriggers = true;

                // find if there is any object between two positions on layer DOOR and OBSTACLES
                if (hit && hit.transform.gameObject != objectToIgnore)
                    return false;

            }

            // no wall or door between both positions
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="target"></param>
        /// <param name="distance">must be normal (Utils.Dist1), not powered by 2</param>
        /// <returns></returns>
        public static bool IsPathClear(Entity entity, Vector3 target, float distance) // TODO nastavuje se nejak divne
        {
            var charPos = entity.GetPosition();
            var targetPos = target;
            const int mask = 1 << Utils.UNWALKABLE_LAYER | 1 << Utils.DOOR_LAYER | 1 << Utils.REPULSOR_LAYER | 1 << Utils.UNWALKABLE_SEE_THROUGH_LAYER; // unwalkable or door only

            var hit = Physics2D.CircleCast(charPos, .5f, targetPos - charPos, distance, mask);

            /*if (hit)
            {
                Debug.DrawLine(charPos, targetPos, Color.red, .5f);
            }
            else
            {
                Debug.DrawLine(charPos, targetPos, Color.green, .5f);
            }*/
            return !hit;
        }

        /// <summary>
        /// returns true if two points in game can see one another. There must be no walls or door between them.
        /// This method allows specifying array of gameobjects that are ignored from the visibility check. 
        /// </summary>
        public static bool CanSeeExcept(GameObject obj, GameObject target, params GameObject[] except)
        {
            var result = Physics2D.LinecastAll(obj.transform.position, target.transform.position, 1 << UNWALKABLE_LAYER);
            foreach (RaycastHit2D hit in result)
            {
                if (hit.transform.gameObject == obj || hit.transform.gameObject == target || except.Any(t => t == hit.transform.gameObject))
                {
                    continue;
                }
                else
                {
                    return false;
                }
            }
            return true;
        }

        public static bool NearlyEqual(this float a, float b, double epsilon)
        {
            const double MinNormal = 2.2250738585072014E-308d;
            double absA = Math.Abs(a);
            double absB = Math.Abs(b);
            double diff = Math.Abs(a - b);

            if (a.Equals(b))
            { 
                // shortcut, handles infinities
                return true;
            } 
            else if (a == 0 || b == 0 || absA + absB < MinNormal) 
            {
                // a or b is zero or both are extremely close to it
                // relative error is less meaningful here
                return diff < (epsilon * MinNormal);
            }
            else
            { // use relative error
                return diff / (absA + absB) < epsilon;
            }
        }

        /// <summary>
        /// generate random world position around one point.
        /// Doesn't check walkable / unwalkable areas, etc.
        /// </summary>
        public static Vector3 GenerateRandomPositionAround(Vector3 pos, float maxRange, float minRange)
        {
            //LH TODO rework

            int limit = 6;
            while (--limit > 0)
            {
                float randX = Random.Range(minRange, maxRange);
                float randY = Random.Range(minRange, maxRange);

                if (Random.Range(0, 2) == 0)
                    randX *= -1;

                if (Random.Range(0, 2) == 0)
                    randY *= -1;

                Vector3 v = new Vector3(pos.x + randX, pos.y +randY, 0);

                //TODO check if position is not within walls or smth? 

                return v;
            }

            Debug.LogWarning("couldnt find a position that doesnt go into walls!");

            return pos;
        }

        public static Vector3 GenerateRandomPositionWithinBounds(Bounds bounds)
        {
            return new Vector3(
                Random.Range(bounds.min.x, bounds.max.x),
                Random.Range(bounds.min.y, bounds.max.y),
                Random.Range(bounds.min.z, bounds.max.z)
            );
        }

        public static Vector3 GetPerpendicularVector(Vector3 vector)
        {
            return new Vector3(vector.y, -vector.x);
        }

        /// <summary>
        /// returns true if path is possible between two points. 
        /// doesnt consider how difficult that path is, just if its possible at all
        /// </summary>
        public static bool PathExists(Vector3 a, Vector3 b)
        {
            GraphNode node1 = AstarPath.active.GetNearest(a, NNConstraint.Default).node;
            GraphNode node2 = AstarPath.active.GetNearest(b, NNConstraint.Default).node;

            return PathUtilities.IsPathPossible(node1, node2);
        }

        public static bool CanStepOn(Vector3 a)
        {
            var tilePos = Gamesystem.Instance.StructuresTilemap.WorldToCell(a);

            return CanStepOn(tilePos);
        }

        public static bool CanStepOn(Vector3Int tilePos, bool ignoreConstructionEntities=false)
        {
            if (!ignoreConstructionEntities)
            {
                var cEntity = TilemapUtils.GetConstructionEntityAtTile(Gamesystem.Instance.GridInformation, tilePos);
                if (cEntity != null && !cEntity.CanWalkOnThisEntity())
                {
                    return false;
                }
            }

            var structure = TilemapUtils.GetStructureAtTile(Gamesystem.Instance.GridInformation, tilePos);
            if (structure != null && !structure.CanWalkOnThisEntity())
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// returns Pathfidning node that is nearest the given world position
        /// </summary>
        public static GraphNode GetNodeAtPos(Vector3 a)
        {
            return AstarPath.active.GetNearest(a, NNConstraint.Default).node;
        }

        /// <summary>
        /// returns true if path is possible between a world position and a Pathfinding node. 
        /// doesnt consider how difficult that path is, just if its possible at all
        /// </summary>
        public static bool PathExists(Vector3 a, GraphNode targetNode)
        {
            GraphNode node1 = AstarPath.active.GetNearest(a, NNConstraint.Default).node;

            return PathUtilities.IsPathPossible(node1, targetNode);
        }

        /// <summary>
        /// returns true if path exists between two points, BUT if path between 'from' and 'target's is not possible, it also checks this:
        /// - take tile of 'target' position
        /// - take all neighbour tiles (4 tiles)
        /// check if path is possible between 'from' position to (at least) one of the tiles' position. 
        ///
        /// Used for finding out which Traps can be reloaded by a worker (worker can reach at least one side of the trap)
        /// </summary>
        public static bool CanReachTileFromSide(Vector3 from, Vector3 target)
        {
            var fromNode = GetNodeAtPos(from);
            if (PathExists(target, fromNode))
            {
                return true;
            }

            var targetTilePos = TilemapUtils.PositionToTilePos(target, Gamesystem.Instance.GroundTilemap);

            var possibleTiles = new Vector3Int[]
            {
                new Vector3Int(targetTilePos.x + 1, targetTilePos.y, targetTilePos.z),
                new Vector3Int(targetTilePos.x - 1, targetTilePos.y, targetTilePos.z),
                new Vector3Int(targetTilePos.x, targetTilePos.y + 1, targetTilePos.z),
                new Vector3Int(targetTilePos.x, targetTilePos.y - 1, targetTilePos.z)
            };

            return possibleTiles.Any(t => PathExists(TilemapUtils.TileCenter(t, Gamesystem.Instance.GroundTilemap), fromNode));
        }

        /// <summary>
        /// format money into a string for UI
        /// </summary>
        /// <param name="money"></param>
        /// <returns></returns>
        public static string FormatMoney(int money)
        {
            NumberFormatInfo nfi = (NumberFormatInfo)CultureInfo.InvariantCulture.NumberFormat.Clone();
            nfi.NumberGroupSeparator = " ";
            nfi.NumberDecimalDigits = 0;

            /*if (money >= 100000)
                return FormatMoney(money / 1000) + "K";
            if (money >= 10000) {
                return (money / 1000D).ToString("0.#") + "K";
            }*/

            return string.Format("{0:N0}", money);
        }

        public static bool RandomBoolean()
        {
            return Random.Range(0, 2) == 0;
        }
        
        /// <summary>
        /// copies Seeker objects settings from an entity (path preferences, penalties, etc) to a generic Pathfinding path that is not linked with any Entity yet
        /// </summary>
        public static void CopySeekerSettingsToPath(Entity owner, Path path, bool applyTraversalProvider=true)
        {
            if (applyTraversalProvider)
            {
                if (owner is Zombie && ((Zombie)owner).IsClaimingPath())
                {
                    path.claimedObject = owner.GetEntityId();
                    path.entityClass = (int) ((Zombie) owner).zombieClass;
                    path.traversalProvider = Gamesystem.Instance.ZombieTraversalProvider;
                }
                else
                {
                    path.claimedObject = 0;
                    path.entityClass = -1;
                }

                if (owner is Player)
                {
                    path.traversalProvider = Gamesystem.Instance.playerTraversalProvider;
                }
            }

            if (owner.GetSeeker() != null)
            {
                path.nnConstraint.graphMask = owner.GetSeeker().graphMask;
                path.tagPenalties = owner.GetSeeker().tagPenalties;
                path.enabledTags = owner.GetSeeker().traversableTags;
            }
        }

        public static IEnumerator FindEnemyInfoPath(Entity owner, Seeker seeker, Vector3 from, Vector3 to, Action<ABPath> result, long entityId)
        {
            var path = ABPath.Construct(from, to, null);

            path.claimedObject = entityId;

            if (owner is Zombie zombie)
            {
                path.entityClass = (int) zombie.zombieClass;
                path.traversalProvider = Gamesystem.Instance.ZombieTraversalProvider;
            }
            else if (owner is ZombieBait bait)
            {
                path.entityClass = (int)bait.monsterClasses.First();
                path.traversalProvider = Gamesystem.Instance.ZombieTraversalProvider;
            }
            else if (owner is PathVisualiser visualiser)
            {
                path.entityClass = (int) visualiser.simulatedMonsterClass;
                path.traversalProvider = Gamesystem.Instance.pathVisualiserTraversalProvider;
            }

            path.nnConstraint.graphMask = seeker.graphMask;
            path.tagPenalties = seeker.tagPenalties;
            path.enabledTags = seeker.traversableTags;

            AstarPath.StartPath(path);

            yield return owner.StartCoroutine(path.WaitForPath());

            /*if(owner is ZombieBait)
                Debug.Log("cost-pre: " + path.GetTotalCost());*/

            if (owner is Character ownerCharacter)
            {
                ownerCharacter.PathFindFinishedCallback(path);
            }

            /*if (owner is ZombieBait)
                Debug.Log("cost-post: " + path.GetTotalCost());*/

            result(path);
        }

        public static void FindPathAsync(Entity owner, Vector3 from, Vector3 to, Action<Path> result, bool applyTraversalProvider)
        {
            var path = ABPath.Construct(from, to, null);

            CopySeekerSettingsToPath(owner, path, applyTraversalProvider);

            AstarPath.StartPath(path);
            // the path returns frames later; skip it if its owner was destroyed in the meantime
            path.callback = path1 =>
            {
                if (owner == null) return;
                result(path1);
            };
        }

        public static IEnumerator FindPath(Entity owner, Vector3 from, Vector3 to, Action<ABPath> result)
        {
            var path = ABPath.Construct(from, to, null);

            CopySeekerSettingsToPath(owner, path);

            AstarPath.StartPath(path);

            yield return owner.StartCoroutine(path.WaitForPath());

            result(path);
        }

        /// <summary>
        /// A coroutine.
        /// From a list of possible positions, find position that has the shortest path to the 'from' position. 
        /// </summary>
        /// <param name="owner">Entity with a Pathfinding's Seeker that defines path preferences/penalties, etc.</param>
        /// <param name="from">position to find paths from</param>
        /// <param name="targets">list of possible targets</param>
        /// <param name="result">action delegate to specify what to do with the found target</param>
        /// <returns></returns>
        public static IEnumerator FindTargetWithShortestPath(Entity owner, Vector3 from, Vector3[] targets, Action<int> result)
        {
            if (!targets.Any())
            {
                result(-1);
                yield break;
            }

            var mp = MultiTargetPath.Construct(from, targets, null, null);
            mp.pathsForAll = true;

            CopySeekerSettingsToPath(owner, mp);

            AstarPath.StartPath(mp);
            yield return owner.StartCoroutine(mp.WaitForPath());

            result(mp.chosenTarget);
        }

        public static IEnumerator FindEntityWithShortestPath(Entity owner, Vector3 from, Entity[] entities, Action<Entity> result)
        {
            var targets = entities.Where(e => e != null).Select(e => new {entity = e, pos = e.GetPosition()}).ToArray();

            if (!targets.Any())
            {
                result(null);
                yield break;
            }

            var mp = MultiTargetPath.Construct(from, targets.Select(t => t.pos).ToArray(), null, null);
            mp.pathsForAll = true;

            CopySeekerSettingsToPath(owner, mp);

            AstarPath.StartPath(mp);
            yield return owner.StartCoroutine(mp.WaitForPath());

            if (mp.chosenTarget > -1)
            {
                var target = targets[mp.chosenTarget].entity;
                if (target != null)
                {
                    result(target);
                }
                else result(null);
            }
            else result(null);
        }

        public static IEnumerator FindGameObjectWithShortestPath(Entity owner, Vector3 from, GameObject[] entities, Action<GameObject> result)
        {
            var targets = entities.Where(e => e != null).Select(e => new { entity = e, pos = e.transform.position }).ToArray();

            if (!targets.Any())
            {
                result(null);
                yield break;
            }

            var mp = MultiTargetPath.Construct(from, targets.Select(t => t.pos).ToArray(), null, null);
            mp.pathsForAll = true;

            CopySeekerSettingsToPath(owner, mp);

            AstarPath.StartPath(mp);
            yield return owner.StartCoroutine(mp.WaitForPath());

            if (mp.chosenTarget > -1)
            {
                var target = targets[mp.chosenTarget].entity;
                if (target != null)
                {
                    result(target);
                }
                else result(null);
            }
            else result(null);
        }

        public static IEnumerator FindGameObjectWithShortestPath(Entity owner, Vector3 from, ObjectWithPositions[] entities, Action<List<GameObject>, Vector3?> result)
        {
            var lookupMap = new Dictionary<Vector3Int, List<GameObject>>();

            foreach (ObjectWithPositions entity in entities)
            {
                foreach (Vector3 position in entity.positions)
                {
                    var positionInt = ConvertVector3ToIntVariant(position);

                    if (lookupMap.ContainsKey(positionInt))
                    {
                        lookupMap[positionInt].Add(entity.gameObject);
                    }
                    else
                    {
                        lookupMap.Add(positionInt, new List<GameObject>() { entity.gameObject} );
                    }
                }
            }

            var targets = entities.Where(e => e.gameObject != null).SelectMany(e => e.positions).ToArray();

            if (!targets.Any())
            {
                result(null, null);
                yield break;
            }

            var mp = MultiTargetPath.Construct(from, targets.ToArray(), null, null);
            mp.pathsForAll = true;

            CopySeekerSettingsToPath(owner, mp);

            AstarPath.StartPath(mp);
            yield return owner.StartCoroutine(mp.WaitForPath());

            if (mp.chosenTarget > -1)
            {
                var target = targets[mp.chosenTarget];

                var targetInt = ConvertVector3ToIntVariant(target);

                result(lookupMap[targetInt], target);
            }
            else result(null, null);
        }

        public static Vector3Int ConvertVector3ToIntVariant(Vector3 v, int multiplyBy=100)
        {
            return new Vector3Int((int) Math.Round(v.x * multiplyBy), (int)Math.Round(v.y * multiplyBy), (int)(v.z * multiplyBy));
        }

        public static Vector3 ConvertVector3IntToWorldVariant(Vector3Int v, int multiplyBy = 100)
        {
            return new Vector3((v.x / (float)multiplyBy), (v.y * (float)multiplyBy), (v.z * (float)multiplyBy));
        }

        public struct ObjectWithPositions
        {
            public GameObject gameObject;
            public List<Vector3> positions;
        }

        /// <summary>
        /// creates a prefab instance as 'Placeholder' - not a working object, but a semi-transparent object that shows where something will be built.
        /// This Placeholder object is ignored by other objects (its invisible to them), doesn't have collider, etc.
        /// </summary>
        public static GameObject CreatePlaceholder(GameObject prefab, Quaternion placeholderRotation)
        {
            var entity = prefab.GetComponentInChildren<Entity>();

            if(entity != null) entity.isBuildingPlaceholder = true;
            var newPlaceholder = Gamesystem.CreateObject(prefab, false);
            if(entity != null) entity.isBuildingPlaceholder = false;

            placeholderRotation.x = 0;
            placeholderRotation.y = 0;

            newPlaceholder.transform.rotation = placeholderRotation;

            var e = newPlaceholder.GetComponentInChildren<Entity>();
            if (e != null)
            {
                var tilesFunc = e.GetPlaceholderVisualiseTilesArea();
                PlaceholderUpdater placeholderUpdater = newPlaceholder.AddComponent<PlaceholderUpdater>();

                placeholderUpdater.onStart = e.OnPlaceholderStart;
                placeholderUpdater.onEnd = e.OnPlaceholderEnd;
                placeholderUpdater.onUpdate = e.OnPlaceholderUpdate;
                placeholderUpdater.visualiseTilesColor = e.GetPlaceholderVisualiseTilesColor();

                e.UpdatePlaceholderUpdater(placeholderUpdater);

                if (tilesFunc != null)
                {
                    placeholderUpdater.visualiseTilesFunc = tilesFunc;
                }

                Func<Vector3, Vector3, List<Action>> shapesFunc = e.GetPlaceholderVisualiseShapesDraws();
                if (shapesFunc != null)
                {
                    placeholderUpdater.visualiseShapesFunc = shapesFunc;
                }

                //TODO draw line 
                //TODO create rectangle + autoinsert floor inside? ala staveni mistností
                Object.Destroy(e);
            }

            var a = newPlaceholder.GetComponentInChildren<Animator>();
            if (a != null) Object.Destroy(a);

            var c = newPlaceholder.GetComponentInChildren<Collider2D>();
            if (c != null)
            {
                c.enabled = false;
                //Object.Destroy(c);
            }

            var fow = newPlaceholder.GetComponentInChildren<FogOfWarUnit>();
            if (fow != null) Object.Destroy(fow);

            var lc = newPlaceholder.GetComponentInChildren<LightCollider2D>();
            if (lc != null) Object.Destroy(lc);

            var dlc = newPlaceholder.GetComponentInChildren<DayLightCollider2D>();
            if (dlc != null) Object.Destroy(dlc);

            var shadow = newPlaceholder.transform.Find("Shadow");
            if (shadow != null)
            {
                Object.Destroy(shadow.gameObject);
            }

            var srs = newPlaceholder.GetComponentsInChildren<SpriteRenderer>();
            if (srs != null)
            {
                foreach (SpriteRenderer sr in srs)
                {
                    if (sr.gameObject.name.Contains("Trigger"))
                    {
                        sr.enabled = false;
                    }
                    else
                    {
                        sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, .5f);
                    }
                }
            }

            return newPlaceholder;
        }

        public static GameObject CreateConstructionItem(GameObject prefab, Quaternion placeholderRotation, Vector3 pos, ItemCost[] priceItems, Entity entityToReplaceWhenBuilt=null)
        {
            var entity = prefab.GetComponentInChildren<Entity>();

            if (entity != null) entity.isBuildingPlaceholder = true;
            var newPlaceholder = Gamesystem.CreateObject(prefab, false);
            if (entity != null) entity.isBuildingPlaceholder = false;

            placeholderRotation.x = 0;
            placeholderRotation.y = 0;

            newPlaceholder.transform.rotation = placeholderRotation;
            newPlaceholder.transform.position = pos;

            var e = newPlaceholder.GetComponentInChildren<Entity>();

            ConstructionEntity construction;
            if (e != null)
            {
                construction = e.gameObject.AddComponent<ConstructionEntity>();

                construction.prefabEntityHasParent = e.gameObject.transform.parent != null;

                //TODO draw line 
                //TODO create rectangle + autoinsert floor inside? ala staveni mistností
                Object.Destroy(e);
            }
            else
            {
                construction = newPlaceholder.AddComponent<ConstructionEntity>();
            }

            construction.prefab = prefab;
            construction.priceItems = priceItems;
            construction.entityToReplaceWhenBuilt = entityToReplaceWhenBuilt;

            if (entity != null)
            {
                construction.buildDuration = Gamestatus.Instance.GetBaseItemBuildDuration(entity.prefabId);
                construction.canWalkOnThisEntity = entity.CanWalkOnThisEntity();
            }
            
            construction.OnAfterCreated();

            var shadow = newPlaceholder.transform.Find("Shadow");
            if (shadow != null)
            {
                Object.Destroy(shadow.gameObject);
            }

            var a = newPlaceholder.GetComponentInChildren<Animator>();
            if (a != null) Object.Destroy(a);

            var lc = newPlaceholder.GetComponentInChildren<LightCollider2D>();
            if (lc != null) Object.Destroy(lc);

            var dlc = newPlaceholder.GetComponentInChildren<DayLightCollider2D>();
            if (dlc != null) Object.Destroy(dlc);

            var c = newPlaceholder.GetComponentsInChildren<Collider2D>();
            if (c != null)
            {
                foreach (var collider2D in c)
                {
                    collider2D.isTrigger = true;
                }
                //Object.Destroy(c);
            }

            var fow = newPlaceholder.GetComponentInChildren<FogOfWarUnit>();
            if (fow != null) Object.Destroy(fow);

            var srs = newPlaceholder.GetComponentsInChildren<SpriteRenderer>();
            if (srs != null)
            {
                foreach (SpriteRenderer sr in srs)
                {
                    sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, .25f);
                }
            }

            newPlaceholder.gameObject.layer = 22;
            foreach (Transform child in newPlaceholder.transform)
            {
                child.gameObject.layer = 22;
            }

            return newPlaceholder;
        }

        public static List<Vector3Int> GetFloodedWalkableTiles(Vector3Int from, int tiles, int maxDistance, HashSet<Vector3Int> filter, bool onlySeenTiles=true)
        {
            var retValue = new HashSet<Vector3Int>();

            var fromWorld = TilemapUtils.TileCenter(from, Gamesystem.Instance.StructuresTilemap);
            
            Stack<Vector3Int> stack = new Stack<Vector3Int>();
            stack.Push(from);
            
            while (stack.Any())
            {
                var tile = stack.Pop();

                if (retValue.Contains(tile)) continue;
                
                if (CanStepOn(tile, true))
                {
                    if ((from - tile).magnitude <= maxDistance)
                    {
                        if (retValue.Add(tile))
                        {
                            //tiles--;
                            //if (tiles <= 0) break;
                            
                            stack.Push(new Vector3Int(tile.x + 1, tile.y, tile.z));
                            stack.Push(new Vector3Int(tile.x - 1, tile.y, tile.z));
                            stack.Push(new Vector3Int(tile.x, tile.y + 1, tile.z));
                            stack.Push(new Vector3Int(tile.x, tile.y - 1, tile.z));
                        }
                    }
                }
            }

            return retValue.OrderBy(v => (v - from).sqrMagnitude)
                .Take(tiles)
                .Where(tile => !filter.Contains(tile))
                .Where(tile => !onlySeenTiles || Utils.CanSee(fromWorld, TilemapUtils.TileCenter(tile, Gamesystem.Instance.StructuresTilemap))).ToList();
        }

        /// <summary>
        /// finds a child gameobject in parent gameobject, by name
        /// looks recursively into all children levels
        /// </summary>
        public static GameObject GetChildByNameRecursively(this GameObject parent, string name)
        {
            foreach (Transform child in parent.transform)
            {
                if (string.Equals(child.gameObject.name, name, StringComparison.InvariantCultureIgnoreCase))
                {
                    return child.gameObject;
                }
                else
                {
                    var found = GetChildByNameRecursively(child.gameObject, name);
                    if (found != null) return found;
                }
            }

            return null;
        }

        /// <summary>
        /// returns UI icon for a game resource (eg Wood)
        /// </summary>
        public static Sprite GetResourceIcon(this GameResource resource)
        {
            switch (resource)
            {
                case GameResource.Money:
                    return Gamesystem.References.resourceMoneyIcon;
                case GameResource.Wood:
                    return Gamesystem.References.resourceWoodIcon;
                case GameResource.Stone:
                    return Gamesystem.References.resourceStoneIcon;
                case GameResource.Explosium:
                    return Gamesystem.References.resourceExplosiumIcon;
                case GameResource.Iron:
                    return Gamesystem.References.resourceIronIcon;
                case GameResource.Food:
                    return Gamesystem.References.resourceFoodIcon;
                case GameResource.DemonEssence:
                    return Gamesystem.References.resourceDemonEssenceIcon;
                case GameResource.Wheat:
                    return Gamesystem.References.resourceWheatIcon;
                case GameResource.Corpse:
                    return Gamesystem.References.resourceCorpseIcon;
                case GameResource.DefaultArrow:
                    return Gamesystem.References.resourceArrowsIcon;
                case GameResource.ImprovedArrow:
                    return Gamesystem.References.resourcePiercingArrowsIcon;
                case GameResource.DefaultStoneBullet:
                    return Gamesystem.References.resourceStoneBulletIcon;
                case GameResource.ImprovedStoneBullet:
                    return Gamesystem.References.resourcePiercingStoneBulletIcon;
                case GameResource.ImprovedIronBullet:
                    return Gamesystem.References.resourceStoneBulletIcon;
                case GameResource.DefaultMagicBullet:
                case GameResource.InfiniteAmmo:
                    return Gamesystem.References.genericIcon;
                default:
                    throw new ArgumentOutOfRangeException(nameof(resource), resource, null);
            }
        }

        public static string GetWorkerFocusName(this WorkerFocus focus)
        {
            switch (focus)
            {
                case WorkerFocus.None:
                    return "None";
                case WorkerFocus.ReloadTraps:
                    return "Operate Traps";
                case WorkerFocus.CarryCorpse:
                    return "Carry Corpses";
                case WorkerFocus.MonsterExtractor:
                    return "Monster Extractor";
                case WorkerFocus.TransportAndBuild:
                    return "Build & Carry";
                case WorkerFocus.Woodcutter:
                    return "Gather Wood";
                case WorkerFocus.WorkshopWorker:
                    return "Craft Ammo";
                case WorkerFocus.Miner:
                    return "Mine";
                case WorkerFocus.FoodGatherer:
                    return "Gather Food";
                default:
                    throw new ArgumentOutOfRangeException(nameof(focus), focus, null);
            }
        }

        public static Sprite GetZombieClassIcon(this MonsterClass monsterClass)
        {
            return Gamesystem.References.zombieDeadBodyIcon;
            /*switch (zombieClass)
            {
                case GameResource.Money:
                    return Gamesystem.Instance.resourceMoneyIcon;
                case GameResource.Wood:
                    return Gamesystem.Instance.resourceWoodIcon;
                case GameResource.Stone:
                    return Gamesystem.Instance.resourceStoneIcon;
                case GameResource.Explosium:
                    return Gamesystem.Instance.resourceExplosiumIcon;
                case GameResource.Arrow:
                    return Gamesystem.Instance.resourceArrowsIcon;
                case GameResource.StoneBullet:
                    return Gamesystem.Instance.resourceStoneBulletIcon;
                case GameResource.AdvancedBullet:
                    return Gamesystem.Instance.resourceStoneBulletIcon;
                default:
                    throw new ArgumentOutOfRangeException(nameof(resource), resource, null);
            }*/
        }

        public static GameObject GetResourceGameobject(this GameResource resource)
        {
            switch (resource)
            {
                case GameResource.Wood:
                    return Gamesystem.References.woodResource;
                case GameResource.Stone:
                    return Gamesystem.References.stoneResource;
                case GameResource.Explosium:
                    return Gamesystem.References.explosiumResource;
                case GameResource.Food:
                    return Gamesystem.References.foodResource;
                case GameResource.DemonEssence:
                    return Gamesystem.References.demonEssenceResource;
                case GameResource.Wheat:
                    return Gamesystem.References.wheatResource;
                case GameResource.Corpse:
                    return Gamesystem.References.corpseResource;
                case GameResource.DefaultArrow:
                    return Gamesystem.References.defaultArrowResource;
                case GameResource.ImprovedArrow:
                    return Gamesystem.References.piercingArrowResource;
                case GameResource.DefaultStoneBullet:
                    return Gamesystem.References.defaultStoneBulletResource;
                case GameResource.ImprovedStoneBullet:
                    return Gamesystem.References.piercingStoneBulletResource;
                case GameResource.Iron:
                    return Gamesystem.References.ironResource;
                default:
                    throw new ArgumentOutOfRangeException(nameof(resource), resource, null);
            }
        }

        /// <summary>
        /// returns UI name for a game resource (eg Wood)
        /// </summary>
        public static string GetResourceUiName(this GameResource resource)
        {
            switch (resource)
            {
                case GameResource.Money:
                    return "$";
                case GameResource.Wood:
                    return "Wood";
                case GameResource.Stone:
                    return "Stone";
                case GameResource.Explosium:
                    return "Explosium";
                case GameResource.Food:
                    return "Food";
                case GameResource.DemonEssence:
                    return "Demon Essence";
                case GameResource.Wheat:
                    return "Wheat";
                case GameResource.Corpse:
                    return "Corpse";
                case GameResource.ImprovedArrow:
                    return "Improved Arrow";
                case GameResource.ImprovedStoneBullet:
                    return "Improved Stone Bullet";
                case GameResource.DefaultArrow:
                    return "Arrow";
                case GameResource.DefaultStoneBullet:
                    return "Stone Bullet";
                case GameResource.DefaultMagicBullet:
                    return "Magic Bullet";
                case GameResource.InfiniteAmmo:
                    return "Infinite Ammo";
                case GameResource.ImprovedIronBullet:
                    return "Iron Bullet";
                case GameResource.Iron:
                    return "Iron";
                default:
                    throw new ArgumentOutOfRangeException(nameof(resource), resource, null);
            }
        }

        /// <summary>
        /// get how many storage slots are taken by a single GameResource. Wood takes more slots than Arrow.
        /// </summary>
        /// <param name="resource"></param>
        /// <returns></returns>
        public static int GetSlotsTaken(this GameResource resource)
        {
            return Gamestatus.Instance.resourceMetadata[resource].tradeSettings.slotTaken;
        }

        /// <summary>
        /// Returns how loud a sound is after it travels some distance
        /// </summary>
        /// <param name="originalIntensity">original loudness of the sound</param>
        /// <param name="distanceTraveled">how far sound traveled</param>
        /// <returns>new loudness of the sound</returns>
        public static float GetSoundIntensity(float originalIntensity, float distanceTraveled)
        {
            const float soundDecreaseCoefficient = 15f;

            return Math.Max(0, originalIntensity + Mathf.Log(1 / distanceTraveled) * soundDecreaseCoefficient);
        }

        public static float GetSoundDistance(float originalIntensity)
        {
            const float soundDecreaseCoefficient = 17f;

            return (float) Math.Pow(Math.E, ((originalIntensity - 50) / soundDecreaseCoefficient));
        }

        public static bool HasEnoughtResourcesToCraft(List<CraftCost> cost, Dictionary<GameResource, int> resources)
        {
            foreach (CraftCost craftCost in cost)
            {
                if (!resources.ContainsKey(craftCost.resource))
                {
                    return false;
                }

                if (resources[craftCost.resource] < craftCost.ammount)
                {
                    return false;
                }
            }

            return true;
        }

        public static Vector3 GetAttackPlayerDestination(Vector3 fromPosition, MonsterClass? sourceClass)
        {
            var obj = GetAttackPlayerEntity(fromPosition, sourceClass);
            if (obj != null)
            {
                return obj.GetPosition();
            }

            return fromPosition;
        }

        public static Structure GetRandomPlayerBuilding(params PrefabIds[] prefabsToFilter)
        {
            var potentialBuildings = GameobjectHolder.Instance.buildings.Where(b =>
                b != null && b.isAlive && b.IsPlayersStructure() && b.team == Team.Player && prefabsToFilter.Contains(b.prefabId)).ToArray();

            if (potentialBuildings.Length == 0) return null;

            return potentialBuildings[Random.Range(0, potentialBuildings.Length)];
        }

        public static Vector3? GetPlayerSafeZone(Player player)
        {
            if (GameobjectHolder.Instance.structures.ContainsKey(typeof(BaseCenter)))
            {
                var center = GameobjectHolder.Instance.structures[typeof(BaseCenter)].FirstOrDefault();
                if (center != null)
                {
                    return center.GetPosition();
                }
            }

            return null;
        }

        public static Entity GetAttackPlayerEntity(Vector3 fromPosition, MonsterClass? sourceClass)
        {
            if (sourceClass.HasValue)
            {
                if (GameobjectHolder.Instance.genericObjects.TryGetValue(typeof(ZombieBait), out var baits))
                {
                    ZombieBait chosenBait = null;
                    float chosenBaitDistance = float.MaxValue;
                    
                    foreach (var entity in baits)
                    {
                        var bait = entity as ZombieBait;
                        if (bait != null && bait.isAlive && bait.AttractsMonster(sourceClass.Value))
                        {
                            var dist = Dist2(fromPosition, bait.GetPosition());
                            if (dist < chosenBaitDistance)
                            {
                                chosenBaitDistance = dist;
                                chosenBait = bait;
                            }
                        }
                    }

                    if (chosenBait != null)
                    {
                        return chosenBait;
                    }
                }
            }
            
            if (GameobjectHolder.Instance.structures.ContainsKey(typeof(BaseCenter)))
            {
                var center = GameobjectHolder.Instance.structures[typeof(BaseCenter)].FirstOrDefault();
                if (center != null)
                {
                    return center;
                }
            }
            
            /*var closestRoom = Gamesystem.Instance.GameobjectHolder.rooms.OrderBy(r => Utils.Dist2(RoomUtils.GetRoomCenter(r), fromPosition)).FirstOrDefault();
            if (closestRoom == null) return null;

            var targets = closestRoom.GetStructuresInRoom().Where(s => s.isAlive).ToList();
            if (targets.Any())
            {
                return targets[Random.Range(0, targets.Count)];
            }*/

            return null;
        }

        private static NNConstraint walkableConstraint = new NNConstraint
        {
            constrainWalkability = true,
            walkable = true
        };

        public static bool IsAreaWalkable(Vector3 pos, bool ignoreTrees=false)
        {
            var nearest = AstarPath.active.GetNearest(pos);
            if (!nearest.node.Walkable)
                return false;
            if (!ignoreTrees && nearest.node.Tag == 6)
                return false;
            return true;
        }

        /// <summary>
        /// </summary>
        /// <param name="triggerPosition"></param>
        /// <param name="sourcePosition"></param>
        /// <param name="maxDistance">-1 means dont check distance</param>
        /// <returns></returns>
        public static bool CanBuildTrapTrigger(Vector3Int triggerPosition, Vector3Int sourcePosition, int maxDistance)
        {
            if (maxDistance > -1 && Math.Abs(triggerPosition.x - sourcePosition.x) > maxDistance+1)
            {
                return false;
            }

            if (maxDistance > -1 && Math.Abs(triggerPosition.y - sourcePosition.y) > maxDistance+1)
            {
                return false;
            }

            var structure = TilemapUtils.GetStructureGameobjectAtTile(Gamesystem.Instance.GridInformation, triggerPosition);
            if (structure != null && !Utils.CanBeTriggerOn(structure))
            {
                return false;
            }

            if (!Utils.IsAreaWalkable(Gamesystem.Instance.StructuresTilemap.CellToWorld(triggerPosition)))
            {
                return false;
            }

            var constructionEntity = TilemapUtils.GetConstructionEntityAtTile(Gamesystem.Instance.GridInformation, triggerPosition);
            if (constructionEntity != null)
            {
                return false;
            }

            if (Gamesystem.Instance.TerrainTilemap.GetTile(triggerPosition) != null)
            {
                return false;
            }

            return true;
        }

        public static bool CanBeAttackedByZombie(Structure s, Zombie z)
        {
            //TODO !! check is walking on walls
            //return (s is Wall wall && (!wall.isWalkable || !z.hasColliderWithWallsDisabled)) || s is Door;
            return s is Wall || s is Door;
        }

        public static bool CanBeTriggerOn(GameObject s)
        {
            var structure = s.GetStructure();
            if(s == null) return true;

            if (structure is StationaryTrap) return true;

            if (structure.AllowTriggerOnTiles()) return true;

            return false;
        }

        public static bool CanCarry(Zombie zombie, Worker worker)
        {
            if (worker.corpseCarryPolicy == CarryCorpsePolicy.CarryAll || worker.corpseCarryPolicy == CarryCorpsePolicy.CarryCollectedByTrap)
            {
                return true;
            }

            switch (zombie.zombieClass)
            {
                case MonsterClass.ZombieCrippled:
                case MonsterClass.ZombieWeak:
                case MonsterClass.Zombie:
                case MonsterClass.ZombieEnhanced:
                    if (worker.corpseCarryPolicy == CarryCorpsePolicy.SkipZombies)
                    {
                        return false;
                    }

                    break;
            }

            return true;
        }

        public static void CalculateFinalDamage(ref float damage, bool isCritical, AttackType attackType, Entity receiver, Entity dealer)
        {
            int damageInt = (int) (damage * 1000);

            CalculateFinalDamage(ref damageInt, isCritical, attackType, receiver, dealer);

            damage = damageInt / 1000f;
        }

        public static bool CalculateAttackMiss(Entity receiver, Entity dealer, AttackType attackType)
        {
            return !Utils.ChanceCheck((int) (dealer.GetAttackAccuracy() * 100));
        }

        public static void CalculateFinalDamage(ref int damage, bool isCritical, AttackType attackType, Entity receiver, Entity dealer)
        {
            if (attackType == AttackType.PercentualDamage)
            {
                damage = (int) Math.Round((damage / 1000f) * receiver.maxHp);
                return;
            }
            
            if (receiver is Character receiverCharacter)
            {
                foreach (var damageModifier in receiverCharacter.damageModifiers)
                {
                    if (damageModifier.Value.IsValid())
                    {
                        damageModifier.Value.ApplyReceivedDamage(ref damage, isCritical, attackType, receiver, dealer);
                    }
                }
            }
            
            if (!attackType.IsStaticDamageAttackType())
            {
                var armorTypeMul = GetAttackToArmorDamageMultiplier(attackType, receiver.armorType);
                
                var armorStrengthMul = GetDefDamageMultiplier(receiver.armorStrength);

                damage = (int)(damage * armorStrengthMul * armorTypeMul);
            }
        }
        
        public static float GetDefDamageMultiplier(int def)
        {
            return 1 - (Gamesystem.Instance.damageSettings.defStrengthConstant * def) /
                (1 + Gamesystem.Instance.damageSettings.defStrengthConstant * Math.Abs(def));
        }
        
        public static float GetAttackToArmorDamageMultiplier(AttackType attackType, ArmorType armorType)
        {
            return Gamesystem.Instance.damageSettings.GetDamageMultiplier(attackType, armorType);
        }

        public static float GetCollisionAngle(Collision2D collision)
        {
            Vector3 normal = collision.GetContact(0).normal;

            return Vector3.Angle(collision.relativeVelocity, -normal);
        }

        /*public static bool CheckPositionSafe(Vector3 pos)
        {
            return Gamesystem.Instance.TileNotifier.IsTileSafe(Gamesystem.Instance.StructuresTilemap.WorldToCell(pos));
        }*/

        public static int GetZombieClassPriority(MonsterClass monsterClass)
        {
            switch (monsterClass)
            {
                case MonsterClass.ZombieCrippled:
                    return 1;
                case MonsterClass.ZombieWeak:
                    return 2;
                case MonsterClass.Zombie:
                    return 3;
                case MonsterClass.ZombieEnhanced:
                    return 4;
                case MonsterClass.Werewolf:
                    return 100;
                case MonsterClass.Skeleton:
                    return 50;
                default:
                    return (int) monsterClass;
            }
        }

        public static float GetHarvestHitInterval(Worker worker, Entity target)
        {
            float interval = worker.harvestHitInterval;
            if (target is HarvestableObject ho && ho.resource == GameResource.Wood)
            {
                interval = worker.woodHarvestHitInterval;
            }
            else if (target is Rock rock)
            {
                switch (rock.resource)
                {
                    case GameResource.Explosium:
                        interval = worker.explosiumHarvestHitInterval;
                        break;
                    case GameResource.Iron:
                        interval = worker.ironHarvestHitInterval;
                        break;
                    case GameResource.Stone:
                        interval = worker.stoneHarvestHitInterval;
                        break;
                }
            }

            return interval;
        }

        public static float PingBetweenAngles(float angle, float speed, bool unscaledTime=true)
        {
            var time = unscaledTime ? Time.unscaledTime : Time.time;
            
            var stage = (time*speed) % (angle * 4) > (angle*2) ? -1 : 1;

            return ((time * speed) % (angle*2) - angle) * stage;
        }

        public static bool IsAnyHotkeyButtonDown()
        {
            for (var index = 0; index < hotKeys.Count; index++)
            {
                var key = hotKeys[index];
                if (Input.GetKeyDown((KeyCode) key))
                {
                    return true;
                }
            }

            return false;
        }

        public static string GetHotkeyUiName(this Hotkeys hotkey)
        {
            switch (hotkey)
            {
                case Hotkeys.Key0: return "0";
                case Hotkeys.Key1: return "1";
                case Hotkeys.Key2: return "2";
                case Hotkeys.Key3: return "3";
                case Hotkeys.Key4: return "4";
                case Hotkeys.Key5: return "5";
                case Hotkeys.Key6: return "6";
                case Hotkeys.Key7: return "7";
                case Hotkeys.Key8: return "8";
                case Hotkeys.Key9: return "9";
            }

            return hotkey.ToString();
        }
        
        public static T GetCopyOf<T>(this Component comp, T other) where T : Component
        {
            Type type = comp.GetType();
            if (type != other.GetType()) return null; // type mis-match
            BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Default | BindingFlags.DeclaredOnly;
            PropertyInfo[] pinfos = type.GetProperties(flags);
            foreach (var pinfo in pinfos) {
                if (pinfo.CanWrite) {
                    try {
                        pinfo.SetValue(comp, pinfo.GetValue(other, null), null);
                    }
                    catch { } // In case of NotImplementedException being thrown. For some reason specifying that exception didn't seem to catch it, so I didn't catch anything specific.
                }
            }
            FieldInfo[] finfos = type.GetFields(flags);
            foreach (var finfo in finfos) {
                finfo.SetValue(comp, finfo.GetValue(other));
            }
            return comp as T;
        }
        
        public static T AddCopyComponent<T>(this GameObject go, T toAdd) where T : Component
        {
            return go.AddComponent<T>().GetCopyOf(toAdd) as T;
        }

        public static bool CheckPosOnSameTileAsMouse(Entity entity, Vector3 mousePos)
        {
            var tiles = entity.GetMultipleTilePositions();

            var mouseTile = Gamesystem.Instance.StructuresTilemap.WorldToCell(mousePos);
            if (tiles != null)
            {
                return tiles.Any(t => mouseTile == t);
            }
            else
            {
                return mouseTile == Gamesystem.Instance.StructuresTilemap.WorldToCell(entity.GetPosition());
            }
        }

        public static void UpdatePathfindingGraph(Bounds bounds, Action<GridNode> func, bool recalculateConnections=false)
        {
            AstarPath.active.AddWorkItem(new AstarWorkItem(ctx =>
            {
                var gridGraph = AstarPath.active.data.gridGraph;
                foreach (var node in gridGraph.GetNodesInRegion(bounds))
                {
                    var gNode = (GridNode) node;
                    func(gNode);
                    
                    if (recalculateConnections)
                    {
                        //TODO does it work?
                        gridGraph.CalculateConnectionsForCellAndNeighbours(gNode.XCoordinateInGrid, gNode.ZCoordinateInGrid);
                    }
                }
                
            }));
        }

        public static Transform GetFirstChildOrNull(this GameObject parent, string name)
        {
            var children = parent.GetChildrenWithName(name);
            if (children.Length == 0) return null;

            return children[0];
        }
    }
}
