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
    /// Run away 'cleverly' if zombie gets too close
    /// </summary>
    public class FleeFromAttackTargetModule : AiModule
    {
        public float retreatDistance = 3;
        public float fastRetreatDistance = 1.5f;

        private float nextStatusChange = 0;

        private float panicDuration = 10f;
        private float fastRetreatDuration = 3f;

        public float nextPathRecalc = 0;
        public float pathRecalcInterval = 0.75f;

        public float nextPanicCalc = 0;
        public float panicCalcInterval = 10f;
        public float nextFastRetreatCalc = 0;
        public float fastRetreatCalcInterval = 1f;

        public FleeFromAttackTargetModule(float updateInterval) : base(updateInterval)
        {
        }

        public override void OnStart(Character character, BaseAi characterAi)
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

            if (nextStatusChange < Time.time)
            {
                return true;
            }
            return false;
        }

        private void SetStatus(Player player, BaseAi characterAi, SoldierMentalStatus st)
        {
            if(st == player.mentalStatus) return;

            if (player.mentalStatus != SoldierMentalStatus.None && st == SoldierMentalStatus.None)
            {
                player.SetMoveTarget(null);
            }

            player.SetSoldierStatus(st);

            if (st == SoldierMentalStatus.Panic)
            {
                nextStatusChange = Time.time + panicDuration;
            }
            else if (st == SoldierMentalStatus.FastRetreat)
            {
                nextStatusChange = Time.time + fastRetreatDuration;
            }
            else if (st == SoldierMentalStatus.Retreat)
            {
                nextStatusChange = 0; // retreat doesnt last long
            }
            else if (st == SoldierMentalStatus.None)
            {
                nextStatusChange = 0;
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

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
            var player = (Player) character;

            if (character.attackTarget != null)
            {
                if (CanChangeStatus(player, characterAi))
                {
                    var dist = Utils.Dist1(character.GetPosition(), character.attackTarget.GetPosition());
                    if (dist > GetRetreatDistance(player))
                    {
                        if (player.mentalStatus == SoldierMentalStatus.FastRetreat)
                        {
                            SetStatus(player, characterAi, SoldierMentalStatus.Retreat);
                        }
                        else
                        {
                            SetStatus(player, characterAi, SoldierMentalStatus.None);
                        }

                        return;
                    }

                    if (dist < fastRetreatDistance) // too close - panic run away
                    {
                        if (player.mentalStatus != SoldierMentalStatus.Panic && CalcDoPanic(player, characterAi))
                        {
                            //TODO chance ze jen ztuhne a stoji na miste
                            SetStatus(player, characterAi, SoldierMentalStatus.Panic);
                            player.OnRetreat(true);
                            Gamesystem.Instance.GamespaceCanvas.AddMessage(player.GetPosition(), "PANIC", 1f);
                        }
                        else if(player.mentalStatus != SoldierMentalStatus.FastRetreat && CalcDoFastRetreat(player, characterAi))
                        {
                            SetStatus(player, characterAi, SoldierMentalStatus.FastRetreat);
                            player.OnRetreat(false);
                            Gamesystem.Instance.GamespaceCanvas.AddMessage(player.GetPosition(), "retreat!", 1f);
                        }
                    }
                    else  // not close enought, but retreat slowly
                    {
                        if (player.mentalStatus != SoldierMentalStatus.FastRetreat && player.mentalStatus != SoldierMentalStatus.Retreat)
                        {
                            SetStatus(player, characterAi, SoldierMentalStatus.Retreat);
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
                SetStatus(player, characterAi, SoldierMentalStatus.None);
            }
        }
    }
}
