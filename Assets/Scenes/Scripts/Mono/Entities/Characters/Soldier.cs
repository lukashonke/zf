using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Data;
using Assets.Scenes.Scripts.Data.Ai;
using Assets.Scenes.Scripts.Data.Ai.Activities;
using Assets.Scenes.Scripts.Data.Ai.Modules;
using Assets.Scenes.Scripts.Data.Ai.Modules.Other;
using Assets.Scenes.Scripts.Data.Ai.Modules.Soldiers;
using Assets.Scenes.Scripts.Data.Ai.Modules.Zombie;
using Assets.Scenes.Scripts.Data.Upgrades.Soldiers;
using Assets.Scenes.Scripts.Extensions;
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

        [JsonProperty] public int magazineCapacity = 10;
        [JsonProperty] public int magazineAmmo = 10;
        public bool isReloading = false;
        
        /// <summary>
        /// 1000 = 100% hit chance
        /// TODO do settings
        /// </summary>
        [JsonProperty] public int shootDamage = 10;
        [JsonProperty] public int totalAmmoCapacity = 50; // TODO ammo capacity + replenish
        [JsonProperty] public int currentAmmoCapacity = 50;
        [JsonProperty] public float maxShootDistance = 10f;

        [JsonProperty] public int baseAccuracy = 500; // accuracy at max range
        [JsonProperty] public int baseCriticalRate = 50; // crit rate at max range
        [JsonProperty] public int accuracyGainPerDistUnitCloser = 50;
        [JsonProperty] public int critRateGainPerDistUnitCloser = 50;
        [JsonProperty] public float maxAngleToShoot = 8f;
        [JsonProperty] public bool isHoldingFire = false;

        [JsonProperty] public int ammoRoundPrice = 1;

        [ES3NonSerializable][JsonIgnore] public GameObject projectile;

        [JsonProperty] public SoldierFocus focus;

        [JsonProperty] public SoldierHolder.SoldierWeapon currentWeapon = SoldierHolder.SoldierWeapon.Handgun;

        [JsonProperty] public bool hasGuardTarget = false;
        [JsonProperty] public Vector3 guardTarget;

        [JsonProperty] public int shootEmitNoiseDistance = 20;
        [JsonProperty] public int shootEmitNoiseAggro = 10;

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
            Ai = new PlayerAi(this, aggressionReduceInterval, activityUpdateInterval);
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
            Ai.Modules.Add(new BackupMeleeAttackModule(.25f, meleeAttackInterval));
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
                        if (CanFire(target.Value))
                        {
                            nextShoottime = Time.time + shootInterval;
                            Fire(target.Value);
                        }
                    }
                }
            }
        }

        public override bool CalculateCritical(ref int damage, AttackType type, Entity hitEntity)
        {
            if (type == AttackType.Ranged)
            {
                var distance = Utils.DistSqr(this.GetPosition(), hitEntity.GetPosition());

                var critChance = this.baseCriticalRate + (int)Math.Round((maxShootDistance - distance) * critRateGainPerDistUnitCloser);

                //Debug.Log($"crit rate: {critChance}");

                bool crit = Utils.ChanceCheck(critChance, 1000);
                if (crit)
                {
                    if(type == AttackType.Ranged) damage = (int) Math.Round(damage * primaryCriticalDamageMultiplier);

                    Gamesystem.Instance.GamespaceCanvas.AddMessage(hitEntity.GetPosition(), "Critical!", 1f);
                }
                /*else
                {
                    Gamesystem.Instance.GamespaceCanvas.AddMessage(hitEntity.GetPosition(), $"HIT", 1f);
                }*/

                return crit;
            }
            else
            {
                return base.CalculateCritical(ref damage, type, hitEntity);
            }
        }

        public bool CalculateIsMiss(float distance)
        {
            var hitChance = this.baseAccuracy + (int)((maxShootDistance - distance) * accuracyGainPerDistUnitCloser);

            hitChance = Math.Min(1000, hitChance);

            //Debug.Log($"hit chance {hitChance}");

            return !Utils.ChanceCheck(hitChance, 1000);
        }

        public override void Resupply()
        {
            base.Resupply();

            var boughtRounds = Gamesystem.Instance.Status.BuyRounds(ammoRoundPrice, totalAmmoCapacity, out int price);

            if (boughtRounds > 0)
            {
                magazineAmmo = Math.Min(boughtRounds, magazineCapacity);
                currentAmmoCapacity = Math.Max(0, boughtRounds - magazineAmmo);

                Gamesystem.Instance.GamespaceCanvas.AddMessage(GetPosition(), $"bought ammo for ${price}", 1f);
            }
            else
            {
                Gamesystem.Instance.GamespaceCanvas.AddMessage(GetPosition(), $"we dont have money for ammo!", 1f);
            }
        }

        public void Fire(Vector3 target)
        {
            if (magazineAmmo > 0)
            {
                var position = this.muzzle.transform.position;

                var dist = Utils.DistSqr(this.GetPosition(), target);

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
                projectile.damage = this.shootDamage;

                Physics2D.IgnoreCollision(bulletCollider, this.GetComponent<Collider2D>());
                if (parentEntity != null)
                {
                    Physics2D.IgnoreCollision(bulletCollider, this.parentEntity.GetComponent<Collider2D>());
                }

                bool doMiss = CalculateIsMiss(dist);
                var missDegrees = doMiss 
                    ? (Random.Range(5, 10) * (Utils.RandomBoolean() ? -1 : 1)) 
                    : Random.Range(-1, 1);

                /*if(doMiss)
                    Gamesystem.Instance.GamespaceCanvas.AddMessage(GetPosition(), $"MISS", 1f);
                else
                {
                    Gamesystem.Instance.GamespaceCanvas.AddMessage(GetPosition(), $"HIT", 1f);
                }*/
                //Debug.Log($"miss: {doMiss}");
                //Debug.DrawRay(position, heading * 10f, Color.green, 1f);

                var heading = Quaternion.Euler(new Vector3(0, 0, missDegrees)) * (target - position).normalized;


                rb.velocity = heading * projectile.speed;

                if (shootEffect != null)
                {
                    shootEffect.Play(true);
                }

                magazineAmmo--;

                EmitSound(this.shootEmitNoiseDistance, this.shootEmitNoiseAggro);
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
            if (currentAmmoCapacity == 0)
            {
                if (!HasActivity(typeof(GoForAmmoActivity)))
                {
                    Gamesystem.Instance.GamespaceCanvas.AddMessage(GetPosition(), "Outta ammo!", 1f);
                    AddActivity(new GoForAmmoActivity());
                }
                return;
            }

            isReloading = true;

            Gamesystem.Instance.GamespaceCanvas.AddMessage(this.GetPosition(), "reloading!", 1f);

            StartCoroutine(Reload());
        }

        public bool CanFire(Vector3 target)
        {
            if (isHoldingFire)
            {
                return false;
            }

            var angleToAttackTarget = 0f;

            if (attackTarget != null)
            {
                angleToAttackTarget = Utils.AngleToTarget(this.transform.rotation, GetPosition(), attackTarget.GetPosition());
            }

            return !isReloading && status != SoldierStatus.Panic && status != SoldierStatus.FastRetreat && Math.Abs(angleToAttackTarget) < maxAngleToShoot;
        }

        private IEnumerator Reload()
        {
            yield return new WaitForSeconds(reloadDuration);
            SetGunReloaded();
        }

        private void SetGunReloaded()
        {
            var toReload = Math.Min(magazineCapacity, currentAmmoCapacity);

            magazineAmmo = toReload;
            currentAmmoCapacity -= toReload;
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
                defaultLabel = "Do nothing",
                onClick = OnDoNothing
            },
            new CharacterAction
            {
                defaultLabel = "Guard",
                onClick = OnGuard
            },
            new CharacterAction
            {
                defaultLabel = "Hold fire",
                onClick = OnHoldFire,
                getText = (ch) => (((Soldier)ch).isHoldingFire ? "Resume fire" : "Hold fire"),
                getValue = (ch) => (((Soldier)ch).isHoldingFire ? 1 : 0),
            }
        };

        public static List<CharacterAction> GetActions()
        {
            return actions.ToList();
        }

        private static void OnDoNothing(List<Character> obj, int val)
        {
            foreach (Soldier soldier in obj.Where(o => o is Soldier))
            {
                soldier.focus = SoldierFocus.None;

                Gamesystem.Instance.GamespaceCanvas.AddMessage(soldier.GetPosition(), "I love that", 1f);
            }
        }

        private static void OnHoldFire(List<Character> obj, int val)
        {
            foreach (Soldier soldier in obj.Where(o => o is Soldier))
            {
                soldier.isHoldingFire = val == 1 ? false : true;

                if (val == 0)
                {
                    Gamesystem.Instance.GamespaceCanvas.AddMessage(soldier.GetPosition(), "I wont shoot.", 1f);
                }
                else
                {
                    Gamesystem.Instance.GamespaceCanvas.AddMessage(soldier.GetPosition(), "I will shoot.", 1f);
                }
            }
        }

        private static void OnGuard(List<Character> obj, int val)
        {
            foreach (Soldier soldier in obj.Where(o => o is Soldier))
            {
                soldier.focus = SoldierFocus.Guard;

                soldier.hasGuardTarget = true;
                soldier.guardTarget = soldier.GetPosition();

                Gamesystem.Instance.GamespaceCanvas.AddMessage(soldier.GetPosition(), "I'll guard this position", 1f);
            }
        }

        public void SetAutoShootTarget(Func<Vector3?> target)
        {
            this.autoShootTarget = target;
        }

        public override void DrawContextMenuActions()
        {
            base.DrawContextMenuActions();

            foreach (Upgrade upgrade in CharUtils.GetAvailableUpgrades(this, availableUpgrades))
            {
                if (GUILayout.Button($"Upgrade: {upgrade.GetName()} ${upgrade.GetCost()}"))
                {
                    ApplyUpgrade(upgrade);
                    OnContextMenuAction();
                }
            }

            //TODO swap costs

            if (currentWeapon != SoldierHolder.SoldierWeapon.Handgun && GUILayout.Button("Swap to handgun"))
            {
                var difference = Gamesystem.Instance.SoldierHolder.GetPriceDifference(currentWeapon,
                    SoldierHolder.SoldierWeapon.Handgun);

                if (difference <= 0 || Gamesystem.Instance.Status.CanBuy(difference))
                {
                    ChangeWeapon(SoldierHolder.SoldierWeapon.Handgun);
                    Gamesystem.Instance.Status.Buy(difference);
                }
                
                OnContextMenuAction();
            }

            if (currentWeapon != SoldierHolder.SoldierWeapon.Smg && GUILayout.Button($"Swap to SMG $({Gamesystem.Instance.SoldierHolder.GetPriceDifference(currentWeapon, SoldierHolder.SoldierWeapon.Smg)})"))
            {
                var difference = Gamesystem.Instance.SoldierHolder.GetPriceDifference(currentWeapon,
                    SoldierHolder.SoldierWeapon.Smg);

                if (difference <= 0 || Gamesystem.Instance.Status.CanBuy(difference))
                {
                    ChangeWeapon(SoldierHolder.SoldierWeapon.Smg);
                    Gamesystem.Instance.Status.Buy(difference);
                }
                OnContextMenuAction();
            }

            if (currentWeapon != SoldierHolder.SoldierWeapon.Rifle && GUILayout.Button($"Swap to Rifle $({Gamesystem.Instance.SoldierHolder.GetPriceDifference(currentWeapon, SoldierHolder.SoldierWeapon.Rifle)})"))
            {
                var difference = Gamesystem.Instance.SoldierHolder.GetPriceDifference(currentWeapon,
                    SoldierHolder.SoldierWeapon.Rifle);

                if (difference <= 0 || Gamesystem.Instance.Status.CanBuy(difference))
                {
                    ChangeWeapon(SoldierHolder.SoldierWeapon.Rifle);
                    Gamesystem.Instance.Status.Buy(difference);
                }
                OnContextMenuAction();
            }
        }

        public void ChangeWeapon(SoldierHolder.SoldierWeapon weapon)
        {
            this.currentWeapon = weapon;

            Gamesystem.Instance.SoldierHolder.ApplyWeaponChange(this, weapon);

            magazineAmmo = magazineCapacity;
            currentAmmoCapacity = totalAmmoCapacity;
        }

        public override void Cleanup()
        {

        }

        public override string GetInfoPanelTitle()
        {
            return $"Soldier (Lv{level})";
        }

        public override string GetInfoPanelDescription()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"HP: {hp} / {maxHp}");
            sb.AppendLine($"Ammo: {currentAmmoCapacity} / {totalAmmoCapacity}");
            sb.AppendLine($"Magazine: {magazineAmmo} / {magazineCapacity}");
            sb.AppendLine($"Cost: ${dailyWage} / day");
            sb.AppendLine($"Focus: {focus.ToString()}");
            if(isReloading) sb.AppendLine($"reloading");

            return sb.ToString();
        }

        public override bool OnGoToOrder(Vector3 goToPosition)
        {
            var objectsAt = Utils.GetObjectsAtPosition(goToPosition);
            foreach (Collider2D coll in objectsAt)
            {
                if (coll != null && coll.gameObject != null)
                {
                    var entity = coll.gameObject.GetEntity();
                    if (entity != null)
                    {
                        if (!this.IsFriendly(entity))
                        {
                            OverriddeAttackTarget(entity);
                            Gamesystem.Instance.GamespaceCanvas.AddMessage(this.GetPosition(), "I'll kill him!", 1f);
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        private void OverriddeAttackTarget(Entity target)
        {
            // hate new target so much to attack it
            var mostHated = Ai.GetMostHatedEntity();
            int aggroToAdd = 0;

            if (mostHated.Key != null)
            {
                aggroToAdd = mostHated.Value * 2;
            }

            aggroToAdd = Math.Max(1500, aggroToAdd);

            Ai.AddAggression(target, aggroToAdd, aggroToAdd);
        }

        private static readonly List<Upgrade> availableUpgrades = new List<Upgrade>()
        {
            new AmmoBackpackUpgrade(), new BodyArmorUpgrade(), new CombatTrainingUpgrade(), new ExpertCombatTrainingUpgrade(), new ExpertMindTrainingUpgrade(), new ExpertMeleeTrainingUpgrade(), new FullBodyArmorUpgrade(), new LongerKnivesUpgrade(), new MeleeTrainingUpgrade(), new MindTrainingUpgrade(), new SharperKnivesUpgrade()
        };
    }

    public enum SoldierStatus
    {
        None,
        Retreat,
        FastRetreat,
        Panic
    }
}
