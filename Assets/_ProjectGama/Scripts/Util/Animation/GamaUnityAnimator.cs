using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Util.Animation
{
    public class GamaUnityAnimator : GamaAnimator
    {
        private readonly Animator animator;

        public GamaUnityAnimator(Animator animator)
        {
            this.animator = animator;
        }

        public override void SetTrigger(string name)
        {
            animator.SetTrigger(name);
        }

        public override void ResetTrigger(string name)
        {
            animator.ResetTrigger(name);
        }

        public override void SetSpeed(float speed)
        {
            animator.speed = speed;
        }

        public override void SetFloat(string name, float val)
        {
            animator.SetFloat(name, val);
        }

        public override void Destroy()
        {
            GameObject.Destroy(animator);
        }
    }
}
