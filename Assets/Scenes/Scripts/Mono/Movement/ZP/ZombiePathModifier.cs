using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono.Entities;
using Pathfinding;

namespace Assets.Scenes.Scripts.Mono.Movement.ZP
{
    class ZombiePathModifier : MonoModifier
    {
        public Entity entity;

        public override int Order { get; } = 0;

        protected override void Awake()
        {
            entity = GetComponent<Entity>();
        }

        public override void Apply (Path path) 
        {
            if (path.error || path.vectorPath == null || path.vectorPath.Count <= 2) {
                return;
            }


        }
    }
}
