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
        
        public override bool CanUpdate(Character character)
        {
            return base.CanUpdate(character) && character.IsDefaultAiState();
        }

        private static NNConstraint safeNodeConstraint = new NNConstraint()
        {
            constrainDanger = true,
            constrainDangerValue = false,
            constrainTags = true,
            tags = 1 << 0
        };

        public override void OnUpdate(Character character)
        {
            var worker = (Mono.Entities.Characters.Worker) character;

            if (!worker.IsTryingToAvoidPathsToDangerousAreas())
            {
                worker.isCurrentlyGettingAwayFromDangerousArea = false;
                return;
            }

            if (worker.IsInDangerousPosition() && worker.mentalStatus != SoldierMentalStatus.Panic)
            {
                var nearestSafeNode = AstarPath.active.GetNearest(worker.GetPosition(), safeNodeConstraint);
                if (nearestSafeNode.node is GridNode node)
                {
                    worker.isCurrentlyGettingAwayFromDangerousArea = true;
                    worker.SetMoveTarget(() => (Vector3) node.position, true);
                }
                else
                {
                    worker.isCurrentlyGettingAwayFromDangerousArea = false;
                }
            }
            else
            {
                worker.isCurrentlyGettingAwayFromDangerousArea = false;
            }

            worker.CheckCurrentPathIsSafe();
        }
    }
}
