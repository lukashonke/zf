using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using DarkTonic.MasterAudio;
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Environment
{
    [JsonObject(MemberSerialization.OptIn)]
    public class Tree : NaturalObject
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

        [JsonProperty] public int droppedWood = 5;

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

            triggerCollider = GetComponents<CircleCollider2D>().OrderBy(c => c.radius).First(t => t.isTrigger);
        }

        public override void OnDie(Entity killer)
        {
            base.OnDie(killer);

            Destroy(this.gameObject);
        }

        public override List<Entity> DropOnKill()
        {
            List<Entity> res = new List<Entity>();
            for (int i = 0; i < droppedWood; i++)
            {
                res.Add(Instantiate(Gamesystem.Instance.woodResource, this.GetPosition(), Quaternion.identity)
                    ?.gameObject?.GetEntity());
            }

            return res;
        }

        public override HarvestType GetHarvestType()
        {
            return HarvestType.Destroy;
        }

        public override bool CanBeHarvested()
        {
            return true;
        }
    }
}
