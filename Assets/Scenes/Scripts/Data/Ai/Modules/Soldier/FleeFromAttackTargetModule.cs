using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Structures;
using Assets.Scenes.Scripts.Mono.Entities.Traps;
using Assets.Scenes.Scripts.Util;
using Pathfinding;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Scenes.Scripts.Data.Ai.Modules
{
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

        public FleeFromAttackTargetModule(ref float updateInterval) : base(ref updateInterval)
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

                var knownZombies = characterAi.AggressionPoints.Keys.Count(e => e is Mono.Entities.Characters.Zombie);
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
            if (nextStatusChange < Time.time)
            {
                return true;
            }
            return false;
        }

        private void SetStatus(Player player, BaseAi characterAi, SoldierStatus st)
        {
            if(st == player.status) return;

            if (player.status != SoldierStatus.None && st == SoldierStatus.None)
            {
                player.SetMoveTarget(null);
            }

            player.SetSoldierStatus(st);

            if (st == SoldierStatus.Panic)
            {
                nextStatusChange = Time.time + panicDuration;
            }
            else if (st == SoldierStatus.FastRetreat)
            {
                nextStatusChange = Time.time + fastRetreatDuration;
            }
            else if (st == SoldierStatus.Retreat)
            {
                nextStatusChange = 0; // retreat doesnt last long
            }
            else if (st == SoldierStatus.None)
            {
                nextStatusChange = 0;
            }

            nextPathRecalc = 0;
        }

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
            var player = (Player) character;

            if (character.AttackTarget != null)
            {
                if (CanChangeStatus(player, characterAi))
                {
                    var dist = Utils.DistSqr(character.GetPosition(), character.AttackTarget.GetPosition());
                    if (dist > retreatDistance)
                    {
                        SetStatus(player, characterAi, SoldierStatus.None);
                        return;
                    }

                    if (dist < fastRetreatDistance) // too close - panic run away
                    {
                        if (CalcDoPanic(player, characterAi))
                        {
                            //TODO chance ze jen ztuhne a stoji na miste
                            SetStatus(player, characterAi, SoldierStatus.Panic);
                            Gamesystem.Instance.GamespaceCanvas.AddMessage(player.GetPosition(), "nato seru sori", 1f);
                        }
                        else if(CalcDoFastRetreat(player, characterAi))
                        {
                            SetStatus(player, characterAi, SoldierStatus.FastRetreat);
                            Gamesystem.Instance.GamespaceCanvas.AddMessage(player.GetPosition(), "ustup jaksvin", 1f);
                        }
                    }
                    else // not close enought, but retreat slowly
                    {
                        SetStatus(player, characterAi, SoldierStatus.Retreat);
                    }
                }

                if (player.status == SoldierStatus.Panic || player.status == SoldierStatus.FastRetreat || player.status == SoldierStatus.Retreat)
                {
                    if (nextPathRecalc < Time.time)
                    {
                        int strength = 1000;
                        if(player.status == SoldierStatus.Panic) strength = 6000;
                        if(player.status == SoldierStatus.FastRetreat) strength = 3000;
                        if(player.status == SoldierStatus.Retreat) strength = 3000;

                        FleePath path = FleePath.Construct(character.GetPosition(), character.AttackTarget.GetPosition(), strength);
                        path.aimStrength = 1;
                        path.spread = 1000;
                        nextPathRecalc = Time.time + pathRecalcInterval;

                        character.SetPath(path);
                    }
                }
            }
            else
            {
                SetStatus(player, characterAi, SoldierStatus.None);
            }
        }
    }
}
