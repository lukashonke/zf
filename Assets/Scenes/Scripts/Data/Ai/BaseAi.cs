using System;
using System.Collections.Generic;
using Assets.Scenes.Scripts.Data.Ai.Modules;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using UnityEngine;

namespace Assets.Scenes.Scripts.Data.Ai
{
    [Serializable]
    public class BaseAi
    {
        public Entity AttackTarget;
        public Vector3? MoveTarget;

        public List<AiModule> Modules;

        public void OnStart(Character character)
        {
            if (Modules == null) return;

            foreach (AiModule module in Modules)
            {
                module.OnStart(character, this);
            }
        }

        public void OnUpdate(Character character)
        {
            if (Modules == null) return;

            foreach (AiModule module in Modules)
            {
                module.OnUpdate(character, this);
            }
        }
    }
}
