using System;
using System.CodeDom;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Scenarios;
using Assets._ProjectGama.Scripts.Util;
using Pathfinding;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Zombies
{
    /// <summary>
    /// used by zombie leaders. This zombie can order other zombies to attack something.
    /// </summary>
    public class ScriptedAiModule : AiModule
    {
        public ScriptedAiModule(float updateInterval) : base(updateInterval)
        {
        }

        public override void OnStart(Character character)
        {
        }
        
        public override bool CanUpdate(Character character)
        {
            if (character is Zombie z && !z.IsScriptedAiModuleAllowed()) return false;
            
            return base.CanUpdate(character) && character.IsDefaultAiState();
        }

        public override void OnUpdate(Character character)
        {
            var zombie = (Zombie) character;

            //TODO hasMoveTarget = cesta se nerefreshuje
            if ((zombie.GetScriptedGroup() == null && zombie.GetScriptedBehaviour() == null) || zombie.attackTarget != null || (zombie.HasMoveTarget() && !zombie.HasPathOfType(MovementPathType.ScriptedAiPath)))
            {
                return;
            }

            if (zombie.GetScriptedBehaviour() != null) // scriped AI defined by a step to do
            {
                OnUpdateSimpleStep(zombie, zombie.GetScriptedBehaviour());
            }
            else if(zombie.GetScriptedGroup() != null) // scripted AI define by group
            {
                if (zombie.GetScriptedGroup().behaviourType == BehaviourType.Complex)
                {
                    OnUpdateComplex(zombie);
                }
                else
                {
                    OnUpdateSimpleStep(zombie, zombie.GetScriptedGroup().behaviour);
                }
            }
        }

        private void OnUpdateComplex(Zombie zombie)
        {
            if (zombie.attackWaveGroupBehaviourIndex > zombie.GetScriptedGroup().behaviourSteps.Count - 1)
            {
                zombie.attackWaveGroupBehaviourIndex = 0;
            }

            var step = zombie.GetScriptedGroup().behaviourSteps[zombie.attackWaveGroupBehaviourIndex];

            if (OnUpdateSimpleStep(zombie, step, true))
            {
                zombie.attackWaveGroupBehaviourIndex++;
            }
        }

        private bool moveToPlayerOrDefaultBuildingCalculated = false;
        private bool moveToPlayerOrDefaultBuildingCalculatedResult;
        private Vector3 moveToPlayerOrDefaultBuildingCalculatedResultDestination;

        private bool OnUpdateSimpleStep(Zombie zombie, AttackWaveGroupBehaviourStep step, bool returnTrueOnlyIfStepCompleted=false)
        {
            const int aggressionToAdd = 25;
            const int attackOnlyAggression = int.MaxValue;

            switch (step.behaviour)
            {
                case AttackWaveGroupBehaviour.Guard:

                    var target = step.guardTarget;
                    if (target != null)
                    {
                        Func<Path> pathFunc = () =>
                        {
                            if (target == null)
                            {
                                return null;
                            }

                            var range = Random.Range(1000, (int)(step.maxGuardDistance * 1000));
                            RandomPath rp = RandomPath.Construct(target.position, range);

                            rp.spread = 1000;

                            rp.traversalProvider = Gamesystem.Instance.ZombieTraversalProvider;
                            return rp;
                        };

                        zombie.SetPath(pathFunc);

                        if (returnTrueOnlyIfStepCompleted)
                        {
                            return Utils.Dist2(zombie.GetPosition(), step.guardTarget.position) < step.maxGuardDistance * step.maxGuardDistance / 2;
                        }
                        else
                        {
                            return true;
                        }
                    }

                    break;
                case AttackWaveGroupBehaviour.MoveToPlayerOrRandomBuilding:

                    if (!moveToPlayerOrDefaultBuildingCalculated)
                    {
                        moveToPlayerOrDefaultBuildingCalculatedResult = Utils.ChanceCheck(step.chanceToMoveToBuilding);
                        moveToPlayerOrDefaultBuildingCalculated = true;

                        if (moveToPlayerOrDefaultBuildingCalculatedResult)
                        {
                            var randomBuilding = Utils.GetRandomPlayerBuilding(PrefabIds.BaseCenter);
                            if (randomBuilding != null)
                            {
                                moveToPlayerOrDefaultBuildingCalculatedResultDestination = randomBuilding.GetPosition();
                            }
                            else
                            {
                                moveToPlayerOrDefaultBuildingCalculatedResultDestination = Utils.GetAttackPlayerDestination((Vector3) zombie?.GetPosition(), zombie.prefabId, zombie.zombieClass);
                            }
                        }
                    }

                    if (moveToPlayerOrDefaultBuildingCalculatedResult)
                    {
                        zombie.SetMoveTarget(() => moveToPlayerOrDefaultBuildingCalculatedResultDestination, pathType: MovementPathType.ScriptedAiPath);

                        if (returnTrueOnlyIfStepCompleted)
                        {
                            return Utils.Dist2(zombie.GetPosition(), moveToPlayerOrDefaultBuildingCalculatedResultDestination) < 10;
                        }
                        else
                        {
                            return true;
                        }
                    }
                    else
                    {
                        zombie.SetMoveTarget(() => Utils.GetAttackPlayerDestination((Vector3)zombie?.GetPosition(), zombie.prefabId, zombie.zombieClass), pathType: MovementPathType.ScriptedAiPath);

                        if (returnTrueOnlyIfStepCompleted)
                        {
                            return Utils.Dist2(zombie.GetPosition(), Utils.GetAttackPlayerDestination((Vector3)zombie?.GetPosition(), zombie.prefabId, zombie.zombieClass)) < 10;
                        }
                        else
                        {
                            return true;
                        }
                    }
                    
                case AttackWaveGroupBehaviour.MoveToPlayer:

                    zombie.SetMoveTarget(() => Utils.GetAttackPlayerDestination((Vector3)zombie?.GetPosition(), zombie.prefabId, zombie.zombieClass), pathType: MovementPathType.ScriptedAiPath);

                    if (returnTrueOnlyIfStepCompleted)
                    {
                        return Utils.Dist2(zombie.GetPosition(), Utils.GetAttackPlayerDestination((Vector3)zombie?.GetPosition(), zombie.prefabId, zombie.zombieClass)) < 10;
                    }
                    else
                    {
                        return true;
                    }

                case AttackWaveGroupBehaviour.WanderToPlayer:
                    zombie.SetWandering(true);
                    zombie.SetMoveTarget(() => Utils.GetAttackPlayerDestination((Vector3)zombie?.GetPosition(), zombie.prefabId, zombie.zombieClass), pathType: MovementPathType.ScriptedAiPath);

                    if (returnTrueOnlyIfStepCompleted)
                    {
                        return Utils.Dist2(zombie.GetPosition(), Utils.GetAttackPlayerDestination((Vector3)zombie?.GetPosition(), zombie.prefabId, zombie.zombieClass)) < 10;
                    }
                    else
                    {
                        return true;
                    }

                case AttackWaveGroupBehaviour.AttackPlayer:
                    var entity = Utils.GetAttackPlayerEntity((Vector3)zombie?.GetPosition(), zombie.prefabId, zombie.zombieClass);

                    if (entity != null)
                    {
                        if (step.attackOnlyPlayer)
                        {
                            zombie.AddAggression(entity, attackOnlyAggression, attackOnlyAggression, attackOnlyAggression);
                        }
                        else
                        {
                            zombie.AddAggression(entity, aggressionToAdd, aggressionToAdd, aggressionToAdd);
                        }
                    }

                    if (returnTrueOnlyIfStepCompleted)
                    {
                        return entity == null || entity.isAlive;
                    }
                    else
                    {
                        return true;
                    }

                case AttackWaveGroupBehaviour.AttackTarget:
                    if (step.targetToAttack != null)
                    {
                        if (step.attackOnlyTarget)
                        {
                            zombie.AddAggression(step.targetToAttack, attackOnlyAggression, attackOnlyAggression, attackOnlyAggression);
                        }
                        else
                        {
                            zombie.AddAggression(step.targetToAttack, aggressionToAdd, aggressionToAdd, aggressionToAdd);
                        }
                    }

                    if (returnTrueOnlyIfStepCompleted)
                    {
                        return step.targetToAttack == null || step.targetToAttack.isAlive;
                    }
                    else
                    {
                        return true;
                    }

                    break;
                case AttackWaveGroupBehaviour.MoveToPoint:
                    zombie.SetMoveTarget(() => step.moveToPoint?.position ?? zombie.GetPosition(), pathType: MovementPathType.ScriptedAiPath);

                    if (returnTrueOnlyIfStepCompleted)
                    {
                        return Utils.Dist2(zombie.GetPosition(), step.moveToPoint?.position ?? zombie.GetPosition()) < 10;
                    }
                    else
                    {
                        return true;
                    }

                case AttackWaveGroupBehaviour.WanderToPoint:
                {
                    zombie.SetWandering(true);
                    zombie.SetMoveTarget(() => step.wanderToPoint?.position ?? zombie.GetPosition(), pathType: MovementPathType.ScriptedAiPath);

                    if (returnTrueOnlyIfStepCompleted)
                    {
                        return Utils.Dist2(zombie.GetPosition(), step.wanderToPoint?.position ?? zombie.GetPosition()) < 10;
                    }
                    else
                    {
                        return true;
                    }
                    break;
                }
                case AttackWaveGroupBehaviour.RandomWander:
                case AttackWaveGroupBehaviour.Idle:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            return false;
        }
    }
}
