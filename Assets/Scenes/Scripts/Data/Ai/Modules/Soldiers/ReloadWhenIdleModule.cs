using Assets.Scenes.Scripts.Mono.Entities.Characters;

namespace Assets.Scenes.Scripts.Data.Ai.Modules.Soldiers
{
    /// <summary>
    /// if no enemy is nearby, reload gun if needed
    /// </summary>
    public class ReloadWhenIdleModule : AiModule
    {
        public ReloadWhenIdleModule(float updateInterval) : base(updateInterval)
        {
        }

        public override void OnStart(Character character, BaseAi characterAi)
        {
        }

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
            if (characterAi.GetMostHatedEntity().Key == null)
            {
                var soldier = character as Mono.Entities.Characters.Soldier;
                if (soldier != null)
                {
                    if (!soldier.isReloading && soldier.magazineAmmo < soldier.magazineCapacity)
                    {
                        soldier.DoReload();
                    }
                }
            }
        }
    }
}
