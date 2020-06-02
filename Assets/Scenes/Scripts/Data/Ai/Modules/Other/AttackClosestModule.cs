using System.Linq;
using Assets.Scenes.Scripts.Mono;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Util;
using UnityEngine;

namespace Assets.Scenes.Scripts.Data.Ai.Modules.Other
{
    public class AttackClosestModule : AiModule
    {
        public bool onlyVisible = true;

        public AttackClosestModule(ref float updateInterval) : base(ref updateInterval)
        {
        }

        public override void OnStart(Character character, BaseAi characterAi)
        {
        }

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
            bool attacking = false;
            int order = 0;

            foreach (Entity e in characterAi.AggressionPoints.Select(v => v.Key).Where(e => !e.isAlive).ToArray())
            {
                characterAi.ResetAggression(e);
            }

            var allHated = characterAi.AggressionPoints.Select(v => v.Key).OrderBy(c => Utils.Dist(character.GetPosition(), c.GetBoundsPosition(character.GetPosition()))).ToList();

            int skip = 0;

            while (!attacking)
            {
                var hated = allHated.Skip(skip++).FirstOrDefault();
                if (hated == null)
                {
                    break;
                }

                if (Utils.DistSqr(character.GetPosition(), hated.GetPosition()) < character.primaryAttackDistance && Utils.CanSee(character.GetPosition(), hated.GetPosition()))
                {
                    if (hated != character.AttackTarget)
                    {
                        Gamesystem.Instance.GamespaceCanvas.AddMessage(character.GetPosition(), "Ou shit", 1f);
                    }

                    character.SetAttackTarget(hated);
                    attacking = true;
                }
            }

            if (!attacking)
            {
                character.SetAttackTarget(null);
            }
        }
    }
}
