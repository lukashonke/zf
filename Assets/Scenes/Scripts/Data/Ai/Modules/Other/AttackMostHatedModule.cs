using Assets.Scenes.Scripts.Mono;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Util;
using UnityEngine;

namespace Assets.Scenes.Scripts.Data.Ai.Modules.Other
{
    /// <summary>
    /// from the AggressionPoints collection, attack the one that is hated the most
    /// </summary>
    public class AttackMostHatedModule : AiModule
    {
        public AttackMostHatedModule(float updateInterval) : base(updateInterval)
        {
        }

        public override void OnStart(Character character, BaseAi characterAi)
        {
        }

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
            bool attacking = false;
            int order = 0;

            while (!attacking)
            {
                var hated = characterAi.GetMostHatedEntity(++order).Key;

                if (hated == null)
                {
                    // nothing to hate
                    break;
                }

                if (!hated.isAlive)
                {
                    characterAi.ResetAggression(hated);
                    continue;
                }

                if (Utils.Dist1(character.GetPosition(), hated.GetPosition()) < character.primaryAttackDistance && Utils.CanSee(character.GetPosition(), hated.GetPosition()))
                {
                    if (hated != character.attackTarget)
                    {
                        Gamesystem.Instance.GamespaceCanvas.AddMessage(character.GetPosition(), "Ou shit", 1f);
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
