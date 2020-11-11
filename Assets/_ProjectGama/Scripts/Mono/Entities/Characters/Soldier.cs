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
using PathologicalGames;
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
        [HideInInspector][FoldoutGroup("References")][PropertyTooltip("Child object where projectiles are spawned.")]
        public GameObject muzzle;
        [FoldoutGroup("References")][PropertyTooltip("VFX effect when soldier shoots.")]
        public ParticleSystem shootEffect;
        [FoldoutGroup("References")][PropertyTooltip("Prefab of projectile for shooting.")]
        public GameObject projectile;
        [FoldoutGroup("References")][PropertyTooltip("Weapon soldier holds if separated from soldiers animations.")]
        public GameObject weapon;

        [HideInInspector][FoldoutGroup("References")][PropertyTooltip("Shows progress of aiming.")]
        public StatusbarData aimBar;
        [HideInInspector][FoldoutGroup("References")][PropertyTooltip("Shows progress of reloading.")]
        public StatusbarData reloadBar;

        [JsonProperty][FoldoutGroup("AI")][PropertyTooltip("All historically hated entities are continously 'forgotten' by decreasing their hatred value. This interval specifies how often is hatred reduced. Lower value means if forgets hated objects more quickly.")]
        public float aggressionReduceInterval = 2f;
        [JsonProperty][FoldoutGroup("AI")][PropertyTooltip("How often are AI modules updated. Lower value means more responsive AI.")]
        public float aiUpdateInterval = 0.5f;
        [JsonProperty][FoldoutGroup("AI")][PropertyTooltip("Max distance in which other entities can be seen.")]
        public float visibilityRange = 15f;

        [JsonProperty][FoldoutGroup("Combat")][PropertyTooltip("Specifies if soldier is automatically rotated towards its attack target when it fires.")]
        public bool instantRotateTowardsTargetBeforeFiring = false;

        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Melee")][PropertyTooltip("True if this soldier can melee attack.")]
        public bool hasMeleeAttack = true;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Melee")][PropertyTooltip("Curve for moving melee weapon")]
        public AnimationCurve meleeAnimationCurve;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Melee")][PropertyTooltip("Critical change of melee attack. Max is 1000.")]
        public int meleeCriticalHitChance = 750;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Melee")][PropertyTooltip("If melee critical hit, damage is multiplied by this value.")]
        public float meleeCriticalDamageMultiplier = 10;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][PropertyTooltip("If ranged critical hit, damage is multiplied by this value.")]
        public float rangedCriticalDamageMultiplier = 10;

        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][PropertyTooltip("Movement speed is decreased by this value when soldier is aiming at attack target.")]
        public float aimingMovementSpeedPenalty = 0.8f;
        [JsonProperty][FoldoutGroup("Combat")][PropertyTooltip("Soldier's order to guard or patrol.")]
        public SoldierFocus soldierGuardingFocus;

        [JsonProperty][FoldoutGroup("Combat")][PropertyTooltip("If true, soldier will attempt to stay in 'guard target' location. He can run away from enemies tho if needed, but then he will return.")]
        public bool hasGuardTarget = false;
        [JsonProperty][FoldoutGroup("Combat")][PropertyTooltip("The position to be guarded")]
        public Vector3 guardTarget;

        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][PropertyTooltip("True if this soldier has ranged attack.")]
        public bool hasRangedAttack = true;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][PropertyTooltip("When automatic fire (machine gun) is opened, how often will it fire. 0.2 means 5 rounds/sec.")]
        public float fullAutoShootInterval = 0.2f;
        [JsonProperty][FoldoutGroup("Combat")] [BoxGroup("Combat/Ranged")][PropertyTooltip("How long it takes to reload gun (restore magazine to its max capacity).")]
        public float reloadDuration = 5f;

        [JsonProperty][FoldoutGroup("Combat")] [BoxGroup("Combat/Ranged")][PropertyTooltip("How many rounds can be in magazine.")]
        public int magazineCapacity = 10;
        [JsonProperty][FoldoutGroup("Combat")] [BoxGroup("Combat/Ranged")][PropertyTooltip("How many rounds are currently in magazine.")]
        public int magazineAmmo = 10;
        [JsonProperty][FoldoutGroup("Combat")] [BoxGroup("Combat/Ranged")][PropertyTooltip("Ammo type consumed by this soldier when shooting.")]
        public GameResource ammoType = GameResource.PistolAmmo;
        
        [FoldoutGroup("Combat")][HideInInspector][PropertyTooltip("If true, the soldier is currently reloading and cannot fire.")]
        public bool isReloading = false;
        
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][PropertyTooltip("Base damage done by projectiles fired by this soldier.")]
        public int shootDamage = 10;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][PropertyTooltip("How far can the soldier shoot.")]
        public float maxShootDistance = 10f;

        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][PropertyTooltip("Soldier can shoot only if he's rotated toward its attack target. This is the maximum angle difference between soldier and its attack target. Lower value means the soldier takes more time to shoot as he needs to rotate more precisely.")]
        public float maxAngleToShoot = 8f;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][PropertyTooltip("The soldier is ordered to hold fire and not shoot.")]
        public bool isHoldingFire = false;
        
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][PropertyTooltip("Weapon of the soldier.")]
        public SoldierWeapon currentWeapon = SoldierWeapon.Handgun;

        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][PropertyTooltip("How much noise is emited by this soldier when it shoots. The stronger is the noise, the further it travels.")]
        public int shootEmitNoiseIntensity = 150;

        [FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][PropertyTooltip("Curve which sais how long it takes to aim based on distance to attack target.")]
        public AnimationCurve aimingDurationCurve;
        [FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][PropertyTooltip("Curve which sais how much accuracy is decreased based on distance to attack target.")]
        public AnimationCurve aimEffectivityReductionPerRange;
        [FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][PropertyTooltip("Curve which sais how much critical chance is decreased based on distance to attack target.")]
        public AnimationCurve critRateEffectivityReductionPerRange;
        [FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][PropertyTooltip("Only when fully automatic fire. Curve which sais how much accuracy is decreased based on distance to attack target.")]
        public AnimationCurve fullAutoAimEffectivityReductionPerRange;
        [FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][PropertyTooltip("Only when fully automatic fire. Curve which sais how much critical chance is decreased based on distance to attack target.")]
        public AnimationCurve fullAutoCritRateEffectivityReductionPerRange;

        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][MaxValue(1000)][PropertyTooltip("Minimum accuracy of every projectile. Max value is 1000 (100% hit chance always).")]
        public int minAccuracy = 50;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][MaxValue(1000)][PropertyTooltip("Minimum critical chance of every projectile. Max value is 1000 (100% hit chance always).")]
        public int minCritRate = 10;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][PropertyTooltip("When shooting-aiming (no automatic fire), this is the minimum duration the soldier needs to aim before it can shoot.")]
        public float minAimingDuration = 0.1f;

        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][PropertyTooltip("Player orders to soldier's fire mode. Default value is 'AI' - AI manages its shooting mode.")]
        public FireMode forcedFireMode = FireMode.AI;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][PropertyTooltip("Current soldier's fire mode.")]
        public FireMode currentFireMode;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][PropertyTooltip("If semiauto (burst) fire is selected, how many shots are fired.")]
        public int semiautoFireRounds = 3;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][PropertyTooltip("How much is each consecutive burst fire round's hit and critical chance reduced. First round shot is not affected by this. Second round is affected by this once value once. Third round is affectd two times. Etc.")]
        public int burstFireReduceChancePerNextShot = 100;

        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][PropertyTooltip("If the distance between soldier and attack target is lower than this value, soldier will swap to burst fire.")]
        public float distanceToSwapBurstFire = -1;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][PropertyTooltip("If the distance between soldier and attack target is lower than this value, soldier will swap to fully automatic fire.")]
        public float distanceToSwapFullAuto = -1;

        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][PropertyTooltip("If true, soldier can swap to automatic fire.")]
        public bool canFullAutoFire;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][PropertyTooltip("If true, soldier can swap to semiauto (burst) fire.")]
        public bool canBurstFire;

        #region privates

        private float angleToAttackTarget;
        private float nextAngleToAttackTargetTime;
        private float angleToAttackTimeInterval = .25f;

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

            if (hasRangedAttack)
            {
                Ai.Modules.Add(new AutoFireAttackModule(aiUpdateInterval));
            }

            Ai.Modules.Add(new KeepRotationAtAttackTargetModule(aiUpdateInterval));
            Ai.Modules.Add(new ReloadWhenIdleModule(aiUpdateInterval));
            //Ai.Modules.Add(new KeepDistanceFromAttackTargetModule(aiUpdateInterval));
            //Ai.Modules.Add(new EvadeAttackTargetModule(aiUpdateInterval));
            //Ai.Modules.Add(new WanderModule(aiUpdateInterval));
            Ai.Modules.Add(new FleeFromAttackTargetModule(aiUpdateInterval));

            if (hasMeleeAttack)
            {
                Ai.Modules.Add(new SoldierMeleeAttackModule(.25f, meleeAttackInterval));
            }

            Ai.Modules.Add(new GuardPositionModule(aiUpdateInterval));
            Ai.Modules.Add(new BarracksModule(aiUpdateInterval));
        }

        public override void BeginMeleeAttack(GameObject target)
        {
            base.BeginMeleeAttack(target);

            if (currentWeapon == SoldierWeapon.Spear)
            {
                StartCoroutine(SpearAttackCoroutine());
;           }
        }

        private float meleeAttackStart;
        private float meleeAttackEnd;
        private HashSet<Entity> meleeHitEntities;

        //TODO doladit kolizi kopí

        private IEnumerator SpearAttackCoroutine()
        {
            meleeAttackStart = 0;
            meleeAttackEnd = meleeAttackDuration;
            meleeHitEntities = new HashSet<Entity>();

            var origPosition = new Vector3(weapon.transform.localPosition.x, weapon.transform.localPosition.y,
                weapon.transform.localPosition.z);


            /*rotationTargetDifference = Utils.RotationAngleDiff(this.transform.rotation, newRotation);

            if (rotationTargetDifference < .5f && idleRotationTarget.Value.resetOnceRotated)
            {
                idleRotationTarget = null;
            }*/

            

            while (meleeAttackStart < meleeAttackEnd)
            {
                var weaponHeading = Utils.GetLocalHeading(weapon.transform);

                var value = meleeAnimationCurve.Evaluate(meleeAttackStart) - 1;

                meleeAttackStart += Time.deltaTime;

                weapon.transform.localPosition = origPosition + (weaponHeading * value);

                yield return null;
            }

            weapon.transform.localPosition = origPosition;
        }

        public override void MeleeAttackAnimationHit()
        {
            if (currentWeapon == SoldierWeapon.Spear)
            {
                // handled by collision between spear and entity
            }
            else
            {
                base.MeleeAttackAnimationHit();
            }
        }

        public override void OnNotifiedTriggerEnter2D(NotifyParentAboutCollisions notifyParentAboutCollisions, Collider2D collision)
        {
            if (isCurrentlyMeleeAttacking && currentWeapon == SoldierWeapon.Spear)
            {
                if (notifyParentAboutCollisions.gameObject.name == "Spear")
                {
                    var entity = collision.gameObject.GetEntity();
                    if (entity != null && entity.isAlive && !entity.IsFriendly(this) && !meleeHitEntities.Contains(entity))
                    {
                        meleeHitEntities.Add(entity);

                        int damage = meleeDamage + Random.Range(-meleeDamageRandomAdd, meleeDamageRandomAdd);
                        CalculateCritical(null, ref damage, AttackType.Melee, entity);

                        entity.ReceiveDamage(damage, this);

                        this.OnAttack(entity, damage);
                    }
                }
            }
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
        }

        // Update is called once per frame
        public override void Update()
        {
            base.Update();

            if (magazineAmmo <= 0 && !isReloading)
            {
                StartReloading();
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

        private void UpdateAimParameters()
        {
            // TODO update aimDuration, based on mental status, here
        }

        /// <summary>
        /// fires soldier's gun once at 'targetGo' 
        /// </summary>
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

                var bulletInstance = PoolManager.Pools[Pools.Projectiles].Spawn(this.projectile, this.muzzle.transform.position, this.transform.rotation, null).gameObject;

                if (instantRotateTowardsTargetBeforeFiring)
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
            switch (mentalStatus)
            {
                case SoldierMentalStatus.None:
                case SoldierMentalStatus.Retreat:
                    SetSpeed(moveSpeed * (currentMovementSpeedMultiplier + currentMovementSpeedAdd) * GetCarryMovementBonus() * (aimingStarted ? aimingMovementSpeedPenalty : 1f));
                    break;
                case SoldierMentalStatus.FastRetreat:
                case SoldierMentalStatus.Panic:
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

        /// <summary>
        /// starts Coroutine to reload gun
        /// </summary>
        public void StartReloading()
        {
            isReloading = true;

            Gamesystem.Instance.GamespaceCanvas.AddMessage(this.GetPosition(), "reloading!", 1f);

            var boughtRounds = Gamesystem.Instance.Status.GetOrBuyAmmo(ammoType, magazineCapacity, out int price);

            if (boughtRounds > 0)
            {
                StartCoroutine(ReloadCoroutine(boughtRounds));
            }
        }

        /// <summary>
        /// returns true of this soldier can currently fire gun at the target
        /// </summary>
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

            return magazineAmmo > 0 && !isReloading && mentalStatus != SoldierMentalStatus.Panic && mentalStatus != SoldierMentalStatus.FastRetreat && angleToAttackTarget < maxAngleToShoot;
        }

        private IEnumerator ReloadCoroutine(int roundsBought)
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

        /// <summary>
        /// called when player requests soldier's FireMode change
        /// </summary>
        private static void OnFireModeChangeByPlayerOrder(List<Character> arg1, int arg2)
        {
            var fireMode = (FireMode) arg2;

            foreach (Soldier soldier in arg1.Where(o => o is Soldier))
            {
                soldier.forcedFireMode = fireMode;

                Gamesystem.Instance.GamespaceCanvas.AddMessage(soldier.GetPosition(), "OK", 1f);
            }
        }

        private static FireMode GetNextFireModeForPlayerOrder(Soldier soldier)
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

        private static int GetFireModeValueForPlayerOrder(Character arg)
        {
            var soldier = (Soldier) arg;

            var selected = GetNextFireModeForPlayerOrder(soldier);

            return (int) selected;
        }

        private static string GetFireModeTextForPlayerOrder(Character arg)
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
                        getLabelFunc = (ch) => (((Soldier) ch).hasGuardTarget ? "Stop guarding" : "Guard here"),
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
                        getLabelFunc = (ch) => (((Soldier) ch).isHoldingFire ? "Resume fire" : "Hold fire"),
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
                        onClick = OnFireModeChangeByPlayerOrder,
                        getLabelFunc = GetFireModeTextForPlayerOrder,
                        getValue = GetFireModeValueForPlayerOrder,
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
                soldier.soldierGuardingFocus = SoldierFocus.None;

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
                if (val == 1 && soldier.soldierGuardingFocus == SoldierFocus.Guard)
                {
                    soldier.soldierGuardingFocus = SoldierFocus.None;

                    soldier.hasGuardTarget = false;
                    soldier.guardTarget = soldier.GetPosition();
                    Gamesystem.Instance.GamespaceCanvas.AddMessage(soldier.GetPosition(), "I will stop guarding this position", 1f);
                }
                else if(soldier.soldierGuardingFocus != SoldierFocus.Guard && val == 0)
                {
                    soldier.soldierGuardingFocus = SoldierFocus.Guard;

                    soldier.hasGuardTarget = true;
                    soldier.guardTarget = soldier.GetPosition();
                    Gamesystem.Instance.GamespaceCanvas.AddMessage(soldier.GetPosition(), "I will guard this position", 1f);
                }
            }
        }

        /// <summary>
        /// sets the desired target (obtained by calling the func) as automatic shooting target.
        /// automatic shooting is done in this soldier's Update() method, not in AI Modules.
        /// </summary>
        public virtual void SetAutoShootTarget(Func<GameObject> target)
        {
            this.autoShootTarget = target;
        }

        public override List<Upgrade> GetAvailableUpgrades()
        {
            return availableUpgrades;
        }

        /// <summary>
        /// sets weapon of the soldier.
        /// Does not upgrade visual appearance.
        /// </summary>
        public void SetWeapon(SoldierWeapon weapon)
        {
            this.currentWeapon = weapon;

            //Gamesystem.Instance.SoldierHolder.ApplyWeaponChange(this, weapon);

            magazineAmmo = magazineCapacity;
        }

        /// <summary>
        /// Soldier does not implement this method of shooting
        /// </summary>
        public void Fire(Vector3 target)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// SOldier does not implement this method of shooting
        /// </summary>
        public bool CanFire(Vector3 target)
        {
            throw new NotImplementedException();
        }

        public override string GetEntityUiTitle()
        {
            return $"Soldier (Lv{level})";
        }

        public override string GetUiBriefDescription()
        {
            return "Soldier takes care of stuff when all lines of defences fail.";
        }

        public override string GetUiStatsDescription()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"HP: {hp} / {maxHp}");
            sb.AppendLine($"Magazine: {magazineAmmo} / {magazineCapacity}");
            sb.AppendLine($"Cost: ${dailyWage} / day");
            sb.AppendLine($"Focus: {soldierGuardingFocus.ToString()}");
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

        public override bool ShowInfoOnMouseHover()
        {
            return true;
        }

        protected override IEnumerator OnHoverSelectedTick()
        {
            if (hasGuardTarget)
            {
                RemoveLines();

                // render line showing position which is guarded by this soldier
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
