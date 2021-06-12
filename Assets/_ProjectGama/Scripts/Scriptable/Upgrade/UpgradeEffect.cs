using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Data.AmmoEffects;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;

namespace Assets._ProjectGama.Scripts.Scriptable.Upgrade
{
    [Serializable]
    public abstract class UpgradeEffect
    {
        public abstract void Apply(Entity e);
    }

    [Serializable]
    public class AmmoEffectUpgradeEffect : UpgradeEffect
    {
        public BaseAmmoEffect ammoEffect;

        public override void Apply(Entity e)
        {
            if (e is Character ch)
            {
                ch.selectedAmmoEffect = ammoEffect;
            }
        }
    }
}
