using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.ArrowTrap
{
    public sealed class ArrowTrapBleedUpgrade : Upgrade
    {
        public ArrowTrapBleedUpgrade()
        {
            SetConditionUpgrades(new List<Type[]> { new Type[] { typeof(ArrowTrapManualAimingUpgrade), typeof(ArrowTrapFasterAimUpgrade), typeof(ArrowTrapReloadSpeedUpgrade), typeof(ArrowTrapRangeUpgrade) }, 
                new Type[] { typeof(ArrowTrapDoubleShotUpgrade), typeof(ArrowTrapForceUpgrade), typeof(ArrowTrapReloadSpeedUpgrade), typeof(ArrowTrapFourProjectilesUpgrade) } });
        }

        public override string GetName()
        {
            return "Add Bleed";
        }

        public override string GetShortDescription()
        {
            return "hit enemies will slowly bleed to death";
        }

        public override string GetLongDescription()
        {
            return "TODO";
        }

        public override void Apply(Character ch)
        {
            var trap = (ShootingTrap) ch;

            trap.projectileApplyBleedChance = 100;
            trap.projectileBleedIntervalSec = 1f;
            trap.projectileApplyBleedDamagePerTick = 5;
            trap.projectileBleedDuration = 10;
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
