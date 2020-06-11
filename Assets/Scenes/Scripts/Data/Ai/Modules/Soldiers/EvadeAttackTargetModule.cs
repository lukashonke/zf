using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Structures;
using Assets.Scenes.Scripts.Mono.Entities.Traps;
using Assets.Scenes.Scripts.Util;
using UnityEngine;

namespace Assets.Scenes.Scripts.Data.Ai.Modules
{
    [Obsolete]
    public class EvadeAttackTargetModule : AiModule
    {
        public float evadeDistance = 4;
        public float lookAheadDistance = 4;
        public float targetDistPrediction = 20;
        public float targetDistPredictionMult = 20;
        public float target;

        private Vector3 targetPosition;

        public EvadeAttackTargetModule(ref float updateInterval) : base(ref updateInterval)
        {
        }

        public override void OnStart(Character character, BaseAi characterAi)
        {
        }

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
            if (character.attackTarget != null)
            {
                if (Utils.Dist(character.GetPosition(), character.attackTarget.GetPosition()) > evadeDistance)
                {
                    return;
                }

                character.SetMoveTarget(() => Target(character, character.attackTarget));
            }
        }

        // Evade in the opposite direction
        private Vector3 Target(Character character, Entity toEvade)
        {
            // Calculate the current distance to the target and the current speed
            var distance = (toEvade.GetPosition() - character.GetPosition()).magnitude;
            var speed = character.GetSpeed();

            float futurePrediction = 0;
            // Set the future prediction to max prediction if the speed is too small to give an accurate prediction
            if (speed <= distance / targetDistPrediction) {
                futurePrediction = targetDistPrediction;
            } else {
                futurePrediction = (distance / speed) * targetDistPredictionMult; // the prediction should be accurate enough
            }

            // Predict the future by taking the velocity of the target and multiply it by the future prediction
            var prevTargetPosition = targetPosition;
            targetPosition = toEvade.GetPosition();
            var position = targetPosition + (targetPosition - prevTargetPosition) * futurePrediction;

            return character.GetPosition() + (character.GetPosition() - position).normalized * lookAheadDistance;
        }
    }
}
