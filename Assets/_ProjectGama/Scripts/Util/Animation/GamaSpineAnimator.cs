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

        public GamaSpineAnimator(SkeletonAnimation animation)
        {
            this.animation = animation;
        }

	public void RunCustomAnimation(string name)
        {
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
            //TODO improve code behind this
            if (name == "MeleeAttack")
            {
                animation.state.SetAnimation(0, "attack1", false);
            }
        }

        public override void ResetTrigger(string name)
        {
        }

        public override void SetSpeed(float speed)
        {
            animation.timeScale = speed;
        }

        private bool isMoving = false;

        public override void SetFloat(string name, float val)
        {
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

        public override void Destroy()
        {
            GameObject.Destroy(animation);
        }
    }
}
