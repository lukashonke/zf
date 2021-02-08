using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;

namespace Assets._ProjectGama.Scripts.Data.AmmoEffects
{
    public abstract class BaseAmmoEffect
    {
        public abstract string GetName();

        public abstract string GetDescription();

        public abstract GameResource GetCostResourceType();

        public abstract int GetCostResourceAmount();
    }
}
