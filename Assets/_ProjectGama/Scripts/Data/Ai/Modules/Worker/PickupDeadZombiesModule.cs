using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Worker
{
    /// <summary>
    /// if a targeted resource is nearby, harvest it
    /// </summary>
    public class PickupDeadZombiesModule : AiModule
    {
        /// <summary>
        /// time when next harvest attack can be triggered (eg hit tree with axe)
        /// </summary>
        private float nextHarvestAttack = 0f;

        public PickupDeadZombiesModule(float updateInterval) : base(updateInterval)
        {
        }

        public override void OnStart(Character character)
        {
        }

        public override void OnUpdate(Character character)
        {
            
        }
    }
}
