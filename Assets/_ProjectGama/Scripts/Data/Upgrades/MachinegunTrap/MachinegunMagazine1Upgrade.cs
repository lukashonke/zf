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
    public sealed class MachinegunMagazine1Upgrade : Upgrade
    {
        public MachinegunMagazine1Upgrade()
        {
            //SetDisjunctiveUpgrades(new Type[] { typeof(GunTrapReloadSpeed1Upgrade )});
        }

        public override string GetName()
        {
            return "Double Magazine";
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

            trap.maxAmmo *= 2;
        }

        public override UpgradeBranch GetUpgradeBranch()
        {
            return UpgradeBranch.Branch1;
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
