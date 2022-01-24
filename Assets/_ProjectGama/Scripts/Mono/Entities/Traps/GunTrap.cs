using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Data.Upgrades.GunTrap;
using Assets._ProjectGama.Scripts.Interfaces;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Text;
using Assets._ProjectGama.Scripts.Data.AmmoEffects;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Traps
{
    [JsonObject(MemberSerialization.OptIn)]
    public class GunTrap : ShootingTrap, ICanFire
    {
        private Animator animator;
        
        public GameObject[] muzzles;
        
        public ParticleSystem[] shootingEffects;

        
        public GunTrap()
        {
        }
        
        private int lastMuzzle = 0;
        
        public override Vector3 GetMuzzleForProjectilePosition(int index)
        {
            if (muzzles == null || muzzles.Length == 0) return base.GetMuzzleForProjectilePosition(index);

            if(index >= muzzles.Length) index = 0;
            return muzzles[index].transform.position;
        }

        public override void Awake()
        {
            base.Awake();
            this.animator = GetComponent<Animator>();
        }
       
        public override void DoUpdate()
        {
            base.DoUpdate();
            if (isReloading)
            {
                if (animator != null)
                {
                    this.animator.SetTrigger("reloading");
                }
            }
        }

        public override void PlayShootingEffect()
        {
            for (int i = 0; i < projectilesShot; i++)
            {
                shootingEffects[i].Play();
            }
        }

        public override void Fire(Vector3 target, Entity targetEntity)
        {
            base.Fire(target, targetEntity);

            if(animator != null) this.animator.SetTrigger("shooting");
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
