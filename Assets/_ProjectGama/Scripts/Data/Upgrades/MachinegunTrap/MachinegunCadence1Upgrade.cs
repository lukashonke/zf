using System;
using Assets._ProjectGama.Scripts.Data.Upgrades.ArrowTrap;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Util;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.GunTrap
{
    public sealed class MachinegunCadence1Upgrade : Upgrade
    {
        public MachinegunCadence1Upgrade()
        {
            //SetDisjunctiveUpgrades(new Type[] { typeof(GunTrapReloadSpeed1Upgrade )});
        }

        public override string GetName()
        {
            return "Double Cadence";
        }

        public override string GetShortDescription()
        {
            return "doubles shots fired.";
        }

        public override string GetLongDescription()
        {
            return "TODO";
        }

        public override void Apply(Entity ch)
        {
            var trap = (ShootingTrap) ch;

            trap.fireInterval /= 2f;
        }

        public override UpgradeBranch GetUpgradeBranch()
        {
            return UpgradeBranch.Branch2;
        }

        public override int GetUpgradeIndex()
        {
            return 0;
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[0];
        }
    }
}
