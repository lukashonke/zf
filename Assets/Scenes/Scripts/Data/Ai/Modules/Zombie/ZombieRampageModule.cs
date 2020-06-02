
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Util;
using UnityEngine;

namespace Assets.Scenes.Scripts.Data.Ai.Modules.Zombie
{
    public class ZombieRampageModule : AiModule
    {
        private float rampageThresholdSeconds;
        private float howMuchCloserPerTickToNotRampage;
        private float rampageCircleRadius;
        private int minRampageAggroToAdd;
        private float rampageDistRandomizer = 1f;

        private float noActionDuration;

        private bool canStartRampage;
        private Vector3? savedTargetPosition;
        private float savedTime;
        private float? savedDistance;

        public ZombieRampageModule(ref float updateInterval, ref float rampageThresholdSeconds, ref float howMuchCloserPerTickToNotRampage, ref float rampageCircleRadius, ref int minRampageAggroToAdd) : base(ref updateInterval)
        {
            this.rampageThresholdSeconds = rampageThresholdSeconds;
            this.howMuchCloserPerTickToNotRampage = howMuchCloserPerTickToNotRampage;
            this.rampageCircleRadius = rampageCircleRadius;
            this.minRampageAggroToAdd = minRampageAggroToAdd;

            ResetRampage();
        }

        private void ResetRampage()
        {
            noActionDuration = 0f;
            savedTargetPosition = null;
            savedDistance = null;
            savedTime = 0f;
            canStartRampage = false;
        }

        public override void OnAttack(Character character, BaseAi characterAi, Entity target, int damage)
        {
            base.OnAttack(character, characterAi, target, damage);

            //TODO call this from AI

            ResetRampage();
        }

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
            var zombie = character as Mono.Entities.Characters.Zombie;
            if (zombie == null)
            {
                return;
            }

            if (character.AttackTarget != null)
            {
                if (canStartRampage)
                {
                    var distanceToPreviouslySaved = Utils.DistSqr(zombie.GetPosition(), savedTargetPosition.Value);

                    float movedByDistance = savedDistance.Value - distanceToPreviouslySaved;

                    if (movedByDistance > howMuchCloserPerTickToNotRampage)
                    {
                        // moved closer - no rampaging
                        noActionDuration = 0f;
                    }
                    else
                    {
                        noActionDuration += Time.time - savedTime;
                    }
                }

                var percentRampage = (noActionDuration / rampageThresholdSeconds);
                
                if (zombie.isRampaging) percentRampage = 1;

                zombie.GetComponent<SpriteRenderer>().color = new Color(1-percentRampage, 1, 1-percentRampage);

                var currentDistance = Utils.DistSqr(zombie.GetPosition(), character.AttackTarget.GetPosition());

                savedDistance = currentDistance;
                savedTargetPosition = character.AttackTarget.GetPosition();
                savedTime = Time.time;

                if (!canStartRampage)
                {
                    canStartRampage = true;
                }
            }
            else
            {
                if (canStartRampage)
                {
                    // lost attack target
                    ResetRampage();
                }
            }

            if (noActionDuration > rampageThresholdSeconds)
            {
                DoRampage(zombie, characterAi);
            }
        }

        private void DoRampage(Mono.Entities.Characters.Zombie zombie, BaseAi characterAi)
        {
            if (zombie.isRampaging)
            {
                return;
            }

            zombie.isRampaging = true;

            var linecasts = Utils.LinecastAll(zombie.GetPosition(), zombie.AttackTarget.GetPosition(), false).Select(c => new PotentialTarget(c.transform.gameObject, c.collider, c.distance * c.distance, rampageDistRandomizer, c.transform.gameObject.GetEntity()?.attackers.Count ?? 0));

            var areaCasts = Utils.OverlapCircleAll(zombie.GetPosition(), rampageCircleRadius, false).Select(c =>
                new PotentialTarget(c.gameObject, c.GetComponent<Collider2D>(), Utils.Dist(zombie.GetPosition(), c.transform.position), rampageDistRandomizer, c.gameObject.GetEntity()?.attackers?.Count ?? 0));

            var potentialTargets = linecasts.Union(areaCasts).OrderByDescending(c => c.attackPriority).ThenBy(c => c.currentAttackers).ThenBy(c => c.distance).ToArray();

            var foundTarget = FindRampageTarget(potentialTargets, zombie, characterAi);

            // found no target in direct LoS, check for around targets
            if (!foundTarget)
            {
                // further scanning?
            }
        }

        private bool FindRampageTarget(PotentialTarget[] casts, Mono.Entities.Characters.Zombie zombie, BaseAi characterAi)
        {
            foreach (var cast in casts)
            {
                if (cast.collider.gameObject == zombie.gameObject) continue;
                var entity = cast.collider.gameObject.GetEntity();
                if (entity == null) continue;


                if (Utils.CanSeeExcept(zombie.gameObject, entity.gameObject))
                {
                    entity.gameObject.GetComponent<SpriteRenderer>().color = Color.yellow;
                }
            }

            foreach (PotentialTarget cast in casts)
            {
                if (cast.collider.gameObject == zombie.gameObject) continue;

                var entity = cast.collider.gameObject.GetEntity();
                if (entity == null) continue;

                if (!entity.IsFriendly(zombie) // cant attack friendly
                    && entity != zombie.AttackTarget // cant rampage attack actual target
                    && Utils.CanSeeExcept(zombie.gameObject, entity.gameObject) // dont have to see it // TODO bug utoci i na zdi ZA zdí
                    )  // must see the target
                {
                    Gamesystem.Instance.GamespaceCanvas.AddMessage(zombie.GetPosition(), "Aaaaaa!!", 1f);

                    entity.GetComponent<SpriteRenderer>().color = Color.gray;

                    var mostHated = characterAi.GetMostHatedEntity();

                    int aggroToAdd = Math.Max(minRampageAggroToAdd, mostHated.Key != null ? mostHated.Value * 2 : 30);

                    characterAi.AddAggression(entity, aggroToAdd, aggroToAdd);

                    return true;
                }
            }

            return false;
        }

        public override void OnStart(Character character, BaseAi characterAi)
        {
            var zombie = character as Mono.Entities.Characters.Zombie;
            if (zombie == null)
            {
                throw new Exception($"This module can be used on Zombies only");
            }

            //character.StartCoroutine(DebugRampge(zombie , characterAi));
        }
    }
}
