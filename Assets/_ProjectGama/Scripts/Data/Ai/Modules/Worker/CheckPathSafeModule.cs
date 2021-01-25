using System.Net.Configuration;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;
using JetBrains.Annotations;
using Pathfinding;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Worker
{
    /// <summary>
    /// if a targeted resource is nearby, harvest it
    /// </summary>
    public class CheckPathSafeModule : AiModule
    {
        public CheckPathSafeModule(float updateInterval) : base(updateInterval)
        {
        }

        public override void OnStart(Character character)
        {
        }

        public override void OnUpdate(Character character)
        {
            var worker = (Mono.Entities.Characters.Worker) character;

            if (!worker.IsAvoidingDangerousAreas()) return;

            worker.CheckPathSafe();
        }
    }
}
