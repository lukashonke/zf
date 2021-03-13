using System;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.ArrowTrap
{
    public sealed class ArrowTrapImprovedAimUpgrade : Upgrade
    {
        public const float angle = 70;

        public ArrowTrapImprovedAimUpgrade()
        {
            SetDisjunctiveUpgrades(new Type[] { typeof(ArrowTrapReloadSpeed1Upgrade )});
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

            trap.rotationSpeed += (int)(trap.rotationSpeed / 2f);
            trap.maxAngleToAutoFire = angle;
            trap.chanceProjectileCollideWithDeadBodyMul = 0.5f;
            trap.maxTriggerDistanceFromTrap += trap.maxTriggerDistanceFromTrap / 2;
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
            if (entity is Mono.Entities.Traps.ArrowTrap trap)
            {
                int distance = trap.maxTriggerDistanceFromTrap + trap.maxTriggerDistanceFromTrap / 2;
                var heading = trap.GetForwardVector(Utils.PingBetweenAngles(angle, 40));

                var heading1 = trap.GetForwardVector(angle);
                var heading2 = trap.GetForwardVector(-angle);

                var from1 = entity.GetPosition();

                ShapesDrawer.Draw(() => Shapes.Draw.LineDashed(from1, from1 + heading1*distance), 0.1f, entity.gameObject, false, nameof(ArrowTrapManualAimingUpgrade) + "border1");
                ShapesDrawer.Draw(() => Shapes.Draw.LineDashed(from1, from1 + heading2*distance), 0.1f, entity.gameObject, false, nameof(ArrowTrapManualAimingUpgrade) + "border2");
                ShapesDrawer.Draw(() => Shapes.Draw.Line(from1, from1 + heading*distance), 0.1f, entity.gameObject, false, nameof(ArrowTrapManualAimingUpgrade) + "line1");
            }
        }

        public override void OnHoverEnd(Entity entity)
        {
            base.OnHoverEnd(entity);
            ShapesDrawer.Remove(nameof(ArrowTrapManualAimingUpgrade) + "line1");
            ShapesDrawer.Remove(nameof(ArrowTrapManualAimingUpgrade) + "border1");
            ShapesDrawer.Remove(nameof(ArrowTrapManualAimingUpgrade) + "border2");
        }
    }
}
