using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Mono.UI;
using Assets._ProjectGama.Scripts.Util;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace Assets._ProjectGama.Scripts.Mono.Movement.ZP
{
    public class ProjectilesJob
    {
        public ProjectilesJob()
        {
        }

        public void Update(List<Projectile> projectiles)
        {
        }

        public void FixedUpdate(List<Projectile> projectiles)
        {
            RunJobs(projectiles);
        }

        public void RunJobs(List<Projectile> projectiles)
        {
            var count = projectiles.Count;
            if (count == 0) return;

            Transform[] transforms = new Transform[count];
            NativeArray<float> speeds = new NativeArray<float>(count, Allocator.TempJob);
            NativeArray<float3> targets = new NativeArray<float3>(count, Allocator.TempJob);
            NativeArray<bool> outputIsDone = new NativeArray<bool>(count, Allocator.TempJob);
            
            for (var index = 0; index < count; index++)
            {
                Projectile projectile = projectiles[index];
                
                transforms[index] = projectile.transform;
                speeds[index] = projectile.interpolateParams.speed;
                targets[index] = projectile.interpolateParams.targetPos;
            }

            var transformAccesses = new TransformAccessArray(transforms);

            var job = new MoveProjectileJob()
            {
                deltaTime = Time.fixedDeltaTime,
                speeds = speeds,
                targets = targets,
                outputHits = outputIsDone,
            };

            job.Schedule(transformAccesses).Complete();

            for (var index = outputIsDone.Length - 1; index >= 0; index--)
            {
                if (outputIsDone[index])
                {
                    var projectile = projectiles[index];
                    if (projectile.SimulatedHit())
                    {
                        projectiles.RemoveAt(index);                        
                    }   
                }
            }

            speeds.Dispose();
            targets.Dispose();
            transformAccesses.Dispose();
            outputIsDone.Dispose();
        }

        [BurstCompile]
        public struct MoveProjectileJob : IJobParallelForTransform
        {
            public float deltaTime;
            
            public NativeArray<float3> targets;
            public NativeArray<float> speeds;
            
            public NativeArray<bool> outputHits;

            public void Execute(int index, TransformAccess transform)
            {
                var target = targets[index];
                var speed = speeds[index];
                var maxDistanceDelta = speed * deltaTime;
                var current = (float3) transform.position;
                
                float deltaX = target.x - current.x;
                float deltaY = target.y - current.y;
                
                float sqdist = deltaX * deltaX + deltaY * deltaY;
                if (sqdist == 0 || sqdist <= maxDistanceDelta * maxDistanceDelta)
                {
                    outputHits[index] = true;
                    transform.position = target;
                    return;
                }
                
                var dist = (float)math.sqrt(sqdist);
                
                transform.position = new float3(current.x + deltaX / dist * maxDistanceDelta,
                    current.y + deltaY / dist * maxDistanceDelta,
                    0);
            }
        }
    }
}