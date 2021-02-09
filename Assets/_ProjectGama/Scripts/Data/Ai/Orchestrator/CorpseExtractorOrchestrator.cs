using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data.Ai.Activities;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;
using Random = System.Random;

namespace Assets._ProjectGama.Scripts.Data.Ai.Orchestrator
{
    public class CorpseExtractorOrchestrator : WorkerOrchestrator
    {
        public IEnumerator WorkOnExtractingZombies(Worker worker)
        {
            var extractor = worker.assignedMonsterExtractor;

            /*if (worker.CarryingAnythingExceptResourceOfType(GameResource.Wheat, GameResource.Food))
            {
                Debug.LogError("What now?");
            }*/

            if (extractor == null || !extractor.IsFunctional())
            {
                worker.orchestratorData.nextMonsterExtractTime = Time.time + 1f;
                yield break;
            }

            var morgueRoom = extractor.GetRoom() as ZombieExtractorRoom;
            if (morgueRoom == null)
            {
                worker.orchestratorData.nextMonsterExtractTime = Time.time + 1f;
                yield break;
            }

            StorageRoom room = RoomUtils.GetNearestRoom(RoomType.Storage, worker.GetPosition()) as StorageRoom;
            if (room == null)
            {
                worker.orchestratorData.nextMonsterExtractTime = Time.time + 1f;
                yield break;
            }

            if (extractor.HasAnyZombie())
            {
                worker.Message($"extracting monster!", 1f, UnityEngine.Random.Range(0, 1));
                worker.SetMainWorkActivity(new CraftResourceActivity(worker, GameResource.DemonEssence, extractor)); // TODO predelat
                yield break;
            }

            if (worker.GetCarryingResourceAmount(GameResource.Corpse) > 0)
            {
                worker.SetMainWorkActivity(new CarryResourceToEntityActivity(extractor));
                yield break;
            }
            else
            {
                var storage = room.corpseStorages.FirstOrDefault(s => s.HasAnyZombie());
                if (storage == null)
                {
                    worker.SetMoveTarget(() =>
                    {
                        return morgueRoom != null ? morgueRoom.transform.position : worker.GetPosition();
                    });

                    worker.orchestratorData.nextMonsterExtractTime = Time.time + 1f;
                    yield break;
                }

                worker.SetMainWorkActivity(new RetrieveCorpseFromStorageActivity(worker, storage));
                yield break;
            }
        }

        public MonsterExtractor GetFreeMonsterExtractor(MonsterExtractor preference = null)
        {
            foreach (ZombieExtractorRoom room in GameobjectHolder.Instance.rooms.OfType<ZombieExtractorRoom>())
            {
                if (!room.CanFunction())
                {
                    continue;
                }

                foreach (MonsterExtractor extractor in room.monsterExtractors)
                {
                    if ((preference == null || extractor == preference) && extractor.assignedWorker == null)
                    {
                        return extractor;
                    }
                }
            }

            return null;
        }

        public bool HasOrFindZombieExtractor(Worker worker, MonsterExtractor preference = null)
        {
            if (worker.assignedMonsterExtractor == null)
            {
                var freeOven = GetFreeMonsterExtractor();

                if (freeOven != null)
                {
                    worker.assignedMonsterExtractor = freeOven;
                    freeOven.assignedWorker = worker;
                }
            }

            return worker.assignedMonsterExtractor != null;
        }
    }
}
