using System;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;

namespace Assets._ProjectGama.Scripts.Data.AmmoType
{
    public class PiercingStoneBullet : BaseAmmo
    {
        public const float damageMul = 1.5f; // TODO?

        public override void CalculateDamage(ref int damage, bool isCritical, AttackType attackType, Entity receiver, Entity dealer)
        {
            damage = (int) Math.Round(damage * damageMul);
        }
    }
}
