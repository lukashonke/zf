using System;
using Assets._ProjectGama.Scripts.Data.Upgrades.ArrowTrap;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Util;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.GunTrap
{
    public sealed class GunTrapManualAimingUpgrade : Upgrade
    {
        private const float angle = 45f;

        public GunTrapManualAimingUpgrade()
        {
            SetDisjunctiveUpgrades(new Type[] { typeof(GunTrapProjectile1Upgrade) });
        }

        public override string GetName()
        {
            return "Manual Aiming";
        }

        public override string GetShortDescription()
        {
            return "trap rotates 45 degrees to aim at enemies";
        }

        public override string GetLongDescription()
        {
            return "Improves accuracy of this trap by enabling workers to aim this trap at incoming enemies in a wide angle.";
        }

        public override void Apply(Entity ch)
        {
            var trap = (ShootingTrap) ch;

            trap.canAutoAim = true;
            trap.maxAngleToAutoFire = angle;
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

        public override void OnHoverUpdate(Entity entity)
        {
            if (entity is Mono.Entities.Traps.GunTrap trap)
            {
                var heading = trap.GetForwardVector(Utils.PingBetweenAngles(angle, 20));

                var heading1 = trap.GetForwardVector(angle);
                var heading2 = trap.GetForwardVector(-angle);

                var from1 = entity.GetPosition();

                ShapesDrawer.Draw(() => Shapes.Draw.LineDashed(from1, from1 + heading1*trap.maxTriggerDistanceFromTrap), 0.1f, entity.gameObject, false, nameof(GunTrapManualAimingUpgrade) + "border1");
                ShapesDrawer.Draw(() => Shapes.Draw.LineDashed(from1, from1 + heading2*trap.maxTriggerDistanceFromTrap), 0.1f, entity.gameObject, false, nameof(GunTrapManualAimingUpgrade) + "border2");
                ShapesDrawer.Draw(() => Shapes.Draw.Line(from1, from1 + heading*trap.maxTriggerDistanceFromTrap), 0.1f, entity.gameObject, false, nameof(GunTrapManualAimingUpgrade) + "line1");
            }
        }

        public override void OnHoverEnd(Entity entity)
        {
            base.OnHoverEnd(entity);
            ShapesDrawer.Remove(nameof(GunTrapManualAimingUpgrade) + "line1");
            ShapesDrawer.Remove(nameof(GunTrapManualAimingUpgrade) + "border1");
            ShapesDrawer.Remove(nameof(GunTrapManualAimingUpgrade) + "border2");
        }
    }
}
