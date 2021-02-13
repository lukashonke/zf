using System;
using Assets._ProjectGama.Scripts.Data.Upgrades.ArrowTrap;
using Assets._ProjectGama.Scripts.Data.Upgrades.StunTrap;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Util;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.GunTrap
{
    public sealed class GunTrapDualShotUpgrade : Upgrade
    {
        public GunTrapDualShotUpgrade()
        {
            SetDisjunctiveUpgrades(new Type[] { typeof(GunTrapManualAimingUpgrade) });
        }

        public override string GetName()
        {
            return "2 Bullets";
        }

        public override string GetShortDescription()
        {
            return "trap fires two bullets at once";
        }

        public override string GetLongDescription()
        {
            return "Improves firepower of this trap by making it fire two bullets at once.";
        }

        public override void Apply(Character ch)
        {
            var trap = (ShootingTrap) ch;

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
            return 0;
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[0];
        }

        public override void OnHoverUpdate(Character character)
        {
            if (character is Mono.Entities.Traps.GunTrap trap)
            {
                var perpendicular = Utils.GetPerpendicularVector(trap.GetForwardVector()).normalized;

                var borderFrom1 = character.GetPosition() - perpendicular * (character.physicalSize / 2f);
                var borderFrom2 = character.GetPosition() + perpendicular * (character.physicalSize / 2f);
                var headingBorder = trap.GetForwardVector();

                var projectilesShot = 2;
                var from = character.GetPosition();

                var angle = -((trap.fireSpreadDegrees * projectilesShot) / 2f - (trap.fireSpreadDegrees / 2f));

                for (int i = 0; i < projectilesShot; i++)
                {
                    var heading = trap.GetForwardVector(angle);

                    ShapesDrawer.Draw(() => Shapes.Draw.Line(from, from + heading*trap.maxTriggerDistanceFromTrap), 0.1f, character.gameObject, false, nameof(GunTrapDualShotUpgrade) + "line" + i);

                    angle += trap.fireSpreadDegrees;
                }

                ShapesDrawer.Draw(() => Shapes.Draw.LineDashed(borderFrom1, borderFrom1 + headingBorder*trap.maxTriggerDistanceFromTrap), 0.1f, character.gameObject, false, nameof(GunTrapDualShotUpgrade) + "border1");
                ShapesDrawer.Draw(() => Shapes.Draw.LineDashed(borderFrom2, borderFrom2 + headingBorder*trap.maxTriggerDistanceFromTrap), 0.1f, character.gameObject, false, nameof(GunTrapDualShotUpgrade) + "border2");
            }
        }

        public override void OnHoverEnd(Character character)
        {
            base.OnHoverEnd(character);
            var projectilesShot = 2;
            for (int i = 0; i < projectilesShot; i++)
                ShapesDrawer.Remove(nameof(GunTrapDualShotUpgrade) + "line" + i);
            ShapesDrawer.Remove(nameof(GunTrapDualShotUpgrade) + "border1");
            ShapesDrawer.Remove(nameof(GunTrapDualShotUpgrade) + "border2");
        }
    }
}
