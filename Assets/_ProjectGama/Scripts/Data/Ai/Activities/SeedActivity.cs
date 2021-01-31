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
                entity.SetAssignedWorker(worker);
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
            var worker = (Worker) character;

            if (this.target != null && this.target.assignedWorker == worker)
            {
                this.target.SetAssignedWorker(null);
            }

            target = null;

            if (worker.workBar.show)
            {
                worker.workBar.show = false;
                worker.statusbar.Recalculate(worker.workBar);
            }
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
                worker.workBar.show = false;
                worker.workBar.value = 0;
                worker.statusbar.Recalculate(worker.workBar);

                seedProgress = 0;
                return TERMINATE;
            }
            else
            {
                if (Utils.Dist2(workerPosition, target.GetBoundsPosition(workerPosition)) > worker.harvestDistance * worker.harvestDistance)
                {
                    worker.workBar.show = false;
                    worker.workBar.value = 0;
                    worker.workBar.maxValue = (int)(target.GetSeedDuration() * 1000);
                    worker.statusbar.Recalculate(worker.workBar);

                    seedProgress = 0;
                    character.SetMoveTarget(() => target != null ? target.GetBoundsPosition(worker.GetPosition()) : worker.GetPosition(), false, 1f);
                }
                else
                {
                    worker.SetHarvestTarget(target);

                    seedProgress += .1f;

                    if (!worker.workBar.shown)
                    {
                        worker.workBar.show = true;
                        worker.workBar.maxValue = (int)(target.GetSeedDuration() * 1000);
                    }

                    worker.workBar.value = (int)(seedProgress * 1000);
                    worker.statusbar.Recalculate(worker.workBar);

                    if (target.GetSeedDuration() < seedProgress)
                    {
                        worker.workBar.show = false;
                        worker.workBar.value = 0;
                        worker.statusbar.Recalculate(worker.workBar);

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
