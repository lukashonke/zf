using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Data.Ai.Activities;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Ai.Orchestrator
{
    /// <summary>
    /// methods for worker of role Carrier
    /// </summary>
    public class CarrierOrchestrator : WorkerOrchestrator
    {
        public void CarryResourcesToStorage(Worker worker)
        {
            worker.SetMainWorkActivity(new CarryResourceToStorageActivity());
        }

        public IEnumerator FindConstructionEntity(Worker worker)
        {
            worker.DebugState("CO", "FindConstructionEntity start");

            var toConstruct = GameobjectHolder.Instance.constructionEntities;
            var toConstructArray = toConstruct.Where(tc => tc.initialized && tc.markedToBeConstructedBy == null && !tc.isAborted && !tc.isFinished).Select(tc => new Utils.ObjectWithPositions()
            {
                gameObject = tc.gameObject,
                positions = tc.GetPositionsFromWhichThisEntityCanBeBuiltByWorker()
            }).ToArray();

            if (!toConstructArray.Any())
            {
                worker.orchestratorData.nextConstructionEntityFindTime = Time.time + 1f; 
                yield break;
            }

            yield return Utils.FindGameObjectWithShortestPath(worker, worker.GetPosition(), toConstructArray, (targets) =>
            {
                if (targets != null)
                {
                    var target = targets.OrderBy(t => Utils.Dist2(t.transform.position, worker.GetPosition())).First();

                    worker.DebugState("CO", "FoundGOToBuild");

                    worker.SetMainWorkActivity(new BuildActivity(worker, target.GetComponent<ConstructionEntity>()));
                }
            });
        }

        public IEnumerator FindResourcesToCarry(Worker worker)
        {
            var storageBoxesToMove = new List<StorageBox>();

            if (Gamesystem.Instance.GameobjectHolder.structures.TryGetValue(typeof(LargeWoodStorageBox), out var woodBoxes))
            {
                storageBoxesToMove.AddRange(woodBoxes.Cast<StorageBox>());
            }

            storageBoxesToMove = storageBoxesToMove.Where(b => b.GetTakenCapacity() > 0).ToList();

            yield return Utils.FindTargetWithShortestPath(worker, worker.GetPosition(), storageBoxesToMove.Select(dz => dz.GetPosition()).ToArray(), (index) =>
            {
                if (index > -1)
                {
                    var foundStorageBox = storageBoxesToMove[index];

                    if (foundStorageBox != null && foundStorageBox.GetTakenCapacity() > 0)
                    {
                        worker.SetMainWorkActivity(new RetrieveResourceFromStorageActivity(worker, foundStorageBox));
                    }
                }
            });
        }

        public IEnumerator FindDeadZombiesToCarry(Worker worker, float maxDistance)
        {
            var fromPosition = worker.GetPosition();

            var maxDistSqr = maxDistance * maxDistance;

            var deadZombies = Gamesystem.Instance.GameobjectHolder.zombies
                .Where(z => !z.isAlive && z.IsVisibleInFogOfWar() && z.carriedBy == null && z.markedCarriedById == null && !z.isInZombieStorage);

            var deadZombiesFiltered = deadZombies.Select(dz => new {zomb = dz, dist = Utils.Dist2(fromPosition, dz.GetPosition())}).Where(dz => dz.dist < maxDistSqr).OrderBy(dz => dz.dist).ToArray();

            if (!deadZombiesFiltered.Any())
            {
                worker.orchestratorData.nextZombieFindTime = Time.time + 1f;
                yield break;
            }

            var targets = deadZombiesFiltered.Select(dz => dz.zomb.GetPosition()).ToArray();

            yield return Utils.FindTargetWithShortestPath(worker, fromPosition, targets, (index) =>
            {
                if (index > -1)
                {
                    var foundZombie = deadZombiesFiltered[index].zomb;

                    if (foundZombie != null && !foundZombie.isAlive && foundZombie.carriedBy == null &&
                        foundZombie.markedCarriedById == null && !foundZombie.isInZombieStorage)
                    {
                        worker.SetMainWorkActivity(new PickupZombieActivity(worker, new List<Zombie>() { foundZombie }, true));
                    }
                }
            });
        }
    }
}
