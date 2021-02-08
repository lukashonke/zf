using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.StunTrap
{
    public sealed class StunTrapVulnerableUpgrade : Upgrade
    {
        public StunTrapVulnerableUpgrade()
        {
            SetConditionUpgrades(new List<Type[]> { new Type[] { typeof(StunTrapManualAimUpgrade), typeof(StunTrapFasterAimUpgrade), typeof(StunTrapRangeUpgrade), typeof(StunTrapReloadSpeedUpgrade) }, 
                new Type[] { typeof(StunTrapTripleShotUpgrade), typeof(StunTrapStunDurationUpgrade), typeof(StunTrap6ShotUpgrade), typeof(StunTrapReloadSpeedUpgrade) } });
        }

        public override string GetName()
        {
            return "Decrease ";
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

            trap.applyDamageWeaknessChance = 100;
            trap.applyDamageWeaknessDuration = 60f;
            trap.applyDamageWeaknessStrength = 0.25f;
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
