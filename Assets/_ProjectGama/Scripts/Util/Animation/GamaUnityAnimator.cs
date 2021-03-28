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

        public GamaUnityAnimator(Animator animator, bool enabled=true)
        {
            this.enabled = enabled;
            this.animator = animator;

            if (!enabled)
            {
                animator.enabled = false;
            }
        }

        public override void SetTrigger(string name)
        {
            if (!enabled) return;
            animator.SetTrigger(name);
        }
        
        public override void SetBool(string name, bool val)
        {
            if (!enabled) return;

            if (animator.GetBool(name) != val)
            {
                animator.SetBool(name, val);
            }
        }

        public override void ResetTrigger(string name)
        {
            if (!enabled) return;
            animator.ResetTrigger(name);
        }

        public override void SetSpeed(float speed)
        {
            if (!enabled) return;
            animator.speed = speed;
        }

        public override void SetFloat(string name, float val)
        {
            if (!enabled) return;
            animator.SetFloat(name, val);
        }

        public override void SetVisible(bool b)
        {
            if (animator != null)
            {
                animator.enabled = b;
            }
        }

        public override void Destroy()
        {
            GameObject.Destroy(animator);
        }
    }
}
