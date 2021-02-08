using System;
using Assets._ProjectGama.Scripts.Data.Upgrades.GunTrap;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.KaboomTrap
{
    public sealed class KaboomStunUpgrade : Upgrade
    {
        public KaboomStunUpgrade()
        {
            SetConditionUpgrades(new Type[] { typeof(KaboomPiercingUpgrade) });
        }

        public override string GetName()
        {
            return "Stun upon Explode";
        }

        public override string GetShortDescription()
        {
            return "all enemies not killed will be stunned";
        }

        public override string GetLongDescription()
        {
            return "TODO";
        }

        public override void Apply(Character ch)
        {
            var trap = (BlowupManTrap) ch;

            trap.stunDuration = 7f;
        }

        public override UpgradeBranch GetUpgradeBranch()
        {
            throw new NotImplementedException();
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[0];
        }
    }
}
