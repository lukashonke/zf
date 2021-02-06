using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using ES3Types;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.AmmoType
{
    public abstract class BaseAmmo
    {
        public abstract void CalculateDamage(ref int damage, bool isCritical, AttackType attackType, Entity receiver,
            Entity dealer);

        public abstract GameResource GetResource();

        public virtual float GetDuration(DebuffType stun, float baseDuration)
        {
            return baseDuration;
        }

        public virtual bool IsInfinite()
        {
            return false;
        }

        public abstract GameObject GetPrefab();
    }
}
