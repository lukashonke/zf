using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets._ProjectGama.Scripts.Util.Animation
{
    /// <summary>
    /// Wrapper for animation controller
    /// Some objects use different animation engines and this controls them in a unified way
    /// </summary>
    public abstract class GamaAnimator
    {
        public bool enabled;

        public abstract void SetTrigger(string name);
        public abstract void ResetTrigger(string name);

        public abstract void SetBool(string name, bool val);

        public abstract void SetSpeed(float speed);
        public abstract void SetFloat(string name, float val);

        public abstract void SetVisible(bool b);

        public abstract void Destroy();
    }
}
