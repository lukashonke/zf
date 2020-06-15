using Assets.Scenes.Scripts.Interfaces;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Util;
using UnityEngine;

namespace Assets.Scenes.Scripts.Data.Ai.Modules.Soldiers
{
    public class FireAttackModule : AiModule
    {
        public float attackInterval;
        private float maxDistanceToFire;
        private float lastAttack;

        public FireAttackModule(float updateInterval, float attackInterval, float maxDistanceToFire) : base(updateInterval)
        {
            this.attackInterval = attackInterval;
            this.maxDistanceToFire = maxDistanceToFire;
        }

        public override void OnStart(Character character, BaseAi characterAi)
        {
        }

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
            if (character.attackTarget != null && !character.isCurrentlyMeleeAttacking)
            {
                var firable = (character as ICanFire);

                if (firable != null && firable.CanFire(character.attackTarget.GetPosition()))
                {
                    var dist = Utils.DistSqr(character.attackTarget.GetBoundsPosition(character.GetPosition()), character.GetPosition());

                    if (dist <= maxDistanceToFire)
                    {
                        if (lastAttack + attackInterval < Time.time)
                        {
                            lastAttack = Time.time;
                            firable.Fire(character.attackTarget.GetPosition());
                        }
                    }
                }
            }
        }
    }
}
