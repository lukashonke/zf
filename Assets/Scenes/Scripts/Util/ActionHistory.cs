using UnityEngine;

namespace Assets.Scenes.Scripts.Util
{
    public struct ActionHistory
    {
        public float Time { get; set; }
        public ActionType ActionType { get; set; }

        public Vector3 Position { get; set; }

        //public float DistanceToAttackTarget { get; set; }
        public Vector3 AttackTargetPosition { get; set; }

        public float Velocity { get; set; }
    }

    public enum ActionType
    {
        Move,
        DealDamage
    }
}
