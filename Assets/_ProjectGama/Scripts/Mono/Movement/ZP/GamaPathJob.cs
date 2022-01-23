using System.Linq;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;
using Pathfinding.RVO;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Movement.ZP
{
    public class GamaPathJob
    {
        private readonly GameobjectHolder holder;
        
        private readonly ISimulator simulator;

        public GamaPathJob(GameobjectHolder holder, RVOSimulator rvoSimulator)
        {
            this.holder = holder;
            simulator = rvoSimulator.GetSimulator();
        }

        private NativeArray<float3> dummyArray = new NativeArray<float3>(1, Allocator.Persistent);

        public void FixedUpdate()
        {
            //var burstSim = (SimulatorBurst) simulator;
            
            var toMove = holder.movables.Where(m => (m.hasGamaPath && m.gamaPath.DoMove()) || m.GetRotationTarget().HasValue).ToArray();
            int movablesCount = toMove.Length;

            MoveToTargetJob[] movementJobs = new MoveToTargetJob[movablesCount];
            NativeArray<JobHandle> jobHandles = new NativeArray<JobHandle>(movablesCount, Allocator.TempJob);

            for (var index = 0; index < movablesCount; index++)
            {
                Character character = toMove[index];
                var gamaPath = character.gamaPath;

                var doPath = character.hasGamaPath && gamaPath.DoMove();

                float3 rotateTarget = float3.zero;

                var rotateTargetVector = character.GetRotationTarget();

                bool doRotate = false;
                if (rotateTargetVector.HasValue)
                {
                    doRotate = true;
                    rotateTarget = rotateTargetVector.Value;
                }

                var hasRvo = character.hasRvoController && character.rvoController.enabled;
                
                var data = new MoveToTargetJob()
                {
                    waypoints = doPath ? gamaPath.pathWaypoints : dummyArray,
                    movePath = doPath,
                    maxSpeed = doPath ? gamaPath.maxSpeed : 0,
                    currentWaypoint = doPath ? gamaPath.currentWaypoint : 0,
                    reachedEndOfPath = doPath ? gamaPath.reachedEndOfPath : false,
                    deltaTime = Time.fixedDeltaTime,
                    
                    position = character.GetPosition(),
                    currentRotation = character.transform.rotation,
                    
                    rotate = doRotate,
                    rotateTarget = rotateTarget,
                    rotateSpeed = character.rotationSpeed,
                    
                    hasRvo = hasRvo,
                    rvoCalculatedSpeed = hasRvo ? character.rvoController.rvoAgent.CalculatedSpeed : 0,
                    rvoCalculatedTargetPoint = hasRvo ? (float3) character.rvoController.rvoAgent.CalculatedTargetPoint : float3.zero,
                    
                    outputPositions = new NativeArray<float3>(3, Allocator.TempJob),
                    outputs = new NativeArray<bool>(6, Allocator.TempJob),
                    outputWaypoints = new NativeArray<int>(1, Allocator.TempJob),
                    outputRotation = new NativeArray<quaternion>(1, Allocator.TempJob),
                };

                movementJobs[index] = data;
                jobHandles[index] = data.Schedule();

                //character.gamaPath.OnUpdate();
            }
            
            JobHandle.CompleteAll(jobHandles);
            
            for (var index = 0; index < movablesCount; index++)
            {
                Character character = toMove[index];
                var gamaPath = character.gamaPath;

                var data = movementJobs[index];

                if (data.movePath)
                {
                    gamaPath.reachedEndOfPath = data.reachedEndOfPath;
                    gamaPath.currentWaypoint = data.outputWaypoints[0];

                    character.rb.MovePosition((Vector3)data.outputPositions[0]);
                    
                    if (data.outputs[0])
                    {
                        gamaPath.path.Release(gamaPath);
                        gamaPath.path = null;
                        gamaPath.pathWaypoints.Dispose();
                        gamaPath.OnPathSetToNull();
                    }

                    if (data.outputs[3] && gamaPath.enableRotation)
                    {
                        character.SetRotationTarget(data.outputPositions[1]);
                    }
                    
                    if (data.outputs[1])
                    {
                        character.OnTargetReached();
                    }

                    if (data.outputs[2])
                    {
                        gamaPath.reachedEndOfPath = true;
                    }

                    if (data.outputs[4])
                    {
                        if (character.hasRvoController)
                        {
                            character.rvoController.SetTarget(data.outputPositions[2], character.gamaPath.maxSpeed, character.gamaPath.maxSpeed * 1.2f);
                        }
                    }
                    
                    character.SetBlockedInCrowd(data.outputs[5]);
                }

                if (data.rotate)
                {
                    //character.rb.MoveRotation(data.outputRotation[0]);
                    //character.rb.transform.rotation = data.outputRotation[0];

                    if (character.hasRb)
                    {
                        character.rb.rotation = ((Quaternion) data.outputRotation[0]).eulerAngles.z;
                    }
                    else
                    {
                        character.transform.rotation = data.outputRotation[0];
                    }
                }
                
                data.outputPositions.Dispose();
                data.outputs.Dispose();
                data.outputWaypoints.Dispose();
                data.outputRotation.Dispose();
            }

            jobHandles.Dispose();
        }

        [BurstCompile]
        public struct MoveToTargetJob : IJob
        {
            [ReadOnly] public float deltaTime;
            
            [ReadOnly] public bool movePath;
            
            [ReadOnly] public float3 position;
            [ReadOnly] public float maxSpeed;
            
            [ReadOnly] public NativeArray<float3> waypoints;
            [ReadOnly] public int currentWaypoint;

            [ReadOnly] public bool rotate;
            [ReadOnly] public quaternion currentRotation;
            [ReadOnly] public float3 rotateTarget;
            [ReadOnly] public int rotateSpeed;
            
            [ReadOnly] public bool reachedEndOfPath;
            
            [ReadOnly] public bool hasRvo;
            [ReadOnly] public float3 rvoCalculatedTargetPoint;
            [ReadOnly] public float rvoCalculatedSpeed;

            [WriteOnly] public NativeArray<float3> outputPositions;
            [WriteOnly] public NativeArray<bool> outputs;
            [WriteOnly] public NativeArray<int> outputWaypoints;
            [WriteOnly] public NativeArray<quaternion> outputRotation;

            public void Execute()
            {
                float distanceToWaypoint;
                var prevTargetReached = reachedEndOfPath;

                if (rotate)
                {
                    var targetRotation = quaternion.LookRotationSafe(position - rotateTarget, new float3(0, 0, 1));
                    targetRotation.value.x = 0;
                    targetRotation.value.y = 0;
                    outputRotation[0] = MMExtensions.RotateTowards(currentRotation, targetRotation, rotateSpeed * deltaTime);
                }

                if (movePath)
                {
                    float3 nextWaypoint;
                    while (true)
                    {
                        nextWaypoint = waypoints[currentWaypoint];
                        distanceToWaypoint = math.distancesq(position, nextWaypoint);
                        
                        if (distanceToWaypoint < 0.04f)
                        {
                            // Check if there is another waypoint or if we have reached the end of the path
                            if (currentWaypoint + 1 < waypoints.Length) 
                            {
                                currentWaypoint++;
                            } 
                            else 
                            {
                                if (distanceToWaypoint < 0.04f)
                                {
                                    // Set a status variable to indicate that the agent has reached the end of the path.
                                    // You can use this to trigger some special code if your game requires that.
                                    outputs[2] = true;
                                    reachedEndOfPath = true;
                                }
                                break;
                            }
                        }
                        else
                        {
                            break;
                        }
                    }

                    outputWaypoints[0] = currentWaypoint;

                    if (!reachedEndOfPath)
                    {
                        float3 desiredVelocity = math.normalize(nextWaypoint - position) * maxSpeed;
                        float3 desiredPosition = position + desiredVelocity;
                        
                        float3 moveDelta;

                        if (hasRvo)
                        {
                            var delta = (rvoCalculatedTargetPoint - position);

                            moveDelta = ClampMagnitude(delta, rvoCalculatedSpeed * deltaTime);

                            var difference = math.abs(desiredPosition - rvoCalculatedTargetPoint);
                            
                            // the difference between character target and the target chosen by RVO controller is more than 0.6 * 0.6
                            // -> mark him as stuck in crowd (crowd is affecting where he moves)
                            outputs[5] = math.lengthsq(difference) > 0.36f;
                        }
                        else
                        {
                            moveDelta = desiredVelocity * deltaTime;
                        }
                        
                        outputPositions[0] = position + moveDelta;
                        outputPositions[1] = desiredPosition;
                        outputPositions[2] = desiredPosition;
                        outputs[3] = true;
                        outputs[4] = true; // set use rvo
                    }
                    else
                    {
                        if (distanceToWaypoint > 2f)
                        {
                            outputs[0] = true;
                            outputPositions[0] = position;
                            return;
                        }
                        
                        var diff = distanceToWaypoint / 0.04f;
                        var slowdown = CalculateSlowdown(diff);
                        
                        if (!prevTargetReached)
                        {
                            outputs[1] = true;
                        }

                        if (slowdown > 0.01f)
                        {
                            float desiredSpeed = maxSpeed * slowdown;
                            float3 desiredVelocity = math.normalize(nextWaypoint - position) * desiredSpeed;
                            float3 desiredPosition = position + desiredVelocity;

                            float3 moveDelta;
                            if (hasRvo)
                            {
                                var delta = (rvoCalculatedTargetPoint - position);

                                moveDelta = ClampMagnitude(delta, rvoCalculatedSpeed * deltaTime);
                            }
                            else
                            {
                                moveDelta = desiredVelocity * deltaTime;
                            }
                            
                            /*var remainingDistance = math.length((waypoint - translation.Value)) + math.length((waypoint - p2));
                            for (int i = pathfinder.wp; i < vectorPath.Length - 1; i++) pathfinder.remainingDistance +=
                                math.length(To2DIn3D(vectorPath[i + 1].Value - vectorPath[i].Value));*/

                            var rvoTarget = position + ClampMagnitude(desiredVelocity, math.sqrt(distanceToWaypoint));
                            
                            outputPositions[0] = position + moveDelta;
                            outputPositions[1] = desiredPosition;
                            outputPositions[2] = rvoTarget;
                            outputs[3] = true;
                            outputs[4] = true; // set use rvo
                        }
                        else
                        {
                            outputs[0] = true;
                            outputPositions[0] = position;
                        }
                    }
                }
            }

            private float CalculateSlowdown(float diff)
            {
                var x = Clamp01(diff);

                return (float) (math.abs(x - 1) < 0.0001f ? 1 : 1 - math.pow(2, -10 * x));
            }

            private float Clamp01(float value)
            {
                if ((float) value < 0.0)
                    return 0.0f;
                return (float) value > 1.0 ? 1f : value;
            }
            
            private float3 ClampMagnitude(float3 vector, float maxLength)
            {
                float sqrMagnitude = SqrMagnitude(vector);
                if ((double) sqrMagnitude <= (double) maxLength * (double) maxLength)
                    return vector;
                float num1 = (float) math.sqrt((double) sqrMagnitude);
                float num2 = vector.x / num1;
                float num3 = vector.y / num1;
                return new float3(num2 * maxLength, num3 * maxLength, 0);
            }
            
            private float SqrMagnitude(float3 a) => (float) ((double) a.x * (double) a.x + (double) a.y * (double) a.y);

        }
    }
}