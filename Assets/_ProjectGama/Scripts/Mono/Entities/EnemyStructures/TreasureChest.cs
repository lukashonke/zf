using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Scenarios;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;
using UnityEngine.Serialization;

namespace Assets._ProjectGama.Scripts.Mono.Entities.EnemyStructures
{
    public class TreasureChest : Structure
    {
        [FormerlySerializedAs("resourcesReceivedWhenKilledNative")] public SerializableDictionary<GameResource, int> resourcesReceivedWhenKilled = new SerializableDictionary<GameResource, int>();

        public Sprite spriteChangeToOnDie;

        public TreasureChest()
        {
            width = 1;
        }

        public override void OnDie(Entity killer)
        {
            base.OnDie(killer);

            if (resourcesReceivedWhenKilled != null)
            {
                foreach (var kp in resourcesReceivedWhenKilled)
                {
                    Gamestatus.Instance.AddResource(kp.Value, kp.Key, true, true);
                }
            }

            if (spriteChangeToOnDie != null)
            {
                spriteRenderer.sprite = spriteChangeToOnDie;
            }
        }

        public override bool DeleteOnDie()
        {
            return false;
        }
    }
}