using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Worker
{
    /// <summary>
    /// if a targeted resource is nearby, harvest it
    /// </summary>
    public class HarvestResourceModule : AiModule
    {
        /// <summary>
        /// time when next harvest attack can be triggered (eg hit tree with axe)
        /// </summary>
        private float nextHarvestAttack = 0f;

        public HarvestResourceModule(float updateInterval) : base(updateInterval)
        {
        }

        public override void OnStart(Character character)
        {
        }

        public override void OnUpdate(Character character)
        {
            var worker = (Mono.Entities.Characters.Worker) character;

            if (worker.isCurrentlyMeleeAttacking || worker.mentalStatus == SoldierMentalStatus.Panic)
            {
                return;
            }

            if (worker.harvestTarget != null)
            {
                var dist = Utils.Dist1(worker.harvestTarget.GetBoundsPosition(worker.GetPosition()), worker.GetPosition());

                if (dist <= worker.meleeDistance)
                {
                    if (nextHarvestAttack < Time.time)
                    {
                        nextHarvestAttack = Time.time + worker.harvestHitInterval;

                        worker.BeginMeleeAttack(worker.harvestTarget.gameObject);
                    }
                }
            }
        }
    }
}
