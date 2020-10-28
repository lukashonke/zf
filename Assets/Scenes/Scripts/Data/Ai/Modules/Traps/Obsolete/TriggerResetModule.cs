using System;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using UnityEngine;

namespace Assets.Scenes.Scripts.Data.Ai.Modules.Traps
{
    [Obsolete]
    public class TriggerResetModule : AiModule
    {
        public TriggerResetModule(float updateInterval) : base(updateInterval)
        {
        }

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
            var trap = (Mono.Entities.Traps.Trap) character;

            if (trap.IsTriggered)
            {
                if (trap.nextTriggerResetTime < Time.time)
                {
                    trap.IsTriggered = false;
                }
            }
        }
    }
}
