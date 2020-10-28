using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Mono;
using Assets.Scenes.Scripts.Mono.Building;
using Assets.Scenes.Scripts.Mono.Entities.Characters;

namespace Assets.Scenes.Scripts.Data.Upgrades.ArrowTraps
{
    public class DualshotUpgrade : Upgrade
    {
        public override string GetName()
        {
            return "Double Crossbow";
        }

        public override string GetDescription()
        {
            return "shots two arrows instead of one";
        }

        public override void Apply(Character ch)
        {
            var trap = (Mono.Entities.Traps.ArrowTrap) ch;

            trap.arrowsShot = 2;
        }

        public override void Revert(Character ch)
        {
            
        }

        public override Upgrade Clone()
        {
            return new DualshotUpgrade();
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[] { new ItemCost(GameResource.Money, 4000), };
        }
    }
}
