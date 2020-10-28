using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Data.Ai.Activities;
using Assets.Scenes.Scripts.Mono;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Structures;
using Assets.Scenes.Scripts.Util;
using Pathfinding;
using UnityEngine;

namespace Assets.Scenes.Scripts.Data.Ai.Orchestrator
{
    /// <summary>
    /// methods for worker of role Carrier
    /// </summary>
    public class CarrierOrchestrator
    {
        public void CarryResourcesToStorage(Worker worker)
        {
            worker.SetMainActivity(new CarryResourceToStorageActivity());
        }

        public IEnumerator FindResourcesToCarry(Worker worker)
        {
            var storageBoxesToMove = new List<StorageBox>();

            if (Gamesystem.Instance.GameobjectHolder.structures.TryGetValue(typeof(LargeWoodStorageBox), out var woodBoxes))
            {
                storageBoxesToMove.AddRange(woodBoxes.Cast<StorageBox>());
            }

            storageBoxesToMove = storageBoxesToMove.Where(b => b.GetTakenCapacity() > 0).ToList();

            //storageBoxesToMove.OrderBy(b => Utils.Dist(worker.GetPosition(), b.GetPosition())).ToList();

            yield return Utils.ClosestPath(worker, worker.GetPosition(), storageBoxesToMove.Select(dz => dz.GetPosition()).ToArray(), (index) =>
            {
                if (index > -1)
                {
                    var foundStorageBox = storageBoxesToMove[index];

                    if (foundStorageBox != null && foundStorageBox.GetTakenCapacity() > 0)
                    {
                        worker.SetMainActivity(new RetrieveResourceFromStorageActivity(worker, foundStorageBox));
                    }
                }
            });
        }

        public IEnumerator FindDeadZombiesToCarry(Worker worker, float maxDistance)
        {
            var fromPosition = worker.GetPosition();

            var maxDistSqr = maxDistance * maxDistance;

            var deadZombies = Gamesystem.Instance.GameobjectHolder.zombies
                .Where(z => !z.isAlive && z.IsFogOfWarVisible() && z.carriedBy == null && z.markedCarriedById == null && !z.isInZombieStorage);

            var deadZombiesFiltered = deadZombies.Select(dz => new {zomb = dz, dist = Utils.Dist2(fromPosition, dz.GetPosition())}).Where(dz => dz.dist < maxDistSqr).OrderBy(dz => dz.dist).ToArray();

            if (!deadZombiesFiltered.Any())
            {
                worker.orchestratorData.nextZombieFindTime = Time.time + 1f;
                yield break;
            }

            var targets = deadZombiesFiltered.Select(dz => dz.zomb.GetPosition()).ToArray();

            yield return Utils.ClosestPath(worker, fromPosition, targets, (index) =>
            {
                if (index > -1)
                {
                    var foundZombie = deadZombiesFiltered[index].zomb;

                    if (foundZombie != null && !foundZombie.isAlive && foundZombie.carriedBy == null &&
                        foundZombie.markedCarriedById == null && !foundZombie.isInZombieStorage)
                    {
                        worker.SetMainActivity(new PickupZombieActivity(worker, new List<Zombie>() { foundZombie }, true));
                    }
                }
            });
        }
    }
}
