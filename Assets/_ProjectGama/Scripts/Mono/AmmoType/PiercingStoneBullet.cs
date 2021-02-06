using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.AmmoType
{
    public class PiercingStoneBullet : BaseAmmo
    {
        public const float damageMul = 1.5f; // TODO?

        public const float stunDurationMul = 1.5f;

        public override void CalculateDamage(ref int damage, bool isCritical, AttackType attackType, Entity receiver, Entity dealer)
        {
            damage = (int) Math.Round(damage * damageMul);
        }

        public override GameResource GetResource()
        {
            return GameResource.PiercingStoneBullet;
        }

        public override float GetDuration(DebuffType type, float baseDuration)
        {
            if (type == DebuffType.Stun)
            {
                return baseDuration * stunDurationMul;
            }

            return baseDuration;
        }

        public override GameObject GetPrefab() => Gamesystem.Instance.references.piercingStoneBullet;
    }
}
