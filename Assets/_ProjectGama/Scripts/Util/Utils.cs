using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using FoW;
using Pathfinding;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Util
{
    public static class Utils
    {
        public const int wallTag = 1 << 2;
        public const int groundTags = 1 << 0 | 1 << 1;

        public static Dictionary<string, Object> loadedResources = new Dictionary<string, Object>();

        //TODO do not use
        /*public static T LoadResource<T>(string path) where T : Object
        {
            if (loadedResources.ContainsKey(path))
            {
                return loadedResources[path] as T;
            }

            var obj = Resources.Load<T>(path);

            loadedResources.Add(path, obj);

            return obj;
        }*/

        public static Collider2D[] GetObjectsAtPosition(Vector3 pos, float radius=0.2f)
        {
            return Physics2D.OverlapCircleAll(pos, radius);
        }

        public static Collider2D[] GetObjectsAtSquare(Vector3 pos, float sizeX, float sizeY)
        {
            float halfX = sizeX / 2f;
            float halfY = sizeY / 2f;

            Debug.DrawLine(new Vector2(pos.x, pos.y), new Vector2(pos.x + sizeX, pos.y + sizeY), Color.red, 2f);
            return Physics2D.OverlapAreaAll(new Vector2(pos.x, pos.y), new Vector2(pos.x + sizeX, pos.y + sizeY));
        }

        public static Collider2D GetFirstObjectAtPosition(Vector3 pos, float radius)
        {
            return Physics2D.OverlapCircle(pos, radius);
        }

        public static GameObject GetObjectAtMousePosition()
        {
            RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero);

            if (hit.transform == null) return null;

            return hit.transform.gameObject;
        }

        public static GameObject GetObjectAtPosition(Vector3 pos)
        {
            RaycastHit2D hit = Physics2D.Raycast(pos, Vector2.zero);

            return hit.transform.gameObject;
        }

        public static Vector3 GetMousePosition()
        {
            var v = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            return new Vector3(v.x, v.y);
        }

        /// <summary>
        /// faster - vrati druhou mocninu
        /// </summary>
        public static float Dist2(Vector3 x, Vector3 y)
        {
            return (x - y).sqrMagnitude;
        }

        /// <summary>
        /// vypocita presnout vzdalenost, vyuziva odmocninu, pomale
        /// </summary>
        public static float Dist1(Vector3 x, Vector3 y)
        {
            return (x - y).magnitude;
        }

        public static float AngleToTarget(Quaternion fromRotation, Vector3 from, Vector3 target)
        {
            Quaternion newRotation = Quaternion.LookRotation(from - target, Vector3.forward);
            newRotation.x = 0;
            newRotation.y = 0;

            return Utils.RotationAngleDiff(fromRotation, newRotation);
        }

        public static float RotationAngleDiff(Quaternion a, Quaternion b)
        {
            float angleA = a.eulerAngles.z;
            float angleB = b.eulerAngles.z;
            return Mathf.DeltaAngle(angleA, angleB);
        }

        public static bool ChanceCheck(int chancePercent, int maxChance=100)
        {
            if (chancePercent >= maxChance) return true;
            if (chancePercent <= 0) return false;
            return Random.Range(0, maxChance) < chancePercent;
        }

        public static RaycastHit2D[] LinecastAll(Vector3 x, Vector3 y, bool applyLayerMask)
        {
            if (applyLayerMask)
            {
                return Physics2D.LinecastAll(x, y, 1 << OBSTACLES_LAYER);
            }
            else
            {
                return Physics2D.LinecastAll(x, y);
            }
        }

        public static Collider2D[] OverlapCircleAll(Vector3 x, float radius, bool applyLayerMask)
        {
            if (applyLayerMask)
            {
                return Physics2D.OverlapCircleAll(x, radius, 1 << OBSTACLES_LAYER);
            }
            else
            {
                return Physics2D.OverlapCircleAll(x, radius);
            }
        }

        public static Vector3 GetHeading(Transform transform)
        {
            float angleRad = (transform.rotation.eulerAngles.z + 90) * Mathf.Deg2Rad;
            return new Vector3(Mathf.Cos(angleRad), Mathf.Sin(angleRad), 0);
        }

        public static Vector3 GetDirectionVector(Vector3 from, Vector3 to)
        {
            return from - to;
        }

        /*public static Quaternion GetRotationToDirectionVector(Vector3 vector)
        {
            return Quaternion.LookRotation(vector, Vector3.forward);
        }

        public static Quaternion GetRotationToTarget(Vector3 sourcePos, Vector3 targetPos)
		{
            targetPos.z = 0;

			Vector3 target = targetPos - sourcePos;
			Quaternion r = Quaternion.LookRotation(target);
			return r;
		}*/

        public const int OBSTACLES_LAYER = 8;
        public const int DOOR_LAYER = 13;
        public const int TRIGGER_TRAP_LAYER = 12;

        public static bool CanSee(Vector3 source, Vector3 target)
        {
            if (Physics2D.Linecast(source, target, 1 << OBSTACLES_LAYER | 1 << DOOR_LAYER))
                return false;
            return true;
        }

        public static bool CanSeeIncludeObstacles(GameObject source, GameObject target)
        {
            var hits = Physics2D.LinecastAll(source.transform.position, target.transform.position);

            return !hits.Any(h => h.transform.gameObject != source && h.transform.gameObject != target);
        }

        public static bool CanSeeExcept(GameObject obj, GameObject target, params GameObject[] except)
        {
            var result = Physics2D.LinecastAll(obj.transform.position, target.transform.position, 1 << OBSTACLES_LAYER);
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

        public static Vector3 GenerateRandomPositionAround(Vector3 pos, float maxRange, float minRange)
        {
            return GenerateRandomPositionAround(pos, pos, maxRange, minRange);
        }

        public static Vector3 GenerateRandomPositionAround(Vector3 from, Vector3 pos, float maxRange, float minRange)
        {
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

                return v;
            }

            Debug.LogWarning("couldnt find a position that doesnt go into walls!");

            return pos;
        }

        public static bool PathExists(Vector3 a, Vector3 b)
        {
            GraphNode node1 = AstarPath.active.GetNearest(a, NNConstraint.Default).node;
            GraphNode node2 = AstarPath.active.GetNearest(b, NNConstraint.Default).node;

            return PathUtilities.IsPathPossible(node1, node2);
        }

        public static GraphNode GetNodeAtPos(Vector3 a)
        {
            return AstarPath.active.GetNearest(a, NNConstraint.Default).node;
        }

        public static bool PathExists(Vector3 a, GraphNode targetNode)
        {
            GraphNode node1 = AstarPath.active.GetNearest(a, NNConstraint.Default).node;

            return PathUtilities.IsPathPossible(node1, targetNode);
        }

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

        public static void CopySeekerSettingsToPath(Entity owner, Path mp)
        {
            if (owner is Zombie && ((Zombie)owner).IsClaimingPath())
            {
                mp.claimedObject = owner.GetSavedEntityId();
                mp.traversalProvider = Gamesystem.Instance.ZombieTraversalProvider;
            }
            else
            {
                mp.claimedObject = 0;
            }

            if (owner is Player)
            {
                mp.traversalProvider = Gamesystem.Instance.SoldierTraversalProvider;
            }

            if (owner.GetSeeker() != null)
            {
                mp.nnConstraint.graphMask = owner.GetSeeker().graphMask;
                mp.tagPenalties = owner.GetSeeker().tagPenalties;
                mp.enabledTags = owner.GetSeeker().traversableTags;
            }
        }

        public static IEnumerator ClosestPath(Entity owner, Vector3 from, Vector3[] targets, Action<int> result)
        {
            var mp = MultiTargetPath.Construct(from, targets, null, null);
            mp.pathsForAll = true;

            CopySeekerSettingsToPath(owner, mp);

            AstarPath.StartPath(mp);
            //owner.GetSeeker().StartPath(mp, path => {});
            yield return owner.StartCoroutine(mp.WaitForPath());

            /*if (mp.vectorPaths.Any())
            {
                int chosen = mp.chosenTarget;
                for (int i = 0; i < mp.vectorPaths[chosen].Count; i++)
                {
                    Vector3 start, end;
                    if (i == 0)
                    {
                        start = from;
                        end = mp.vectorPaths[chosen][i];
                    }
                    else
                    {
                        start = mp.vectorPaths[chosen][i - 1];
                        end = mp.vectorPaths[chosen][i];
                    }
                    Debug.DrawLine(start, end, Color.green, 0.5f);
                }
            }*/

            result(mp.chosenTarget);
        }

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
                //TODO draw line 
                //TODO create rectangle + autoinsert floor inside? ala staveni mistností
                Object.Destroy(e);
            }

            var a = newPlaceholder.GetComponentInChildren<Animator>();
            if (a != null) Object.Destroy(a);

            var c = newPlaceholder.GetComponentInChildren<Collider2D>();
            if (c != null) Object.Destroy(c);

            var fow = newPlaceholder.GetComponentInChildren<FogOfWarUnit>();
            if (fow != null) Object.Destroy(fow);

            var sr = newPlaceholder.GetComponentInChildren<SpriteRenderer>();
            if (sr != null) sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, .5f);

            return newPlaceholder;
        }

        public static int GetAimDifficulty(AnimationCurve aimingCurve, float distance, float maxDistance, float targetSize)
        {
            return (int) Math.Max(0, aimingCurve.Evaluate(distance/10f) * 1000 / targetSize);
        }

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

        public static Sprite GetResourceIcon(this GameResource resource)
        {
            switch (resource)
            {
                case GameResource.Money:
                    return Gamesystem.Instance.resourceMoneyIcon;
                case GameResource.Wood:
                    return Gamesystem.Instance.resourceWoodIcon;
                case GameResource.Stone:
                    return Gamesystem.Instance.resourceStoneIcon;
                case GameResource.Arrow:
                    return Gamesystem.Instance.resourceArrowsIcon;
                case GameResource.PistolAmmo:
                    return Gamesystem.Instance.resourceAmmoIcon;
                case GameResource.RifleAmmo:
                    return Gamesystem.Instance.resourceAmmoIcon;
                case GameResource.ShotgunAmmo:
                    return Gamesystem.Instance.resourceShotgunAmmoIcon;
                default:
                    throw new ArgumentOutOfRangeException(nameof(resource), resource, null);
            }
        }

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
                case GameResource.Arrow:
                    return "Arrows";
                case GameResource.PistolAmmo:
                    return "Pistol Ammo";
                case GameResource.RifleAmmo:
                    return "Rifle Ammo";
                case GameResource.ShotgunAmmo:
                    return "Shotgun Ammo";
                default:
                    throw new ArgumentOutOfRangeException(nameof(resource), resource, null);
            }
        }

        public static int GetSlotsTaken(this GameResource resource)
        {
            return Gamestatus.Instance.resourceMetadata[resource].slotTaken;
        }

        public static float GetSoundIntensity(float originalIntensity, float distance2)
        {
            const float soundDecreaseCoefficient = 17f;

            return Math.Max(0, originalIntensity + Mathf.Log(1 / distance2) * soundDecreaseCoefficient);
        }
    }
}
