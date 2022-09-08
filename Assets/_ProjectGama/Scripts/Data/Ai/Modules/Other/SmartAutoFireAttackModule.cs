using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using _ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data.Ai.Modules.Soldiers;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Interfaces;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Other
{
    /// <summary>
    /// replaces <see cref="AttackClosestModule"/> and <see cref="AutoFireAttackModule"/> and <see cref="KeepRotationAtAttackTargetModule"/>
    /// 
    /// </summary>
    public class SmartAutoFireAttackModule : AiModule
    {
        public bool onlyWithinAttackDistance;

        public SmartAutoFireAttackModule(float updateInterval, bool onlyWithinAttackDistance) : base(updateInterval)
        {
            this.onlyWithinAttackDistance = onlyWithinAttackDistance;
        }

        public override void OnStart(Character character)
        {
        }

        public override void OnAttackTargetDied(Character character, Entity attackTarget)
        {
            base.OnAttackTargetDied(character, attackTarget);

            Recalculate(character);
        }

        public override void OnUpdate(Character character)
        {
            Recalculate(character);
        }
        
        public override bool CanUpdate(Character character)
        {
            return base.CanUpdate(character) && character.IsDefaultAiState();
        }

        private void Recalculate(Character character)
        {
            bool foundAttackTarget = false;
            bool anyHatedIsDead = false;

            if (character.CanChangeAttackTarget())
            {
                var hatedSortedByDistance = character.AggressionPoints
                    .Select(v => new { entity = v.Key, dist2 = Utils.Dist2(character.GetPosition(), v.Key.GetBoundsPosition(character.GetPosition())) })
                    .OrderBy(v => v.dist2).ToList();

                foreach (var hatedWithDistance in hatedSortedByDistance)
                {
                    if (!hatedWithDistance.entity.isAlive)
                    {
                        anyHatedIsDead = true;
                        continue;
                    }
                    
                    if (character.hasColliderWithWallsDisabled)
                    {
                        if (!CanSeeWithoutSurroundingWalls(character, hatedWithDistance.entity.GetPosition()))
                        {
                            continue;
                        }
                    }
                    else
                    {
                        if (!Utils.CanSee(character.GetPosition(), hatedWithDistance.entity.GetPosition(), !character.canSeeThroughDoor))
                        {
                            continue;
                        }
                    }
                    

                    if (onlyWithinAttackDistance && hatedWithDistance.dist2 > character.distanceToSetEnemyAsAttackTarget * character.distanceToSetEnemyAsAttackTarget)
                    {
                        continue;
                    }

                    character.SetAttackTarget(hatedWithDistance.entity);
                    foundAttackTarget = true;

                    //ShapesDrawer.Draw(() => Shapes.Draw.LineDashed(character.GetPosition(), hatedWithDistance.entity.GetPosition(), new Color(1, 0, 0, 0.2f)), .2f, character.gameObject, false);

                    break;
                }
            }
            else
            {
                foundAttackTarget = character.attackTarget != null;
            }

            if (character is ICanAutoFire characterWithAutoFire)
            {
                if (foundAttackTarget)
                {
                    characterWithAutoFire.SetAutoShootTarget(() =>
                    {
                        if (character.attackTarget != null && character.attackTarget.gameObject != null)
                        {
                            return character.attackTarget.gameObject;
                        }

                        return null;
                    });
                }
                else
                {
                    characterWithAutoFire.SetAutoShootTarget(null);
                }
            }

            if (foundAttackTarget)
            {
                bool canAutoRotate = true;

                if (character is Player player)
                {
                    if (player.mentalStatus == SoldierMentalStatus.Panic || player.mentalStatus == SoldierMentalStatus.FastRetreat || player.HasPathOfType(MovementPathType.PlayerOrder))
                    {
                        canAutoRotate = false;
                    }
                }

                //TODO porad rotuje na attack target i kdyz mu dam prikaz

                if (canAutoRotate)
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
            else
            {
                character.SetAttackTarget(null);

                character.SetMovementAutorotation(true);
                character.SetRotationTarget(null);
            }

            if (anyHatedIsDead)
            {
                foreach (Entity e in character.AggressionPoints.Select(v => v.Key).Where(e => !e.isAlive).ToArray())
                {
                    character.Ai.ResetAggression(e);
                }
            }
        }
        
        RaycastHit2D[] hitsResult = new RaycastHit2D[500];
        
        private bool CanSeeWithoutSurroundingWalls(Character character, Vector3 target)
        {
            Physics2D.queriesHitTriggers = false;

            var hits = Physics2D.LinecastNonAlloc(character.GetPosition(), target, hitsResult, 1 << Utils.UNWALKABLE_LAYER | 1 << Utils.DOOR_LAYER);

            for (int i = 0; i < hits; i++)
            {
                var hit = hitsResult[i];
                if (hit.collider != null && (hit.collider.gameObject == character.gameObject || hit.collider.gameObject == character.parentEntity))
                {
                    continue;
                }
                var hitEntity = hit.collider.gameObject.GetEntityIncludeParent();

                if (hitEntity is Trap || hitEntity is StationaryTrap || character.structureStandingOn == hitEntity)
                {
                    continue;
                }

                if (character.structureStandingOn != null && hitEntity is Wall hitWall)
                {
                    if (character.structureStandingOn is Wall wall && wall.isAlive)
                    {
                        // TODO vzit jen zdi kolmy k targetu
                        if (hitEntity != null && wall.neighbourWalls.Contains(hitWall))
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
