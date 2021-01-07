using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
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
        public int droppedWhenKilled = 1;
        public int droppedPerHit = 1;
        public int droppedEveryHpLoss = 60;

        protected int resourcesToDrop;
        protected int nextResourceDrop;

        [JsonProperty] public GameResource resource;

        public override void Awake()
        {
            base.Awake();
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
                for (int i = 0; i < droppedWhenKilled; i++)
                {
                    res.Add(Instantiate(resource.GetResourceGameobject(), this.GetPosition(), Quaternion.identity)
                        ?.gameObject?.GetEntity());
                }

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

                for (int i = 0; i < droppedPerHit; i++)
                {
                    res.Add(Instantiate(resource.GetResourceGameobject(), this.GetPosition(), Quaternion.identity)
                        ?.gameObject?.GetEntity());
                }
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
