using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Mono;
using Assets.Scenes.Scripts.Mono.Building;
using Assets.Scenes.Scripts.Mono.Entities.Characters;

namespace Assets.Scenes.Scripts.Data.Upgrades.ArrowTraps
{
    public class ReloadSpeedUpgrade : Upgrade
    {
        public override string GetName()
        {
            return "Crossbow Cylinder";
        }

        public override string GetDescription()
        {
            return "reload speed +50%";
        }

        public override void Apply(Character ch)
        {
            var trap = (Mono.Entities.Traps.ArrowTrap) ch;

            trap.reloadTrapSpeed *= 0.5f;
        }

        public override Upgrade Clone()
        {
            return new ReloadSpeedUpgrade();
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[] { new ItemCost(GameResource.Money, 2000), };
        }
    }
}
