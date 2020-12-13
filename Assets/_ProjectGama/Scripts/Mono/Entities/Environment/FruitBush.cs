using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Extensions;
using DarkTonic.MasterAudio;
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Environment
{
    [JsonObject(MemberSerialization.OptIn)]
    public class FruitBush : NaturalObject
    {
        [SoundGroup][FoldoutGroup("Sounds")] [PropertyTooltip("TODO")] public string bushMeleeHitEffect;

        /// <summary>
        /// how much noise emited when someone cuts this tree to harvest it
        /// </summary>
        [JsonProperty][Tooltip("How much sound is emited when worker hits this bush.")]
        public int harvestSoundEmited = 90;

        [JsonProperty] public float sizeVariationMax = 0.1f;

        [JsonProperty] public int droppedFood = 5;

        public override void OnEnable()
        {
            base.OnEnable();

            var random = UnityEngine.Random.Range(-sizeVariationMax, sizeVariationMax);
            this.transform.localScale = new Vector3(1 + random, 1 + random, 1);
        }

        public override void Awake()
        {
            base.Awake();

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
            for (int i = 0; i < droppedFood; i++)
            {
                res.Add(Instantiate(Gamesystem.Instance.foodResource, this.GetPosition(), Quaternion.identity)
                    ?.gameObject?.GetEntity());
            }

            return res;
        }
    }
}
