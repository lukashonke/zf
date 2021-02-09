using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Data.Upgrades.GunTrap;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.KaboomTrap
{
    public sealed class KaboomProjectileUpgrade : Upgrade
    {
        public KaboomProjectileUpgrade()
        {
            SetDisjunctiveUpgrades(new Type[] { typeof(KaboomHp2Upgrade) });
        }

        public override string GetName()
        {
            return "Rigged with Bullets";
        }

        public override string GetShortDescription()
        {
            return "when receiving damage, randomly shots out up to 160 stone bullets";
        }

        public override string GetLongDescription()
        {
            return "TODO";
        }

        public override void Apply(Character ch)
        {
            var trap = (BlowupManTrap) ch;

            trap.projectilesShotOnExplosion = 16;
            trap.projectilesShotTimes = 10;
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
