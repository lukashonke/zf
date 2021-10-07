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
    /// Go and chop down a single tree. 
    /// Activity ends when the tree is destroyed. 
    /// </summary>
    public class HarvestActivity : Activity
    {
        private Entity target;
        
        private Vector3? targetAccessPoint;

        private float nextHarvestAttack = 0f;

        private float harvestProgress = 0;

        public HarvestActivity(Character character, Entity target)
        {
            SetEntityToHarvest(character, target);
        }

        /// <summary>
        /// sets the tree to be chop down
        /// </summary>
        public bool SetEntityToHarvest(Character character, Entity target)
        {
            if (character is Worker worker)
            {
                if (target is CropField field)
                {
                    field.SetAssignedWorker(worker);
                    //TODO pridat oznacovani i ke stromům
                }
                else
                {
                    // kdyz netezi obili, nesmi nic nest, aby mohl harvestovat, u obili je vyjimka
                    if (IsCarryingAnyResource(worker))
                    {
                        return false;
                    }

                    if (target is Tree tree)
                    {
                        tree.assignedWorkerId = character.GetEntityId();
                    }

                    if (target is NaturalObject obj)
                    {
                        targetAccessPoint = obj.GetAccessPoint(worker.GetPosition(), worker);
                    }
                }

                this.target = target;
                return true;
            }

            return false;
        }

        private bool IsCarryingAnyResource(Worker worker)
        {
            return worker.carrying.Any(e => e is Resource);
        }

        public override bool OnStart(Character character)
        {
            return true;
        }

        public override void OnRelease(Character character)
        {
            var worker = (Worker)character;

            if (target is CropField field && field.assignedWorker == worker)
            {
                field.SetAssignedWorker(null);
            }

            if (target is Tree tree)
            {
                if (tree.assignedWorkerId == character.GetEntityId())
                {
                    tree.assignedWorkerId = null;
                }
            }

            if (target is NaturalObject obj)
            {
                obj.FreeAccessPoint(character);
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
                harvestProgress = 0;
            }

            return retValue;
        }

        public override bool CanTerminate(Character character)
        {
            return !((Worker)character).CanStillCarry();
        }
        
        public override int Update(Character character)
        {
            var worker = (Worker) character;
            var workerPosition = character.GetPosition();

            if (target == null || !target.isAlive || !target.CanBeHarvested() || !worker.CheckIfSafeToWorkAtPosition(target.GetPosition()))
            {
                worker.workBar.show = false;
                worker.workBar.value = 0;
                worker.statusbar.Recalculate(worker.workBar);

                harvestProgress = 0;

                return TERMINATE;
            }
            else
            {
                var targetPosition = targetAccessPoint ?? target.GetBoundsPosition(workerPosition); 
                
                if (Utils.Dist2(workerPosition, targetPosition) > worker.harvestDistance * worker.harvestDistance)
                {
                    worker.workBar.show = false;
                    worker.workBar.value = 0;
                    worker.workBar.maxValue = (int) (target.GetHarvestDuration() * 1000);
                    worker.statusbar.Recalculate(worker.workBar);

                    harvestProgress = 0;
                    character.SetMoveTarget(() => target != null ? targetPosition : worker.GetPosition(), false, 1f);
                }
                else
                {
                    worker.SetHarvestTarget(target);

                    if (target.GetHarvestType() == HarvestType.Destroy || target.GetHarvestType() == HarvestType.HitToGainResource)
                    {
                        if (nextHarvestAttack < Time.time)
                        {
                            nextHarvestAttack = Time.time + Utils.GetHarvestHitInterval(worker, target);
                            
                            worker.BeginMeleeAttack(worker.harvestTarget.gameObject);
                        }
                    }
                    else if (target.GetHarvestType() == HarvestType.Pickup)
                    {
                        if (!worker.workBar.shown)
                        {
                            worker.workBar.show = true;
                            worker.workBar.maxValue = (int)(target.GetHarvestDuration() * 1000);
                        }

                        harvestProgress += .1f;

                        worker.workBar.value = (int)(harvestProgress * 1000);
                        worker.statusbar.Recalculate(worker.workBar);

                        if (target.GetHarvestDuration() < harvestProgress)
                        {
                            worker.workBar.show = false;
                            worker.workBar.value = 0;
                            worker.statusbar.Recalculate(worker.workBar);

                            worker.OnHarvestPickup(target);
                            return 0;
                        }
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
