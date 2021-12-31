using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data.Ai.Modules.Other;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Util;
using PathologicalGames;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Characters.Combat
{
    public class ShootingSoldierCombat : CharacterCombat
    {
        public Func<GameObject> autoShootTarget = null;

        private float nextMinShootTime = 0;
        private float fireModeCheckInterval = .5f;
        private float nextFireModeCheck = 0;
        private bool semiautoStarted;
        private int semiautoRoundsLeft = 0;

        private float aimDuration;
        private float aimingTime;
        private float burstFireStarted;

        private float angleToAttackTarget;
        private float nextAngleToAttackTargetTime;
        private float angleToAttackTimeInterval = .05f;

        public ShootingSoldierCombat(Character character) : base(character)
        {
        }

        public override void InitializeAiModules()
        {
            base.InitializeAiModules();

            var smartFireAutoAttack = new SmartAutoFireAttackModule(.1f, true);
            combatModules.Add(smartFireAutoAttack);
            character.Ai.Modules.Add(smartFireAutoAttack);
        }

        public void SetIsAiming(Soldier s, bool b)
        {
            s.isAiming = b;
        }

        public void SetAimAnimation(Soldier s, bool b)
        {
            s.animator?.SetBool("RangedAttack", b);
        }

        public override void SetAutoShootTarget(Func<GameObject> target)
        {
            autoShootTarget = target;
        }
        
        public override bool IsWithinAttackRange(float attackTargetDistance, bool useDist2=false)
        {
            var soldier = (Soldier) character;

            if (useDist2)
            {
                return attackTargetDistance < soldier.maxShootDistance * soldier.maxShootDistance;
            }
            
            return attackTargetDistance < soldier.maxShootDistance;
        }

        private float nextAimbarUpdate;
        private const float aimbarUpdateInterval = 0.05f;

        public override void Update()
        {
            var soldier = (Soldier) character;
            
            soldier.animator?.ResetTrigger("Shoot");

            if (soldier.magazineAmmo <= 0 && !soldier.isReloading)
            {
                StartReloading();
            }

            if (autoShootTarget != null && !soldier.isCurrentlyMeleeAttacking && IsWithinAttackRange(soldier.attackTargetDistance) && !soldier.isReloading && !soldier.attackingDisabled)
            {
                //TODO update based on stress level and nearby enemies

                var target = autoShootTarget();
                if (target != null)
                {
                    UpdateAimParameters();

                    float dist = -1;

                    if (!soldier.isAiming 
                        && soldier.currentFireMode != FireMode.FullAuto // not full auto
                        && !semiautoStarted) // full auto doesnt aim
                    {
                        SetIsAiming(soldier, true);

                        var targetEntity = target.GetEntity();
                        float targetSize = 1f; // TODO zahrnout nejak spis do aiming duration

                        if (targetEntity != null)
                        {
                            targetSize = targetEntity.physicalSize;
                        }

                        dist = Utils.Dist1(soldier.GetPosition(), targetEntity != null ? targetEntity.GetBoundsPosition(soldier.GetPosition()) : target.transform.position);
                        soldier.attackTargetDistance = dist;
                        
                        aimDuration = Math.Max(soldier.minAimingDuration, soldier.aimingDurationCurve.Evaluate(dist / 10f)) * soldier.aimDurationMul;
                        //Debug.Log($"{soldier.currentWeapon.ToString()} aim duration " + aimDuration);

                        aimingTime = 0;
                        soldier.aimBar.show = true;
                        soldier.aimBar.maxValue = (int) (aimDuration * 1000); // to ms
                        soldier.aimBar.value = 0;
                        
                        //SetAimAnimation(soldier, true);
                    }
                    else
                    {
                        if (CanFire(soldier, target) == CanFireResult.Yes)
                        {
                            aimingTime += Time.deltaTime;
                            if (soldier.aimBar.show)
                            {
                                var prevValue = soldier.aimBar.value;
                                
                                soldier.aimBar.value = (int)(aimingTime * 1000); // to ms

                                if (soldier.aimBar.value - prevValue > 49)
                                {
                                    soldier.statusbar.Recalculate(soldier.aimBar);
                                }
                            }

                            SetAimAnimation(soldier, true);
                        }
                        else
                        {
                            SetIsAiming(soldier, false);

                            aimingTime = 0;
                            if (soldier.aimBar.show)
                            {
                                soldier.aimBar.value = (int)(aimingTime * 1000); // to ms

                                if (Time.time > nextAimbarUpdate)
                                {
                                    nextAimbarUpdate = Time.time + aimbarUpdateInterval;
                                    soldier.statusbar.Recalculate(soldier.aimBar);
                                }
                            }
                            
                            SetAimAnimation(soldier, false);
                        }
                    }

                    // check if fire mode needs to be switched if set as controlled by AI
                    if (nextFireModeCheck < Time.time)
                    {
                        if (soldier.forcedFireMode == FireMode.AI)
                        {
                            if (dist < 0)
                            {
                                var targetEntity = target.GetEntity();
                                dist = Utils.Dist1(soldier.GetPosition(), targetEntity != null ? targetEntity.GetPosition() : target.transform.position);
                            }

                            if (soldier.canFullAutoFire && dist < soldier.distanceToSwapFullAuto)
                            {
                                soldier.currentFireMode = FireMode.FullAuto;
                            }
                            else if (soldier.canBurstFire && dist < soldier.distanceToSwapBurstFire)
                            {
                                soldier.currentFireMode = FireMode.Burst;
                            }
                            else
                            {
                                soldier.currentFireMode = FireMode.Single;
                            }
                        }
                        else
                        {
                            soldier.currentFireMode = soldier.forcedFireMode;
                        }

                        nextFireModeCheck = Time.time + fireModeCheckInterval;
                    }


                    if (soldier.currentFireMode == FireMode.FullAuto  // full auto doesnt aim
                        || (soldier.isAiming && aimingTime >= aimDuration)
                        || (semiautoStarted && semiautoRoundsLeft > 0)) // aimed long enought
                    {
                        var canFireResult = CanFire(soldier, target);

                        if (canFireResult == CanFireResult.Yes)
                        {
                            if (nextMinShootTime < Time.time)
                            {
                                soldier.aimBar.show = false;
                                soldier.statusbar.Recalculate(soldier.aimBar);

                                if (soldier.currentFireMode == FireMode.Burst && !semiautoStarted)
                                {
                                    semiautoStarted = true;
                                    semiautoRoundsLeft = soldier.semiautoFireRounds;
                                    burstFireStarted = Time.time;
                                }

                                if (soldier.currentFireMode == FireMode.FullAuto || soldier.currentFireMode == FireMode.Burst)
                                {
                                    nextMinShootTime = Time.time + soldier.fullAutoShootInterval;
                                }

                                Fire(target);

                                if (--semiautoRoundsLeft <= 0)
                                {
                                    semiautoStarted = false;
                                }

                                SetIsAiming(soldier, false);
                                
                                SetAimAnimation(soldier, false);

                                //Debug.Log($"{soldier.currentWeapon.ToString()} ==============");
                            }
                        }
                        else if (canFireResult == CanFireResult.AbortAim)
                        {
                            SetIsAiming(soldier, false);
                            if (soldier.aimBar.shown)
                            {
                                soldier.aimBar.show = false;
                                soldier.statusbar.Recalculate(soldier.aimBar);
                            }
                            
                            SetAimAnimation(soldier, false);
                        }
                    }
                }
                else
                {
                    SetIsAiming(soldier, false);
                    
                    SetAimAnimation(soldier, false);
                }
            }
            else
            {
                SetIsAiming(soldier, false);
                if (soldier.aimBar.shown)
                {
                    soldier.aimBar.show = false;
                    soldier.statusbar.Recalculate(soldier.aimBar);
                }
                
                SetAimAnimation(soldier, false);

                if (autoShootTarget != null)
                {
                    var targetEntity = autoShootTarget()?.GetEntity();

                    if (targetEntity != null)
                    {
                        var dist = Utils.Dist1(soldier.GetPosition(), targetEntity.GetBoundsPosition(soldier.GetPosition()));
                        soldier.attackTargetDistance = dist;    
                    }
                }
            }

            if (soldier.attackTarget == null)
            {
                SetIsAiming(soldier, false);
                SetAimAnimation(soldier, false);
            }
        }

        public enum CanFireResult
        {
            Yes,
            AbortAim,
            Wait
        }

        public CanFireResult CanFire(Soldier soldier, GameObject target)
        {
            if (soldier.isHoldingFire)
            {
                return CanFireResult.AbortAim;
            }

            if (soldier.IsCastingSkill())
            {
                return CanFireResult.AbortAim;
            }

            if (target.GetEntity() is Entity e && !e.isAlive)
            {
                return CanFireResult.AbortAim;
            }

            if (nextAngleToAttackTargetTime < Time.time && soldier.attackTarget != null)
            {
                nextAngleToAttackTargetTime = Time.time + angleToAttackTimeInterval;
                angleToAttackTarget = Math.Abs(Utils.AngleToTarget(soldier.rb.transform.rotation, soldier.GetPosition(), soldier.attackTarget.GetPosition()));
            }

            //TODO nový panic rezim - bude random strilet
            var canAim = (soldier.magazineAmmo > 0 && !soldier.isReloading) &&
                           soldier.mentalStatus != SoldierMentalStatus.Panic &&
                           soldier.mentalStatus != SoldierMentalStatus.FastRetreat &&
                           angleToAttackTarget < soldier.maxAngleToShoot && soldier.IsDefaultAiState();

            if (!canAim) return CanFireResult.Wait;
            return CanFireResult.Yes;
        }

        /// <summary>
        /// fires soldier's gun once at 'targetGo' 
        /// </summary>
        public void Fire(GameObject targetGo)
        {
            var soldier = (Soldier) character;
            
            if (targetGo != null)
            {
                if (soldier.aimBar.shown)
                {
                    soldier.aimBar.show = false;
                    soldier.statusbar.Recalculate(soldier.aimBar);
                }

                var position = soldier.muzzle.transform.position;

                var targetEntity = targetGo.GetEntity();
                var targetPosition = targetEntity.GetPosition();

                var dist = Utils.Dist1(soldier.GetPosition(), targetPosition);

                var projectilePrefab = soldier.loadedAmmoEffect.projectilePrefab;

                var bulletInstance = PoolManager.Pools[Pools.Projectiles].Spawn(projectilePrefab, soldier.muzzle.transform.position, soldier.transform.rotation, null).gameObject;
                if (soldier.instantRotateTowardsTargetBeforeFiring)
                {
                    Quaternion newRotation = Quaternion.LookRotation(position - targetPosition, Vector3.forward);
                    newRotation.x = 0;
                    newRotation.y = 0;

                    soldier.SetRotation(newRotation);
                }

                var rb = bulletInstance.GetComponent<Rigidbody2D>();
                var bulletCollider = bulletInstance.GetComponent<Collider2D>();
                var projectile = bulletInstance.GetComponent<Projectile>();

                projectile.Initialize();

                projectile.team = soldier.team;
                projectile.owner = soldier;
                projectile.attackType = soldier.attackType;
                projectile.damage = soldier.shootDamage + Random.Range(-soldier.shootDamageRandomAdd, soldier.shootDamageRandomAdd);

                projectile.pierceChance = soldier.projectilePierceChance;
                projectile.pierceMaxCount = soldier.projectilePierceCount;
                projectile.pierceChanceDecreaseWhenPenetrated = soldier.pierceChanceDecreaseWhenPenetrated;

                projectile.projectileAmmoEffect = soldier.loadedAmmoEffect;

                soldier.loadedAmmoEffect.ApplyProjectileProperties(projectile);

                projectile.ResetIgnoredColliders();
                
                projectile.IgnoreCollider(soldier.GetComponent<Collider2D>());
                if (soldier.parentEntity != null)
                {
                    projectile.IgnoreCollider(soldier.parentEntity.GetComponent<Collider2D>());
                }

                if (soldier.hasColliderWithWallsDisabled)
                {
                    if (soldier.structureStandingOn is Wall wall && wall.isAlive)
                    {
                        projectile.IgnoreCollider(soldier.structureStandingOn.physicsCollider);
                        foreach (Wall neighbourWall in wall.neighbourWalls)
                        {
                            projectile.IgnoreCollider(neighbourWall.physicsCollider);
                        }
                    }
                }

                int hitChance; // 100% - 1000
                int critChance; // 100% - 1000

                switch (soldier.currentFireMode)
                {
                    case FireMode.Single:

                        float singleFireAccuracyChanceBonusMul = 1f; // TODO bonuses from upgrades, etc. apply here
                        float singleFireCritChanceBonusMul = 1f;

                        var aimReductionPerDistance = (1 - soldier.aimEffectivityReductionPerRange.Evaluate(dist / 10f));
                        var critReduction = (1 - soldier.critRateEffectivityReductionPerRange.Evaluate(dist / 10f));

                        hitChance = (int)Mathf.Clamp(1 * aimReductionPerDistance * singleFireAccuracyChanceBonusMul * 1000, soldier.minRangedAccuracy, 1000);
                        critChance = (int)Mathf.Clamp(1 * critReduction * singleFireCritChanceBonusMul * 1000, soldier.minRangedCritRate, 1000);

                        //Debug.Log($"{soldier.currentWeapon.ToString()} accuracy reduced {aimReductionPerDistance}%      hit chance {hitChance / 1000f}");
                        //Debug.Log($"{soldier.currentWeapon.ToString()} crit rate reduction {critReduction}%    crit chance {critChance / 1000f}");

                        break;
                    case FireMode.Burst:

                        int semiautoRoundIndex = soldier.semiautoFireRounds - semiautoRoundsLeft;

                        float burstFireAccuracyChanceBonusMul = 1f; // TODO bonuses from upgrades, etc. apply here
                        float burstFireCritChanceBonusMul = 1f;

                        var burstFireAimReductionPerDistance = (1 - soldier.aimEffectivityReductionPerRange.Evaluate(dist / 10f));
                        var burstFireCritReduction = (1 - soldier.critRateEffectivityReductionPerRange.Evaluate(dist / 10f));

                        hitChance = (int)Mathf.Clamp(1 * burstFireAimReductionPerDistance * burstFireAccuracyChanceBonusMul * 1000, soldier.minRangedAccuracy, 1000);
                        critChance = (int)Mathf.Clamp(1 * burstFireCritReduction * burstFireCritChanceBonusMul * 1000, soldier.minRangedCritRate, 1000);    

                        if (semiautoRoundIndex > 0)
                        {
                            hitChance = Mathf.Clamp(hitChance - soldier.burstFireReduceChancePerNextShot * semiautoRoundIndex, soldier.minRangedAccuracy, 1000);
                            critChance = Mathf.Clamp(critChance - soldier.burstFireReduceChancePerNextShot * semiautoRoundIndex, soldier.minRangedCritRate, 1000);
                        }

                        //Debug.Log($"{soldier.currentWeapon.ToString()} accuracy reduced {burstFireAimReductionPerDistance}%      hit chance {hitChance / 1000f}");
                        //Debug.Log($"{soldier.currentWeapon.ToString()} crit rate reduction {burstFireCritReduction}%    crit chance {critChance / 1000f}");

                        break;
                    case FireMode.FullAuto:

                        float fullAutoFireAccuracyChanceBonusMul = 1f; // TODO bonuses from upgrades, etc. apply here
                        float fullAutoFireCritChanceBonusMul = 1f;

                        var fullAutoAimReductionPerDistance = (1 - soldier.fullAutoAimEffectivityReductionPerRange.Evaluate(dist / 10f));
                        var fullAutoCritReduction = (1 - soldier.fullAutoCritRateEffectivityReductionPerRange.Evaluate(dist / 10f));

                        hitChance = (int)Mathf.Clamp(1 * fullAutoAimReductionPerDistance * fullAutoFireAccuracyChanceBonusMul * 1000, soldier.minRangedAccuracy, 1000);
                        critChance = (int)Mathf.Clamp(1 * fullAutoCritReduction * fullAutoFireCritChanceBonusMul * 1000, soldier.minRangedCritRate, 1000);

                        //Debug.Log($"{soldier.currentWeapon.ToString()} accuracy reduced {fullAutoAimReductionPerDistance}%      hit chance {hitChance / 1000f}");
                        //Debug.Log($"{soldier.currentWeapon.ToString()} crit rate reduction {fullAutoCritReduction}%    crit chance {critChance / 1000f}");

                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }

                //soldier.Message($"{(int)(hitChance / 1000f * 100)}% (crit {(int)(critChance / 1000f * 100)}%)");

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

                if (projectile.usePhysics)
                {
                    projectile.ShootPhysics(heading * projectile.speed);
                }
                else
                {
                    projectile.ShootInterpolate(projectile.speed, heading, targetEntity);
                }

                if (soldier.shootEffect != null)
                {
                    soldier.shootEffect.Play(true);
                }

                soldier.magazineAmmo--;
                soldier.EmitSound(soldier.shootEmitNoiseIntensity, 20f);

                soldier.PlaySound(soldier.shotSound);

                soldier.animator?.SetTrigger("Shoot");
            }
        }

        /// <summary>
        /// starts Coroutine to reload gun
        /// </summary>
        public override void StartReloading()
        {
            var soldier = (Soldier) character;

            soldier.isReloading = true;

            //TODO this will not work properly for soldiers with magazine > 1
            // he will reload after some time and lose bought upgrades

            soldier.loadedAmmoEffect = soldier.selectedAmmoEffect;

            soldier.PlaySound(soldier.reloadSound);
            //Gamesystem.Instance.GamespaceCanvas.AddMessage(soldier.GetPosition(), "reloading!", 1f);

            soldier.StartCoroutine(ReloadCoroutine(soldier, soldier.magazineCapacity));
        }

        private bool CanBeReloading(Soldier soldier)
        {
            if (soldier.canReloadWhileMoving) return true;

            if (soldier.GetCurrentPath() != null) return false;

            if (soldier.IsStunned()) return false;

            return true;
        }

        private IEnumerator ReloadCoroutine(Soldier soldier, int roundsBought)
        {
            if (soldier.reloadBar != null)
            {
                soldier.reloadBar.show = true;
                soldier.reloadBar.maxValue = (int) (soldier.reloadDuration*1000*soldier.reloadDurationMul); // as milliseconds
                soldier.reloadBar.value = 0;
            }

            var reloadDurationRemaining = soldier.reloadDuration*soldier.reloadDurationMul;

            const float reloadRefreshRate = .1f;
            var waiter = new WaitForSeconds(reloadRefreshRate);
            const int reloadRefreshRateMs = 100;

            while (reloadDurationRemaining > 0)
            {
                if (CanBeReloading(soldier))
                {
                    reloadDurationRemaining -= reloadRefreshRate;

                    if (soldier.statusbar != null)
                    {
                        soldier.reloadBar.value += reloadRefreshRateMs;
                        soldier.statusbar.Recalculate(soldier.reloadBar);
                    }
                }

                yield return waiter;
            }

            if (soldier.reloadBar != null && soldier.statusbar != null)
            {
                soldier.reloadBar.show = false;
                soldier.statusbar?.Recalculate(soldier.reloadBar);
            }
            
            soldier.magazineAmmo = roundsBought;
            soldier.PlaySound(soldier.reloadFinishSound);
            soldier.isReloading = false;
        }

        private void UpdateAimParameters()
        {
            // TODO update aimDuration, based on mental status, here
        }

        public override bool HasMeleeAttack()
        {
            return false;
        }

        public override bool HasAutoShootAttack()
        {
            return true;
        }
    }
}
