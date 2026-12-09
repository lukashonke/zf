using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Sirenix.Utilities;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Util.Animation
{
    public class GamaUnityAnimator : GamaAnimator
    {
        private readonly Animator animator;

        private readonly HashSet<string> parameters;

        public GamaUnityAnimator(Animator animator, bool enabled=true)
        {
            this.enabled = enabled;
            this.animator = animator;

            if (!enabled)
            {
                animator.enabled = false;
            }

            if (animator != null)
            {
                parameters = System.Linq.Enumerable.ToHashSet(animator.parameters.Select(p => p.name));
            }
        }

        public override void SetTrigger(string name)
        {
            if (!enabled || animator == null) return;

            if (!parameters.Contains(name)) return;
            
            animator.SetTrigger(name);
        }
        
        public override void SetBool(string name, bool val)
        {
            if (!enabled || animator == null) return;
            
            if (!parameters.Contains(name)) return;

            if (animator.GetBool(name) != val)
            {
                animator.SetBool(name, val);
            }
        }

        public override void ResetTrigger(string name)
        {
            if (!enabled || animator == null) return;
            
            if (!parameters.Contains(name)) return;
            
            animator.ResetTrigger(name);
        }

        public override void SetSpeed(float speed)
        {
            if (!enabled || animator == null) return;
            animator.speed = speed;
        }

        public override void SetFloat(string name, float val)
        {
            if (!enabled || animator == null) return;
            
            if (!parameters.Contains(name)) return;
            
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
            if (animator != null)
            {
                GameObject.Destroy(animator);
            }
        }
    }
}
