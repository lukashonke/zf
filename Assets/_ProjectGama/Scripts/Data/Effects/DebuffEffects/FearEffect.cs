using System;
using System.Collections.Generic;
using System.Linq;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;
using Pathfinding;
using UnityEngine;

namespace _ProjectGama.Scripts.Data.Effects.DebuffEffects
{
    [Serializable]
    public class FearEffect : BuffEffect
    {
        public float fearApplyInterval = 0.75f;

        public float fearDistance = 6f;
        
        public override void Apply(Entity entity, EffectData effectData)
        {
            if (entity is Character character)
            {
                character.SetAiStatus(AiStatus.Fear);
            }
        }

        public override void Remove(Entity entity, EffectData effectData)
        {
            if (entity is Character character)
            {
                if (character.aiStatus == AiStatus.Fear)
                {
                    character.SetAiStatus(AiStatus.Default);
                }
            }
        }

        public override void OnTick(Entity entity, EffectData effectData)
        {
            var data = (FearEffectData) effectData;
            if (data.fearSource == null || !data.fearSource.isAlive)
            {
                data.markToBeRemoved = true;
                return;
            }
            
            if (Time.time > data.nextFearApply)
            {
                if (entity is Character character)
                {
                    data.nextFearApply = Time.time + fearApplyInterval;

                    var direction = entity.GetPosition() - data.fearSource.GetPosition();
                    var fleeVector = direction * (1 / direction.sqrMagnitude);
                    
                    Debug.DrawRay(entity.GetPosition(), fleeVector, Color.blue, 1f);

                    int strength = (int) (fearDistance * 1000);

                    Func<Path> pathFunc = () =>
                    {
                        FleePath path = FleePath.Construct(character.GetPosition(), fleeVector, strength);
                        path.aimStrength = 1;
                        path.spread = 1000;

                        path.aim = (fleeVector.normalized * 100);
                        path.traversalProvider = Gamesystem.Instance.playerTraversalProvider;
                        
                        return path;
                    };

                    character.SetPath(pathFunc, true);
                }
            }
        }

        public override EffectData CreateEffectData(Entity entity, Entity source)
        {
            return new FearEffectData(this, Time.time + duration)
            {
                fearSource = source
            };
        }
    }

    public class FearEffectData : EffectData
    {
        public float nextFearApply;

        public Entity fearSource;
        
        public FearEffectData(Effect effect, float validUntil) : base(effect, validUntil)
        {
        }
    }
}