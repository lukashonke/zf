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
        /// <summary>
        /// how often can this module shoot
        /// </summary>
        public float attackInterval;

        /// <summary>
        /// max distance between attack target and this entity to still shoot
        /// </summary>
        private float maxDistanceToFire;

        /// <summary>
        /// time when last shoot was done
        /// </summary>
        private float lastAttack;

        public FireAttackModule(float updateInterval, float attackInterval, float maxDistanceToFire) : base(updateInterval)
        {
            this.attackInterval = attackInterval;
            this.maxDistanceToFire = maxDistanceToFire;
        }

        public override void OnStart(Character character)
        {
        }

        public override void OnUpdate(Character character)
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
