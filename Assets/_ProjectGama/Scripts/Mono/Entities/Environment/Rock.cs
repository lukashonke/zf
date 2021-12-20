using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common.Attributes;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Item;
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
    public class Rock : NaturalObject // TODO change to harvestable object and remove common properties and methods
    {
        protected SpriteRenderer sr;

        [SoundGroup][FoldoutGroup("Sounds")] [Tooltip("TODO")] public string stoneMeleeHitEffect;

        /// <summary>
        /// how much noise emited when someone cuts this tree to harvest it
        /// </summary>
        [JsonProperty][Tooltip("How much sound is emited when worker hits this tree.")]
        public int harvestSoundEmited = 90;

        [FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("TODO")]
        public int droppedWhenKilled = 1;
        
        [FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("TODO")]
        public int droppedPerHit = 1;
        
        [FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("TODO")]
        public int droppedEveryHpLoss = 60;

        private int resourcesToDrop;
        private int nextResourceDrop;

        [JsonProperty] public GameResource resource;

        [Tooltip("List of sprites that can be given to this entity.")]
        public Sprite[] sprites;

        [JsonProperty] public int spriteIndex = 0;
        [JsonProperty] public float sizeVariationMax = 0.1f;
        

        public override void OnEnable()
        {
            base.OnEnable();

            var random = UnityEngine.Random.Range(-sizeVariationMax, sizeVariationMax);
            this.transform.localScale = new Vector3(1 + random, 1 + random, 1);
        }

        public override void Awake()
        {
            base.Awake();

            if (sprites.Any())
            {
                sr = GetComponent<SpriteRenderer>();
                var random = Random.Range(0, sprites.Length - 1);
                sr.sprite = sprites[random];
                this.spriteIndex = random;
            }
        }

        public override void Start()
        {
            base.Start();

            resourcesToDrop = (int)Math.Floor(maxHp / (float)droppedEveryHpLoss);
            nextResourceDrop = Math.Max(0, hp - droppedEveryHpLoss);
            
            UpdatePathfindingGraph(GetPathfindingBounds(), false);
        }

        public override void OnDie(Entity killer)
        {
            base.OnDie(killer);
            
            DeleteMe();
        }

        public override void DeleteMe()
        {
            base.DeleteMe();
            
            UpdatePathfindingGraph(GetPathfindingBounds(), true);
        }

        public override Bounds GetPathfindingBounds()
        {
            return TilemapUtils.GetTileBounds(GetPosition());
        }
        
        public override void UpdatePathfindingGraph(Bounds bounds, bool destroying)
        {
            //var update = new GraphUpdateObject(GetPathfindingBounds());
            
            Utils.UpdatePathfindingGraph(GetPathfindingBounds(), (node) => node.Walkable = destroying, true);
            
            //TODO need to recalculate

            /*if (!destroying)
            {
                update.modifyWalkability = true;
                update.setWalkability = false;
            }
            else
            {
                update.modifyWalkability = true;
                update.setWalkability = true;
            }

            AstarPath.active.UpdateGraphs(update, Single.MinValue);*/
        }

        public override List<Entity> DropOnKill()
        {
            if (droppedWhenKilled > 0)
            {
                List<Entity> res = new List<Entity>();

                var go = Instantiate(resource.GetResourceGameobject(), this.GetPosition(), Quaternion.identity)?.gameObject?.GetEntity() as Resource;
                go.amount = droppedWhenKilled;
                res.Add(go);

                return res;
            }

            return null;
        }

        public override List<Entity> OnHarvestBeingHit(Worker worker)
        {
            if (hp <= nextResourceDrop)
            {
                List<Entity> res = new List<Entity>();
                nextResourceDrop = Math.Max(0, hp - droppedEveryHpLoss);

                var go = Instantiate(resource.GetResourceGameobject(), this.GetPosition(), Quaternion.identity)?.gameObject?.GetEntity() as Resource;
                go.amount = droppedPerHit;
                res.Add(go);

                return res;
            }

            return null;
        }

        public override HarvestType GetHarvestType()
        {
            return HarvestType.HitToGainResource;
        }

        public override bool CanBeHarvested()
        {
            return true;
        }
        
        private void OnDrawGizmos()
        {
            DrawGizmos();
        }

        private void DrawGizmos()
        {
            Gizmos.color = new Color(.5f, .75f, .75f, 0.25f);
            Gizmos.DrawCube(TilemapUtils.TileCenter(GetTilePosition(Gamesystem.Instance.StructuresTilemap), Gamesystem.Instance.StructuresTilemap), new Vector3(1, 1, 1));
        }
    }
}
