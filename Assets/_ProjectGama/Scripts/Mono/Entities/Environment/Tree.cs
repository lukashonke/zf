using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;
using DarkTonic.MasterAudio;
using Newtonsoft.Json;
using Pathfinding;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Environment
{
    [JsonObject(MemberSerialization.OptIn)]
    public class Tree : HarvestableObject
    {
        protected SpriteRenderer sr;

        [SoundGroup][FoldoutGroup("Sounds")] [Tooltip("TODO")] public string treeMeleeHitEffect;

        /// <summary>
        /// how much noise emited when someone cuts this tree to harvest it
        /// </summary>
        [JsonProperty][Tooltip("How much sound is emited when worker hits this tree.")]
        public int harvestSoundEmited = 90;

        [Tooltip("List of sprites that can be given to this entity.")]
        public Sprite[] sprites;

        [JsonProperty] public int spriteIndex = 0;
        [JsonProperty] public float sizeVariationMax = 0.1f;

        public long? assignedWorkerId;

        public bool isHarvestable = true;

        public override void OnEnable()
        {
            base.OnEnable();

            if (sizeVariationMax > 0)
            {
                var random = UnityEngine.Random.Range(-sizeVariationMax, sizeVariationMax);
                this.transform.localScale = new Vector3(1 + random, 1 + random, 1);
            }
        }

        public override void Awake()
        {
            base.Awake();

            // update collider to scale to the whole tile
            var boxCollider = this.physicsCollider as BoxCollider2D;
            if (boxCollider != null)
            {
                boxCollider.size = new Vector2(1, 1);

                var pos = GetPosition();
                var tileCenter = TilemapUtils.TileCenter(GetTilePosition(Gamesystem.Tilemap), Gamesystem.Tilemap);

                boxCollider.offset = tileCenter - pos;
            }

            if (sprites.Any())
            {
                sr = GetComponent<SpriteRenderer>();
                var random = Random.Range(0, sprites.Length - 1);
                sr.sprite = sprites[random];
                this.spriteIndex = random;
            }

            //triggerCollider = GetComponents<Collider2D>().First(t => t.isTrigger);
        }

        public override void Start()
        {
            base.Start();

            UpdatePathfindingGraph(GetPathfindingBounds(), false);
        }

        public override Bounds GetPathfindingBounds()
        {
            return TilemapUtils.GetTileBounds(GetPosition());
        }

        public override void DeleteMe()
        {
            base.DeleteMe();
            
            UpdatePathfindingGraph(GetPathfindingBounds(), true);
        }

        public override void UpdatePathfindingGraph(Bounds bounds, bool destroying)
        {
            Utils.UpdatePathfindingGraph(GetPathfindingBounds(), (node) => node.Tag = (uint) (destroying ? 0 : 6));
            
            /*var update = new GraphUpdateObject(GetPathfindingBounds());

            if (!destroying)
            {
                update.modifyTag = true;
                update.setTag = 6;
            }
            else
            {
                update.modifyTag = true;
                update.setTag = 0;
            }

            AstarPath.active.UpdateGraphs(update, Single.MinValue);*/
        }
        
        //TODO finish somehow
        
        /*private NNConstraint cachedNNConstraint = NNConstraint.Default;

        public bool IsAccessableForWorker(Character character)
        {
            cachedNNConstraint.tags = character.seeker.traversableTags & ~(Utils.wallLayerTag);

            var point = AstarPath.active.GetNearest(GetPosition(), cachedNNConstraint);
            var nodePos = (Vector3) point.node.position;

            if (this.rb != null)
            {
                this.rb.position = nodePos;
            }
            else
            {
                this.transform.position = nodePos;
            }
        }*/

        public override HarvestType GetHarvestType()
        {
            return HarvestType.HitToGainResource;
        }

        public override bool CanBeHarvested()
        {
            return isHarvestable;
        }

        public override void DoAnyBackgroundCheck()
        {
            var cellPos = Gamesystem.Instance.StructuresTilemap.WorldToCell(this.GetPosition());

            if (!Utils.CanStepOn(cellPos, true))
            {
                DeleteMe();
            }
        }
        
        private void OnDrawGizmos()
        {
            DrawGizmos();
        }

        private void DrawGizmos()
        {
            Gizmos.color = new Color(.5f, .75f, .5f, 0.25f);
            Gizmos.DrawCube(TilemapUtils.TileCenter(GetTilePosition(Gamesystem.Instance.StructuresTilemap), Gamesystem.Instance.StructuresTilemap), new Vector3(1, 1, 1));
        }

        public override bool EditorCheckCanExistHere(params GameObject[] ignore)
        {
            var thisTilePos = GetTilePosition(Gamesystem.Instance.StructuresTilemap);
            
            foreach (Collider2D around in Utils.GetObjectsAtPosition(GetPosition(), 3f))
            {
                var entity = around.gameObject.GetEntity();

                if (entity == this || ignore.Contains(around.gameObject)) continue;
                
                if (entity != null && entity is Tree tree)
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
