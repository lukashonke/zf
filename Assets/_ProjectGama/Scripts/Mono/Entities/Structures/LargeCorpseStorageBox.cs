using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Item;
using Assets._ProjectGama.Scripts.Mono.Scenarios;
using Newtonsoft.Json;
using Sirenix.OdinInspector;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Structures
{
    /// <summary>
    /// represents a box for storing corpses
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public class LargeCorpseStorageBox : StorageBox
    {
        [JsonProperty][FoldoutGroup("Storage")]
        public Dictionary<(ZombieClass, ZombieCorpseDamage), int> storedZombies = new Dictionary<(ZombieClass, ZombieCorpseDamage), int>();

        [FoldoutGroup("Storage")]
        public Dictionary<(ZombieClass, ZombieCorpseDamage), List<Zombie>> storedZombieGos = new Dictionary<(ZombieClass, ZombieCorpseDamage), List<Zombie>>();
        //TODO save / restore

        public LargeCorpseStorageBox()
        {
            width = 2;

            foreach (ZombieClass zombieType in Enum.GetValues(typeof(ZombieClass)))
            {
                foreach (ZombieCorpseDamage zombieCorpseDamage in Enum.GetValues(typeof(ZombieCorpseDamage)))
                {
                    storedZombies.Add((zombieType, zombieCorpseDamage), 0);
                    storedZombieGos.Add((zombieType, zombieCorpseDamage), new List<Zombie>());
                }
            }
        }

        public override BoxType GetStorageBoxType()
        {
            return BoxType.Corpse;
        }

        public override void DropAndStoreEntity(List<Entity> dropped)
        {
            //TODO add zombie corpse management

            foreach (var zombie in dropped.OfType<Zombie>())
            {
                storedZombies[(zombie.zombieClass, ZombieCorpseDamage.Undamaged)]++;

                storedZombieGos[(zombie.zombieClass, ZombieCorpseDamage.Undamaged)].Add(zombie);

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

                var list = storedZombieGos[(zombieClass, corpse)];

                foreach (var zombie in list.Take(count))
                {
                    list.Remove(zombie);
                    zombie.DeleteZombieAsSold();
                }

                RecalcTakenCapacity();
                UpdatePermanentTextInfo();
                return count;
            }
            else
            {
                var toRemove = countStored;
                storedZombies[(zombieClass, corpse)] = 0;

                var list = storedZombieGos[(zombieClass, corpse)];

                foreach (var zombie in list.Take(toRemove).ToList())
                {
                    list.Remove(zombie);
                    zombie.DeleteZombieAsSold();
                }

                RecalcTakenCapacity();
                UpdatePermanentTextInfo();
                return toRemove;
            }
        }

        public override List<Resource> Retrieve(GameResource resource, int ammount, bool removeFromGlobalStorage)
        {
            return new List<Resource>();
        }

        public override int GetTakenCapacity()
        {
            return storedZombies.Select(s => s.Value * 100).Sum();
        }

        public override bool ResourcesStoredCountToGlobalResources()
        {
            return false;
        }
    }
}
