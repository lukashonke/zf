using System;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data.Upgrades.DecoyTrap;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.CorpsePullTrap
{
    public sealed class SolarBurnerTrapRay2Upgrade : Upgrade
    {
        public SolarBurnerTrapRay2Upgrade()
        {
            SetConditionUpgrades(new Type[] { typeof(SolarBurnerTrapRay1Upgrade) });
        }

        public override string GetName()
        {
            return "Burning effectivity II";
        }

        public override string GetShortDescription()
        {
            return "TODO";
        }

        public override string GetLongDescription()
        {
            return "TODO";
        }

        public override void Apply(Entity ch)
        {
            var trap = (Mono.Entities.Traps.SolarBurnerTrap) ch;

            trap.laserEffect = Gamesystem.References.dynamicReference["solarburner_lvl3_laser"];
            trap.burnSpeed = 1f;
            trap.damagePerInterval = 20;
        }

        public override UpgradeBranch GetUpgradeBranch()
        {
            return UpgradeBranch.Branch1;
        }

        public override int GetUpgradeIndex()
        {
            return 1;
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[] { new ItemCost(GameResource.Wood, 100), new ItemCost(GameResource.DemonEssence, 400) };
        }
    }
}
