using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;
using DarkTonic.MasterAudio;
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Environment
{
    [JsonObject(MemberSerialization.OptIn)]
    public class Rock : NaturalObject
    {
        protected SpriteRenderer sr;

        [SoundGroup][FoldoutGroup("Sounds")] [PropertyTooltip("TODO")] public string stoneMeleeHitEffect;

        /// <summary>
        /// how much noise emited when someone cuts this tree to harvest it
        /// </summary>
        [JsonProperty][Tooltip("How much sound is emited when worker hits this tree.")]
        public int harvestSoundEmited = 90;

        [JsonProperty] public int droppedResource = 5;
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

            triggerCollider = GetComponents<Collider2D>().SingleOrDefault(t => !t.isTrigger);
        }

        public override void OnDie(Entity killer)
        {
            base.OnDie(killer);

            Destroy(this.gameObject);
        }

        public override List<Entity> DropOnKill()
        {
            List<Entity> res = new List<Entity>();
            const int droppedStone = 5;
            for (int i = 0; i < droppedStone; i++)
            {
                res.Add(Instantiate(resource.GetResourceGameobject(), this.GetPosition(), Quaternion.identity)
                    ?.gameObject?.GetEntity());
            }

            return res;
        }

        public override List<Entity> OnHarvestBeingHit(Worker worker)
        {
            List<Entity> res = new List<Entity>();
            const int droppedStone = 1;
            for (int i = 0; i < droppedStone; i++)
            {
                res.Add(Instantiate(resource.GetResourceGameobject(), this.GetPosition(), Quaternion.identity)
                    ?.gameObject?.GetEntity());
            }

            return res;
        }

        public override HarvestType GetHarvestType()
        {
            return HarvestType.HitToGainResource;
        }

        public override bool CanBeHarvested()
        {
            return true;
        }
    }
}
