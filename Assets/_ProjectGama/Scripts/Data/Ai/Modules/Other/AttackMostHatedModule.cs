using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Other
{
    /// <summary>
    /// from the AggressionPoints collection, attack the one that is hated the most
    /// </summary>
    public class AttackMostHatedModule : AiModule
    {
        public AttackMostHatedModule(float updateInterval) : base(updateInterval)
        {
        }

        public override void OnStart(Character character)
        {
        }

        public override void OnUpdate(Character character)
        {
            bool attacking = false;
            int order = 0;

            while (!attacking)
            {
                var hated = character.Ai.GetMostHatedEntity(++order).Key;

                if (hated == null)
                {
                    // nothing to hate
                    break;
                }

                if (!hated.isAlive)
                {
                    character.Ai.ResetAggression(hated);
                    continue;
                }

                if (Utils.Dist1(character.GetPosition(), hated.GetPosition()) < character.distanceToSetEnemyAsAttackTarget && Utils.CanSee(character.GetPosition(), hated.GetPosition(), !character.canSeeThroughDoor))
                {
                    if (hated != character.attackTarget)
                    {
                        character.PlaySound(character.onSpotEnemySound);
                        //Gamesystem.Instance.GamespaceCanvas.AddMessage(character.GetPosition(), "Ou shit", 1f);
                    }

                    character.SetAttackTarget(hated);
                    attacking = true;
                }
            }

            if (!attacking)
            {
                character.SetAttackTarget(null);
            }
        }
    }
}
