using System;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Scenarios
{
    [Serializable]
    public class AttackWaveGroupBehaviourStep
    {
        public AttackWaveGroupBehaviour behaviour;

        [ShowIf("behaviour", AttackWaveGroupBehaviour.MoveToPoint)]
        [SceneObjectsOnly]
        public Transform moveToPoint;

        [ShowIf("behaviour", AttackWaveGroupBehaviour.WanderToPoint)]
        [SceneObjectsOnly]
        public Transform wanderToPoint;

        [ShowIf("behaviour", AttackWaveGroupBehaviour.Guard)]
        [SceneObjectsOnly]
        public Transform guardTarget;

        [ShowIf("behaviour", AttackWaveGroupBehaviour.Guard)]
        public float maxGuardDistance;

        [ShowIf("behaviour", AttackWaveGroupBehaviour.AttackPlayer)]
        [Tooltip("Will only attack player and nothing else.")]
        public bool attackOnlyPlayer;

        [ShowIf("behaviour", AttackWaveGroupBehaviour.AttackTarget)]
        [SceneObjectsOnly]
        public Entity targetToAttack;

        [ShowIf("behaviour", AttackWaveGroupBehaviour.AttackTarget)]
        [Tooltip("Will only attack target and nothing else.")]
        public bool attackOnlyTarget;
        
        [ShowIf("behaviour", AttackWaveGroupBehaviour.MoveToPlayerOrRandomBuilding)]
        public int chanceToMoveToBuilding;
    }
}