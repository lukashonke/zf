using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Data;
using Assets.Scenes.Scripts.Data.Ai;
using Assets.Scenes.Scripts.Data.Ai.Modules;
using Assets.Scenes.Scripts.Data.Ai.Modules.Other;
using Assets.Scenes.Scripts.Data.Ai.Modules.Soldiers;
using Assets.Scenes.Scripts.Data.Ai.Modules.Zombie;
using Assets.Scenes.Scripts.Interfaces;
using Assets.Scenes.Scripts.Mono.Entities.Projectiles;
using Assets.Scenes.Scripts.Util;
using Newtonsoft.Json;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Scenes.Scripts.Mono.Entities.Characters
{
    public enum SoldierFocus
    {
        None,
        Automatic,
        Guard,
        Patrol
    }

    [JsonObject(MemberSerialization.OptIn)]
    public class Soldier : Player, ICanFire, ICanAutoFire
    {
        public GameObject muzzle;
        public ParticleSystem shootEffect;

        [JsonProperty] public float shootInterval = 0.5f;
        [JsonProperty] public float reloadDuration = 5f;
        [JsonProperty] public float aiUpdateInterval = 0.5f;
        [JsonProperty] public float visibilityRange = 15f;
        [JsonProperty] public bool rotateBeforeFiring = false;
        [JsonProperty] public float aggressionReduceInterval = 2f;
        [JsonProperty] public float meleeAttackInterval = 5f;

        [JsonProperty] public int magazineCapacity = 7;
        [JsonProperty] public int magazineAmmo = 7;
        [JsonProperty] public bool isReloading = false;

        /// <summary>
        /// 1000 = 100% hit chance
        /// TODO do settings
        /// </summary>
        [JsonProperty] public int minAccuracy = 1000;
        [JsonProperty] public float maxShootDistance = 10f;

        [ES3NonSerializable][JsonIgnore] public GameObject projectile;

        [JsonProperty] public SoldierFocus focus;

        [JsonProperty] public bool hasGuardTarget = false;
        [JsonProperty] public Vector3 guardTarget;

        protected Func<Vector3?> autoShootTarget = null;
        protected float nextShoottime = 0;

        public Soldier()
        {
            this.team = Team.Settlers;
        }

        public override void Awake()
        {
            base.Awake();

            Initialize();
        }

        public override void Start()
        {
            base.Start();
        }

        private void Initialize()
        {
            Ai = new BaseAi(this, aggressionReduceInterval);
            Ai.Modules = new List<AiModule>();
            Ai.Modules.Add(new HateSeenEnemyModule(aiUpdateInterval, visibilityRange));
            //Ai.Modules.Add(new AttackMostHatedModule(aiUpdateInterval));
            Ai.Modules.Add(new AttackClosestModule(aiUpdateInterval, true, () => true));
            //Ai.Modules.Add(new FireAttackModule(aiUpdateInterval, shootInterval, maxShootDistance));
            Ai.Modules.Add(new AutoFireAttackModule(aiUpdateInterval, maxShootDistance));
            Ai.Modules.Add(new KeepRotationAtAttackTargetModule(aiUpdateInterval));
            Ai.Modules.Add(new ReloadWhenIdleModule(aiUpdateInterval));
            //Ai.Modules.Add(new KeepDistanceFromAttackTargetModule(aiUpdateInterval));
            //Ai.Modules.Add(new EvadeAttackTargetModule(aiUpdateInterval));
            //Ai.Modules.Add(new WanderModule(aiUpdateInterval));
            Ai.Modules.Add(new FleeFromAttackTargetModule(aiUpdateInterval));
            Ai.Modules.Add(new BackupMeleeAttackModule(aiUpdateInterval, meleeAttackInterval));
            Ai.Modules.Add(new GuardPositionModule(aiUpdateInterval));
            Ai.Modules.Add(new BarracksModule(aiUpdateInterval));
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
        }

        // Update is called once per frame
        public override void Update()
        {
            base.Update();

            if (autoShootTarget != null && !isCurrentlyMeleeAttacking)
            {
                if (Time.time > nextShoottime)
                {
                    var target = autoShootTarget();
                    if (target.HasValue)
                    {
                        nextShoottime = Time.time + shootInterval;
                        Fire(target.Value);
                    }
                }
            }
        }

        public override bool CalculateCritical(ref int damage, AttackType type, Entity hitEntity)
        {
            return base.CalculateCritical(ref damage, type, hitEntity);
        }

        public void Fire(Vector3 target)
        {
            if (magazineAmmo > 0)
            {
                var position = this.muzzle.transform.position;

                var bulletInstance = Gamesystem.CreateObject(this.projectile, this.muzzle.transform.position, this.transform.rotation, false);

                //var newRotation = Utils.Utils.GetRotationToTarget(this.GetPosition(), target);
                //this.SetRotation(newRotation);

                if (rotateBeforeFiring)
                {
                    Quaternion newRotation = Quaternion.LookRotation(position - target, Vector3.forward);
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

                bool doMiss = Utils.ChanceCheck(this.minAccuracy, 1000);
                var missDegrees = doMiss ? 3 : 0;

                var heading = Quaternion.Euler(new Vector3(0, 0, Random.Range(-missDegrees, missDegrees))) * (target - position).normalized;

                rb.velocity = heading * projectile.speed;

                if (shootEffect != null)
                {
                    shootEffect.Play(true);
                }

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

        public override void DeleteMe(bool destroyGameobject=true)
        {
            base.DeleteMe(destroyGameobject);
        }

        private static CharacterAction[] actions = new CharacterAction[]
        {
            new CharacterAction
            {
                label = "Do nothing",
                onClick = OnDoNothing
            },
            new CharacterAction
            {
                label = "Guard",
                onClick = OnGuard
            },
            new CharacterAction
            {
                label = "Patrol TODO",
                onClick = OnPatrol
            }
        };

        private static void OnDoNothing(List<Character> obj)
        {
            foreach (Soldier soldier in obj.Where(o => o is Soldier))
            {
                soldier.focus = SoldierFocus.None;

                Gamesystem.Instance.GamespaceCanvas.AddMessage(soldier.GetPosition(), "I love that", 1f);
            }
        }

        private static void OnPatrol(List<Character> obj)
        {
            foreach (Soldier soldier in obj.Where(o => o is Soldier))
            {
                Gamesystem.Instance.GamespaceCanvas.AddMessage(soldier.GetPosition(), "omg this is TODO!", 1f);
            }
        }

        private static void OnGuard(List<Character> obj)
        {
            foreach (Soldier soldier in obj.Where(o => o is Soldier))
            {
                soldier.focus = SoldierFocus.Guard;

                soldier.hasGuardTarget = true;
                soldier.guardTarget = soldier.GetPosition();

                Gamesystem.Instance.GamespaceCanvas.AddMessage(soldier.GetPosition(), "I'll guard this position", 1f);
            }
        }

        public void SetFireTarget(Func<Vector3?> target)
        {
            this.autoShootTarget = target;
        }

        public static List<CharacterAction> GetActions()
        {
            return actions.ToList();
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
