using Assets._ProjectGama.Scripts.Mono.Entities.Characters;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Soldiers
{
    /// <summary>
    /// if no enemy is nearby, reload gun if needed
    /// </summary>
    public class ReloadWhenIdleModule : AiModule
    {
        public ReloadWhenIdleModule(float updateInterval) : base(updateInterval)
        {
        }

        public override void OnStart(Character character)
        {
        }
        
        public override bool CanUpdate(Character character)
        {
            return base.CanUpdate(character) && character.IsDefaultAiState();
        }

        public override void OnUpdate(Character character)
        {
            var soldier = character as Soldier;
            if (soldier != null)
            {
                if (character.Ai.GetMostHatedEntity().Key == null)
                {
                    if (!soldier.isReloading && soldier.magazineAmmo < soldier.magazineCapacity)
                    {
                        soldier.StartReloading();
                    }
                }
            }
        }
    }
}
