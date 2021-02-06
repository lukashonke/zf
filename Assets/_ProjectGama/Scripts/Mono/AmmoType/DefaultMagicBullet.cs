using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.AmmoType
{
    public class DefaultMagicBullet : BaseAmmo
    {
        public override void CalculateDamage(ref int damage, bool isCritical, AttackType attackType, Entity receiver, Entity dealer)
        {
            
        }

        public override GameResource GetResource()
        {
            return GameResource.DefaultMagicBullet;
        }

        public override bool IsInfinite() => true;

        public override GameObject GetPrefab() => Gamesystem.Instance.references.defaultMagicBullet;
    }
}
