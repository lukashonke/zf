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
    public class KeepRotationAtAttackTargetModule : AiModule
    {
        public KeepRotationAtAttackTargetModule(ref float updateInterval) : base(ref updateInterval)
        {
        }

        public override void OnStart(Character character, BaseAi characterAi)
        {
        }

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
            var player = (Player) character;
            if (character.attackTarget != null && player.status != SoldierStatus.Panic && player.status != SoldierStatus.FastRetreat)
            {
                character.SetMovementAutorotation(false);
                character.SetRotationTarget(character.attackTarget.GetPosition());
            }
            else
            {
                character.SetMovementAutorotation(true);
                character.SetRotationTarget(null);
            }
        }
    }
}
