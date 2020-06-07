using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Data.Ai;
using Assets.Scenes.Scripts.Data.Ai.Modules;
using Assets.Scenes.Scripts.Data.Ai.Modules.Other;
using Assets.Scenes.Scripts.Data.Ai.Modules.Zombie;
using Assets.Scenes.Scripts.Interfaces;
using Assets.Scenes.Scripts.Mono.Entities.Projectiles;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Scenes.Scripts.Mono.Entities.Characters
{
    public class Soldier : Player, ICanFire
    {
        public float shootInterval = 0.5f;
        public float reloadDuration = 5f;
        public float aiUpdateInterval = 0.5f;
        public float visibilityRange = 15f;
        public bool rotateBeforeFiring = false;
        public float aggressionReduceInterval = 2f;
        public float meleeAttackInterval = 5f;

        public int magazineCapacity = 7;
        public int magazineAmmo = 7;
        public bool isReloading = false;

        [ES3NonSerializable] public GameObject projectile;

        public Soldier()
        {
            this.team = Team.Settlers;
            Initialize();
        }

        public override void Awake()
        {
            base.Awake();
        }

        public override void Start()
        {
            base.Start();
            Gamesystem.Instance.GameobjectSelector.players.Add(this);
        }

        private void Initialize()
        {
            if (Ai != null) return;

            Ai = new BaseAi(aggressionReduceInterval);
            Ai.Modules = new List<AiModule>();
            Ai.Modules.Add(new HateSeenEnemyModule(ref aiUpdateInterval, ref visibilityRange));
            //Ai.Modules.Add(new AttackMostHatedModule(ref aiUpdateInterval));
            Ai.Modules.Add(new AttackClosestModule(ref aiUpdateInterval, true, () => true));
            Ai.Modules.Add(new FireAttackModule(ref aiUpdateInterval, ref shootInterval));
            Ai.Modules.Add(new KeepRotationAtAttackTargetModule(ref aiUpdateInterval));
            Ai.Modules.Add(new ReloadWhenIdleModule(ref aiUpdateInterval));
            //Ai.Modules.Add(new KeepDistanceFromAttackTargetModule(aiUpdateInterval));
            //Ai.Modules.Add(new EvadeAttackTargetModule(aiUpdateInterval));
            //Ai.Modules.Add(new WanderModule(aiUpdateInterval));
            Ai.Modules.Add(new FleeFromAttackTargetModule(ref aiUpdateInterval));
            Ai.Modules.Add(new BackupMeleeAttackModule(ref aiUpdateInterval, ref meleeAttackInterval));
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
        }

        // Update is called once per frame
        public override void Update()
        {
            base.Update();
        }

        public void Fire(Vector3 target)
        {
            if (magazineAmmo > 0)
            {
                var bulletInstance = Instantiate(this.projectile, GetPosition(), this.transform.rotation);

                //var newRotation = Utils.Utils.GetRotationToTarget(this.GetPosition(), target);
                //this.SetRotation(newRotation);

                if (rotateBeforeFiring)
                {
                    Quaternion newRotation = Quaternion.LookRotation(GetPosition() - target, Vector3.forward);
                    newRotation.x = 0;
                    newRotation.y = 0;

                    SetRotation(newRotation);
                }

                var rb = bulletInstance.GetComponent<Rigidbody2D>();
                var bulletCollider = bulletInstance.GetComponent<Collider2D>();
                var projectile = bulletInstance.GetComponent<Projectile>();

                projectile.team = this.team;
                projectile.owner = this;

                Physics2D.IgnoreCollision(bulletCollider, this.GetComponent<Collider2D>());
                if (parentEntity != null)
                {
                    Physics2D.IgnoreCollision(bulletCollider, this.parentEntity.GetComponent<Collider2D>());
                }

                var heading = Quaternion.Euler(new Vector3(0, 0, Random.Range(-5, 5))) * (target - this.GetPosition()).normalized;

                rb.velocity = heading * projectile.speed;

                magazineAmmo--;
            }
            else
            {
                if (!isReloading)
                {
                    DoReload();
                }
            }
        }

        public void DoReload()
        {
            isReloading = true;

            Gamesystem.Instance.GamespaceCanvas.AddMessage(this.GetPosition(), "reloading!", 1f);

            StartCoroutine(Reload());
        }

        public bool CanFire(Vector3 target)
        {
            return !isReloading && status != SoldierStatus.Panic && status != SoldierStatus.FastRetreat;
        }

        private IEnumerator Reload()
        {
            yield return new WaitForSeconds(reloadDuration);
            SetGunReloaded();
        }

        private void SetGunReloaded()
        {
            magazineAmmo = magazineCapacity;
            isReloading = false;
        }

        public override void DeleteMe()
        {
            base.DeleteMe();

            Gamesystem.Instance.GameobjectSelector.players.Remove(this);
        }

        public override void OnEnable()
        {
            base.OnEnable();
        }
 
        public override void OnDisable()
        {
            base.OnDisable();

            //Gamesystem.Instance.GameobjectSelector.selectables.Remove(this);
        }
    }

    public enum SoldierStatus
    {
        None,
        Retreat,
        FastRetreat,
        Panic
    }
}
