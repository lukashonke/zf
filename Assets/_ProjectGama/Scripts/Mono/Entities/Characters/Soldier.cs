using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Data.Ai;
using Assets._ProjectGama.Scripts.Data.Ai.Modules;
using Assets._ProjectGama.Scripts.Data.Ai.Modules.Other;
using Assets._ProjectGama.Scripts.Data.Ai.Modules.Soldiers;
using Assets._ProjectGama.Scripts.Data.Upgrades.Soldiers;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Interfaces;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Characters
{
    /// <summary>
    /// soldier combats zombies that are not killed by traps
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public class Soldier : Player, ICanFire, ICanAutoFire
    {
        [FoldoutGroup("References")]
        public GameObject muzzle;
        [FoldoutGroup("References")]
        public ParticleSystem shootEffect;
        [FoldoutGroup("Reference")]
        public GameObject projectile;

        [FoldoutGroup("References")]
        public StatusbarData aimBar;
        [FoldoutGroup("References")]
        public StatusbarData reloadBar;

        [JsonProperty][FoldoutGroup("AI")]
        public float aggressionReduceInterval = 2f;
        [JsonProperty][FoldoutGroup("AI")]
        public float aiUpdateInterval = 0.5f;
        [JsonProperty][FoldoutGroup("AI")]
        public float visibilityRange = 15f;

        [JsonProperty][FoldoutGroup("Combat")]
        public bool rotateBeforeFiring = false;

        [JsonProperty][FoldoutGroup("Combat")] 
        public int meleeCriticalHitChance = 750;
        [JsonProperty][FoldoutGroup("Combat")] 
        public float meleeCriticalDamageMultiplier = 10;
        [JsonProperty][FoldoutGroup("Combat")] 
        public float rangedCriticalDamageMultiplier = 10;

        [JsonProperty][FoldoutGroup("Combat")] 
        public float aimingMovementSpeedPenalty = 0.8f;
        [JsonProperty][FoldoutGroup("Combat")]
        public SoldierFocus focus;

        [JsonProperty][FoldoutGroup("Combat")]
        public bool hasGuardTarget = false;
        [JsonProperty][FoldoutGroup("Combat")]
        public Vector3 guardTarget;

        [JsonProperty][FoldoutGroup("Shooting")]
        public float shootInterval = 0.5f;
        [JsonProperty][FoldoutGroup("Shooting")]
        public float fullAutoShootInterval = 0.2f;
        [JsonProperty][FoldoutGroup("Shooting")] 
        public float reloadDuration = 5f;

        [JsonProperty][FoldoutGroup("Shooting")] 
        public int magazineCapacity = 10;
        [JsonProperty][FoldoutGroup("Shooting")] 
        public int magazineAmmo = 10;
        [JsonProperty][FoldoutGroup("Shooting")] 
        public GameResource ammoType = GameResource.PistolAmmo;
        
        [FoldoutGroup("Shooting")][HideInInspector]
        public bool isReloading = false;
        
        [JsonProperty][FoldoutGroup("Shooting")]
        public int shootDamage = 10;
        [JsonProperty][FoldoutGroup("Shooting")]
        public float maxShootDistance = 10f;

        [JsonProperty][FoldoutGroup("Shooting")]
        public float maxAngleToShoot = 8f;
        [JsonProperty][FoldoutGroup("Shooting")]
        public bool isHoldingFire = false;
        
        [JsonProperty][FoldoutGroup("Shooting")]
        public SoldierWeapon currentWeapon = SoldierWeapon.Handgun;

        [JsonProperty][FoldoutGroup("Shooting")]
        public int shootEmitNoiseIntensity = 150;

        [FoldoutGroup("Shooting")]
        public AnimationCurve aimingDurationCurve;
        [FoldoutGroup("Shooting")]
        public AnimationCurve aimEffectivityReductionPerRange;
        [FoldoutGroup("Shooting")]
        public AnimationCurve critRateEffectivityReductionPerRange;
        [FoldoutGroup("Shooting")]
        public AnimationCurve fullAutoAimEffectivityReductionPerRange;
        [FoldoutGroup("Shooting")]
        public AnimationCurve fullAutoCritRateEffectivityReductionPerRange;

        [JsonProperty][FoldoutGroup("Shooting")]
        public int minAccuracy = 50;
        [JsonProperty][FoldoutGroup("Shooting")]
        public int minCritRate = 10;
        [JsonProperty][FoldoutGroup("Shooting")]
        public float minAimingDuration = 0.1f;

        [JsonProperty][FoldoutGroup("Shooting")]
        public FireMode forcedFireMode = FireMode.AI;
        [JsonProperty][FoldoutGroup("Shooting")]
        public FireMode currentFireMode;
        [JsonProperty][FoldoutGroup("Shooting")]
        public int semiautoFireRounds = 3;
        [JsonProperty][FoldoutGroup("Shooting")]
        public int burstFireReduceChancePerNextShot = 100;

        [JsonProperty][FoldoutGroup("Shooting")]
        public float distanceToSwapBurstFire = -1;
        [JsonProperty][FoldoutGroup("Shooting")]
        public float distanceToSwapFullAuto = -1;

        [JsonProperty][FoldoutGroup("Shooting")]
        public bool canFullAutoFire;
        [JsonProperty][FoldoutGroup("Shooting")]
        public bool canBurstFire;

        #region privates

        private bool semiautoStarted;
        private int semiautoRoundsLeft = 0;
        private float nextFireModeCheck = 0;
        private float fireModeCheckInterval = .5f;

        protected Func<GameObject> autoShootTarget = null;
        protected float nextMinShootTime = 0;

        private bool aimingStarted;
        private float aimDuration;
        private float aimingTime;
        private float burstFireStarted;

        #endregion

        public Soldier()
        {
            this.team = Team.Player;
        }

        public override void Awake()
        {
            base.Awake();

            Initialize();
        }

        public override void Start()
        {
            base.Start();

            if (statusbar != null)
            {
                aimBar = statusbar.LoadBar(StatusbarTypes.Aimbar, false);
                reloadBar = statusbar.LoadBar(StatusbarTypes.Reloadbar, false);
            }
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

        private void UpdateAimParameters()
        {
            // TODO update aimDuration, etc
        }

        // Update is called once per frame
        public override void Update()
        {
            base.Update();

            if (magazineAmmo <= 0 && !isReloading)
            {
                DoReload();
            }

            if (autoShootTarget != null && !isCurrentlyMeleeAttacking && attackTargetDistance < maxShootDistance && !isReloading && !attackingDisabled)
            {
                //TODO update based on stress level and nearby enemies

                var target = autoShootTarget();
                if (target != null)
                {
                    UpdateAimParameters();

                    float dist = -1;

                    if (!aimingStarted 
                        && currentFireMode != FireMode.FullAuto // not full auto
                        && !semiautoStarted) // full auto doesnt aim
                    {
                        aimingStarted = true;

                        var targetEntity = target.GetEntity();
                        float targetSize = 1f; // TODO zahrnout nejak spis do aiming duration

                        if (targetEntity != null)
                        {
                            targetSize = targetEntity.physicalSize;
                        }

                        dist = Utils.Dist1(GetPosition(), targetEntity != null ? targetEntity.GetPosition() : target.transform.position);
                        attackTargetDistance = dist;

                        aimDuration = Math.Max(minAimingDuration, aimingDurationCurve.Evaluate(dist / 10f));
                        Debug.Log($"{currentWeapon.ToString()} aim duration " + aimDuration);

                        aimingTime = 0;
                        aimBar.show = true;
                        aimBar.maxValue = (int) (aimDuration * 1000); // to ms
                        aimBar.value = 0;
                    }
                    else
                    {
                        if (CanFire(target))
                        {
                            aimingTime += Time.deltaTime;
                            if (aimBar.show)
                            {
                                aimBar.value = (int)(aimingTime * 1000); // to ms

                                statusbar.Recalculate(aimBar);
                            }
                        }
                    }

                    // check if fire mode needs to be switched if set as controlled by AI
                    if (nextFireModeCheck < Time.time)
                    {
                        if (forcedFireMode == FireMode.AI)
                        {
                            if (dist < 0)
                            {
                                var targetEntity = target.GetEntity();
                                dist = Utils.Dist1(GetPosition(), targetEntity != null ? targetEntity.GetPosition() : target.transform.position);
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
                        || (aimingStarted && aimingTime >= aimDuration)
                        || (semiautoStarted && semiautoRoundsLeft > 0)) // aimed long enought
                    {
                        if (CanFire(target) && nextMinShootTime < Time.time)
                        {
                            aimBar.show = false;
                            statusbar.Recalculate(aimBar);

                            if (currentFireMode == FireMode.Burst && !semiautoStarted)
                            {
                                semiautoStarted = true;
                                semiautoRoundsLeft = semiautoFireRounds;
                                burstFireStarted = Time.time;
                            }

                            if (currentFireMode == FireMode.FullAuto || currentFireMode == FireMode.Burst)
                            {
                                nextMinShootTime = Time.time + fullAutoShootInterval;
                            }

                            Fire(target);

                            if (--semiautoRoundsLeft <= 0)
                            {
                                semiautoStarted = false;
                            }

                            aimingStarted = false; // reset aiming

                            Debug.Log($"{currentWeapon.ToString()} ==============");
                        }
                    } 
                }
            }
            else
            {
                if (aimBar.shown)
                {
                    aimBar.show = false;
                    statusbar.Recalculate(aimBar);
                }
            }

            if (attackTarget == null)
            {
                aimingStarted = false;
            }

            RecalculateMovementSpeed();
        }

        public void Fire(GameObject targetGo)
        {
            if (targetGo != null)
            {
                if (aimBar.shown)
                {
                    aimBar.show = false;
                    statusbar.Recalculate(aimBar);
                }

                var position = this.muzzle.transform.position;

                var targetEntity = targetGo.GetEntity();
                var targetPosition = targetEntity.GetPosition();

                var dist = Utils.Dist1(this.GetPosition(), targetPosition);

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

                int hitChance; // 100% - 1000
                int critChance; // 100% - 1000

                switch (this.currentFireMode)
                {
                    case FireMode.Single:

                        float singleFireAccuracyChanceBonusMul = 1f; // TODO bonuses from upgrades, etc. apply here
                        float singleFireCritChanceBonusMul = 1f;

                        var aimReductionPerDistance = (1 - aimEffectivityReductionPerRange.Evaluate(dist / 10f));
                        var critReduction = (1 - critRateEffectivityReductionPerRange.Evaluate(dist / 10f));

                        hitChance = (int)Mathf.Clamp(1 * aimReductionPerDistance * singleFireAccuracyChanceBonusMul * 1000, minAccuracy, 1000);
                        critChance = (int)Mathf.Clamp(1 * critReduction * singleFireCritChanceBonusMul * 1000, minCritRate, 1000);

                        Debug.Log($"{currentWeapon.ToString()} accuracy reduced {aimReductionPerDistance}%      hit chance {hitChance / 1000f}");
                        Debug.Log($"{currentWeapon.ToString()} crit rate reduction {critReduction}%    crit chance {critChance / 1000f}");

                        break;
                    case FireMode.Burst:

                        int semiautoRoundIndex = semiautoFireRounds - semiautoRoundsLeft;

                        float burstFireAccuracyChanceBonusMul = 1f; // TODO bonuses from upgrades, etc. apply here
                        float burstFireCritChanceBonusMul = 1f;

                        var burstFireAimReductionPerDistance = (1 - aimEffectivityReductionPerRange.Evaluate(dist / 10f));
                        var burstFireCritReduction = (1 - critRateEffectivityReductionPerRange.Evaluate(dist / 10f));

                        hitChance = (int)Mathf.Clamp(1 * burstFireAimReductionPerDistance * burstFireAccuracyChanceBonusMul * 1000, minAccuracy, 1000);
                        critChance = (int)Mathf.Clamp(1 * burstFireCritReduction * burstFireCritChanceBonusMul * 1000, minCritRate, 1000);    

                        if (semiautoRoundIndex > 0)
                        {
                            hitChance = Mathf.Clamp(hitChance - burstFireReduceChancePerNextShot * semiautoRoundIndex, minAccuracy, 1000);
                            critChance = Mathf.Clamp(critChance - burstFireReduceChancePerNextShot * semiautoRoundIndex, minCritRate, 1000);
                        }

                        Debug.Log($"{currentWeapon.ToString()} accuracy reduced {burstFireAimReductionPerDistance}%      hit chance {hitChance / 1000f}");
                        Debug.Log($"{currentWeapon.ToString()} crit rate reduction {burstFireCritReduction}%    crit chance {critChance / 1000f}");

                        break;
                    case FireMode.FullAuto:

                        float fullAutoFireAccuracyChanceBonusMul = 1f; // TODO bonuses from upgrades, etc. apply here
                        float fullAutoFireCritChanceBonusMul = 1f;

                        var fullAutoAimReductionPerDistance = (1 - fullAutoAimEffectivityReductionPerRange.Evaluate(dist / 10f));
                        var fullAutoCritReduction = (1 - fullAutoCritRateEffectivityReductionPerRange.Evaluate(dist / 10f));

                        hitChance = (int)Mathf.Clamp(1 * fullAutoAimReductionPerDistance * fullAutoFireAccuracyChanceBonusMul * 1000, minAccuracy, 1000);
                        critChance = (int)Mathf.Clamp(1 * fullAutoCritReduction * fullAutoFireCritChanceBonusMul * 1000, minCritRate, 1000);

                        Debug.Log($"{currentWeapon.ToString()} accuracy reduced {fullAutoAimReductionPerDistance}%      hit chance {hitChance / 1000f}");
                        Debug.Log($"{currentWeapon.ToString()} crit rate reduction {fullAutoCritReduction}%    crit chance {critChance / 1000f}");

                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }

                Message($"{(int)(hitChance / 1000f * 100)}% (crit {(int)(critChance / 1000f * 100)}%)");

                bool doMiss = !Utils.ChanceCheck(hitChance, ShootingConstants.MaxChance);
                var missDegrees = doMiss 
                    ? (Random.Range(1, 4) * (Utils.RandomBoolean() ? -1 : 1)) 
                    : 0;

                projectile.isMiss = doMiss;
                projectile.originalTarget = targetGo;

                projectile.targetRange = dist;
                projectile.critRate = critChance;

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
                EmitSound(this.shootEmitNoiseIntensity);

                animator?.SetTrigger("Shoot");
            }
        }

        public override void RecalculateMovementSpeed()
        {
            switch (status)
            {
                case SoldierStatus.None:
                case SoldierStatus.Retreat:
                    SetSpeed(moveSpeed * (currentMovementSpeedMultiplier + currentMovementSpeedAdd) * GetCarryMovementBonus() * (aimingStarted ? aimingMovementSpeedPenalty : 1f));
                    break;
                case SoldierStatus.FastRetreat:
                case SoldierStatus.Panic:
                    SetSpeed(moveSpeed * (currentMovementSpeedMultiplier + currentMovementSpeedAdd) * GetCarryMovementBonus());
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public override int GetCriticalHitChance(AttackType type)
        {
            if (type == AttackType.Melee)
            {
                return meleeCriticalHitChance;
            }

            // ranged attacks are computed differently
            return 0;
        }

        public override float GetCriticalDamageMultiplier(AttackType type)
        {
            switch (type)
            {
                case AttackType.Ranged:
                    return rangedCriticalDamageMultiplier;
                case AttackType.Melee:
                    return meleeCriticalDamageMultiplier;
                default:
                    return 1;
            }
        }

        public override bool CalculateCritical(Projectile projectile, ref int damage, AttackType type, Entity hitEntity)
        {
            if (projectile != null)
            {
                bool crit = Utils.ChanceCheck(projectile.critRate / (projectile.piercedCount+1), ShootingConstants.MaxChance);
                if (crit)
                {
                    if(type == AttackType.Ranged) damage = (int) Math.Round(damage * GetCriticalDamageMultiplier(type));

                    Gamesystem.Instance.GamespaceCanvas.AddMessage(hitEntity.GetPosition(), "Critical!", 1f);
                }

                return crit;
            }
            else
            {
                return base.CalculateCritical(projectile, ref damage, type, hitEntity);
            }
        }

        public void DoReload()
        {
            isReloading = true;

            Gamesystem.Instance.GamespaceCanvas.AddMessage(this.GetPosition(), "reloading!", 1f);

            var boughtRounds = Gamesystem.Instance.Status.GetOrBuyAmmo(ammoType, magazineCapacity, out int price);

            if (boughtRounds > 0)
            {
                StartCoroutine(Reload(boughtRounds));
            }
        }

        private float angleToAttackTarget;
        private float nextAngleToAttackTargetTime;
        private float angleToAttackTimeInterval = .25f;

        public bool CanFire(GameObject target)
        {
            if (isHoldingFire)
            {
                return false;
            }

            if (nextAngleToAttackTargetTime < Time.time && attackTarget != null)
            {
                nextAngleToAttackTargetTime = Time.time + angleToAttackTimeInterval;
                angleToAttackTarget = Math.Abs(Utils.AngleToTarget(this.transform.rotation, GetPosition(), attackTarget.GetPosition()));
            }

            //TODO nový panic rezim - bude random strilet

            return magazineAmmo > 0 && !isReloading && status != SoldierStatus.Panic && status != SoldierStatus.FastRetreat && angleToAttackTarget < maxAngleToShoot;
        }

        private IEnumerator Reload(int roundsBought)
        {
            if (reloadBar != null)
            {
                reloadBar.show = true;
                reloadBar.maxValue = (int) (reloadDuration*1000); // as milliseconds
                reloadBar.value = 0;
            }

            var reloadDurationRemaining = reloadDuration;

            const float reloadRefreshRate = .1f;
            const int reloadRefreshRateMs = 100;

            while (reloadDurationRemaining > 0)
            {
                reloadDurationRemaining -= reloadRefreshRate;

                if (this.statusbar != null)
                {
                    this.reloadBar.value += reloadRefreshRateMs;
                    this.statusbar.Recalculate(reloadBar);
                }

                yield return new WaitForSeconds(reloadRefreshRate);
            }

            if (reloadBar != null && statusbar != null)
            {
                reloadBar.show = false;
                this.statusbar?.Recalculate(reloadBar);
            }
            
            SetGunReloaded(roundsBought);
        }

        private void SetGunReloaded(int roundsBought)
        {
            magazineAmmo = roundsBought;
            isReloading = false;
        }

        public override void DeleteMe()
        {
            base.DeleteMe();
        }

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

        private static CharacterAction[] actions;
        public static List<CharacterAction> GetActions()
        {
            if (actions == null)
            {
                actions = new CharacterAction[]
                {
                    new CharacterAction
                    {
                        defaultLabel = "Stop",
                        onClick = OnDoNothing,
                        icon = Gamesystem.Instance.orderStopIcon
                    },
                    new CharacterAction
                    {
                        defaultLabel = "Guard here",
                        onClick = OnGuard,
                        getText = (ch) => (((Soldier) ch).hasGuardTarget ? "Stop guarding" : "Guard here"),
                        getValue = (ch) => (((Soldier) ch).hasGuardTarget ? 1 : 0),
                        icon = Gamesystem.Instance.orderGuardIcon,
                        iconFunc = (ch) =>
                            (((Soldier) ch).hasGuardTarget
                                ? Gamesystem.Instance.orderStopGuardIcon
                                : Gamesystem.Instance.orderGuardIcon),
                    },
                    new CharacterAction
                    {
                        defaultLabel = "Hold fire",
                        onClick = OnHoldFire,
                        getText = (ch) => (((Soldier) ch).isHoldingFire ? "Resume fire" : "Hold fire"),
                        getValue = (ch) => (((Soldier) ch).isHoldingFire ? 1 : 0),
                        icon = Gamesystem.Instance.orderHoldFireIcon,
                        iconFunc = (ch) =>
                            (((Soldier) ch).isHoldingFire
                                ? Gamesystem.Instance.orderResumeFireIcon
                                : Gamesystem.Instance.orderHoldFireIcon),
                    },
                    new CharacterAction
                    {
                        defaultLabel = "Fire mode",
                        onClick = OnFireModeChange,
                        getText = GetFireModeText,
                        getValue = GetFireModeValue,
                        icon = Gamesystem.Instance.orderSingleFireIcon,
                        iconFunc = (ch) =>
                        {
                            switch (((Soldier) ch).forcedFireMode)
                            {
                                case FireMode.Single:
                                    return Gamesystem.Instance.orderSingleFireIcon;
                                case FireMode.Burst:
                                    return Gamesystem.Instance.orderBurstFireIcon;
                                case FireMode.FullAuto:
                                    return Gamesystem.Instance.orderAutoFireIcon;
                                case FireMode.AI:
                                    return Gamesystem.Instance.orderAiFireIcon;
                                default:
                                    throw new ArgumentOutOfRangeException();
                            }
                        },
                    }
                };
            }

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
                //TODO this doesnt work with many selected
                if (val == 1 && soldier.focus == SoldierFocus.Guard)
                {
                    soldier.focus = SoldierFocus.None;

                    soldier.hasGuardTarget = false;
                    soldier.guardTarget = soldier.GetPosition();
                    Gamesystem.Instance.GamespaceCanvas.AddMessage(soldier.GetPosition(), "I will stop guarding this position", 1f);
                }
                else if(soldier.focus != SoldierFocus.Guard && val == 0)
                {
                    soldier.focus = SoldierFocus.Guard;

                    soldier.hasGuardTarget = true;
                    soldier.guardTarget = soldier.GetPosition();
                    Gamesystem.Instance.GamespaceCanvas.AddMessage(soldier.GetPosition(), "I will guard this position", 1f);
                }
            }
        }

        public void SetAutoShootTarget(Func<GameObject> target)
        {
            this.autoShootTarget = target;
        }

        public override List<Upgrade> GetAvailableUpgrades()
        {
            return availableUpgrades;
        }

        public void ChangeWeapon(SoldierWeapon weapon)
        {
            this.currentWeapon = weapon;

            //Gamesystem.Instance.SoldierHolder.ApplyWeaponChange(this, weapon);

            magazineAmmo = magazineCapacity;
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

        public override string GetInfoPanelBriefDescription()
        {
            return "Soldier takes care of stuff when all lines of defences fail.";
        }

        public override string GetInfoPanelStatsDescription()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"HP: {hp} / {maxHp}");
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
                        /*else if (entity is AmmoBox)
                        {
                            if (!HasActivity(typeof(GoForAmmoActivity)))
                            {
                                AddActivity(new GoForAmmoActivity());
                                Gamesystem.Instance.GamespaceCanvas.AddMessage(this.GetPosition(), "I'll go reload!", 1f);
                                return true;
                            }
                        }*/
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

        public override bool HasHoverSelectedInfo()
        {
            return true;
        }

        protected override IEnumerator OnHoverSelectedTick()
        {
            if (hasGuardTarget)
            {
                RemoveLines();

                AddLine(() =>
                {
                    return new Vector3[] {this.GetPosition(), guardTarget};
                }, LineStyle.Basic);
            }

            return null;
        }

        private static readonly List<Upgrade> availableUpgrades = new List<Upgrade>()
        {
            new BodyArmorUpgrade(), new CombatTrainingUpgrade(), new ExpertCombatTrainingUpgrade(), new ExpertMindTrainingUpgrade(), new ExpertMeleeTrainingUpgrade(), new FullBodyArmorUpgrade(), new LongerKnivesUpgrade(), new MeleeTrainingUpgrade(), new MindTrainingUpgrade(), new SharperKnivesUpgrade()
        };
    }
}
