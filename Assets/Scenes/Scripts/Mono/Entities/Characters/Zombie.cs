using System.Collections.Generic;
using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Data.Ai;
using Assets.Scenes.Scripts.Data.Ai.Modules;
using Assets.Scenes.Scripts.Extensions;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono.Entities.Characters
{
    public class Zombie : Character
    {
        public float meleeAttackInterval = 1f;

        public Zombie()
        {
            this.Team = Team.Zombies;
            Initialize();
        }

        public override void Start()
        {
            base.Start();
        }

        private void Initialize()
        {
            Ai = new BaseAi();
            Ai.Modules = new List<AiModule>();
            Ai.Modules.Add(new FollowHostileModule());
            Ai.Modules.Add(new AttackHostileModule(meleeAttackInterval));

            Hp = 10;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
        }

        // Update is called once per frame
        public override void Update()
        {
            base.Update();
        }
    }
}
