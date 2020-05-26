using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Data.Ai;
using Assets.Scenes.Scripts.Data.Ai.Modules;
using Assets.Scenes.Scripts.Data.Ai.Modules.Other;
using Assets.Scenes.Scripts.Data.Ai.Modules.Zombie;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Util;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono.Entities.Characters
{
    public class Zombie : Character
    {
        public float meleeAttackInterval = 1f;
        public float aiUpdateInterval = 0.5f;
        public float visibilityRange = 5f;
        public float aggressionReduceInterval = 2f;

        public float howMuchCloserPerTickToNotRampage = 0.25f;
        public float rampageCircleRadius = 9;
        public int minRampageAggroToAdd = 30;

        public float rampageThresholdSeconds = 10f;

        public bool isRampaging = false;

        public List<ActionHistory> actionHistory = new List<ActionHistory>();

        public Zombie()
        {
            this.Team = Team.Zombies;
            Initialize();
        }

        public override void Start()
        {
            base.Start();

            Gamesystem.Instance.zombies.Add(this);
        }

        public override void OnKill(Entity target)
        {
            base.OnKill(target);

            if (isRampaging)
            {
                isRampaging = false;
                actionHistory.Clear();
            }
        }

        public override void OnDealDamage(Entity targetEntity, int damage)
        {
            base.OnDealDamage(targetEntity, damage);

            actionHistory.Add(new ActionHistory
            {
                Time = Time.time,
                ActionType = ActionType.DealDamage
            });
        }

        private void Initialize()
        {
            Ai = new BaseAi(aggressionReduceInterval);
            Ai.Modules = new List<AiModule>();
            Ai.Modules.Add(new HateSeenEnemyModule(aiUpdateInterval, visibilityRange));
            Ai.Modules.Add(new FollowMostHatedModule(aiUpdateInterval));
            Ai.Modules.Add(new MeleeAttackModule(aiUpdateInterval, meleeAttackInterval));
            Ai.Modules.Add(new ZombieRampageModule(1f, rampageThresholdSeconds, howMuchCloserPerTickToNotRampage, rampageCircleRadius, minRampageAggroToAdd));
            Ai.Modules.Add(new WanderModule(aiUpdateInterval));
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
        }

        // Update is called once per frame
        public override void Update()
        {
            base.Update();

            /*if (Ai.AttackTarget != null)
            {
                Ai.AttackTarget.GetBoundsPosition(this.GetPosition());
            }*/
        }

        public override void DeleteMe()
        {
            base.DeleteMe();

            Gamesystem.Instance.zombies.Remove(this);
        }

        public override void DrawContextMenuActions()
        {
            base.DrawContextMenuActions();

            GUILayout.TextArea($"IsRampaging: " + isRampaging);
        }
    }
}
