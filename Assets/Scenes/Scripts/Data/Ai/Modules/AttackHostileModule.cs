using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Structures;
using Assets.Scenes.Scripts.Mono.Entities.Traps;
using UnityEngine;

namespace Assets.Scenes.Scripts.Data.Ai.Modules
{
    public class AttackHostileModule : AiModule
    {
        public float meleeAttackInterval;
        private float lastMeleeAttack;

        public AttackHostileModule(float meleeAttackInterval)
        {
            this.meleeAttackInterval = meleeAttackInterval;
        }

        public override void OnStart(Character character, BaseAi characterAi)
        {
        }

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
            if (characterAi.AttackTarget != null && !character.isAttacking)
            {
                var dist = Utils.Utils.Dist(characterAi.AttackTarget.GetPosition(), character.GetPosition());

                if (dist <= character.attackDistance)
                {
                    if (lastMeleeAttack + meleeAttackInterval < Time.time)
                    {
                        lastMeleeAttack = Time.time;
                        character.BeginMeleeAttack(characterAi.AttackTarget.gameObject);
                    }
                }
            }
        }
    }
}
