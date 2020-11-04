using Assets._ProjectGama.Scripts.Interfaces;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Soldiers
{
    /// <summary>
    /// if attack target exists, set him the main 'autoshoot' target.
    /// Autoshooting is handled in Entity's Update() method, that's neccessary to handle high rate of fire (AI Modules do not run Update() method fast enought)
    /// </summary>
    public class AutoFireAttackModule : AiModule
    {
        /// <summary>
        /// max distance in which attack target can still be set as auto shoot target.
        /// If null, no distance check is done
        /// </summary>
        private float? maxDistanceToFire;

        public AutoFireAttackModule(float updateInterval, float? maxDistanceToFire=null) : base(updateInterval)
        {
            this.maxDistanceToFire = maxDistanceToFire;
        }

        public override void OnStart(Character character)
        {
        }

        public override void OnUpdate(Character character)
        {
            if (character.attackTarget != null && !character.isCurrentlyMeleeAttacking)
            {
                var firable = (ICanAutoFire) character;

                bool doCheck = maxDistanceToFire.HasValue;

                if (!doCheck || Utils.Dist1(character.attackTarget.GetBoundsPosition(character.GetPosition()), character.GetPosition()) <= maxDistanceToFire)
                {
                    firable.SetAutoShootTarget(() =>
                    {
                        if (character.attackTarget != null && character.attackTarget.gameObject != null)
                        {
                            return character.attackTarget.gameObject;
                        }

                        return null;
                    });
                }
                else
                {
                    firable.SetAutoShootTarget(null);
                }
            }
        }
    }
}
