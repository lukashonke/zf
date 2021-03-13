using System;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.ShipCannonTrap
{
    public sealed class ShipCannonProjectileUpgrade : Upgrade
    {
        public ShipCannonProjectileUpgrade()
        {
            SetConditionUpgrades(new Type[] { typeof(ShipCannonPowerUpgrade )});
        }

        public override string GetName()
        {
            return "2 balls";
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
            var trap = (Mono.Entities.Traps.ShipCannonTrap) ch;

            trap.projectilesShot = 2;
            trap.maxAmmo = 2;
            trap.ammo = 2;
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
        
        public override void OnHoverUpdate(Entity entity)
        {
            if (entity is Mono.Entities.Traps.ShipCannonTrap trap)
            {
                var perpendicular = Utils.GetPerpendicularVector(trap.GetForwardVector()).normalized;

                var borderFrom1 = entity.GetPosition() - perpendicular * (entity.physicalSize / 2f);
                var borderFrom2 = entity.GetPosition() + perpendicular * (entity.physicalSize / 2f);
                var headingBorder = trap.GetForwardVector();

                var projectilesShot = 2;
                var from = entity.GetPosition();

                var angle = -((trap.fireSpreadDegrees * projectilesShot) / 2f - (trap.fireSpreadDegrees / 2f));

                for (int i = 0; i < projectilesShot; i++)
                {
                    var heading = trap.GetForwardVector(angle);

                    ShapesDrawer.Draw(() => Shapes.Draw.Line(from, from + heading*trap.maxTriggerDistanceFromTrap), 0.1f, entity.gameObject, false, nameof(ShipCannonProjectileUpgrade) + "line" + i);

                    angle += trap.fireSpreadDegrees;
                }

                ShapesDrawer.Draw(() => Shapes.Draw.LineDashed(borderFrom1, borderFrom1 + headingBorder*trap.maxTriggerDistanceFromTrap), 0.1f, entity.gameObject, false, nameof(ShipCannonProjectileUpgrade) + "border1");
                ShapesDrawer.Draw(() => Shapes.Draw.LineDashed(borderFrom2, borderFrom2 + headingBorder*trap.maxTriggerDistanceFromTrap), 0.1f, entity.gameObject, false, nameof(ShipCannonProjectileUpgrade) + "border2");
            }
        }

        public override void OnHoverEnd(Entity entity)
        {
            base.OnHoverEnd(entity);

            var projectilesShot = 2;
            for (int i = 0; i < projectilesShot; i++)
                ShapesDrawer.Remove(nameof(ShipCannonProjectileUpgrade) + "line" + i);
            ShapesDrawer.Remove(nameof(ShipCannonProjectileUpgrade) + "border1");
            ShapesDrawer.Remove(nameof(ShipCannonProjectileUpgrade) + "border2");
        }
    }
}
