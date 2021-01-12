using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Item;
using Assets._ProjectGama.Scripts.Scriptable;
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
        [SoundGroup][FoldoutGroup("Sounds")] [Tooltip("TODO")] public string bushMeleeHitEffect;

        /// <summary>
        /// how much noise emited when someone cuts this tree to harvest it
        /// </summary>
        [JsonProperty][Tooltip("How much sound is emited when worker hits this bush.")]
        public int harvestSoundEmited = 90;

        [JsonProperty] public float sizeVariationMax = 0.1f;

        [JsonProperty] public int droppedFood = 5;

        [JsonProperty] public bool isHarvested = false;

        [JsonProperty] public float regrowDelay = 20f;

        [JsonProperty] public float harvestDuration = 5f;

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

            SetHarvested(isHarvested);
        }

        public override void OnDie(Entity killer)
        {
            base.OnDie(killer);

            Destroy(this.gameObject);
        }

        public virtual List<Entity> Harvest()
        {
            if (isHarvested) return null;

            SetHarvested(true);

            StartCoroutine(Regrow());

            List<Entity> res = new List<Entity>();
            var go = Instantiate(Gamesystem.References.foodResource, this.GetPosition(), Quaternion.identity)?.gameObject?.GetEntity() as Resource;
            go.amount = droppedFood;
            res.Add(go);
            
            return res;
        }

        public virtual void SetHarvested(bool b)
        {
            isHarvested = b;

            if (isHarvested)
            {
                GetComponent<SpriteRenderer>().sprite = Gamesystem.Instance.visualSettings.fruitBushSprite[FruitBushType.Harvested];
            }
            else
            {
                GetComponent<SpriteRenderer>().sprite = Gamesystem.Instance.visualSettings.fruitBushSprite[FruitBushType.Default];
            }
        }

        private IEnumerator Regrow()
        {
            yield return new WaitForSeconds(regrowDelay);

            if (this.gameObject != null && this.isAlive && isHarvested)
            {
                SetHarvested(false);
            }
        }

        public override bool CanBeHarvested()
        {
            return !isHarvested && isAlive;
        }

        public override HarvestType GetHarvestType()
        {
            return HarvestType.Pickup;
        }

        public override float GetHarvestDuration()
        {
            return harvestDuration;
        }

        public override List<Entity> OnHarvestedPickup(Worker worker)
        {
            return Harvest();
        }
    }
}
