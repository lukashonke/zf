using System;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data.Upgrades.ArrowTrap;
using Assets._ProjectGama.Scripts.Data.Upgrades.GunTrap;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Util;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.StunTrap
{
    public sealed class StunTrapProjectile1Upgrade : Upgrade
    {
        public StunTrapProjectile1Upgrade()
        {
            //SetDisjunctiveUpgrades(new Type[] { typeof(StunTrapManualAimUpgrade) });
        }

        public override string GetName()
        {
            return "5 Bullets";
        }

        public override string GetShortDescription()
        {
            return "trap fires 5 bullets with spread at once";
        }

        public override string GetLongDescription()
        {
            return "TODO";
        }

        public override void Apply(Entity ch)
        {
            var trap = (ShootingTrap) ch;

            trap.projectilesShot = 5;
            trap.maxAmmo = 5;
            trap.ammo = 5;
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
            return new ItemCost[] { new ItemCost(GameResource.Wood, 100), new ItemCost(GameResource.DemonEssence, 100) };
        }

        public override void OnHoverUpdate(Entity entity)
        {
            if (entity is Mono.Entities.Traps.StunTrap trap)
            {
                var perpendicular = Utils.GetPerpendicularVector(trap.GetForwardVector()).normalized;
                var projectilesShot = 5;
                var from = entity.GetPosition();

                var angle = -((trap.fireSpreadDegrees * projectilesShot) / 2f - (trap.fireSpreadDegrees / 2f));

                for (int i = 0; i < projectilesShot; i++)
                {
                    var heading = trap.GetForwardVector(angle);

                    ShapesDrawer.Draw(() => Shapes.Draw.Line(from, from + heading*trap.maxTriggerDistanceFromTrap), 0.1f, entity.gameObject, false, nameof(StunTrapProjectile1Upgrade) + "line" + i);

                    angle += trap.fireSpreadDegrees;
                }

                var borderFrom1 = entity.GetPosition() - perpendicular * (entity.physicalSize / 2f);
                var borderFrom2 = entity.GetPosition() + perpendicular * (entity.physicalSize / 2f);
                var headingBorder = trap.GetForwardVector();

                ShapesDrawer.Draw(() => Shapes.Draw.LineDashed(borderFrom1, borderFrom1 + headingBorder*trap.maxTriggerDistanceFromTrap), 0.1f, entity.gameObject, false, nameof(StunTrapProjectile1Upgrade) + "border1");
                ShapesDrawer.Draw(() => Shapes.Draw.LineDashed(borderFrom2, borderFrom2 + headingBorder*trap.maxTriggerDistanceFromTrap), 0.1f, entity.gameObject, false, nameof(StunTrapProjectile1Upgrade) + "border2");
            }
        }

        public override void OnHoverEnd(Entity entity)
        {
            base.OnHoverEnd(entity);

            var projectilesShot = 5;
            for (int i = 0; i < projectilesShot; i++)
                ShapesDrawer.Remove(nameof(StunTrapProjectile1Upgrade) + "line" + i);

            ShapesDrawer.Remove(nameof(StunTrapProjectile1Upgrade) + "border1");
            ShapesDrawer.Remove(nameof(StunTrapProjectile1Upgrade) + "border2");
        }
    }
}
