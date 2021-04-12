using System;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data.Upgrades.GunTrap;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.KaboomTrap
{
    public sealed class KaboomPiercingUpgrade : Upgrade
    {
        public KaboomPiercingUpgrade()
        {
            SetDisjunctiveUpgrades(new Type[] { typeof(KaboomHp2Upgrade) });
        }

        public override string GetName()
        {
            return "Armor Piercing";
        }

        public override string GetShortDescription()
        {
            return "negates 50% of targets armor";
        }

        public override string GetLongDescription()
        {
            return "Improves effectiveness of this trap against armored enemies.";
        }

        public override void Apply(Entity ch)
        {
            var trap = (Mono.Entities.Traps.DecoyTrap) ch;

            //trap.physicalDamageResistanceNegation += 0.5f;

            //TODO
            //trap.maxHp *= 2; // we already doubled it in previous upgreade
            //trap.hp = trap.maxHp;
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
            return new ItemCost[] { new ItemCost(GameResource.Wood, 100), new ItemCost(GameResource.DemonEssence, 100) };
        }
    }
}
