using System;
using Assets._ProjectGama.Scripts.Data.Upgrades.GunTrap;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.RotateChainTrap
{
    public sealed class RotateChainTrapUltraDamageUpgrade : Upgrade
    {
        public RotateChainTrapUltraDamageUpgrade()
        {
            SetConditionUpgrades(new Type[] { typeof(RotateChainTrapHigherDamageUpgrade) });
        }

        public override string GetName()
        {
            return "Triple Chain";
        }

        public override string GetShortDescription()
        {
            return "trap rotates a very short time but deals much more damage";
        }

        public override string GetLongDescription()
        {
            return "TODO";
        }

        public override void Apply(Entity ch)
        {
            var trap = (Mono.Entities.Traps.RotateChainTrap)ch;

            trap.rotateDuration /= 3;
            trap.damageDealInterval /= 4f;

            trap.SetChains(3);

            //trap.projectilesShot = 2;
            //trap.maxAmmo = 2;
            //trap.ammo = 2;
        }

        public override UpgradeBranch GetUpgradeBranch()
        {
            return UpgradeBranch.Branch2;
        }

        public override int GetUpgradeIndex()
        {
            return 1;
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[0];
        }
    }
}
