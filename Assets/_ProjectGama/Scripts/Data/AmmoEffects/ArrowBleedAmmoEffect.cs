using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;

namespace Assets._ProjectGama.Scripts.Data.AmmoEffects
{
    public class ArrowBleedAmmoEffect : BaseAmmoEffect
    {
        public override string GetName()
        {
            return "Arrow Effect: Bleed";
        }

        public override string GetDescription()
        {
            return "Hit enemies will bleed";
        }

        public override GameResource GetCostResourceType()
        {
            return GameResource.PiercingArrow;
        }

        public override int GetCostResourceAmount()
        {
            return 1;
        }
    }
}
