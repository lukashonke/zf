using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Soldiers
{
    /// <summary>
    /// if enemy gets too close, melee attack him.
    /// </summary>
    public class HealthRegenerationModule : AiModule
    {
        public HealthRegenerationModule(float updateInterval) : base(updateInterval)
        {
        }
        
        public override bool CanUpdate(Character character)
        {
            return base.CanUpdate(character) && character.IsDefaultAiState();
        }

        public override void OnStart(Character character)
        {
        }

        public override void OnUpdate(Character character)
        {
            var player = (Character) character;

            if (player.isAlive && player.CanRegenerateHp())
            {
                if (player.CanRegenerateAtCurrentPosition())
                {
                    player.RegenerateHp();
                }
            }
        }

        public override bool HasFixedDuration() => true;
    }
}
