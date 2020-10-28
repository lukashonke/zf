using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Mono;
using Assets.Scenes.Scripts.Mono.Building;
using Assets.Scenes.Scripts.Mono.Entities.Characters;

namespace Assets.Scenes.Scripts.Data.Upgrades.ArrowTraps
{
    public class FasterFireUpgrade : Upgrade
    {
        public override string GetName()
        {
            return "Enhanced Bowstring";
        }

        public override string GetDescription()
        {
            return "shooting interval -30%";
        }

        public override void Apply(Character ch)
        {
            var trap = (Mono.Entities.Traps.ArrowTrap) ch;

            trap.fireInterval *= 0.7f;
        }

        public override Upgrade Clone()
        {
            return new FasterFireUpgrade();
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[] { new ItemCost(GameResource.Money, 2000), };
        }
    }
}
