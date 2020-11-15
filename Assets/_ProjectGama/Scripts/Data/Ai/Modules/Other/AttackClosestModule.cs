using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Other
{
    /// <summary>
    /// from the AggressionPoints collection, attack the one that is closest
    /// </summary>
    public class AttackClosestModule : AiModule
    {
        /// <summary>
        /// if true, will check if potential target is within primary attack distance
        /// </summary>
        public bool distanceCheck;

        /// <summary>
        /// function which if returns true, then this entity will check if path to the potential attack target exists
        /// </summary>
        public Func<bool> checkIfReachableFunc;

        /// <summary>
        /// only attack enemies that dont have too many attackers already
        /// </summary>
        public bool onlyThoseWithLessThanMaxAttackers = true;

        public AttackClosestModule(float updateInterval, bool distanceCheck, Func<bool> checkIfReachableFunc) : base(updateInterval)
        {
            this.distanceCheck = distanceCheck;
            this.checkIfReachableFunc = checkIfReachableFunc;
        }

        public override void OnStart(Character character)
        {
        }

        public override void OnUpdate(Character character)
        {
            foreach (Entity e in character.AggressionPoints.Select(v => v.Key).Where(e => !e.isAlive).ToArray())
            {
                character.Ai.ResetAggression(e);
            }

            var nearby = character.AggressionPoints.Select(v => v.Key).OrderBy(c => Utils.Dist2(character.GetPosition(), c.GetBoundsPosition(character.GetPosition()))).ToList();
            List<Entity> allHated = nearby;

            var attacking = FindTarget(character, allHated, onlyThoseWithLessThanMaxAttackers);
            if (!attacking)
            {
                if (onlyThoseWithLessThanMaxAttackers)
                {
                    attacking = FindTarget(character, allHated, false);
                }

                if (!attacking)
                {
                    character.SetAttackTarget(null);
                }
            }
        }

        private bool FindTarget(Character character, List<Entity> allHated, bool onlyThoseWithLessThanMaxAttackers)
        {
            bool attacking = false;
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

                if (onlyThoseWithLessThanMaxAttackers && (hated.GetMaxAttackers() != -1 && hated.attackersCount >= hated.GetMaxAttackers()))
                {
                    if (character.attackTarget != hated)
                    {
                        continue;
                    }
                }

                if (distanceCheck)
                {
                    if (Utils.Dist1(character.GetPosition(), hated.GetPosition()) < character.primaryAttackDistance && Utils.CanSee(character.GetPosition(), hated.GetPosition()))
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

            return attacking;
        }
    }
}
