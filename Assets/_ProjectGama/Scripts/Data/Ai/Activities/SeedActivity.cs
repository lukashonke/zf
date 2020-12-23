using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Environment;
using Assets._ProjectGama.Scripts.Mono.Entities.Item;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;
using Tree = Assets._ProjectGama.Scripts.Mono.Entities.Environment.Tree;

namespace Assets._ProjectGama.Scripts.Data.Ai.Activities
{
    /// <summary>
    /// TODO
    /// </summary>
    public class SeedActivity : Activity
    {
        private CropField target;

        private float seedProgress = 0;

        public SeedActivity(Character character, CropField target)
        {
            SetEntityToSeed(character, target);
        }

        public bool SetEntityToSeed(Character character, CropField entity)
        {
            if (character is Worker worker)
            {
                entity.assignedWorker = worker;
                this.target = entity;
                return true;
            }

            return false;
        }

        public override bool OnStart(Character character)
        {
            return true;
        }

        public override void OnRelease(Character character)
        {
            target = null;
        }

        public override bool CanUpdate(Character character)
        {
            var retValue = character.CanWork() && !character.isCurrentlyMeleeAttacking;

            if (!retValue) // reset progress if this activity cannot be updated
            {
                seedProgress = 0;
            }

            return retValue;
        }

        public override bool CanTerminate(Character character)
        {
            return false;  //!((Worker)character).CanStillCarry();
        }

        public override int Update(Character character)
        {
            var worker = (Worker) character;
            var workerPosition = character.GetPosition();

            if (target == null || !target.isAlive || !target.CanBeSeeded())
            {
                seedProgress = 0;
                return TERMINATE;
            }
            else
            {
                if (Utils.Dist2(workerPosition, target.GetBoundsPosition(workerPosition)) > worker.harvestDistance * worker.harvestDistance)
                {
                    seedProgress = 0;
                    character.SetMoveTarget(() => target != null ? target.GetBoundsPosition(worker.GetPosition()) : worker.GetPosition(), false, 1f);
                }
                else
                {
                    worker.SetHarvestTarget(target);

                    seedProgress += .1f;

                    if (target.GetSeedDuration() < seedProgress)
                    {
                        target.Seed();
                        return 0;
                    }

                    return 100;
                }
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
