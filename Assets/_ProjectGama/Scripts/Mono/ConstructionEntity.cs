using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Tilemaps;
using Object = UnityEngine.Object;

namespace Assets._ProjectGama.Scripts.Mono
{
    [JsonObject(MemberSerialization.OptIn)]
    public class ConstructionEntity : MonoBehaviour
    {
        public GameObject prefab;
        public bool prefabEntityHasParent;
        
        private Statusbar statusbar;
        public StatusbarData statusHealthbar;

        public Entity entityToReplaceWhenBuilt;
        
        private float healthbarPreviousVisibleThreshold;

        public bool isAborted = false;
        public bool isFinished = false;

        public bool initialized = false;

        public Worker markedToBeConstructedBy;
        [JsonProperty] public long markedToBeConstructedById;

        public float buildingFor = 0;
        public float buildDuration = 3f;

        public int maxDistanceToBuildFromTiles = 1;

        public Collider2D triggerCollider;

        public bool canWalkOnThisEntity;

        private Vector3Int[] tilePositions;
        public ItemCost[] priceItems;

        public OnFinishDelegate onFinishCallback;
        public OnAbortDelegate onAbortCallback;
        
        public delegate void OnFinishDelegate (ConstructionEntity constructionEntity, GameObject entityGo);
        
        public delegate void OnAbortDelegate (ConstructionEntity constructionEntity);

        //TODO refund cost when aborted

        public void Awake()
        {
            triggerCollider = this.gameObject.GetComponentInChildren<Collider2D>();
            
            statusbar = this.gameObject.GetComponent<Statusbar>();
            if (statusbar != null)
            {
                GameobjectHolder.Instance.AddStatusBar(statusbar);
                
                statusHealthbar = statusbar.LoadBar(StatusbarTypes.Health, false);
            }

            initialized = false;

            StartCoroutine(Initialize());

            RegisterObject();
        }

        public void Start()
        {
            if (statusHealthbar != null)
            {
                statusHealthbar.maxValue = (int)(buildDuration * 1000);
                statusHealthbar.value = 1;
                statusHealthbar.show = true;
                
                statusbar.Recalculate(statusHealthbar);
            }

            if (Gamesystem.Instance.MapEditor.automaticContinousConstruction)
            {
                StartCoroutine(AutomaticConstructionCoroutine());
            }
        }

        public void OnAfterCreated()
        {
            Gamestatus.Instance.OnConstructionEntityCreated(this);
        }

        private WaitForSeconds waiter = new WaitForSeconds(0.1f);
        private IEnumerator AutomaticConstructionCoroutine()
        {
            while (!isFinished && !isAborted)
            {
                yield return waiter;

                AddBuildProgress(0.1f * Gamesystem.Instance.buildingSettings.automaticConstructionSpeedMul, 1, out _);
            }
        }

        private IEnumerator Initialize()
        {
            yield return null;

            InitializeInternal();

            initialized = true;
        }

        private void InitializeInternal()
        {
            tilePositions = GetTiles();

            GridInformation gridInformation = Gamesystem.Instance.GridInformation;

            foreach (Vector3Int tilePos in tilePositions)
            {
                gridInformation.SetPositionProperty(tilePos, "ConstructionEntity", (Object)this.gameObject);
            }
        }

        /// <summary>
        /// return list of tilePositions this structure is positioned on
        /// </summary>
        private Vector3Int[] GetTiles()
        {
            var newTiles = TilemapUtils.GetTilePositionsFromBounds(triggerCollider.bounds, Gamesystem.Instance.StructuresTilemap);

            return newTiles;
        }

        public void Update()
        {
            /*foreach (Collider2D child in GetComponentsInChildren<Collider2D>())
            {
                
            }*/
        }

        public List<Vector3> GetPositionsFromWhichThisEntityCanBeBuiltByWorker(BuildDirectionType directionType, int distance)
        {
            return GetTilesFromWhichThisEntityCanBeBuiltByWorker(directionType, distance).Select(v => TilemapUtils.TileCenter(v, Gamesystem.Instance.StructuresTilemap)).ToList();
        }

        public List<Vector3Int> GetTilesFromWhichThisEntityCanBeBuiltByWorker(BuildDirectionType directionType, int distance=1)
        {
            if (tilePositions.Count() > 1)
            {
                List<Vector3Int> result = new List<Vector3Int>();

                foreach (Vector3Int position in tilePositions)
                {
                    result.AddRange(TilemapUtils.GetSurroundingWalkableTiles(position, directionType, distance));
                }

                var retValue = result.Distinct().ToList();

                if (!retValue.Any())
                {
                    if (distance < maxDistanceToBuildFromTiles)
                    {
                        distance++;
                        return GetTilesFromWhichThisEntityCanBeBuiltByWorker(directionType, distance);
                    }
                }

                return retValue;
            }
            else
            {
                var tiles = TilemapUtils.GetSurroundingWalkableTiles(tilePositions[0], directionType, distance);

                if (!tiles.Any() && distance < maxDistanceToBuildFromTiles)
                {
                    distance++;
                    return GetTilesFromWhichThisEntityCanBeBuiltByWorker(directionType, distance);
                }
                else
                {
                    return tiles;
                }

            }
        }

        public void AddBuildProgress(float duration, float distancePenalty, out bool buildFinished)
        {
            buildingFor += duration / distancePenalty;

            if (statusHealthbar != null)
            {
                statusHealthbar.value = Math.Max((int) (buildingFor * 1000), 1);
                statusbar.DoRecalculate(statusHealthbar);
            }

            if (buildingFor > buildDuration)
            {
                Finish();
                buildFinished = true;
            }
            else
            {
                buildFinished = false;
            }

            //TODO handle when path not exists
        }

        public void Finish()
        {
            if (tilePositions != null)
            {
                foreach (Vector3Int tilePos in tilePositions)
                {
                    Gamesystem.Instance.GridInformation.ErasePositionProperty(tilePos, "ConstructionEntity");
                }

                tilePositions = null;
            }

            GameObject go;
            if (prefabEntityHasParent)
            {
                go = Gamesystem.CreateObject(prefab, this.transform.parent.position, this.transform.parent.rotation, true);
            }
            else
            {
                go = Gamesystem.CreateObject(prefab, this.transform.position, this.transform.rotation, true);
            }

            var entity = go.GetEntity();

            if (entity != null)
            {
                entity.builtByPlayer = true;
                entity.PlayOnBuiltByWorkerSound();
                
                if (entityToReplaceWhenBuilt != null)
                {
                    entityToReplaceWhenBuilt.ReplaceBy(entity);
                }
            }

            isFinished = true;
            markedToBeConstructedBy = null;

            if (statusbar != null)
            {
                GameobjectHolder.Instance.RemoveStatusBar(statusbar);
                
                statusbar.DeleteMe();
            }
            
            onFinishCallback?.Invoke(this, go);
            
            Gamestatus.Instance.OnConstructionEntityDestroyed(this);

            if (prefabEntityHasParent)
            {
                Destroy(this.transform.parent.gameObject);
            }
            else
            {
                Destroy(this.gameObject);
            }
        }

        public void Abort(bool refund=true)
        {
            if (tilePositions != null)
            {
                foreach (Vector3Int tilePos in tilePositions)
                {
                    Gamesystem.Instance.GridInformation.ErasePositionProperty(tilePos, "ConstructionEntity");
                }

                tilePositions = null;
            }

            isAborted = true;
            markedToBeConstructedBy = null;

            if (statusbar != null)
            {
                GameobjectHolder.Instance.RemoveStatusBar(statusbar);

                statusbar.DeleteMe();
            }

            UnregisterObject();
            
            Gamestatus.Instance.OnConstructionEntityDestroyed(this);

            if (refund)
            {
                foreach (ItemCost cost in priceItems)
                {
                    Gamesystem.Instance.Status.AddResource(cost.ammount, cost.resource, true, true);
                }
            }
            
            onAbortCallback?.Invoke(this);

            Destroy(this.gameObject);
        }

        public void Refund()
        {

        }

        public void OnDisable()
        {
            UnregisterObject();

            if (tilePositions != null)
            {
                foreach (Vector3Int tilePos in tilePositions)
                {
                    Gamesystem.Instance.GridInformation.ErasePositionProperty(tilePos, "ConstructionEntity");
                }
            }

            isAborted = true;
            markedToBeConstructedBy = null;
        }

        public Vector3 GetBoundsPosition(Vector2 from)
        {
            if (triggerCollider == null) return transform.position;

            return triggerCollider.ClosestPoint(from);
        }

        public void SaveReferences()
        {
            if (markedToBeConstructedBy != null)
            {
                markedToBeConstructedById = markedToBeConstructedBy.GetEntityId();
            }
        }

        public void RestoreReferences()
        {
            if (markedToBeConstructedById > 0)
            {
                markedToBeConstructedBy = (Worker) Gamesystem.Instance.GetEntityById(markedToBeConstructedById);
            }
        }

        public void RegisterObject()
        {
            GameobjectHolder.Instance.constructionEntities.Add(this);
        }

        public void UnregisterObject()
        {
            GameobjectHolder.Instance.constructionEntities.Remove(this);
        }

        public Vector3Int GetTilePosition(Tilemap tilemap)
        {
            return tilemap.WorldToCell(this.transform.position);
        }

        public bool CanWalkOnThisEntity()
        {
            return canWalkOnThisEntity;
        }
    }
}
