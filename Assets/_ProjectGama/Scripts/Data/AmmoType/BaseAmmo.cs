using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;

namespace Assets._ProjectGama.Scripts.Data.AmmoType
{
    public abstract class BaseAmmo
    {
        public abstract void CalculateDamage(ref int damage, bool isCritical, AttackType attackType, Entity receiver,
            Entity dealer);
    }
}
