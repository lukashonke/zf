using Assets._ProjectGama.Scripts.Interfaces;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Soldiers
{
    /// <summary>
    /// trigger Fire() method if attack target exists and is within range
    /// </summary>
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
                    var dist = Utils.Dist1(character.attackTarget.GetBoundsPosition(character.GetPosition()), character.GetPosition());

                    if (dist <= maxDistanceToFire)
                    {
                        if (lastAttack + attackInterval < Time.time)
                        {
                            lastAttack = Time.time;
                            firable.Fire(character.attackTarget.gameObject);
                        }
                    }
                }
            }
        }
    }
}
