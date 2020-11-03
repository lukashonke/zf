using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Traps
{
    /// <summary>
    /// Special trap which does one thing - attracts nearby zombies to attack it.
    /// TODO create variants that attract certain types of zombies
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public class ZombieBait : Character
    {
        [JsonProperty][FoldoutGroup("Trap")][Tooltip("TODO")]
        public float baitSendInterval = 5f;
        [JsonProperty][FoldoutGroup("Trap")][Tooltip("TODO")]
        public float baitSendIntervalRandom = 1f;
        [JsonProperty][FoldoutGroup("Trap")][Tooltip("TODO")]
        public int aggroGenerated = 10;
        [JsonProperty][FoldoutGroup("Trap")][Tooltip("TODO")]
        public float range = 15;

        [JsonProperty][FoldoutGroup("Trap")][Tooltip("TODO")]
        public bool generateHate = true;

        public override void Start()
        {
            base.Start();

            StartCoroutine(SignalAggression());
        }

        private IEnumerator SignalAggression()
        {
            yield return new WaitForSeconds(1f);

            while (isAlive)
            {
                var node = Utils.GetNodeAtPos(GetPosition());
                //var baitPos = GetPosition();

                var aggroIfPathExists = aggroGenerated;
                var aggroIfPathNotExists = (int) (aggroGenerated * 0.9f);

                /*var zombiesWithDistance = Gamesystem.Instance.GameobjectSelector.zombies.Select(z => new
                {
                    Zombie = z,
                    Dist = Utils.Dist(z.GetPosition(), baitPos)
                });*/

                //int order = 0;

                foreach (Zombie zombie in Gamesystem.Instance.GameobjectHolder.zombies)
                {
                    if (zombie.isAlive && Utils.Dist2(zombie.GetPosition(), GetPosition()) < range*range)
                    {
                        if (Utils.PathExists(zombie.GetPosition(), node))
                        {
                            zombie.AddAggression(this, aggroIfPathExists, aggroIfPathExists, aggroIfPathExists);
                        }
                        else
                        {
                            zombie.AddAggression(this, aggroIfPathNotExists, aggroIfPathNotExists, aggroIfPathNotExists);
                        }
                    }
                }

                yield return new WaitForSeconds(baitSendInterval + Random.Range(-baitSendIntervalRandom, baitSendIntervalRandom));
            }
        }

        public override void Update()
        {
            base.Update();
        }

        public override IEnumerable<ContextAction> GetContextActions()
        {
            return base.GetContextActions().Union(
                new List<ContextAction>()
                {
                    new ContextAction
                    {
                        Label = this.generateHate ? "Disable" : "Enable",
                        Action = (e) =>
                        {
                            this.generateHate = !this.generateHate;
                        },
                        Icon = Gamesystem.Instance.enableDisableIcon
                    },
                });
        }

        public override void RegisterObject(GameObject prefab)
        {
            GameobjectHolder.Instance.AddGenericObject(this);
        }

        public override void UnregisterObject()
        {
            GameobjectHolder.Instance.RemoveGenericObject(this);
        }

        public override string GetInfoPanelTitle()
        {
            return $"Zombie Bait";
        }

        public override string GetInfoPanelBriefDescription()
        {
            return "Special object which attracts zombies to attack it.";
        }
    }
}
