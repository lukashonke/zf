using System;
using System.Linq;
using Assets.Scenes.Scripts.Mono;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Util;
using Pathfinding;
using UnityEngine;

namespace Assets.Scenes.Scripts.Data.Ai.Modules.Other
{
    public class AttackClosestModule : AiModule
    {
        public bool distanceCheck;
        public Func<bool> checkIfReachableFunc;

        public AttackClosestModule(float updateInterval, bool distanceCheck, Func<bool> checkIfReachableFunc) : base(updateInterval)
        {
            this.distanceCheck = distanceCheck;
            this.checkIfReachableFunc = checkIfReachableFunc;
        }

        public override void OnStart(Character character, BaseAi characterAi)
        {
        }

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
            bool attacking = false;

            foreach (Entity e in character.AggressionPoints.Select(v => v.Key).Where(e => !e.isAlive).ToArray())
            {
                characterAi.ResetAggression(e);
            }

            var allHated = character.AggressionPoints.Select(v => v.Key).OrderBy(c => Utils.Dist(character.GetPosition(), c.GetBoundsPosition(character.GetPosition()))).ToList();

            int skip = 0;

            while (!attacking)
            {
                var hated = allHated.Skip(skip++).FirstOrDefault();
                if (hated == null)
                {
                    break;
                }

                if (checkIfReachableFunc() && !Utils.PathExists(character.GetPosition(), hated.GetBoundsPosition(character.GetPosition())))
                {
                    continue;
                }

                if (distanceCheck)
                {
                    if (Utils.DistSqr(character.GetPosition(), hated.GetPosition()) < character.primaryAttackDistance && Utils.CanSee(character.GetPosition(), hated.GetPosition()))
                    {
                        if (character.attackTarget == null)
                        {
                            // new target
                            Gamesystem.Instance.GamespaceCanvas.AddMessage(character.GetPosition(), "Ou shit", 1f);
                        }

                        character.SetAttackTarget(hated);
                        attacking = true;
                    }
                }
                else
                {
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
