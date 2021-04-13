using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Interfaces;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Item;
using Assets._ProjectGama.Scripts.Mono.Scenarios;
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Structures
{
    [JsonObject(MemberSerialization.OptIn)]
    public class CorpseStorageBox : StorageBox, IStoreZombies
    {
        public int zombieTakeCapacity = 100;

        [JsonProperty]
        [FoldoutGroup("Storage")]
        public Dictionary<(PrefabIds, ZombieCorpseDamage), int> storedZombies = new Dictionary<(PrefabIds, ZombieCorpseDamage), int>();

        public CorpseStorageBox()
        {
            width = 1;
        }

        public Dictionary<(PrefabIds, ZombieCorpseDamage), int> GetStoredZombies() => storedZombies;

        public override void Awake()
        {
            base.Awake();

            storedZombies.Clear();
        }

        public override BoxType GetStorageBoxType()
        {
            return BoxType.Corpse;
        }

        public bool HasAnyZombie()
        {
            return storedZombies.Any(s => s.Value > 0);
        }

        public int GetAmount(PrefabIds zombieClass)
        {
            int amount = 0;

            foreach (ZombieCorpseDamage zombieCorpseDamage in Enum.GetValues(typeof(ZombieCorpseDamage)))
            {
                if (storedZombies.ContainsKey((zombieClass, ZombieCorpseDamage.Undamaged)))
                {
                    amount += storedZombies[(zombieClass, zombieCorpseDamage)];
                }
            }

            return amount;
        }

        public override void DropAndStoreEntity(IEnumerable<Entity> dropped)
        {
            foreach (var zombie in dropped.OfType<Zombie>())
            {
                if (!storedZombies.ContainsKey((zombie.prefabId, ZombieCorpseDamage.Undamaged)))
                {
                    storedZombies.Add((zombie.prefabId, ZombieCorpseDamage.Undamaged), 0);
                }
                
                storedZombies[(zombie.prefabId, ZombieCorpseDamage.Undamaged)]++;

                Gamesystem.Instance.Status.AddZombieCorpse(zombie.prefabId, ZombieCorpseDamage.Undamaged, 1);

                zombie.DeleteMe();
            }

            foreach (var zombie in dropped.OfType<CorpseResource>())
            {
                if (!storedZombies.ContainsKey((zombie.zombieId, ZombieCorpseDamage.Undamaged)))
                {
                    storedZombies.Add((zombie.zombieId, ZombieCorpseDamage.Undamaged), 0);
                }
                
                storedZombies[(zombie.zombieId, ZombieCorpseDamage.Undamaged)]++;

                Gamesystem.Instance.Status.AddZombieCorpse(zombie.zombieId, ZombieCorpseDamage.Undamaged, 1);

                zombie.DeleteMe();
            }

            RecalcTakenCapacity();
            UpdatePermanentTextInfo();
        }

        public override int RemoveZombieCorpseFromStorage(PrefabIds zombieId, ZombieCorpseDamage corpse, int count)
        {
            if (!storedZombies.ContainsKey((zombieId, corpse))) return 0;

            var countStored = storedZombies[(zombieId, corpse)];

            if (countStored >= count)
            {
                storedZombies[(zombieId, corpse)] -= count;

                RecalcTakenCapacity();
                UpdatePermanentTextInfo();
                return count;
            }
            else
            {
                var toRemove = countStored;
                storedZombies[(zombieId, corpse)] = 0;

                RecalcTakenCapacity();
                UpdatePermanentTextInfo();
                return toRemove;
            }
        }

        public Vector3? GetCollectPosition()
        {
            return null;
        }

        public void SetMarkedToBeEmptiedBy(long? entityId)
        {
            //TODO
        }

        public bool CountsToGlobalStorage()
        {
            return true;
        }

        public override List<Resource> Retrieve(GameResource resource, int ammount, bool removeFromGlobalStorage)
        {
            return new List<Resource>();
        }

        public override int GetTakenCapacity()
        {
            return storedZombies.Select(s => s.Value * zombieTakeCapacity).Sum();
        }

        public override bool ResourcesStoredCountToGlobalResources()
        {
            return false;
        }
    }
}
