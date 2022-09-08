using _ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Soldiers
{
    /// <summary>
    /// if attack target exists and the player is fine (not panicking, running away), keep rotated at him
    /// </summary>
    public class KeepRotationAtAttackTargetModule : AiModule
    {
        public KeepRotationAtAttackTargetModule(float updateInterval) : base(updateInterval)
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
            var player = (Player) character;
            if (character.attackTarget != null && player.mentalStatus != SoldierMentalStatus.Panic && player.mentalStatus != SoldierMentalStatus.FastRetreat && !player.HasPathOfType(MovementPathType.PlayerOrder))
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
