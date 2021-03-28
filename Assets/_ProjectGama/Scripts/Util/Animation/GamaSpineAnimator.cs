using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spine;
using Spine.Unity;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Util.Animation
{
    /// <summary>
    /// Uses Spine animator
    /// http://esotericsoftware.com/
    /// </summary>
    public class GamaSpineAnimator : GamaAnimator
    {
        private readonly SkeletonAnimation animation;

        public GamaSpineAnimator(SkeletonAnimation animation, bool enable=true)
        {
            this.enabled = enable;
            this.animation = animation;
        }

	    public void RunCustomAnimation(string name)
        {
            if (!enabled) return;
            try
            {
                animation.state.SetAnimation(0, name, false);
            }
            catch (Exception e)
            {
            }
        }

        public override void SetTrigger(string name)
        {
            if (!enabled) return;

            //TODO improve code behind this
            if (name == "MeleeAttack")
            {
                animation.state.SetAnimation(0, "attack1", false);
            }
        }

        public override void ResetTrigger(string name)
        {
        }

        public override void SetBool(string name, bool val)
        {
            //TODO
        }

        public override void SetSpeed(float speed)
        {
            if (!enabled) return;

            animation.timeScale = speed;
        }

        private bool isMoving = false;

        public override void SetFloat(string name, float val)
        {
            if (!enabled) return;

            //TODO improve code behind this
            if (name == "MovementSpeed")
            {
                if (val > 0)
                {
                    if (!isMoving)
                    {
                        animation.AnimationState.SetAnimation(0, "walk1", true);
                        isMoving = true;
                    }
                }
                else
                {
                    if (isMoving)
                    {
                        animation.state.SetAnimation(0, "idle1", true);
                        isMoving = false;
                    }
                }
            }
        }

        public override void SetVisible(bool b)
        {
            animation.enabled = b;
        }

        public override void Destroy()
        {
            GameObject.Destroy(animation);
        }
    }
}
