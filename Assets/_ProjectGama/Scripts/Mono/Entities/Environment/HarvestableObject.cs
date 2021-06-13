using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common.Attributes;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Item;
using Assets._ProjectGama.Scripts.Util;
using DarkTonic.MasterAudio;
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = System.Random;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Environment
{
    [JsonObject(MemberSerialization.OptIn)]
    public abstract class HarvestableObject : NaturalObject // TODO procistit a ostatni at od tohoto odvodi
    {
        public SpriteRenderer renderer;
        
        private Color originalColor;
        private Color transparentColor;
        
        [FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("TODO")]
        public int droppedWhenKilled = 1;
        
        [FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("TODO")]
        public int droppedPerHit = 1;
        
        [FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("TODO")]
        public int droppedEveryHpLoss = 60;

        protected int resourcesToDrop;
        protected int nextResourceDrop;

        [JsonProperty] public GameResource resource;

        public override void Awake()
        {
            base.Awake();

            renderer = GetComponent<SpriteRenderer>();

            originalColor = renderer.color;
            transparentColor = new Color(originalColor.r, originalColor.g, originalColor.b, .5f);
        }

        public override void Start()
        {
            base.Start();

            resourcesToDrop = (int)Math.Floor(maxHp / (float)droppedEveryHpLoss);
            nextResourceDrop = Math.Max(0, hp - droppedEveryHpLoss);
        }

        public override void OnDie(Entity killer)
        {
            base.OnDie(killer);

            Destroy(this.gameObject);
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

        private float transparentUntil;
        private bool transparentUntilRunning = false;

        private static WaitForSeconds waiter = new WaitForSeconds(.5f);

        private IEnumerator BeingHitMakeTransparent()
        {
            transparentUntilRunning = true;
            while (transparentUntil > Time.time)
            {
                renderer.color = transparentColor;

                yield return waiter;
            }

            renderer.color = originalColor;
            transparentUntilRunning = false;
        }

        public override List<Entity> OnHarvestBeingHit(Worker worker)
        {
            transparentUntil = Time.time + Constants.hitResourceBecomeTransparentMinDuration;
            if (!transparentUntilRunning)
            {
                StartCoroutine(BeingHitMakeTransparent());
            }
            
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

        public override bool CanBeHarvested()
        {
            return true;
        }
    }
}
