using System;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.PushTrap
{
    public sealed class PushTrapChainsawUpgrade : Upgrade
    {
        public PushTrapChainsawUpgrade()
        {
            SetConditionUpgrades(new Type[] { typeof(PushTrapSpikesUpgrade) });
        }

        public override string GetName()
        {
            return "Chainsaw";
        }

        public override string GetShortDescription()
        {
            return "trap deals more damage to hit enemies";
        }

        public override string GetLongDescription()
        {
            return "TODO";
        }

        public override void Apply(Entity ch)
        {
            var trap = (Mono.Entities.Traps.PushTrap)ch;

            trap.shootSpeed = 5;
            trap.handle.rb.mass = 1;
            trap.dealDamageOnContact = 30;
            trap.handle.collider.isTrigger = true;
            trap.dealDamageOnTriggerCollider = true;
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
