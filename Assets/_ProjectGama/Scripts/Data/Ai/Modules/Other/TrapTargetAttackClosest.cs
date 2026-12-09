using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Other
{
    /// <summary>
    /// if sees an enemy, add him to the Hated list
    /// </summary>
    public class TrapTargetAttackClosest : AiModule
    {
        public enum TargetPriority
        {
            ClosestFirst,
            ByStrongest,
            Custom
        }

        private readonly bool setRotationTarget;
        private readonly Func<bool> canRun;

        private readonly Quaternion? baseRotation;
        private readonly Func<Entity, bool> canAutoAttackFunc;

        private readonly bool? onlyDead;
        private readonly TargetPriority targetPriority;
        private readonly Func<List<Entity>, Entity> getTargetFromCandidatesFunc;

        public TrapTargetAttackClosest(float updateInterval, float visibilityRange, bool setRotationTarget, Func<bool> canRun, Quaternion? baseRotation, Func<Entity, bool> canAutoAttackFunc, bool? onlyDead, TargetPriority targetPriority, Func<List<Entity>, Entity> getTargetFromCandidatesFunc=null) : base(updateInterval)
        {
            this.setRotationTarget = setRotationTarget;
            this.canRun = canRun;
            this.baseRotation = baseRotation;
            this.canAutoAttackFunc = canAutoAttackFunc;
            this.onlyDead = onlyDead;
            this.targetPriority = targetPriority;
            this.getTargetFromCandidatesFunc = getTargetFromCandidatesFunc;
        }

        public override void OnStart(Character character)
        {
        }

        private List<Entity> targets = new List<Entity>();

        private Collider2D[] buffer = new Collider2D[4096];

        public override void OnUpdate(Character character)
        {
            if (!canRun())
            {
                return;
            }

            ShootingTrap trap = (ShootingTrap) character;

            float range = trap.maxTriggerDistanceFromTrap;
            float autoshootAngle = trap.maxAngleToAutoFire;

            targets.Clear();

            Entity attackTarget = null;

            var colllidersCount = Physics2D.OverlapCircle(character.GetPosition(), range,
                Utils.LegacyContactFilter(onlyDead.HasValue
                    ? (onlyDead == true ? Utils.seeLayerDeadBodyMask : Utils.seeLayerMask)
                    : Utils.seeLayerDeadBodyAndAliveMask), buffer);
            for (int i = 0; i < colllidersCount; i++)
            {
                var collider = buffer[i];

                if (collider.gameObject == null)
                {
                    continue;
                }

                Entity targetEntity = collider.gameObject.GetEntity();

                if (targetEntity == null
                    || targetEntity == character
                    || (onlyDead != null && targetEntity.isAlive != !onlyDead)
                    || !targetEntity.IsVisibleInFogOfWar()
                    || character.IsFriendly(targetEntity)
                    || targetEntity is Projectile)
                {
                    continue;
                }

                if (targetEntity is Structure || targetEntity is Trap)
                {
                    continue;
                }

                if (canAutoAttackFunc != null && !canAutoAttackFunc(targetEntity))
                {
                    continue;
                }

                if (!CanSeeWithoutSurroundingWalls(character, targetEntity.GetPosition()))
                {
                    continue;
                }

                if (baseRotation != null)
                {
                    var angle = Utils.AngleToTarget(baseRotation.Value, character.GetPosition(),
                        targetEntity.GetPosition());
                    //Debug.Log(angle);

                    if (autoshootAngle > 0 && Math.Abs(angle) > autoshootAngle)
                    {
                        continue;
                    }
                }

                if (trap.playerForcedAttackTarget == targetEntity)
                {
                    attackTarget = trap.playerForcedAttackTarget;
                }

                targets.Add(targetEntity);
            }

            var pos = character.GetPosition();

            if (attackTarget == null)
            {
                if (getTargetFromCandidatesFunc != null)
                {
                    attackTarget = getTargetFromCandidatesFunc(targets);
                }
                else
                {
                    switch (targetPriority)
                    {
                        case TargetPriority.ClosestFirst:
                            attackTarget = targets
                                .OrderBy(c => Utils.Dist2(pos, c.GetBoundsPosition(character.GetPosition())))
                                .FirstOrDefault();
                            break;
                        case TargetPriority.ByStrongest:
                            attackTarget = targets
                                .OrderByDescending(c => ((Zombie)c).strengthIndex)
                                .FirstOrDefault();
                            break;
                        default:
                            throw new NotImplementedException("no implementation for " + targetPriority);
                    }
                }
            }

            if (attackTarget != null)
            {
                if (character is ShootingTrap shootingTrap)
                {
                    shootingTrap.nextCanResetRotationTime = Time.time + 1.5f;
                }
                
                character.SetAttackTarget(attackTarget);

                if (setRotationTarget)
                {
                    character.SetMovementAutorotation(false);
                    character.SetRotationTarget(attackTarget.GetPosition());
                }
            }
            else
            {
                character.SetAttackTarget(null);

                if (setRotationTarget)
                {
                    character.SetMovementAutorotation(true);
                    character.SetRotationTarget(null);
                }
            }
        }

        RaycastHit2D[] hitsResult = new RaycastHit2D[500];

        private bool CanSeeWithoutSurroundingWalls(Character character, Vector3 target)
        {
            Physics2D.queriesHitTriggers = false;

            var hits = Physics2D.Linecast(character.GetPosition(), target, Utils.LegacyContactFilter(1 << Utils.UNWALKABLE_LAYER | 1 << Utils.DOOR_LAYER), hitsResult);

            for (int i = 0; i < hits; i++)
            {
                var hit = hitsResult[i];
                if (hit.collider != null && (hit.collider.gameObject == character.gameObject || hit.collider.gameObject == character.parentEntity))
                {
                    continue;
                }
                var hitEntity = hit.collider.gameObject.GetEntityIncludeParent();

                if (hitEntity is Trap || hitEntity is StationaryTrap)
                {
                    continue;
                }

                if (character.parentEntity != null)
                {
                    if (character.parentEntity.GetEntity() is Wall wall)
                    {
                        //if (hitEntity != null && wall.neighbourWalls.Where(w => !w.HasTrap()).Contains(hitEntity))
                        if (hitEntity != null && wall.neighbourWalls.Contains(hitEntity))
                        {
                            continue;
                        }
                    }
                }

                return false;
            }

            Physics2D.queriesHitTriggers = true;

            return true;
        }
    }
}
