using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Item;
using Assets._ProjectGama.Scripts.Mono.Scenarios;
using Newtonsoft.Json;
using UnityEngine.TestTools;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Structures
{
    [JsonObject(MemberSerialization.OptIn)]
    public class MonsterExtractor : WorkshopBench
    {
        public Dictionary<(ZombieClass, ZombieCorpseDamage), int> storedZombies = new Dictionary<(ZombieClass, ZombieCorpseDamage), int>();

        public MonsterExtractor()
        {
            craftedResource = GameResource.DemonEssence;

            width = 2;

            foreach (ZombieClass zombieType in Enum.GetValues(typeof(ZombieClass)))
            {
                foreach (ZombieCorpseDamage zombieCorpseDamage in Enum.GetValues(typeof(ZombieCorpseDamage)))
                {
                    storedZombies.Add((zombieType, zombieCorpseDamage), 0);
                }
            }
        }

        public override void ReceiveCarryingEntity(Entity e)
        {
            if (e is CorpseResource res)
            {
                AddResource(res.GetResourceType(), 1);
                AddZombieCorpse(res.zombieClass, res.corpseDamage, 1);
                e.DeleteMe();
            }
        }

        public bool HasAnyZombie()
        {
            return storedZombies.Any(s => s.Value > 0);
        }

        public void AddZombieCorpse(ZombieClass zombieClass, ZombieCorpseDamage corpseDamage, int count)
        {
            storedZombies[(zombieClass, corpseDamage)] += count;
        }

        public bool GetAnyZombieCorpse(out (ZombieClass zombieClass, ZombieCorpseDamage damage) corpse, bool removeFromStorage)
        {
            foreach (var kp in storedZombies)
            {
                if (kp.Value > 0)
                {
                    corpse = (kp.Key.Item1, kp.Key.Item2);
                    if (removeFromStorage)
                    {
                        RemoveZombieCorpseFromStorage(corpse.zombieClass, corpse.damage, 1);
                    }

                    return true;
                }
            }
            corpse = default;
            return false;
        }

        public int RemoveZombieCorpseFromStorage(ZombieClass zombieClass, ZombieCorpseDamage corpse, int count)
        {
            if (!storedZombies.ContainsKey((zombieClass, corpse))) return 0;

            var countStored = storedZombies[(zombieClass, corpse)];

            if (countStored >= count)
            {
                storedZombies[(zombieClass, corpse)] -= count;

                UpdatePermanentTextInfo();
                return count;
            }
            else
            {
                var toRemove = countStored;
                storedZombies[(zombieClass, corpse)] = 0;

                UpdatePermanentTextInfo();
                return toRemove;
            }
        }

        public override void SaveReferences()
        {
            base.SaveReferences();

            if (assignedWorker != null)
            {
                assignedWorkerId = assignedWorker.GetEntityId();
            }
        }

        public override void RestoreReferences()
        {
            base.RestoreReferences();

            if (assignedWorkerId > 0)
            {
                assignedWorker = (Worker)Gamesystem.Instance.GetEntityById(assignedWorkerId);
            }
        }

        public bool IsFunctional()
        {
            return isAlive;
        }
    }
}
