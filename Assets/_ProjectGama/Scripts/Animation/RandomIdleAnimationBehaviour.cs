using UnityEngine;

namespace _ProjectGama.Scripts.Animation
{
    public class RandomIdleAnimationBehaviour : StateMachineBehaviour
    {
        private readonly float idleMinTime = 1;
        private readonly float idleMaxTime = 3;
        private float _idleTimer = 0;
        private readonly string[] _idleTriggers = {"Idle1", "Idle2", "Idle3"};
        
        public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            if (_idleTimer <= 0)
            {
                PlayRandomIdle(animator);
                _idleTimer = Random.Range(idleMinTime, idleMaxTime);
            }
            else
            {
                _idleTimer -= Time.deltaTime;
            }
        }

        private void PlayRandomIdle(Animator animator)
        {
            System.Random rnd = new System.Random();
            int idlePosition = rnd.Next(_idleTriggers.Length);
            string idleTrigger = _idleTriggers[idlePosition];
            animator.SetTrigger(idleTrigger);
        }
    }
}
