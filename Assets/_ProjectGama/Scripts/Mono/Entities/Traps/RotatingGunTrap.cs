using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Data.Upgrades.GunTrap;
using Assets._ProjectGama.Scripts.Interfaces;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Text;
using Assets._ProjectGama.Scripts.Data.AmmoEffects;
using Assets._ProjectGama.Scripts.Data.Upgrades.ArrowTrap;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Traps
{
    [JsonObject(MemberSerialization.OptIn)]
    public class RotatingGunTrap : GunTrap, ICanFire
    {
        public RotatingGunTrap()
        {
        }

        public override void Awake()
        {
            base.Awake();
        }
       
        public override void DoUpdate()
        {
            base.DoUpdate();
        }

        public override string GetUiStatsDescription()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"HP: {hp} / {maxHp}");
            sb.AppendLine($"Ammo: {ammo} / {maxAmmo}");

            return sb.ToString();
        }
    }
}
