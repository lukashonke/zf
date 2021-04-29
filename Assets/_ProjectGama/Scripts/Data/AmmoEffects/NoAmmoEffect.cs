using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;

namespace Assets._ProjectGama.Scripts.Data.AmmoEffects
{
    [Serializable]
    public class NoAmmoEffect : BaseAmmoEffect
    {
        public NoAmmoEffect(string uiAmmoTypeTitle, GameResource requiredResource, int requiredResourceAmount, BaseAmmoEffectClass effectClass) : base(uiAmmoTypeTitle, requiredResource, requiredResourceAmount, effectClass)
        {
        }

        public override string GetDefaultName()
        {
            return "None";
        }

        public override string GetDefaultDescription()
        {
            return "No special effect";
        }
    }
}
