using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets._ProjectGama.Scripts.Util.Animation
{
    public abstract class GamaAnimator
    {
        public abstract void SetTrigger(string name);
        public abstract void ResetTrigger(string name);

        public abstract void SetSpeed(float speed);
        public abstract void SetFloat(string name, float val);

        public abstract void Destroy();
    }
}
