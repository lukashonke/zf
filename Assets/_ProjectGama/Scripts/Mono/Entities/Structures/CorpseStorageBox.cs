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
        public Dictionary<(ZombieClass, ZombieCorpseDamage), int> storedZombies = new Dictionary<(ZombieClass, ZombieCorpseDamage), int>();

        public CorpseStorageBox()
        {
            width = 1;
        }

        public Dictionary<(ZombieClass, ZombieCorpseDamage), int> GetStoredZombies() => storedZombies;

        public override void Awake()
        {
            base.Awake();

            storedZombies.Clear();

            foreach (ZombieClass zombieType in Enum.GetValues(typeof(ZombieClass)))
            {
                foreach (ZombieCorpseDamage zombieCorpseDamage in Enum.GetValues(typeof(ZombieCorpseDamage)))
                {
                    storedZombies.Add((zombieType, zombieCorpseDamage), 0);
                }
            }
        }

        public override BoxType GetStorageBoxType()
        {
            return BoxType.Corpse;
        }

        public bool HasAnyZombie()
        {
            return storedZombies.Any(s => s.Value > 0);
        }

        public int GetAmount(ZombieClass zombieClass)
        {
            int amount = 0;

            foreach (ZombieCorpseDamage zombieCorpseDamage in Enum.GetValues(typeof(ZombieCorpseDamage)))
            {
                amount += storedZombies[(zombieClass, zombieCorpseDamage)];
            }

            return amount;
        }

        public override void DropAndStoreEntity(IEnumerable<Entity> dropped)
        {
            //TODO add zombie corpse management

            foreach (var zombie in dropped.OfType<Zombie>())
            {
                storedZombies[(zombie.zombieClass, ZombieCorpseDamage.Undamaged)]++;

                Gamesystem.Instance.Status.AddZombieCorpse(zombie.zombieClass, ZombieCorpseDamage.Undamaged, 1);

                zombie.DeleteMe();
            }

            foreach (var zombie in dropped.OfType<CorpseResource>())
            {
                storedZombies[(zombie.zombieClass, ZombieCorpseDamage.Undamaged)]++;

                Gamesystem.Instance.Status.AddZombieCorpse(zombie.zombieClass, ZombieCorpseDamage.Undamaged, 1);

                zombie.DeleteMe();
            }

            RecalcTakenCapacity();
            UpdatePermanentTextInfo();
        }

        public override int RemoveZombieCorpseFromStorage(ZombieClass zombieClass, ZombieCorpseDamage corpse, int count)
        {
            if (!storedZombies.ContainsKey((zombieClass, corpse))) return 0;

            var countStored = storedZombies[(zombieClass, corpse)];

            if (countStored >= count)
            {
                storedZombies[(zombieClass, corpse)] -= count;

                RecalcTakenCapacity();
                UpdatePermanentTextInfo();
                return count;
            }
            else
            {
                var toRemove = countStored;
                storedZombies[(zombieClass, corpse)] = 0;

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
