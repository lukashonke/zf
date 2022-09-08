using _ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Soldiers
{
    /// <summary>
    /// if enemy gets too close, melee attack him.
    /// </summary>
    public class PlayerRequirementModule : AiModule
    {
        public PlayerRequirementModule(float updateInterval) : base(updateInterval)
        {
        }

        public override void OnStart(Character character)
        {
        }
        
        public override void OnUpdate(Character character)
        {
            var player = (Player) character;

            if (player.isAlive)
            {
                player.CheckHasRequirements();
            }
        }
    }
}
