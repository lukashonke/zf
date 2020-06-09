using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Interfaces;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Structures;
using Assets.Scenes.Scripts.Mono.Entities.Traps;
using Assets.Scenes.Scripts.Util;
using UnityEngine;

namespace Assets.Scenes.Scripts.Data.Ai.Modules
{
    public class FireAttackModule : AiModule
    {
        public float attackInterval;
        private float lastAttack;

        public FireAttackModule(ref float updateInterval, ref float attackInterval) : base(ref updateInterval)
        {
            this.attackInterval = attackInterval;
        }

        public override void OnStart(Character character, BaseAi characterAi)
        {
        }

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
            if (character.attackTarget != null && !character.isCurrentlyAttacking)
            {
                var firable = (character as ICanFire);

                if (firable != null && firable.CanFire(character.attackTarget.GetPosition()))
                {
                    var dist = Utils.DistSqr(character.attackTarget.GetBoundsPosition(character.GetPosition()), character.GetPosition());

                    if (dist <= character.primaryAttackDistance)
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
