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
    public class PiercingArrow : BaseAmmo
    {
        public const float damageMul = 1.5f; // TODO?

        public override void CalculateDamage(ref int damage, bool isCritical, AttackType attackType, Entity receiver, Entity dealer)
        {
            damage = (int) Math.Round(damage * damageMul);
        }

        public override GameResource GetResource()
        {
            return GameResource.PiercingArrow;
        }

        public override GameObject GetPrefab() => Gamesystem.Instance.references.piercingArrow;
    }
}
