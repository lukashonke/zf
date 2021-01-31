using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Interfaces
{
    public interface IStoreZombies
    {
        Dictionary<(ZombieClass, ZombieCorpseDamage), int> GetStoredZombies();

        int RemoveZombieCorpseFromStorage(ZombieClass zombieClass, ZombieCorpseDamage corpse, int count);

        Vector3? GetCollectPosition();

        void SetMarkedToBeEmptiedBy(long? entityId);

        bool CountsToGlobalStorage();
    }
}
