using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.GunTrap
{
    /*public sealed class GunTrapSilencerUpgrade : Upgrade
    {
        public GunTrapSilencerUpgrade()
        {
            SetConditionUpgrades(new List<Type[]> { new Type[] { typeof(GunTrapManualAimingUpgrade), typeof(GunTrapImprovedAimUpgrade), typeof(GunTrapReloadSpeedUpgrade), typeof(GunTrapRangeUpgrade) }, 
                new Type[] { typeof(GunTrapDualShotUpgrade), typeof(GunTrapPierceUpgrade), typeof(GunTrapReloadSpeedUpgrade), typeof(GunTrapFourProjectilesUpgrade) } });
        }

        public override string GetName()
        {
            return "Silencer";
        }

        public override string GetShortDescription()
        {
            return "monsters will not hear this trap shooting";
        }

        public override string GetLongDescription()
        {
            return "TODO";
        }

        public override void Apply(Character ch)
        {
            var trap = (ShootingTrap) ch;

            trap.shootEmitNoiseIntensity = 0;
            trap.hasSilencedSound = true;
        }

        public override UpgradeBranch GetUpgradeBranch()
        {
            throw new NotImplementedException();
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[0];
        }
    }*/
}
