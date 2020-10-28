using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Util;
using UnityEngine;

namespace Assets.Scenes.Scripts.Data.Ai.Modules.Zombies
{
    /// <summary>
    /// used by zombie leaders. This zombie can order other zombies to attack something.
    /// </summary>
    public class LeadZombieModule : AiModule
    {
        private Entity selectedTarget;

        public LeadZombieModule(float updateInterval) : base(updateInterval)
        {
        }

        public override void OnStart(Character character, BaseAi characterAi)
        {
        }

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
            var zombie = (Mono.Entities.Characters.Zombie) character;

            if (!zombie.isZombieLeader) return;

            if (selectedTarget == null || !selectedTarget.isAlive)
            {
                //TODO this is cheating - leader must see them, not pick up randomly
                selectedTarget = Gamesystem.Instance.GameobjectHolder.GetRandomPlayer();
            }

            const int aggressionToAdd = 25;

            if (selectedTarget != null)
            {
                character.AddAggression(selectedTarget, aggressionToAdd, aggressionToAdd, aggressionToAdd);

                var collliders = Physics2D.OverlapCircleAll(character.GetPosition(), zombie.zombieLeadRange);

                foreach (Collider2D colllider in collliders)
                {
                    if (colllider.gameObject == null) continue;

                    Entity targetEntity = colllider.gameObject.GetEntity();

                    if (targetEntity == null || targetEntity == character || !targetEntity.isAlive || !targetEntity.IsFriendly(character) || !(targetEntity is Mono.Entities.Characters.Zombie))
                    {
                        continue;
                    }

                    if (!Utils.CanSee(targetEntity.GetPosition(), character.GetPosition()))
                    {
                        continue;
                    }

                    var targetZombie = (Mono.Entities.Characters.Zombie) targetEntity;

                    if (targetZombie.AddAggression(selectedTarget, aggressionToAdd, aggressionToAdd, aggressionToAdd) == 1)
                    {
                        targetZombie.Message("uaauuu", 1f);
                    }
                }
            }
        }
    }
}
