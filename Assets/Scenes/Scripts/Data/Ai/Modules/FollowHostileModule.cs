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
    public class FollowHostileModule : AiModule
    {
        public override void OnStart(Character character, BaseAi characterAi)
        {
        }

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
            const int scanRange = 15;

            var collliders = Physics2D.OverlapCircleAll(character.GetPosition(), scanRange);

            foreach (Collider2D colllider in collliders)
            {
                if (colllider.gameObject == null || colllider.gameObject.GetEntity() == null) continue;

                var targetEntity = colllider.gameObject.GetEntity();

                // disable attacking structures yet
                if (targetEntity is Structure || targetEntity is Trap) continue;

                if (targetEntity == character) continue;

                if (!character.IsFriendly(targetEntity))
                {
                    characterAi.AttackTarget = targetEntity;
                }
            }

            if (characterAi.AttackTarget != null)
            {
                characterAi.MoveTarget = characterAi.AttackTarget.GetPosition();
            }
        }
    }
}
