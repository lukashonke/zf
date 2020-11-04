using System.Linq;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Item;
using Assets._ProjectGama.Scripts.Util;
using Tree = Assets._ProjectGama.Scripts.Mono.Entities.Environment.Tree;

namespace Assets._ProjectGama.Scripts.Data.Ai.Activities
{
    /// <summary>
    /// Go and chop down a single tree. 
    /// Activity ends when the tree is destroyed. 
    /// </summary>
    public class ChopDownTreeActivity : Activity
    {
        private Tree targetTree;

        public ChopDownTreeActivity(Character character, Tree target)
        {
            SetTreeToChopDown(character, target);
        }

        /// <summary>
        /// sets the tree to be chop down
        /// </summary>
        public bool SetTreeToChopDown(Character character, Tree target)
        {
            if (character is Worker worker && !IsCarryingWood(worker))
            {
                targetTree = target;
                return true;
            }

            return false;
        }

        private bool IsCarryingWood(Worker worker)
        {
            return worker.carrying.Any(e => e is WoodResource);
        }

        public override bool OnStart(Character character)
        {
            return true;
        }

        public override void OnRelease(Character character)
        {
            targetTree = null;
        }

        public override bool CanUpdate(Character character)
        {
            return character.attackTarget == null;
        }

        public override bool CanTerminate(Character character)
        {
            //TODO
            return false;
        }

        public override int Update(Character character)
        {
            var worker = (Worker) character;
            var workerPosition = character.GetPosition();

            if (worker.carrying.Any())
            {
                return TERMINATE;
            }

            if (targetTree == null || !targetTree.isAlive)
            {
                return TERMINATE;
            }
            else
            {
                var targetPos = targetTree.GetPosition();

                if (Utils.Dist2(workerPosition, targetTree.GetBoundsPosition(targetPos)) > 1f)
                {
                    character.SetMoveTarget(() => targetTree != null ? targetTree.GetBoundsPosition(worker.GetPosition()) : worker.GetPosition(), false, 1f);
                }
                else
                {
                    worker.SetHarvestTarget(targetTree);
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
