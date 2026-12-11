using System;
using Assets._ProjectGama.Scripts.Mono.Entities;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Scenarios
{
    [Serializable]
    public class AttackWaveGroupBehaviourStep
    {
        public AttackWaveGroupBehaviour behaviour;

        public Transform moveToPoint;

        public Transform wanderToPoint;

        public Transform guardTarget;

        public float maxGuardDistance;

        [Tooltip("Will only attack player and nothing else.")]
        public bool attackOnlyPlayer;

        public Entity targetToAttack;

        [Tooltip("Will only attack target and nothing else.")]
        public bool attackOnlyTarget;
        
        public int chanceToMoveToBuilding;
    }
}