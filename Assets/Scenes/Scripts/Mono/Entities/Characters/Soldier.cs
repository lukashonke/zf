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
using Assets.Scenes.Scripts.Mono.Entities.Structures;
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

    public enum FireMode
    {
        Single,
        Burst,
        FullAuto,
        AI
    }

    [JsonObject(MemberSerialization.OptIn)]
    public class Soldier : Player, ICanFire, ICanAutoFire
    {
        [Space(10f)]
        [Header("Soldier settings")]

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
        [JsonProperty] public int totalAmmoCapacity = 50;
        [JsonProperty] public int currentAmmoCapacity = 50;
        [JsonProperty] public float maxShootDistance = 10f;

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

        protected Func<GameObject> autoShootTarget = null;
        protected float nextMinShootTime = 0;

        public AnimationCurve aimDifficultyCurve;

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
            Ai.Modules.Add(new AimedFireAttackModule(aiUpdateInterval, maxShootDistance));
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

        private bool aimingStarted;
        private float aimingStartedTime;
        private float aimDuration;
        

        [Space(10f)]
        [Header("Shooting settings")]

        public AnimationCurve aimEffectivityReductionPerRange;
        public AnimationCurve burstFireAimReductionPerRange;

        // jsons
        public int aimStrengthPerSecond = 250;
        public int critRatePerSecond = 225;
        public int maxAimStrength = 800;
        public int maxCritRate = 800;
        public int minAccuracy = 50;
        public int minCritRate = 10;

        public FireMode forcedFireMode = FireMode.AI;
        public FireMode currentFireMode;
        public int semiautoFireRounds = 3;
        public int semiautoRoundReduceAimEffectivity = 100;

        public float distanceToSwapBurstFire = -1;
        public float distanceToSwapFullAuto = -1;

        public bool canFullAutoFire;
        public bool canBurstFire;

        private bool semiautoStarted;
        private int semiautoRoundsLeft = 0;
        private float nextFireModeCheck = 0;
        private float fireModeCheckInterval = .5f;

        public float aimingMovementSpeedPenalty = 0.8f;

        private void UpdateAimParameters()
        {
            // TODO update aimDuration, etc
        }

        private float burstFireStarted;

        // Update is called once per frame
        public override void Update()
        {
            base.Update();

            if (magazineAmmo <= 0 && !isReloading)
            {
                DoReload();
            }

            if (autoShootTarget != null && !isCurrentlyMeleeAttacking && attackTargetDistance < maxShootDistance)
            {
                //TODO update based on stress level and nearby enemies

                var target = autoShootTarget();
                if (target != null)
                {
                    UpdateAimParameters();

                    float dist = -1;

                    if (!aimingStarted 
                        && currentFireMode != FireMode.FullAuto
                        && !semiautoStarted) // full auto doesnt aim
                    {
                        aimingStarted = true;
                        aimingStartedTime = Time.time;

                        var targetEntity = target.GetEntity();
                        float targetSize = 1f;

                        if (targetEntity != null)
                        {
                            targetSize = targetEntity.size;
                        }

                        dist = Utils.DistSqr(GetPosition(), targetEntity != null ? targetEntity.GetPosition() : target.transform.position);

                        int requiredAimStrength = Utils.GetAimDifficulty(aimDifficultyCurve, dist, maxShootDistance, targetSize) - minAccuracy;

                        aimDuration = ((Math.Min(requiredAimStrength, maxAimStrength)) / (float)aimStrengthPerSecond);
                        Debug.Log($"{currentWeapon.ToString()} aim duration " + aimDuration);
                    }

                    if (nextFireModeCheck < Time.time)
                    {
                        if (forcedFireMode == FireMode.AI)
                        {
                            if (dist < 0)
                            {
                                var targetEntity = target.GetEntity();
                                dist = Utils.DistSqr(GetPosition(), targetEntity != null ? targetEntity.GetPosition() : target.transform.position);
                            }

                            if (canFullAutoFire && dist < distanceToSwapFullAuto)
                            {
                                this.currentFireMode = FireMode.FullAuto;
                            }
                            else if (canBurstFire && dist < distanceToSwapBurstFire)
                            {
                                this.currentFireMode = FireMode.Burst;
                            }
                            else
                            {
                                this.currentFireMode = FireMode.Single;
                            }
                        }
                        else
                        {
                            this.currentFireMode = this.forcedFireMode;
                        }

                        nextFireModeCheck = Time.time + fireModeCheckInterval;
                    }

                    if (currentFireMode == FireMode.FullAuto  // full auto doesnt aim
                        || (aimingStarted && aimingStartedTime + aimDuration < Time.time)
                        || (semiautoStarted && semiautoRoundsLeft > 0)) // aimed long enought
                    {
                        if (CanFire(target) && nextMinShootTime < Time.time)
                        {
                            if (currentFireMode == FireMode.Burst && !semiautoStarted)
                            {
                                semiautoStarted = true;
                                semiautoRoundsLeft = semiautoFireRounds;
                                burstFireStarted = Time.time;
                            }

                            nextMinShootTime = Time.time + shootInterval;
                            Fire(target);

                            if (--semiautoRoundsLeft <= 0)
                            {
                                semiautoStarted = false;
                            }

                            aimingStarted = false; // reset aiming
                            //aimingStartedTime = Time.time;

                            Debug.Log($"{currentWeapon.ToString()} ==============");
                        }
                    } 
                }
            }

            if (attackTarget == null)
            {
                aimingStarted = false;
            }

            RecalculateMovementSpeed();
        }

        public override void RecalculateMovementSpeed()
        {
            SetSpeed(moveSpeed * (currentMovementSpeedMultiplier + currentMovementBoost) * GetCarryMovementBonus() * (aimingStarted ? aimingMovementSpeedPenalty : 1f));
        }

        public override bool CalculateCritical(Projectile projectile, ref int damage, AttackType type, Entity hitEntity)
        {
            //TODO crit jen u prvního, u dalsich mnohem nizsi sance

            if (projectile != null)
            {
                bool crit = Utils.ChanceCheck(projectile.critRate / ((projectile.piercedCount+1)*2), projectile.aimDifficulty);
                if (crit)
                {
                    if(type == AttackType.Ranged) damage = (int) Math.Round(damage * primaryCriticalDamageMultiplier);

                    Gamesystem.Instance.GamespaceCanvas.AddMessage(hitEntity.GetPosition(), "Critical!", 1f);
                }

                return crit;
            }
            else
            {
                return base.CalculateCritical(projectile, ref damage, type, hitEntity);
            }
        }

        public void Fire(GameObject targetGo)
        {
            if (targetGo != null)
            {
                var position = this.muzzle.transform.position;

                var targetEntity = targetGo.GetEntity();
                var targetPosition = targetEntity.GetPosition();

                var dist = Utils.DistSqr(this.GetPosition(), targetPosition);

                var bulletInstance = Gamesystem.CreateObject(this.projectile, this.muzzle.transform.position, this.transform.rotation, false);

                if (rotateBeforeFiring)
                {
                    Quaternion newRotation = Quaternion.LookRotation(position - targetPosition, Vector3.forward);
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

                int aimDifficulty = Utils.GetAimDifficulty(aimDifficultyCurve, dist, maxShootDistance, targetEntity.size); // how difficult to hit target - 100 = range 1; 1000 = range 10
                var reduction = (1 - aimEffectivityReductionPerRange.Evaluate(dist / maxShootDistance));

                int finalAimingStrength = 0;
                int finalCritRate = 0;
                if (this.currentFireMode == FireMode.Single)
                {
                    int aimingStrength = (int) Math.Round((Time.time - aimingStartedTime) * (aimStrengthPerSecond));

                    finalAimingStrength = (int) (Math.Min(this.minAccuracy + aimingStrength, aimDifficulty) * reduction);
                    finalCritRate = (int) (Math.Min(Math.Round((Time.time - aimingStartedTime) * (critRatePerSecond)) + this.minCritRate, aimDifficulty) * reduction);
                }
                else if (this.currentFireMode == FireMode.Burst)
                {
                    int semiautoRoundIndex = semiautoFireRounds - semiautoRoundsLeft;
                    int aimingStrength = (int) Math.Round((burstFireStarted - aimingStartedTime) * (aimStrengthPerSecond));

                    finalAimingStrength = (int) (Math.Min(this.minAccuracy + aimingStrength, aimDifficulty) * reduction);
                    finalCritRate = (int) (Math.Min(Math.Round((burstFireStarted - aimingStartedTime) * (critRatePerSecond)) + this.minCritRate, aimDifficulty) * reduction);

                    if (semiautoRoundIndex > 0)
                    {
                        var burstFireReduction = 1 - semiautoRoundIndex * burstFireAimReductionPerRange.Evaluate(dist / maxShootDistance);

                        Debug.Log($"{currentWeapon.ToString()} burst reduction " + burstFireReduction);

                        finalAimingStrength = (int) (finalAimingStrength * burstFireReduction);
                        finalCritRate = (int) (finalCritRate * burstFireReduction);
                    }
                }
                else if (this.currentFireMode == FireMode.FullAuto)
                {
                    int aimingStrength = 0;

                    finalAimingStrength = (int) ((this.minAccuracy + aimingStrength) * reduction);
                    finalCritRate = (int) (this.minCritRate * reduction);
                }

                finalCritRate = Math.Min(maxCritRate, finalCritRate);

                Debug.Log($"{currentWeapon.ToString()} aim strength: {finalAimingStrength} / {aimDifficulty} - reduced {reduction} %      chance {finalAimingStrength/(float)aimDifficulty}");
                Debug.Log($"{currentWeapon.ToString()} crit rate: {finalCritRate} / {aimDifficulty} - reduction {reduction} %     chance {finalCritRate/(float)aimDifficulty}");

                Message($"{(int)(finalAimingStrength/(float)aimDifficulty*100)}% (crit {(int)(finalCritRate/(float)aimDifficulty*100)}%)");

                bool doMiss = !Utils.ChanceCheck(finalAimingStrength, aimDifficulty);
                var missDegrees = doMiss 
                    ? (Random.Range(1, 4) * (Utils.RandomBoolean() ? -1 : 1)) 
                    : 0;

                projectile.isMiss = doMiss;
                projectile.originalTarget = targetGo;

                projectile.aimDifficulty = aimDifficulty;
                projectile.aimStrength = finalAimingStrength;
                projectile.targetRange = dist;
                projectile.critRate = finalCritRate;

                //TODO crit rate set here

                /*if(doMiss)
                    Gamesystem.Instance.GamespaceCanvas.AddMessage(GetPosition(), $"MISS", 1f);
                else
                {
                    Gamesystem.Instance.GamespaceCanvas.AddMessage(GetPosition(), $"HIT", 1f);
                }*/
                //Debug.Log($"miss: {doMiss}");
                //Debug.DrawRay(position, heading * 10f, Color.green, 1f);

                var heading = Quaternion.Euler(new Vector3(0, 0, missDegrees)) * (targetPosition - position).normalized;
                rb.velocity = heading * projectile.speed;

                if (shootEffect != null)
                {
                    shootEffect.Play(true);
                }

                magazineAmmo--;
                EmitSound(this.shootEmitNoiseDistance, this.shootEmitNoiseAggro);

                animator?.SetTrigger("Shoot");

                Gamesystem.Instance.Status.BuyRounds(ammoRoundPrice, 1, out _);
            }
        }

        public override void Resupply()
        {
            base.Resupply();

            //var boughtRounds = Gamesystem.Instance.Status.BuyRounds(ammoRoundPrice, totalAmmoCapacity, out int price);

            magazineAmmo = magazineCapacity;
            currentAmmoCapacity = totalAmmoCapacity;

            /*if (boughtRounds > 0)
            {
                magazineAmmo = Math.Min(boughtRounds, magazineCapacity);
                currentAmmoCapacity = Math.Max(0, boughtRounds - magazineAmmo);

                //Gamesystem.Instance.GamespaceCanvas.AddMessage(GetPosition(), $"bought ammo for ${price}", 1f);
            }
            else
            {
                //Gamesystem.Instance.GamespaceCanvas.AddMessage(GetPosition(), $"we dont have money for ammo!", 1f);
            }*/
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

        public bool CanFire(GameObject target)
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

            //TODO nový panic - bude random strilet

            return magazineAmmo > 0 && !isReloading && status != SoldierStatus.Panic && status != SoldierStatus.FastRetreat && Math.Abs(angleToAttackTarget) < maxAngleToShoot;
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
                onClick = OnDoNothing,
                iconPath = "Order/ArrowBoldLeft",
            },
            new CharacterAction
            {
                defaultLabel = "Guard",
                onClick = OnGuard,
                iconPath = "Order/Badgeicon 1",
            },
            new CharacterAction
            {
                defaultLabel = "Hold fire",
                onClick = OnHoldFire,
                getText = (ch) => (((Soldier)ch).isHoldingFire ? "Resume fire" : "Hold fire"),
                getValue = (ch) => (((Soldier)ch).isHoldingFire ? 1 : 0),
            },
            new CharacterAction
            {
                defaultLabel = "Fire mode",
                onClick = OnFireModeChange,
                getText = GetFireModeText,
                getValue = GetFireModeValue,
            }
        };

        private static void OnFireModeChange(List<Character> arg1, int arg2)
        {
            var fireMode = (FireMode) arg2;

            foreach (Soldier soldier in arg1.Where(o => o is Soldier))
            {
                soldier.forcedFireMode = fireMode;

                Gamesystem.Instance.GamespaceCanvas.AddMessage(soldier.GetPosition(), "OK", 1f);
            }
        }

        private static FireMode GetNextFireMode(Soldier soldier)
        {
            List<FireMode> fireModes = new List<FireMode>();
            fireModes.Add(FireMode.AI);
            fireModes.Add(FireMode.Single);
            if(soldier.canBurstFire) fireModes.Add(FireMode.Burst);
            if(soldier.canFullAutoFire) fireModes.Add(FireMode.FullAuto);

            var index = fireModes.IndexOf(soldier.forcedFireMode);

            FireMode selected;
            if (index + 1 >= fireModes.Count)
            {
                selected = fireModes[0];
            }
            else
            {
                selected = fireModes[index + 1];
            }

            return selected;
        }

        private static int GetFireModeValue(Character arg)
        {
            var soldier = (Soldier) arg;

            var selected = GetNextFireMode(soldier);

            return (int) selected;
        }

        private static string GetFireModeText(Character arg)
        {
            var soldier = (Soldier) arg;

            return $"Fire mode: {soldier.forcedFireMode.ToString()}";
        }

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

        public void SetAutoShootTarget(Func<GameObject> target)
        {
            this.autoShootTarget = target;
        }

        public override void DrawContextMenuActions()
        {
            base.DrawContextMenuActions();

            foreach (Upgrade upgrade in CharUtils.GetAvailableUpgrades(this, availableUpgrades))
            {
                if (GUILayout.Button($"Upgrade: {upgrade.GetName()}"))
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

        public override List<Upgrade> GetAvailableUpgrades()
        {
            return availableUpgrades;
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

        public void Fire(Vector3 target)
        {
            throw new NotImplementedException();
        }

        public bool CanFire(Vector3 target)
        {
            throw new NotImplementedException();
        }

        public override string GetInfoPanelTitle()
        {
            return $"Soldier (Lv{level})";
        }

        public override string GetInfoPanelStatsDescription()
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
                        else if (entity is AmmoBox)
                        {
                            if (!HasActivity(typeof(GoForAmmoActivity)))
                            {
                                AddActivity(new GoForAmmoActivity());
                                Gamesystem.Instance.GamespaceCanvas.AddMessage(this.GetPosition(), "I'll go reload!", 1f);
                                return true;
                            }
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
