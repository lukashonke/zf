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
    public sealed class GunTrapImprovedAimUpgrade : Upgrade
    {
        private const float angle = 70f;

        public GunTrapImprovedAimUpgrade()
        {
            SetDisjunctiveUpgrades(new Type[] { typeof(GunTrapReloadSpeed1Upgrade )});
        }

        public override string GetName()
        {
            return "Improved Aiming";
        }

        public override string GetShortDescription()
        {
            return "increases aiming speed, angle, range and accuracy";
        }

        public override string GetLongDescription()
        {
            return "TODO";
        }

        public override void Apply(Entity ch)
        {
            var trap = (ShootingTrap) ch;

            trap.rotationSpeed += (int) (trap.rotationSpeed / 2f);
            trap.maxAngleToAutoFire = angle;
            trap.chanceProjectileCollideWithDeadBodyMul = 0.5f;
            trap.maxTriggerDistanceFromTrap += trap.maxTriggerDistanceFromTrap / 2;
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

        public override void OnHoverUpdate(Entity entity)
        {
            if (entity is Mono.Entities.Traps.GunTrap trap)
            {
                int distance = trap.maxTriggerDistanceFromTrap + trap.maxTriggerDistanceFromTrap / 2;
                var heading = trap.GetForwardVector(Utils.PingBetweenAngles(angle, 40));

                var heading1 = trap.GetForwardVector(angle);
                var heading2 = trap.GetForwardVector(-angle);

                var from1 = entity.GetPosition();

                ShapesDrawer.Draw(() => Shapes.Draw.LineDashed(from1, from1 + heading1*distance), 0.1f, entity.gameObject, false, nameof(GunTrapImprovedAimUpgrade) + "border1");
                ShapesDrawer.Draw(() => Shapes.Draw.LineDashed(from1, from1 + heading2*distance), 0.1f, entity.gameObject, false, nameof(GunTrapImprovedAimUpgrade) + "border2");
                ShapesDrawer.Draw(() => Shapes.Draw.Line(from1, from1 + heading*distance), 0.1f, entity.gameObject, false, nameof(GunTrapImprovedAimUpgrade) + "line1");
            }
        }

        public override void OnHoverEnd(Entity entity)
        {
            base.OnHoverEnd(entity);
            ShapesDrawer.Remove(nameof(GunTrapImprovedAimUpgrade) + "line1");
            ShapesDrawer.Remove(nameof(GunTrapImprovedAimUpgrade) + "border1");
            ShapesDrawer.Remove(nameof(GunTrapImprovedAimUpgrade) + "border2");
        }
    }
}
