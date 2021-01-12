using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Item;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Scenarios;
using Assets._ProjectGama.Scripts.Scriptable;
using Assets._ProjectGama.Scripts.Util;
using Pathfinding;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Data.Ai.Activities
{
    /// <summary>
    /// Go and pickup a single or multiple resources. 
    /// Activity ends when resources are picked up or the entity cannot carry anymore resources
    /// </summary>
    public class CraftResourceActivity : Activity
    {
        private WorkshopBench bench;

        private GameResource resourceToCraft;

        private bool isCrafting = false;

        // pick up resources lying on the ground and carry them to main storage usually
        public CraftResourceActivity(Character character, GameResource resourceToCraft, WorkshopBench benchToCraftAt)
        {
            this.resourceToCraft = resourceToCraft;
            this.bench = benchToCraftAt;
        }

        public override bool OnStart(Character character)
        {
            var worker = (Worker)character;

            if (worker.carrying.Count > 0)
            {
                return false;
            }

            if (!Utils.HasEnoughtResourcesToCraft(
                Gamestatus.Instance.resourceMetadata[resourceToCraft].tradeSettings.costToCraft, bench.resources))
            {
                return false;
            }

            return true;
        }

        public override void OnRelease(Character character)
        {
        }

        public override bool CanUpdate(Character character)
        {
            return character.CanWork();
        }

        public override bool CanTerminate(Character character)
        {
            if (isCrafting) return false;

            var worker = (Worker)character;

            if (!Utils.HasEnoughtResourcesToCraft(
                Gamestatus.Instance.resourceMetadata[resourceToCraft].tradeSettings.costToCraft, bench.resources))
            {
                return true;
            }

            return false;
        }

        private (ZombieClass zombieClass, ZombieCorpseDamage damage) corpseBeingExtracted;

        public override int Update(Character character)
        {
            var worker = (Worker) character;

            if (isCrafting)
            {
                if (bench == null || !bench.isAlive)
                {
                    return TERMINATE;
                }

                worker.workBar.value += 200;

                if (worker.workBar.value >= worker.workBar.maxValue)
                {
                    worker.workBar.show = false;
                    isCrafting = false;

                    var craftedResourceSettings = Gamestatus.Instance.resourceMetadata[resourceToCraft].tradeSettings;

                    var craftAmount = craftedResourceSettings.craftAmmount;
                    if (resourceToCraft == GameResource.DemonEssence)
                    {
                        var extractor = (MonsterExtractor)bench;

                        extractor.RemoveZombieCorpseFromStorage(corpseBeingExtracted.zombieClass,
                            corpseBeingExtracted.damage, 1);

                        var metadata = Gamestatus.Instance.zombieCorpseMetadata[(corpseBeingExtracted.zombieClass, corpseBeingExtracted.damage)];

                        craftAmount = metadata.extractEssenceAmount;
                    }

                    foreach (CraftCost cost in craftedResourceSettings.costToCraft)
                    {
                        bench.resources[cost.resource] -= cost.ammount;
                    }

                    for (int i = 0; i < craftAmount; i++)
                    {
                        Entity item;
                        switch (resourceToCraft)
                        {
                            case GameResource.Arrow:
                                item = Object.Instantiate(Gamesystem.References.arrowResource, bench.GetPosition(), Utils.RandomRotation()).GetEntity();
                                break;
                            case GameResource.StoneBullet:
                                item = Object.Instantiate(Gamesystem.References.stoneBulletResource, bench.GetPosition(), Utils.RandomRotation()).GetEntity();
                                break;
                            case GameResource.Food:
                                item = Object.Instantiate(Gamesystem.References.foodResource, bench.GetPosition(), Utils.RandomRotation()).GetEntity();
                                break;
                            case GameResource.DemonEssence:
                                item = Object.Instantiate(Gamesystem.References.demonEssenceResource, bench.GetPosition(), Utils.RandomRotation()).GetEntity();
                                break;
                            default:
                                throw new ArgumentOutOfRangeException();
                        }

                        worker.Carry(item);
                    }

                    worker.PlayCraftFinishedSound(resourceToCraft);

                    worker.statusbar.Recalculate(worker.workBar);

                    return SUCCESS;
                }

                worker.statusbar.Recalculate(worker.workBar);

                return 200;
            }

            var workerPosition = character.GetPosition();

            if (Utils.Dist2(workerPosition, bench.GetBoundsPosition(workerPosition)) > 1f)
            {
                Func<Vector3> posFunc = () =>
                {
                    if (bench == null) return worker.GetPosition();
                    return bench.GetPosition();
                };

                character.SetMoveTarget(posFunc, false, Random.Range(0, 1f));
            }
            else
            {
                isCrafting = true;

                if (resourceToCraft == GameResource.DemonEssence)
                {
                    var extractor = (MonsterExtractor)bench;

                    if (extractor.GetAnyZombieCorpse(out var removedZombie, false))
                    {
                        var metadata = Gamestatus.Instance.zombieCorpseMetadata[(removedZombie.zombieClass, removedZombie.damage)];

                        worker.workBar.maxValue = (int)(metadata.extractEssenceDuration * 1000);

                        corpseBeingExtracted = removedZombie;
                    }
                }
                else
                {
                    worker.workBar.maxValue = (int)(Gamestatus.Instance.resourceMetadata[resourceToCraft].tradeSettings.craftDuration * 1000);
                }

                worker.workBar.show = true;
                
                worker.workBar.value = 0;

                worker.statusbar.Recalculate(worker.workBar);

                worker.PlayCraftStartSound(resourceToCraft);

                return 200;
            }

            return SUCCESS;
        }

        public override void SaveReferences(Character owner)
        {
            //TODO
        }

        public override void RestoreReferences(Character owner)
        {
            //TODO
        }

        public override ActivityType GetActivityType()
        {
            return ActivityType.Work;
        }
    }
}
