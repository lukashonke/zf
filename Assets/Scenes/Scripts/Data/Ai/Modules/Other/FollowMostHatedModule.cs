using Assets.Scenes.Scripts.Mono.Entities.Characters;
using UnityEngine;

namespace Assets.Scenes.Scripts.Data.Ai.Modules.Zombie
{
    public class FollowMostHatedModule : AiModule
    {
        public bool setAsAttackTarget = true;

        public FollowMostHatedModule(ref float updateInterval) : base(ref updateInterval)
        {
        }

        public override void OnStart(Character character, BaseAi characterAi)
        {
        }

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
            var hated = characterAi.GetMostHatedEntity().Key;
            if (hated != null)
            {
                var pos = hated.GetBoundsPosition(character.GetPosition(), true);
                character.SetMoveTarget(pos, false, Random.Range(0, 1f));

                if (setAsAttackTarget)
                {
                    character.SetAttackTarget(hated);
                }
            }
            else // reset - nothing to hate
            {
                if (!character.wandering)
                {
                    character.SetMoveTarget(null);
                }

                if (setAsAttackTarget)
                {
                    character.SetAttackTarget(null);
                }
            }
        }
    }
}
