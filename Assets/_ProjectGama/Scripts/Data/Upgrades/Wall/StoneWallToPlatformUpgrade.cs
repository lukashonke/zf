using System;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data.Upgrades.ArrowTrap;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Util;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.StunTrap
{
    public sealed class StoneWallToPlatformUpgrade : Upgrade
    {
        public StoneWallToPlatformUpgrade()
        {
        }

        public override string GetName()
        {
            return "Upgrade to Platform";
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
            if (ch.prefabId == PrefabIds.StoneThinWall)
            {
                var wall = ch as Wall;

                var pos = wall.GetPosition();
                var rot = wall.transform.rotation;
                
                ch.DeleteMe();
                var newGo = Gamesystem.CreateObject(Gamesystem.Instance.GetPrefab(PrefabIds.StoneWall), pos, rot, true);
            }
        }

        public override UpgradeBranch GetUpgradeBranch()
        {
            return UpgradeBranch.Branch1;
        }

        public override int GetUpgradeIndex()
        {
            return 0;
        }

        public override bool OnApplyUpgradeCloseContextMenu()
        {
            return true;
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[] { new ItemCost(GameResource.Stone, 3) };
        }
    }
}
