using System.Collections.Generic;
using System.Linq;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Actions;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Newtonsoft.Json;

namespace _ProjectGama.Scripts.Mono.Entities.Structures.Buildings
{
    [JsonObject(MemberSerialization.OptIn)]
    public class Forge : Structure
    {
        public Forge()
        {
        }
        
        private static PlayerOrder[] actions;
        public static List<PlayerOrder> GetActions()
        {
            if (actions == null)
            {
                actions = new PlayerOrder[]
                {
                    OrderBuilder.CreateUnlockOrder(0, "Unlock Simple Guns", "Unlocks simple stone ammo guns for traps and soldiers.", null, UpgradeIds.UnlockStoneGuns, new List<PrefabIds>() { PrefabIds.GunTrap, PrefabIds.RotatingGunTrap, PrefabIds.Blunderbussman }, null, null),
                    OrderBuilder.CreateUnlockOrder(1, "Unlock Physical Traps", "Unlocks some physics based traps.", null, UpgradeIds.UnlockPhysicalTraps, new List<PrefabIds>() { PrefabIds.PushTrap, PrefabIds.RotateChainTrap, PrefabIds.BearTrap }, null, null),
                    OrderBuilder.CreateUnlockOrder(2, "Unlock Monster Essence", "Unlocks tools for monster essence extraction.", null, UpgradeIds.UnlockMonsterEssence, new List<PrefabIds>() { PrefabIds.CorpsePullTrap, PrefabIds.Scientist }, null, null),
                    OrderBuilder.CreateUnlockOrder(3, "Unlock Iron Guns", "Unlocks advanced iron ammo guns for traps and soldiers", null, UpgradeIds.UnlockIronGuns, new List<PrefabIds>() { PrefabIds.MachinegunTrap, PrefabIds.Machinegunman, PrefabIds.ShotgunTrap }, null, null),
                    OrderBuilder.CreateUnlockOrder(4, "Unlock Explosions", "Unlocks advanced iron ammo guns for traps and soldiers", null, UpgradeIds.UnlockExplosions, new List<PrefabIds>() { PrefabIds.ShipCannonTrap, PrefabIds.BlowupManTrap, PrefabIds.FlamethrowerTrap }, null, null),
                };
            }

            return actions.ToList();
        }
    }
}
