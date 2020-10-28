using Assets.Scenes.Scripts.Interfaces;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Util;
using UnityEngine;

namespace Assets.Scenes.Scripts.Data.Ai.Modules.Soldiers
{
    /// <summary>
    /// if attack target exists, set him the main 'autoshoot' target. Autoshooting is handled in Entity's Update() method to work better.
    /// </summary>
    public class AimedFireAttackModule : AiModule
    {
        private float maxDistanceToFire;

        public AimedFireAttackModule(float updateInterval, float maxDistanceToFire) : base(updateInterval)
        {
            this.maxDistanceToFire = maxDistanceToFire;
        }

        public override void OnStart(Character character, BaseAi characterAi)
        {
        }

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
            if (character.attackTarget != null && !character.isCurrentlyMeleeAttacking)
            {
                var firable = (ICanAutoFire) character;

                //var dist = Utils.DistSqr(character.attackTarget.GetBoundsPosition(character.GetPosition()), character.GetPosition());

                //if (dist <= maxDistanceToFire)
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
                /*else
                {
                    firable.SetAutoShootTarget(null);
                }*/
            }
        }
    }
}
