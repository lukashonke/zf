using System;
using Assets._ProjectGama.Scripts.Data.Upgrades.GunTrap;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Util;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.StunTrap
{
    public sealed class StunTrap6ShotUpgrade : Upgrade
    {
        public StunTrap6ShotUpgrade()
        {
            //SetConditionUpgrades(new Type[] { typeof(StunTrap3ShotUpgrade) });
        }

        public override string GetName()
        {
            return "6 Bullets";
        }

        public override string GetShortDescription()
        {
            return "fires 6 projectiles instead of 3";
        }

        public override string GetLongDescription()
        {
            return "TODO";
        }

        public override void Apply(Character ch)
        {
            var trap = (ShootingTrap) ch;

            trap.projectilesShot = 6;
            trap.maxAmmo = 6;
            trap.ammo = 6;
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

        public override void OnHoverUpdate(Character character)
        {
            if (character is Mono.Entities.Traps.StunTrap trap)
            {
                var perpendicular = Utils.GetPerpendicularVector(trap.GetForwardVector()).normalized;
                var projectilesShot = 6;
                var from = character.GetPosition();

                var angle = -((trap.fireSpreadDegrees * projectilesShot) / 2f - (trap.fireSpreadDegrees / 2f));

                for (int i = 0; i < projectilesShot; i++)
                {
                    var heading = trap.GetForwardVector(angle);

                    ShapesDrawer.Draw(() => Shapes.Draw.Line(from, from + heading*trap.maxTriggerDistanceFromTrap), 0.1f, character.gameObject, false, nameof(StunTrap3ShotUpgrade) + "line" + i);

                    angle += trap.fireSpreadDegrees;
                }

                var borderFrom1 = character.GetPosition() - perpendicular * (character.physicalSize / 2f);
                var borderFrom2 = character.GetPosition() + perpendicular * (character.physicalSize / 2f);
                var headingBorder = trap.GetForwardVector();

                ShapesDrawer.Draw(() => Shapes.Draw.LineDashed(borderFrom1, borderFrom1 + headingBorder*trap.maxTriggerDistanceFromTrap), 0.1f, character.gameObject, false, nameof(StunTrap3ShotUpgrade) + "border1");
                ShapesDrawer.Draw(() => Shapes.Draw.LineDashed(borderFrom2, borderFrom2 + headingBorder*trap.maxTriggerDistanceFromTrap), 0.1f, character.gameObject, false, nameof(StunTrap3ShotUpgrade) + "border2");
            }
        }

        public override void OnHoverEnd(Character character)
        {
            base.OnHoverEnd(character);

            var projectilesShot = 6;
            for (int i = 0; i < projectilesShot; i++)
                ShapesDrawer.Remove(nameof(StunTrap3ShotUpgrade) + "line" + i);

            ShapesDrawer.Remove(nameof(StunTrap3ShotUpgrade) + "border1");
            ShapesDrawer.Remove(nameof(StunTrap3ShotUpgrade) + "border2");
        }
    }
}
