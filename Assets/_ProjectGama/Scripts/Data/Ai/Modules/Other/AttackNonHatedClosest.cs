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
    public class AttackNonHatedClosest : AiModule
    {
        /// <summary>
        /// how far this entity can see enemies to hate them
        /// </summary>
        public float visibilityRange;

        private readonly bool setRotationTarget;
        private readonly Func<bool> canRun;

        public AttackNonHatedClosest(float updateInterval, float visibilityRange, bool setRotationTarget, Func<bool> canRun) : base(updateInterval)
        {
            this.visibilityRange = visibilityRange;
            this.setRotationTarget = setRotationTarget;
            this.canRun = canRun;
        }

        public override void OnStart(Character character)
        {
        }

        private List<Entity> targets = new List<Entity>();

        public override void OnUpdate(Character character)
        {
            if (!canRun())
            {
                return;
            }

            targets.Clear();

            //TODO to nonAlloc
            var collliders = Physics2D.OverlapCircleAll(character.GetPosition(), visibilityRange);

            foreach (Collider2D colllider in collliders)
            {
                if (colllider.gameObject == null)
                {
                    continue;
                }

                Entity targetEntity = colllider.gameObject.GetEntity();

                if (targetEntity == null 
                    || targetEntity == character 
                    || !targetEntity.isAlive 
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

                if (!CanSeeWithoutSurroundingWalls(character, targetEntity.GetPosition()))
                {
                    continue;
                }

                targets.Add(targetEntity);
            }

            var pos = character.GetPosition();

            var nearby = targets
                .OrderBy(c => Utils.Dist2(pos, c.GetBoundsPosition(character.GetPosition())))
                .FirstOrDefault();

            if (nearby != null)
            {
                character.SetAttackTarget(nearby);

                if (setRotationTarget)
                {
                    character.SetMovementAutorotation(false);
                    character.SetRotationTarget(nearby.GetPosition());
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

            var hits = Physics2D.LinecastNonAlloc(character.GetPosition(), target, hitsResult, 1 << Utils.UNWALKABLE_LAYER | 1 << Utils.DOOR_LAYER);

            for (int i = 0; i < hits; i++)
            {
                var hit = hitsResult[i];
                if (hit.collider != null && (hit.collider.gameObject == character.gameObject || hit.collider.gameObject == character.parentEntity))
                {
                    continue;;
                }
                else
                {
                    return false;
                }
            }

            Physics2D.queriesHitTriggers = true;

            return true;
        }
    }
}
