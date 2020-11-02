using System;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Traps.Obsolete
{
    [Obsolete]
    public class TriggerResetModule : AiModule
    {
        public TriggerResetModule(float updateInterval) : base(updateInterval)
        {
        }

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
            var trap = (Trap) character;

            /*if (trap.IsTriggered)
            {
                if (trap.nextTriggerResetTime < Time.time)
                {
                    trap.IsTriggered = false;
                }
            }*/
        }
    }
}
