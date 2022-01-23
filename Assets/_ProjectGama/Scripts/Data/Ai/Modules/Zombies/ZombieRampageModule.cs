using System;
using System.Linq;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Zombies
{
//    /// <summary>
//    /// if zombie has an attack target but cannot get close to it, this module makes him go Rampage = attack randomly nearby walls, traps, etc.
//    /// </summary>
//    public class ZombieRampageModule : AiModule
//    {
//        //TODO add comments and clean up the code
//
//        private float rampageDistRandomizer = 1f;
//
//        private float noActionDuration;
//        private float rampageStatusPercent;
//        private float rampageDecreaseRatePerUpdate = 0.1f;
//
//        private bool canStartRampage;
//        private Vector3? savedTargetPosition;
//        private float savedTime;
//        private float? savedDistance;
//
//        public ZombieRampageModule(float updateInterval) : base(updateInterval)
//        {
//            ResetRampage();
//        }
//        
//        public override bool CanUpdate(Character character)
//        {
//            return base.CanUpdate(character) && character.IsDefaultAiState();
//        }
//
//        private void ResetRampage()
//        {
//            noActionDuration = 0f;
//            savedTargetPosition = null;
//            savedDistance = null;
//            savedTime = 0f;
//            canStartRampage = false;
//            rampageStatusPercent = 0f;
//        }
//
//        private void UpdateZombieRampageStatus(Zombie zombie)
//        {
//            zombie.SetRampagePercent(rampageStatusPercent);
//
//
//            if (zombie.renderer != null)
//            {
//                zombie.renderer.color = new Color(1-zombie.rampagePercent, 1, 1-zombie.rampagePercent);
//            }
//
//            if (zombie.rampagePercent == 0)
//            {
//                zombie.ResetRampage();
//            }
//        }
//
//        public override void OnKill(Character character, Entity target)
//        {
//            base.OnKill(character, target);
//        }
//
//        public override void OnUpdate(Character character)
//        {
//            var zombie = (Zombie) character;
//
//            // rampage was reset by something externally
//            if (rampageStatusPercent > 0 && zombie.rampagePercent == 0)
//            {
//                ResetRampage();
//                UpdateZombieRampageStatus((Zombie)character);
//                return;
//            }
//
//            Vector3? target = character.attackTarget?.GetPosition()
//                              ?? character.lastHeardSound;
//
//            if (target != null)
//            {
//                if (canStartRampage)
//                {
//                    var distanceToPreviouslySaved = Utils.Dist1(zombie.GetPosition(), savedTargetPosition.Value);
//
//                    float movedByDistance = savedDistance.Value - distanceToPreviouslySaved;
//
//                    if (movedByDistance > zombie.howMuchCloserPerTickToNotRampage)
//                    {
//                        // moved closer - no rampaging
//                        noActionDuration = 0f;
//                        rampageStatusPercent = Math.Max(0f, rampageStatusPercent - rampageDecreaseRatePerUpdate);
//                    }
//                    else
//                    {
//                        noActionDuration += Time.time - savedTime;
//                        rampageStatusPercent = Math.Min(1f, noActionDuration / zombie.rampageThresholdSeconds);
//                    }
//
//                    UpdateZombieRampageStatus(zombie);
//                }
//
//                //Debug.Log(rampageStatusPercent);
//
//                var currentDistance = Utils.Dist1(zombie.GetPosition(), target.Value);
//
//                savedDistance = currentDistance;
//                savedTargetPosition = target.Value;
//                savedTime = Time.time;
//
//                if (!canStartRampage)
//                {
//                    canStartRampage = true;
//                }
//            }
//            else
//            {
//                if (canStartRampage)
//                {
//                    // lost attack target
//                    ResetRampage();
//                    UpdateZombieRampageStatus(zombie);
//                }
//            }
//
//            if (noActionDuration > zombie.rampageThresholdSeconds)
//            {
//                DoRampage(target, zombie, zombie.Ai);
//            }
//        }
//
//        private void DoRampage(Vector3? target, Zombie zombie, BaseAi characterAi)
//        {
//            if (zombie.isRampaging || target == null)
//            {
//                return;
//            }
//
//            zombie.isRampaging = true;
//
//            zombie.rampagePercent = 100;
//
//            /*if (zombie.canRampageClimbWalls)
//            {
//                var linecasts = Utils.LinecastAll(zombie.GetPosition(), zombie.attackTarget.GetPosition(), false).Select(c => new PotentialTarget(c.transform.gameObject, c.collider, c.distance * c.distance, rampageDistRandomizer, c.transform.gameObject.GetEntity()?.attackers.Count ?? 0));
//                var areaCasts = Utils.OverlapCircleAll(zombie.GetPosition(), rampageCircleRadius, false).Select(c =>
//                    new PotentialTarget(c.gameObject, c.GetComponent<Collider2D>(), Utils.Dist(zombie.GetPosition(), c.transform.position), rampageDistRandomizer, c.gameObject.GetEntity()?.attackers?.Count ?? 0));
//
//                //TODO select closest wall
//            }
//            else
//            {*/
//                var linecasts = Utils.LinecastAll(zombie.GetPosition(), target.Value, false).Select(c => new ZombieRampagePotentialTarget(c.transform.gameObject, c.collider, c.distance * c.distance, rampageDistRandomizer, c.transform.gameObject.GetEntity()?.attackersCount ?? 0));
//                var areaCasts = Utils.OverlapCircleAll(zombie.GetPosition(), zombie.rampageCircleRadius, false).Select(c =>
//                    new ZombieRampagePotentialTarget(c.gameObject, c.GetComponent<Collider2D>(), Utils.Dist2(zombie.GetPosition(), c.transform.position), rampageDistRandomizer, c.gameObject.GetEntity()?.attackersCount ?? 0));
//
//                //var potentialTargets = linecasts.Union(areaCasts).OrderByDescending(c => c.attackPriority).ThenBy(c => c.currentAttackers).ThenBy(c => c.distance).ToArray();
//                var potentialTargets = linecasts.Union(areaCasts).ToArray();
//
//                var foundTarget = FindRampageMeleeDistanceTarget(potentialTargets, zombie, characterAi, false, true);
//
//                // no target in melee distance, find surrounding targets
//                if (!foundTarget)
//                {
//                    foundTarget = FindRampageTarget(potentialTargets, zombie, characterAi, true, true);
//                }
//
//                // found no target in direct LoS, check for around targets
//                if (!foundTarget)
//                {
//                    foundTarget = FindRampageTarget(potentialTargets, zombie, characterAi, false, true);
//                }
//
//                if (!foundTarget)
//                {
//                    Debug.LogWarning($"No rampage target found");
//                }
//            //}
//
//            
//        }
//
//        private bool FindRampageMeleeDistanceTarget(ZombieRampagePotentialTarget[] casts, Zombie zombie, BaseAi characterAi, bool onlySeen, bool onlyIfCanReachByFoot)
//        {
//            Entity target = null;
//
//            var zombiePos = zombie.GetPosition();
//
//            // try to find first target in melee distance
//            foreach (var cast in casts.OrderBy(c => c.distance))
//            {
//                if (cast.collider.gameObject == zombie.gameObject) continue;
//                var potentialTargetEntity = cast.collider.gameObject.GetEntity();
//                if (potentialTargetEntity == null) continue;
//
//                if (!potentialTargetEntity.IsFriendly(zombie) // cant attack friendly
//                    && potentialTargetEntity != zombie.attackTarget // cant rampage attack actual target
//                    && (!onlySeen || Utils.CanSeeExcept(zombie.gameObject, potentialTargetEntity.gameObject)) // dont have to see it
//                    && (!onlyIfCanReachByFoot || Utils.CanReachTileFromSide(zombiePos, potentialTargetEntity.GetPosition()))
//                )
//                {
//                    var dist = Utils.Dist1(zombiePos, potentialTargetEntity.GetBoundsPosition(zombiePos));
//
//                    if (dist <= zombie.meleeDistance)
//                    {
//                        target = potentialTargetEntity;
//                        break;
//                    }
//
//                    if (dist > zombie.meleeDistance)
//                    {
//                        break;
//                    }
//                }
//            }
//
//            if (target != null)
//            {
//                Gamesystem.Instance.GamespaceCanvas.AddMessage(zombie.GetPosition(), "Aaaaaay!!", 1f);
//
//                if (zombie.canRampageClimbWalls && target is Wall)
//                {
//                    zombie.AttemptClimbWall(target);
//                }
//                else if(zombie.canRampageDestroy)
//                {
//                    RampageAttack(zombie, target, characterAi);
//                }
//
//                Debug.DrawLine(zombiePos, target.GetPosition(), Color.blue, 2f);
//
//                return true;
//            }
//
//            return false;
//        }
//
//        private void RampageAttack(Zombie zombie, Entity target, BaseAi characterAi)
//        {
//            //target.GetComponent<SpriteRenderer>().color = Color.gray;
//
//            var mostHated = characterAi.GetMostHatedEntity();
//            int aggroToAdd = Math.Max(zombie.minRampageAggroToAdd, mostHated.Key != null ? mostHated.Value * 2 : zombie.minRampageAggroToAdd);
//
//            characterAi.AddRampageAttackTarget(target);
//            characterAi.AddAggression(target, aggroToAdd, aggroToAdd);
//        }
//
//        private bool FindRampageTarget(ZombieRampagePotentialTarget[] casts, Zombie zombie, BaseAi characterAi, bool onlySeen, bool onlyIfCanReachByFoot)
//        {
//            casts = casts.OrderByDescending(c => c.attackPriority).ThenBy(c => c.currentAttackers)
//                .ThenBy(c => c.distance).ToArray();
//
//            var zombiePos = zombie.GetPosition();
//
//            foreach (ZombieRampagePotentialTarget cast in casts)
//            {
//                if (cast.collider.gameObject == zombie.gameObject) continue;
//
//                var potentialTargetEntity = cast.collider.gameObject.GetEntity();
//                if (potentialTargetEntity == null) continue;
//
//                if (!potentialTargetEntity.IsFriendly(zombie) // cant attack friendly
//                    && potentialTargetEntity != zombie.attackTarget // cant rampage attack actual target
//                    && (!onlySeen || Utils.CanSeeExcept(zombie.gameObject, potentialTargetEntity.gameObject)) // dont have to see it
//                    && (!onlyIfCanReachByFoot || Utils.CanReachTileFromSide(zombiePos, potentialTargetEntity.GetPosition()))
//                    )  // must see the target
//                {
//                    Gamesystem.Instance.GamespaceCanvas.AddMessage(zombie.GetPosition(), "Aaaaaa!!", 1f);
//
//                    if (zombie.canRampageClimbWalls && potentialTargetEntity is Wall)
//                    {
//                        zombie.AttemptClimbWall(potentialTargetEntity);
//                    }
//                    else
//                    {
//                        RampageAttack(zombie, potentialTargetEntity, characterAi);
//                    }
//                    
//                    Debug.DrawLine(zombiePos, potentialTargetEntity.GetPosition(), Color.red, 2f);
//
//                    return true;
//                }
//            }
//
//            return false;
//        }
//
//        public override void OnStart(Character character)
//        {
//            var zombie = character as Zombie;
//            if (zombie == null)
//            {
//                throw new Exception($"This module can be used on Zombies only");
//            }
//
//            //character.StartCoroutine(DebugRampge(zombie , characterAi));
//        }
//    }
}
