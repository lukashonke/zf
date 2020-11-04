using System;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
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
        /// distance between soldier and his attack target when soldier will start retreating (he will slowly walk backwards, still shooting at target)
        /// </summary>
        public float retreatDistance = 3;

        /// <summary>
        /// distance between soldier and his attack target when soldier will start retreating QUICKLY (means he will turn around and run away)
        /// </summary>
        public float fastRetreatDistance = 1.5f;

        /// <summary>
        /// time when a next status change can happen
        /// </summary>
        private float nextRetreatStatusChange = 0;

        /// <summary>
        /// if panic is triggered, how long will it last
        /// </summary>
        private float panicDuration = 10f;

        /// <summary>
        /// how long does a fast retreat (run away) take
        /// </summary>
        private float fastRetreatDuration = 3f;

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
            if (player.mentalStatus == SoldierMentalStatus.FastRetreat || player.mentalStatus == SoldierMentalStatus.Retreat || player.mentalStatus == SoldierMentalStatus.None)
            {
                return true;
            }

            if (nextRetreatStatusChange < Time.time)
            {
                return true;
            }
            return false;
        }

        private void SetStatus(Player player, SoldierMentalStatus st)
        {
            if(st == player.mentalStatus) return;

            if (player.mentalStatus != SoldierMentalStatus.None && st == SoldierMentalStatus.None)
            {
                player.SetMoveTarget(null);
            }

            player.SetSoldierStatus(st);

            if (st == SoldierMentalStatus.Panic)
            {
                nextRetreatStatusChange = Time.time + panicDuration;
            }
            else if (st == SoldierMentalStatus.FastRetreat)
            {
                nextRetreatStatusChange = Time.time + fastRetreatDuration;
            }
            else if (st == SoldierMentalStatus.Retreat)
            {
                nextRetreatStatusChange = 0; // retreat doesnt last long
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

            return retreatDistance;
        }

        public override void OnUpdate(Character character)
        {
            var player = (Player) character;

            if (character.attackTarget != null)
            {
                if (CanChangeStatus(player, character.Ai))
                {
                    var dist = Utils.Dist1(character.GetPosition(), character.attackTarget.GetPosition());
                    if (dist > GetRetreatDistance(player))
                    {
                        if (player.mentalStatus == SoldierMentalStatus.FastRetreat)
                        {
                            SetStatus(player, SoldierMentalStatus.Retreat);
                        }
                        else
                        {
                            SetStatus(player, SoldierMentalStatus.None);
                        }

                        return;
                    }

                    if (dist < fastRetreatDistance) // too close - panic run away
                    {
                        if (player.mentalStatus != SoldierMentalStatus.Panic && CalcDoPanic(player, character.Ai))
                        {
                            //TODO chance ze jen ztuhne a stoji na miste
                            SetStatus(player, SoldierMentalStatus.Panic);
                            player.OnRetreat(true);
                            Gamesystem.Instance.GamespaceCanvas.AddMessage(player.GetPosition(), "PANIC", 1f);
                        }
                        else if(player.mentalStatus != SoldierMentalStatus.FastRetreat && CalcDoFastRetreat(player, character.Ai))
                        {
                            SetStatus(player, SoldierMentalStatus.FastRetreat);
                            player.OnRetreat(false);
                            Gamesystem.Instance.GamespaceCanvas.AddMessage(player.GetPosition(), "retreat!", 1f);
                        }
                    }
                    else  // not close enought, but retreat slowly
                    {
                        if (player.mentalStatus != SoldierMentalStatus.FastRetreat && player.mentalStatus != SoldierMentalStatus.Retreat)
                        {
                            SetStatus(player, SoldierMentalStatus.Retreat);
                        }
                    }
                }

                if (player.mentalStatus == SoldierMentalStatus.Panic || player.mentalStatus == SoldierMentalStatus.FastRetreat || player.mentalStatus == SoldierMentalStatus.Retreat)
                {
                    if (nextPathRecalc < Time.time)
                    {
                        int strength = 1000;
                        if(player.mentalStatus == SoldierMentalStatus.Panic) strength = 6000;
                        if(player.mentalStatus == SoldierMentalStatus.FastRetreat) strength = 6000;
                        if(player.mentalStatus == SoldierMentalStatus.Retreat) strength = 3500;

                        var start = character.GetPosition();
                        var targets = character.AggressionPoints.Select(s => s.Key).Where(s => s != null);
                        var vectors = targets.Select(t => start - t.GetPosition()).Select(v => v * (1/v.sqrMagnitude)).ToList();

                        Vector3 finalVector = vectors[0];

                        foreach (Vector3 vector in vectors.Skip(1))
                        {
                            finalVector += vector;
                        }

                        //TODO zlepsit ... vojak se hejbe divne a obcas kdyz nema kam, tak na ne nabehne stejne. Pridat nejakou penalty na pathfinding?

                        Func<Path> pathFunc = () =>
                        {
                            FleePath path = FleePath.Construct(character.GetPosition(), finalVector, strength);
                            path.aimStrength = 1;
                            path.spread = 1000;

                            path.aim = (finalVector.normalized * 100);
                            path.traversalProvider = Gamesystem.Instance.SoldierTraversalProvider;

                            nextPathRecalc = Time.time + pathRecalcInterval;
                            return path;
                        };

                        character.SetPath(pathFunc);
                    }
                }
            }
            else
            {
                SetStatus(player, SoldierMentalStatus.None);
            }
        }
    }
}
