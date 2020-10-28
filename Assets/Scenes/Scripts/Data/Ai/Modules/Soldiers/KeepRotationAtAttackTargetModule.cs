using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Mono.Entities.Characters;

namespace Assets.Scenes.Scripts.Data.Ai.Modules.Soldiers
{
    /// <summary>
    /// if attack target exists and the player is fine (not panicking, running away), keep rotated at him
    /// </summary>
    public class KeepRotationAtAttackTargetModule : AiModule
    {
        public KeepRotationAtAttackTargetModule(float updateInterval) : base(updateInterval)
        {
        }

        public override void OnStart(Character character, BaseAi characterAi)
        {
        }

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
            var player = (Player) character;
            if (character.attackTarget != null && player.status != SoldierStatus.Panic && player.status != SoldierStatus.FastRetreat)
            {
                character.SetMovementAutorotation(false);
                character.SetRotationTarget(character.attackTarget.GetPosition());
            }
            else
            {
                character.SetMovementAutorotation(true);
                character.SetRotationTarget(null);
            }
        }
    }
}
