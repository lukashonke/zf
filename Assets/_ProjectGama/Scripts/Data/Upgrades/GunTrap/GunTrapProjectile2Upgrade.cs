using System;
using Assets._ProjectGama.Scripts.Data.Upgrades.ArrowTrap;
using Assets._ProjectGama.Scripts.Data.Upgrades.StunTrap;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Util;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.GunTrap
{
    public sealed class GunTrapProjectile2Upgrade : Upgrade
    {
        public GunTrapProjectile2Upgrade()
        {
            SetConditionUpgrades(new Type[] { typeof(GunTrapProjectile1Upgrade) });
        }

        public override string GetName()
        {
            return "4 Bullets";
        }

        public override string GetShortDescription()
        {
            return "trap fires 4 bullets at once";
        }

        public override string GetLongDescription()
        {
            return "Improves firepower of this trap by making it fire 4 bullets at once.";
        }

        public override void Apply(Entity ch)
        {
            var trap = (ShootingTrap)ch;

            trap.projectilesShot = 4;
            trap.maxAmmo = 4;
            trap.ammo = 4;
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
            return new ItemCost[0];
        }

        public override void OnHoverUpdate(Entity entity)
        {
            if (entity is Mono.Entities.Traps.GunTrap trap)
            {
                var perpendicular = Utils.GetPerpendicularVector(trap.GetForwardVector()).normalized;

                var borderFrom1 = entity.GetPosition() - perpendicular * (entity.physicalSize / 2f);
                var borderFrom2 = entity.GetPosition() + perpendicular * (entity.physicalSize / 2f);
                var headingBorder = trap.GetForwardVector();

                var projectilesShot = 4;
                var from = entity.GetPosition();

                var angle = -((trap.fireSpreadDegrees * projectilesShot) / 2f - (trap.fireSpreadDegrees / 2f));

                for (int i = 0; i < projectilesShot; i++)
                {
                    var heading = trap.GetForwardVector(angle);

                    ShapesDrawer.Draw(() => Shapes.Draw.Line(from, from + heading*trap.maxTriggerDistanceFromTrap), 0.1f, entity.gameObject, false, nameof(GunTrapProjectile2Upgrade) + "line" + i);

                    angle += trap.fireSpreadDegrees;
                }

                ShapesDrawer.Draw(() => Shapes.Draw.LineDashed(borderFrom1, borderFrom1 + headingBorder*trap.maxTriggerDistanceFromTrap), 0.1f, entity.gameObject, false, nameof(GunTrapProjectile2Upgrade) + "border1");
                ShapesDrawer.Draw(() => Shapes.Draw.LineDashed(borderFrom2, borderFrom2 + headingBorder*trap.maxTriggerDistanceFromTrap), 0.1f, entity.gameObject, false, nameof(GunTrapProjectile2Upgrade) + "border2");
            }
        }

        public override void OnHoverEnd(Entity entity)
        {
            base.OnHoverEnd(entity);
            var projectilesShot = 4;
            for (int i = 0; i < projectilesShot; i++)
                ShapesDrawer.Remove(nameof(GunTrapProjectile2Upgrade) + "line" + i);

            ShapesDrawer.Remove(nameof(GunTrapProjectile2Upgrade) + "border1");
            ShapesDrawer.Remove(nameof(GunTrapProjectile2Upgrade) + "border2");
        }
    }
}
