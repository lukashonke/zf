using System;
using Assets._ProjectGama.Scripts.Mono.Entities;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Scenarios
{
    [Serializable]
    public class AttackWaveGroupBehaviourStep
    {
        public AttackWaveGroupBehaviour behaviour;

        // Scene objects, which waves.json cannot name: set only by code. MoveToPoint and WanderToPoint without one stay put.
        [NonSerialized] public Transform moveToPoint;

        [NonSerialized] public Transform wanderToPoint;

        [NonSerialized] public Transform guardTarget;

        public float maxGuardDistance;

        [Tooltip("Will only attack player and nothing else.")]
        public bool attackOnlyPlayer;

        [NonSerialized] public Entity targetToAttack;

        [Tooltip("Will only attack target and nothing else.")]
        public bool attackOnlyTarget;
        
        public int chanceToMoveToBuilding;
    }
}