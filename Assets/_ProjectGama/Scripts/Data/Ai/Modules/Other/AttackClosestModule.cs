using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using _ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine.UIElements;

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

        private readonly bool rotateToAttackTarget;
        private readonly bool rotateToAttackTargetOnlyWhenNotMoving;

        /// <summary>
        /// only attack enemies that dont have too many attackers already
        /// </summary>
        public bool onlyThoseWithLessThanMaxAttackers = true;

        public AttackClosestModule(float updateInterval, bool distanceCheck, Func<bool> checkIfReachableFunc, bool rotateToAttackTarget, bool rotateToAttackTargetOnlyWhenNotMoving = false) : base(updateInterval)
        {
            this.distanceCheck = distanceCheck;
            this.checkIfReachableFunc = checkIfReachableFunc;
            this.rotateToAttackTarget = rotateToAttackTarget;
            this.rotateToAttackTargetOnlyWhenNotMoving = rotateToAttackTargetOnlyWhenNotMoving;
        }

        public override void OnStart(Character character)
        {
        }

        public override bool CanUpdate(Character character)
        {
            return base.CanUpdate(character) && character.IsAiFullyEnabled();
        }

        public override void OnUpdate(Character character)
        {
            if (character.attackTarget != null && !character.attackTarget.isAlive) // attack target is dead
            {
                character.SetAttackTarget(null, true);

                if (rotateToAttackTarget)
                {
                    character.SetMovementAutorotation(true);
                    character.SetRotationTarget(null);
                }
            }

            if (character.AggressionPoints.Any())
            {
                foreach (Entity e in character.AggressionPoints.Select(v => v.Key).Where(e => !e.isAlive).ToArray())
                {
                    character.Ai.ResetAggression(e);
                }
            }
            
            if (character.AggressionPoints.Count == 0)
            {
                character.SetAttackTarget(null);

                if (rotateToAttackTarget)
                {
                    character.SetMovementAutorotation(true);
                    character.SetRotationTarget(null);
                }
                
                return;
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

                    if (rotateToAttackTarget)
                    {
                        character.SetMovementAutorotation(true);
                        character.SetRotationTarget(null);
                    }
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

                if (!hated.isAlive)
                {
                    continue;
                }

                if (character is Player player && player.HasFixedAttackTargetByPlayer())
                {
                    if (player.attackTarget != hated)
                    {
                        continue;
                    }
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
                    if (Utils.Dist1(character.GetPosition(), hated.GetPosition()) < character.distanceToSetEnemyAsAttackTarget && Utils.CanSee(character.GetPosition(), hated.GetPosition(), !character.canSeeThroughDoor))
                    {
                        if (character.attackTarget == null)
                        {
                            // new target
                            //Gamesystem.Instance.GamespaceCanvas.AddMessage(character.GetPosition(), "Ou shit", 1f);
                        }

                        character.SetAttackTarget(hated);
                        attacking = true;

                        SetRotateTarget(character, hated);
                    }
                }
                else
                {
                    character.SetAttackTarget(hated);
                    attacking = true;

                    SetRotateTarget(character, hated);
                }
            }

            return attacking;
        }

        private void SetRotateTarget(Character character, Entity target)
        {
            if (!rotateToAttackTarget) return;

            bool canSetRotate = false;

            if (character is Player player)
            {
                if (player.mentalStatus != SoldierMentalStatus.Panic &&
                    player.mentalStatus != SoldierMentalStatus.FastRetreat &&
                    !player.HasPathOfType(MovementPathType.PlayerOrder))
                {
                    canSetRotate = true;
                }
            }
            else
            {
                canSetRotate = true;
            }
            
            if (rotateToAttackTargetOnlyWhenNotMoving)
            {
                if (character.GetCurrentPathType() == MovementPathType.PlayerOrder)
                {
                    character.SetMovementAutorotation(true);
                    character.SetRotationTarget(null);
                    return;
                }
            }

            if (canSetRotate)
            {
                character.SetMovementAutorotation(false);
                character.SetRotationTarget(target.GetPosition());
            }
        }
    }
}
