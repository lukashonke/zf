using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Scenarios;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Entities.EnemyStructures
{
    public class TreasureChest : Structure
    {
        public Dictionary<GameResource, int> resourcesReceivedWhenKilled = new Dictionary<GameResource, int>();

        // Odin migration twin: holds a native copy of the Odin field above until Odin is removed.
        [HideInInspector] public Assets._ProjectGama.Scripts.Util.SerializableDictionary<GameResource, int> resourcesReceivedWhenKilledNative = new Assets._ProjectGama.Scripts.Util.SerializableDictionary<GameResource, int>();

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