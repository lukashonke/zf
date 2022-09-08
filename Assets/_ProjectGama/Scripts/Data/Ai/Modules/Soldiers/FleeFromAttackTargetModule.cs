using System;
using System.Linq;
using _ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Assets._ProjectGama.Scripts.Util;
using Pathfinding;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Soldiers
{
    /// <summary>
    /// Run away 'cleverly' if zombie gets too close.
    /// If zombie is getting close, soldier will start to walk backwards, still able to shoot at target.
    /// If zombie gets very close, soldier will turn and run away. 
    /// If too many zombies are around, soldier might panic and become uncontrollable.
    /// </summary>
    public class FleeFromAttackTargetModule : AiModule
    {
        /// <summary>
        /// time when a next status change can happen
        /// </summary>
        private float nextRetreatStatusChange = 0;

        /// <summary>
        /// how often can a new flee path be calculated
        /// </summary>
        public float pathRecalcInterval = 0.75f;

        /// <summary>
        /// time when a new flee path can be calculated
        /// </summary>
        public float nextPathRecalc = 0;

        /// <summary>
        /// how often can panic be triggered
        /// </summary>
        public float panicCalcInterval = 10f;

        /// <summary>
        /// time when a next panic status change can be trigerred
        /// </summary>
        public float nextPanicCalc = 0;

        /// <summary>
        /// time when a new fast retreat can be triggered
        /// </summary>
        public float nextFastRetreatCalc = 0;

        /// <summary>
        /// how often can fast retreat be triggered
        /// </summary>
        public float fastRetreatCalcInterval = 1f;

        public FleeFromAttackTargetModule(float updateInterval) : base(updateInterval)
        {
        }

        public override void OnStart(Character character)
        {
        }
        
        public override bool CanUpdate(Character character)
        {
            return base.CanUpdate(character) && character.IsDefaultAiState();
        }

        private bool CalcDoPanic(Player player, BaseAi characterAi)
        {
            if (nextPanicCalc < Time.time)
            {
                nextPanicCalc = Time.time + panicCalcInterval;

                var knownZombies = player.AggressionPoints.Keys.Count(e => e is Zombie);
                var chance = player.panicChancePerSingleZombie * knownZombies;

                return Utils.ChanceCheck((int) chance);
            }

            return false;
        }

        private bool CalcDoFastRetreat(Player player, BaseAi characterAi)
        {
            if (!player.CanAutomaticallyRetreat()) return false;

            if (nextFastRetreatCalc < Time.time)
            {
                nextFastRetreatCalc = Time.time + fastRetreatCalcInterval;

                var chance = player.fastRetreatChance;

                return Utils.ChanceCheck((int) chance);
            }

            return false;
        }

        private bool CanChangeStatus(Player player, BaseAi characterAi)
        {
            //if (player.mentalStatus == SoldierMentalStatus.FastRetreat || player.mentalStatus == SoldierMentalStatus.Retreat || player.mentalStatus == SoldierMentalStatus.None)
            if (player.mentalStatus == SoldierMentalStatus.None)
            {
                return true;
            }

            if (nextRetreatStatusChange > Time.time)
            {
                return false;
            }

            return true;
        }

        private void SetMentalStatus(Player player, SoldierMentalStatus st)
        {
            if(st == player.mentalStatus) return;

            if (player.mentalStatus != SoldierMentalStatus.None && st == SoldierMentalStatus.None)
            {
                player.SetMoveTarget(null);
            }

            player.SetMentalStatus(st);

            if (st == SoldierMentalStatus.Panic)
            {
                nextRetreatStatusChange = Time.time + player.panicDuration;
            }
            else if (st == SoldierMentalStatus.FastRetreat)
            {
                nextRetreatStatusChange = Time.time + player.fastRetreatDuration;
            }
            else if (st == SoldierMentalStatus.Retreat)
            {
                if (player.retreatDuration > 0)
                {
                    nextRetreatStatusChange = Time.time + player.retreatDuration;
                }
                else
                {
                    nextRetreatStatusChange = 0; // retreat doesnt last long
                }
            }
            else if (st == SoldierMentalStatus.None)
            {
                nextRetreatStatusChange = 0;
            }

            nextPathRecalc = 0;
        }

        private float GetRetreatDistance(Player player)
        {
            /*if (player.status == SoldierStatus.FastRetreat)
            {
                return retreatDistance * 2;
            }*/

            return player.retreatDistance;
        }

        public override void OnUpdate(Character character)
        {
            var player = (Player) character;

            if (character.attackTarget != null)
            {
                if (CanChangeStatus(player, character.Ai))
                {
                    var dist = Utils.Dist1(character.GetPosition(), character.attackTarget.GetPosition());

                    if (player.CanAutomaticallyRetreat())
                    {
                        if (dist > GetRetreatDistance(player))
                        {
                            if (player.mentalStatus == SoldierMentalStatus.FastRetreat)
                            {
                                SetMentalStatus(player, SoldierMentalStatus.Retreat);
                            }
                            else
                            {
                                SetMentalStatus(player, SoldierMentalStatus.None);
                            }

                            return;
                        }
                    }

                    bool isTooClose = player.fastRetreatDistance > 0 && dist < player.fastRetreatDistance;

                    if (isTooClose) // too close - panic run away
                    {
                        if (player.mentalStatus != SoldierMentalStatus.Panic && CalcDoPanic(player, character.Ai))
                        {
                            //TODO chance ze jen ztuhne a stoji na miste
                            SetMentalStatus(player, SoldierMentalStatus.Panic);
                            Gamesystem.Instance.GamespaceCanvas.AddMessage(player.GetPosition(), "PANIC", 1f);
                        }
                        else if(player.mentalStatus != SoldierMentalStatus.FastRetreat && CalcDoFastRetreat(player, character.Ai))
                        {
                            SetMentalStatus(player, SoldierMentalStatus.FastRetreat);
                            Gamesystem.Instance.GamespaceCanvas.AddMessage(player.GetPosition(), "retreat!", 1f);
                        }
                    }
                    else  // not close enought, but retreat slowly
                    {
                        if (player.CanAutomaticallyRetreat() && player.mentalStatus != SoldierMentalStatus.FastRetreat && player.mentalStatus != SoldierMentalStatus.Retreat)
                        {
                            SetMentalStatus(player, SoldierMentalStatus.Retreat);
                        }
                    }
                }
            }
            else
            {
                if (CanChangeStatus(player, character.Ai))
                {
                    SetMentalStatus(player, SoldierMentalStatus.None);
                }
            }


            if (player.mentalStatus == SoldierMentalStatus.Panic || player.mentalStatus == SoldierMentalStatus.FastRetreat || player.mentalStatus == SoldierMentalStatus.Retreat)
            {
                if (nextPathRecalc < Time.time)
                {
                    var start = character.GetPosition();

                    bool fleeing = false;

                    if (player.fleeTowardsSafeZone)
                    {
                        var safeZone = Utils.GetPlayerSafeZone(player);

                        if (safeZone != null)
                        {
                            character.SetMoveTarget(() => safeZone.Value);
                            nextPathRecalc = Time.time + pathRecalcInterval;
                        }

                        fleeing = true;
                    }

                    if(!fleeing)
                    {
                        var targets = character.AggressionPoints.Select(s => s.Key).Where(s => s != null);
                        var vectors = targets.Select(t => start - t.GetPosition()).Select(v => v * (1 / v.sqrMagnitude)).ToList();

                        Vector3 finalVector = vectors[0];

                        foreach (Vector3 vector in vectors.Skip(1))
                        {
                            finalVector += vector;
                        }

                        //TODO zlepsit ... vojak se hejbe divne a obcas kdyz nema kam, tak na ne nabehne stejne. Pridat nejakou penalty na pathfinding?

                        int strength = 1000;
                        if(player.mentalStatus == SoldierMentalStatus.Panic) strength = 6000;
                        if(player.mentalStatus == SoldierMentalStatus.FastRetreat) strength = 6000;
                        if(player.mentalStatus == SoldierMentalStatus.Retreat) strength = 3500;

                        Func<Path> pathFunc = () =>
                        {
                            FleePath path = FleePath.Construct(character.GetPosition(), finalVector, strength);
                            path.aimStrength = 1;
                            path.spread = 1000;

                            path.aim = (finalVector.normalized * 100);
                            path.traversalProvider = Gamesystem.Instance.playerTraversalProvider;

                            nextPathRecalc = Time.time + pathRecalcInterval;
                            return path;
                        };

                        character.SetPath(pathFunc);
                    }
                }
            }
        }
    }
}
