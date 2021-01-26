using System;
using System.Linq;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Data.Ai.Activities
{
    /// <summary>
    /// Carries a resource to a generic entity
    /// </summary>
    public class CarryResourceToEntityActivity : Activity
    {
        /// <summary>
        /// entity where the resource will be carried to
        /// </summary>
        private Entity targetEntity;

        public CarryResourceToEntityActivity(Entity target)
        {
            this.SetTargetStorageBox(target);
        }

        /// <summary>
        /// sets storage box to carry resources to
        /// </summary>
        public bool SetTargetStorageBox(Entity targetEntity)
        {
            this.targetEntity = targetEntity;
            return true;
        }

        public override bool OnStart(Character character)
        {
            if (character is Worker worker)
            {
                if (worker.carrying.Any())
                {
                    return true;
                }
            }
            return false;
        }

        public override void OnRelease(Character character)
        {
            /*var worker = (Worker) character;
            if (worker.carrying.Any())
            {
                foreach (Entity entity in worker.carrying.ToArray())
                {
                    if (entity is Resource resource)
                    {
                        worker.Drop(resource, Utils.GenerateRandomPositionAround(worker.GetPosition(), 0.25f, 0.15f), null, false);
                    }
                }
            }*/
        }

        public override bool CanUpdate(Character character)
        {
            return character.CanWork();
        }

        public override bool CanTerminate(Character character)
        {
            if (targetEntity == null || !targetEntity.isAlive)
            {
                return true;
            }

            if (character is Worker worker)
            {
                if (!worker.carrying.Any())
                {
                    return true;
                }

                /*if (!worker.CheckIfSafeToWorkAtPosition(targetEntity.GetPosition()))
                {
                    return true;
                }*/
            }
            return false;
        }

        public override int Update(Character character)
        {
            var worker = (Worker) character;
            var workerPosition = character.GetPosition();

            if (Utils.Dist2(workerPosition, targetEntity.GetBoundsPosition(workerPosition)) > 1f)
            {
                Func<Vector3> posFunc = () =>
                {
                    if (targetEntity == null) return worker.GetPosition();
                    return targetEntity.GetPosition();
                };

                character.SetMoveTarget(posFunc, false, Random.Range(0, 1f));
            }
            else
            {
                var toDrop = worker.carrying.ToList();

                foreach (Entity entity in toDrop) // TODO add filter to what can be dropped
                {
                    worker.Drop(entity, targetEntity.GetPosition(), null, true);
                    targetEntity.ReceiveCarryingEntity(entity);
                }

                worker.PlayDropSound();
            }

            return SUCCESS;
        }

        public override void SaveReferences(Character owner)
        {
            //TODO
        }

        public override void RestoreReferences(Character owner)
        {
            //TODO
        }

        public override ActivityType GetActivityType()
        {
            return ActivityType.Work;
        }
    }
}
