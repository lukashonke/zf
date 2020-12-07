using System.Linq;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Environment;
using Assets._ProjectGama.Scripts.Mono.Entities.Item;
using Assets._ProjectGama.Scripts.Util;
using Tree = Assets._ProjectGama.Scripts.Mono.Entities.Environment.Tree;

namespace Assets._ProjectGama.Scripts.Data.Ai.Activities
{
    /// <summary>
    /// Go and chop down a single tree. 
    /// Activity ends when the tree is destroyed. 
    /// </summary>
    public class MineRockActivity : Activity
    {
        private Rock rock;

        public MineRockActivity(Character character, Rock target)
        {
            SetRockToMine(character, target);
        }

        /// <summary>
        /// sets the tree to be chop down
        /// </summary>
        public bool SetRockToMine(Character character, Rock rock)
        {
            if (character is Worker worker && !IsCarryingAnyResource(worker))
            {
                this.rock = rock;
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
            rock = null;
        }

        public override bool CanUpdate(Character character)
        {
            return character.CanWork();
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

            if (rock == null || !rock.isAlive)
            {
                return TERMINATE;
            }
            else
            {
                var targetPos = rock.GetPosition();

                if (Utils.Dist2(workerPosition, rock.GetBoundsPosition(workerPosition)) > 1f)
                {
                    character.SetMoveTarget(() => rock != null ? rock.GetBoundsPosition(worker.GetPosition()) : worker.GetPosition(), false, 1f);
                }
                else
                {
                    worker.SetHarvestTarget(rock);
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
