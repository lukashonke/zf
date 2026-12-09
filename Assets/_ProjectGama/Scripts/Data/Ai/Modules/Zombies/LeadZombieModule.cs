using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Zombies
{
    /// <summary>
    /// used by zombie leaders. This zombie can order other zombies to attack something.
    /// </summary>
    public class LeadZombieModule : AiModule
    {
        /// <summary>
        /// this is sort of cheating (TODO).
        /// ZombieLeader will be given random soldier to attack even if he doesnt see him. This player is stored into this variable.
        /// </summary>
        private Entity selectedTarget;

        public LeadZombieModule(float updateInterval) : base(updateInterval)
        {
        }
        
        public override bool CanUpdate(Character character)
        {
            return base.CanUpdate(character) && character.IsDefaultAiState();
        }

        public override void OnStart(Character character)
        {
        }

        private Collider2D[] buffer = new Collider2D[4096];

        public override void OnUpdate(Character character)
        {
            var zombie = (Zombie) character;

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

                var collidersCount = Physics2D.OverlapCircle(character.GetPosition(), zombie.zombieLeadRange, Utils.LegacyContactFilter(Utils.seeLayerMask), buffer);

                for (int i = 0; i < collidersCount; i++)
                {
                    var collider = buffer[i];

                    if (collider.gameObject == null) continue;

                    Entity targetEntity = collider.gameObject.GetEntity();

                    if (targetEntity == null || targetEntity == character || !targetEntity.isAlive || !targetEntity.IsFriendly(character) || !(targetEntity is Zombie))
                    {
                        continue;
                    }

                    if (!Utils.CanSee(targetEntity.GetPosition(), character.GetPosition(), !character.canSeeThroughDoor))
                    {
                        continue;
                    }

                    var targetZombie = (Zombie)targetEntity;

                    if (targetZombie.AddAggression(selectedTarget, aggressionToAdd, aggressionToAdd, aggressionToAdd) == 1)
                    {
                        targetZombie.Message("uaauuu", 1f);
                    }
                }
            }
        }
    }
}
