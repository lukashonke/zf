using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common.Attributes;
using Assets._ProjectGama.Scripts.Content;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Data.Ai;
using Assets._ProjectGama.Scripts.Data.Ai.Modules;
using Assets._ProjectGama.Scripts.Data.Ai.Modules.Other;
using Assets._ProjectGama.Scripts.Data.Ai.Modules.Soldiers;
using Assets._ProjectGama.Scripts.Data.AmmoEffects;
using Assets._ProjectGama.Scripts.Data.Upgrades.Soldiers;
using Assets._ProjectGama.Scripts.Data.Upgrades.Soldiers.Knight;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Interfaces;
using Assets._ProjectGama.Scripts.Mono.Actions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters.Combat;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Assets._ProjectGama.Scripts.Util;
using DarkTonic.MasterAudio;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Serialization;
using Object = System.Object;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Characters
{
    /// <summary>
    /// soldier combats zombies that are not killed by traps
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public class Soldier : Player, ICanAutoFire
    {
        [Tooltip("Child object where projectiles are spawned.")]
        public GameObject muzzle;
        [Tooltip("VFX effect when soldier shoots.")]
        public ParticleSystem shootEffect;
        [Tooltip("Weapon soldier holds if separated from soldiers animations.")]
        public GameObject weapon;

        [SoundGroup][Tooltip("TODO")] public string shotSound;
        [SoundGroup]public string reloadSound;
        [SoundGroup]public string reloadFinishSound;

        [HideInInspector][Tooltip("Shows progress of aiming.")]
        public StatusbarData aimBar;
        [HideInInspector][Tooltip("Shows progress of reloading.")]
        public StatusbarData reloadBar;
        
        [Tooltip("List of skills this unit has")]
        public List<SkillSlot> skills;

        [JsonProperty][Tooltip("All historically hated entities are continously 'forgotten' by decreasing their hatred value. This interval specifies how often is hatred reduced. Lower value means if forgets hated objects more quickly.")]
        public float aggressionReduceInterval = 2f;
        [JsonProperty][Tooltip("How often are AI modules updated. Lower value means more responsive AI.")]
        public float aiUpdateInterval = 0.5f;
        [JsonProperty][Upgradable][Tooltip("Max distance in which other entities can be seen.")]
        public float visibilityRange = 7f;

        [JsonProperty][Tooltip("Specifies if soldier is automatically rotated towards its attack target when it fires.")]
        public bool instantRotateTowardsTargetBeforeFiring = false;

        [JsonProperty] [Upgradable] [Tooltip("Revive time for hero.")]
        public bool reviveOnDie = false;
        
        [JsonProperty] [Upgradable] [Tooltip("Revive time for hero.")]
        public float reviveTime = 60f;

        [JsonProperty][Upgradable][Tooltip("Critical change of melee attack. Max is 1000.")]
        public int meleeCriticalHitChance = 0;
        [JsonProperty][Upgradable][Tooltip("If melee critical hit, damage is multiplied by this value.")]
        public float meleeCriticalDamageMultiplier = 4;
        [JsonProperty][Upgradable][Tooltip("If ranged critical hit, damage is multiplied by this value.")]
        public float rangedCriticalDamageMultiplier = 4;

        [JsonProperty][Tooltip("Movement speed is decreased by this value when soldier is aiming at attack target.")]
        public float aimingMovementSpeedPenalty = 1f;
        [JsonProperty][Tooltip("Soldier's order to guard or patrol.")]
        public SoldierFocus soldierGuardingFocus;

        [JsonProperty][Tooltip("If true, soldier will attempt to stay in 'guard target' location. He can run away from enemies tho if needed, but then he will return.")]
        public bool hasGuardTarget = false;
        [JsonProperty][Tooltip("The position to be guarded")]
        public Vector3 guardTarget;

        [JsonProperty][Tooltip("True if this soldier has ranged attack.")]
        public bool hasRangedAttack = true;
        [JsonProperty][Upgradable][Tooltip("When automatic fire (machine gun) is opened, how often will it fire. 0.2 means 5 rounds/sec.")]
        public float fullAutoShootInterval = 0.2f;
        [JsonProperty][Upgradable] [Tooltip("How long it takes to reload gun (restore magazine to its max capacity).")]
        public float reloadDuration = 5f;

        [JsonProperty][Upgradable] [Tooltip("TODO")]
        public float reloadDurationMul = 1f;

        [JsonProperty][Upgradable] [Tooltip("TODO")]
        public float aimDurationMul = 1f;

        [Tooltip("TODO")]
        public bool canReloadWhileMoving = true;

        [JsonProperty][Upgradable] [Tooltip("How many rounds can be in magazine.")]
        public int magazineCapacity = 10;
        [JsonProperty][Tooltip("How many rounds are currently in magazine.")]
        public int magazineAmmo = 10;

        [Tooltip("TODO")]
        public BaseAmmoEffect loadedAmmoEffect;

        [Tooltip("TODO")]
        public bool usesAmmo = true;

        [HideInInspector][Tooltip("If true, the soldier is currently reloading and cannot fire.")]
        public bool isReloading = false;

        [JsonProperty] [Tooltip("When received attack order, what range to keep from the target, if distance is higher, soldier moves closer")] 
        public float maxShootDistanceReductionInAttackOrder = 0.5f;
        
        [JsonProperty][Upgradable][Tooltip("Base damage done by projectiles fired by this soldier.")]
        public int shootDamage = 10;
        [JsonProperty][Upgradable][Tooltip("Random add or subtract from damage.")]
        public int shootDamageRandomAdd = 0;
        [JsonProperty][Upgradable][Tooltip("How far can the soldier shoot.")]
        public float maxShootDistance = 10f;

        [JsonProperty][Tooltip("Soldier can shoot only if he's rotated toward its attack target. This is the maximum angle difference between soldier and its attack target. Lower value means the soldier takes more time to shoot as he needs to rotate more precisely.")]
        public float maxAngleToShoot = 8f;
        [JsonProperty][Tooltip("The soldier is ordered to hold fire and not shoot.")]
        public bool isHoldingFire = false;

        [JsonProperty] [Upgradable] [Tooltip("How many enemies can the projectile pierce.")]
        public int projectilePierceCount = 1;

        [JsonProperty] [Upgradable] [Tooltip("Chance that projectile pierces more than one enemy.")]
        public int projectilePierceChance = 0;

        [JsonProperty] [Upgradable] [Tooltip("How much the chance decreases to pierce another enemy if an enemy was already pierced.")]
        public int pierceChanceDecreaseWhenPenetrated = 0;

        [FormerlySerializedAs("currentWeapon")] [JsonProperty][Tooltip("Weapon of the soldier.")]
        public SoldierType soldierType;

        [JsonProperty][Upgradable][Tooltip("How much noise is emited by this soldier when it shoots. The stronger is the noise, the further it travels.")]
        public int shootEmitNoiseIntensity = 150;

        [Tooltip("Curve which sais how long it takes to aim based on distance to attack target.")]
        public AnimationCurve aimingDurationCurve;
        [Tooltip("Curve which sais how much accuracy is decreased based on distance to attack target.")]
        public AnimationCurve aimEffectivityReductionPerRange;
        [Tooltip("Curve which sais how much critical chance is decreased based on distance to attack target.")]
        public AnimationCurve critRateEffectivityReductionPerRange;
        [Tooltip("Only when fully automatic fire. Curve which sais how much accuracy is decreased based on distance to attack target.")]
        public AnimationCurve fullAutoAimEffectivityReductionPerRange;
        [Tooltip("Only when fully automatic fire. Curve which sais how much critical chance is decreased based on distance to attack target.")]
        public AnimationCurve fullAutoCritRateEffectivityReductionPerRange;

        [JsonProperty][Tooltip("Minimum accuracy of every projectile. Max value is 1000 (100% hit chance always).")]
        public int minRangedAccuracy = 1000;
        [JsonProperty][Tooltip("Minimum critical chance of every projectile. Max value is 1000 (100% hit chance always).")]
        public int minRangedCritRate = 0;
        [JsonProperty][Tooltip("When shooting-aiming (no automatic fire), this is the minimum duration the soldier needs to aim before it can shoot.")]
        public float minAimingDuration = 0.1f;
        
        [JsonProperty][Tooltip("Player orders to soldier's fire mode. Default value is 'AI' - AI manages its shooting mode.")]
        public FireMode forcedFireMode = FireMode.AI;
        [JsonProperty][Tooltip("Current soldier's fire mode.")]
        public FireMode currentFireMode;
        [JsonProperty][Tooltip("If semiauto (burst) fire is selected, how many shots are fired.")]
        public int semiautoFireRounds = 3;
        [JsonProperty][Tooltip("How much is each consecutive burst fire round's hit and critical chance reduced. First round shot is not affected by this. Second round is affected by this once value once. Third round is affectd two times. Etc.")]
        public int burstFireReduceChancePerNextShot = 100;

        [JsonProperty][Tooltip("If the distance between soldier and attack target is lower than this value, soldier will swap to burst fire.")]
        public float distanceToSwapBurstFire = -1;
        [JsonProperty][Tooltip("If the distance between soldier and attack target is lower than this value, soldier will swap to fully automatic fire.")]
        public float distanceToSwapFullAuto = -1;

        [JsonProperty][Tooltip("If true, soldier can swap to automatic fire.")]
        public bool canFullAutoFire;
        [JsonProperty][Tooltip("If true, soldier can swap to semiauto (burst) fire.")]
        public bool canBurstFire;

        [Tooltip("If true, soldier is currently aiming.")]
        public bool isAiming;

        public Soldier()
        {
            this.team = Team.Player;
        }

        public override void Awake()
        {
            base.Awake();

            if (combat == null)
            {
                switch (soldierType)
                {
                    case SoldierType.Spearman:
                        combat = new SpearmanCombat(this);
                        break;
                    case SoldierType.Knight:
                        combat = new KnightCombat(this);
                        break;
                    case SoldierType.Test:
                        combat = new GenericMeleeCombat(this);
                        break;
                    case SoldierType.VanDinci:
                    {
                        combat = new HybridCharacterCombat(this, new List<CharacterCombat>()
                        {
                            new ShootingSoldierCombat(this) { combatName = "ranged"},
                            new AnimationMeleeCombat(this) { combatName = "melee"},
                        });
                        break;
                    }
                    default:
                        combat = new ShootingSoldierCombat(this);
                        break;
                }
            }

            Initialize();

            if (loadedAmmoEffect == null)
            {
                loadedAmmoEffect = selectedAmmoEffect;
            }
        }

        public override void Start()
        {
            base.Start();

            if (statusbar != null)
            {
                aimBar = statusbar.LoadBar(StatusbarTypes.Aimbar, false);
                reloadBar = statusbar.LoadBar(StatusbarTypes.Reloadbar, false);
            }

            if (skills != null)
            {
                foreach (SkillSlot skill in skills)
                {
                    AddSkill(Gamesystem.Instance.SkillSystem.CreateEntitySkill(this, skill.skillId, skill.isVisibleInGrid ? skill.actionGridSlot : (int?)null, skill.hotkey));
                }
            }

            BuildSkills();
        }

        private void Initialize()
        {
            Ai = new PlayerAi(this, aggressionReduceInterval, activityUpdateInterval);
            Ai.Modules = new List<AiModule>();
            Ai.Modules.Add(new HateSeenEnemyModule(aiUpdateInterval, visibilityRange, Utils.playerSeeLayerIncludingBuildingMask));

            Ai.Modules.Add(new ReloadWhenIdleModule(aiUpdateInterval));
            Ai.Modules.Add(new FleeFromAttackTargetModule(aiUpdateInterval));

            Ai.Modules.Add(new GuardPositionModule(aiUpdateInterval));

            //Ai.Modules.Add(new PlayerRequirementModule(5f));
            Ai.Modules.Add(new HealthRegenerationModule(regenerateHpIntervalSec));
            
            Ai.Modules.Add(new SoldierPlayerAttackModule(0.1f));

            if (!isBuildingPlaceholder)
            {
                combat.InitializeAiModules();    
            }

            this.HandleSpawnEffect();
        }

        private void HandleSpawnEffect()
        {
            var effectSpawner = GetComponentInChildren<SpawnEffect>();

            if (effectSpawner != null)
            {
                effectSpawner.PlaySpawnEffect();
            }
            else
            {
                Debug.Log($"Soldier: {this.name} has no spawn effect");
            }
        }

        protected override void RefreshRotationToAttackTarget()
        {
            base.RefreshRotationToAttackTarget();

            foreach (AiModule module in Ai.Modules)
            {
                switch (module)
                {
                    case SmartAutoFireAttackModule _:
                    case AttackClosestModule _:
                    case KeepRotationAtAttackTargetModule _:
                        if (module.CanUpdate(this))
                        {
                            module.RunUpdateNow(this);
                        }
                        break;
                }
            }
        }

        // Update is called once per frame
        public override void DoUpdate()
        {
            base.DoUpdate();

            //TODO optimize call less often?
            RecalculateMovementSpeed();
        }

        public override void CheckHasRequirements()
        {
            base.CheckHasRequirements();
        }

        public override void RecalculateMovementSpeed()
        {
            switch (mentalStatus)
            {
                case SoldierMentalStatus.None:
                case SoldierMentalStatus.Retreat:
                    SetSpeed((moveSpeed * (currentMovementSpeedMultiplier + currentMovementSpeedAdd) * GetCarryMovementBonus() * (isAiming ? aimingMovementSpeedPenalty : 1f) * happinessMovementMul * GetStunMovementMul() * GetEffectsMovementMul()) + GetEffectsMovementAdd());
                    break;
                case SoldierMentalStatus.FastRetreat:
                case SoldierMentalStatus.Panic:
                    SetSpeed((moveSpeed * (currentMovementSpeedMultiplier + currentMovementSpeedAdd) * GetCarryMovementBonus() * happinessMovementMul * GetStunMovementMul() * GetEffectsMovementMul()) + GetEffectsMovementAdd());
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public override int GetCriticalHitChance(AttackType type)
        {
            if (type.IsMeleeAttackType())
            {
                return meleeCriticalHitChance;
            }

            // ranged attacks are computed differently
            return 0;
        }

        public override float GetCriticalDamageMultiplier(AttackType type)
        {
            if (type.IsMeleeAttackType())
            {
                return meleeCriticalDamageMultiplier;
            }

            if (type.IsRangedAttackType())
            {
                return rangedCriticalDamageMultiplier;
            }
            
            return 1;
        }

        public override bool CalculateCritical(Projectile projectile, ref int damage, AttackType attackType, Entity hitEntity)
        {
            if (projectile != null)
            {
                bool crit = Utils.ChanceCheck(projectile.critRate / (projectile.piercedCount+1), ShootingConstants.MaxChance);
                if (crit)
                {
                    if(attackType.IsRangedAttackType()) damage = (int) Math.Round(damage * GetCriticalDamageMultiplier(attackType));
                }

                return crit;
            }
            else
            {
                return base.CalculateCritical(projectile, ref damage, attackType, hitEntity);
            }
        }

        /// <summary>
        /// starts Coroutine to reload gun
        /// </summary>
        public void StartReloading()
        {
            combat.StartReloading();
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

        private static PlayerOrder[] actions;
        public static List<PlayerOrder> GetActions()
        {
            if (actions == null)
            {
                actions = new PlayerOrder[]
                {
                    new PlayerOrder
                    {
                        preferedSlotIndex = 4,
                        defaultLabel = "Hold Position [H]",
                        onClick = OnHoldPosition,
                        getLabelFunc = (ch) =>
                        {
                            if (((Soldier) ch).soldierGuardingFocus == SoldierFocus.GuardCurrentPosition)
                            {
                                return "Do Not Hold Position [H]";
                            }
                            return "Hold Position [H]";
                        },
                        getValue = (ch) =>
                        {
                            if (((Soldier) ch).soldierGuardingFocus == SoldierFocus.GuardCurrentPosition)
                            {
                                return 1;
                            }
                            return 0;
                        },
                        icon = Gamesystem.References.orderGuardIcon,
                        iconFunc = (ch) =>
                        {
                            if (((Soldier) ch).soldierGuardingFocus == SoldierFocus.GuardCurrentPosition)
                            {
                                return Gamesystem.References.orderStopGuardIcon;
                            }
                            return Gamesystem.References.orderGuardIcon;
                        }
                    },
                    /*new PlayerOrder
                    {
                        preferedSlotIndex = 6,
                        defaultLabel = "Allow Retreat",
                        onClick = OnChangeRetreat,
                        getLabelFunc = (ch) => (((Soldier) ch).isAllowingRetreat ? "Do Not Retreat" : "Allow Retreat"),
                        getValue = (ch) => (((Soldier) ch).isAllowingRetreat ? 1 : 0),
                        icon = Gamesystem.References.genericIcon,
                        iconFunc = (ch) =>
                            (((Soldier) ch).isAllowingRetreat
                                ? Gamesystem.References.genericIcon // TODO better icon
                                : Gamesystem.References.genericIcon),
                    },*/
                    new PlayerOrder
                    {
                        preferedSlotIndex = 5,
                        defaultLabel = "Hold fire",
                        onClick = OnHoldFire,
                        getLabelFunc = (ch) => (((Soldier) ch).isHoldingFire ? "Resume fire" : "Hold fire"),
                        getValue = (ch) => (((Soldier) ch).isHoldingFire ? 1 : 0),
                        icon = Gamesystem.References.orderHoldFireIcon,
                        iconFunc = (ch) =>
                            (((Soldier) ch).isHoldingFire
                                ? Gamesystem.References.orderResumeFireIcon
                                : Gamesystem.References.orderHoldFireIcon),
                    },
                    /*new PlayerOrder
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
                    }*/
                };
            }

            return actions.ToList();
        }

        private static void OnHoldFire(List<Entity> obj, int val)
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

        private static void OnChangeRetreat(List<Entity> obj, int val)
        {
            foreach (Soldier soldier in obj.Where(o => o is Soldier))
            {
                soldier.isAllowingRetreat = val == 1 ? false : true;

                if (val == 0)
                {
                    Gamesystem.Instance.GamespaceCanvas.AddMessage(soldier.GetPosition(), "I wont retreat.", 1f);
                }
                else
                {
                    Gamesystem.Instance.GamespaceCanvas.AddMessage(soldier.GetPosition(), "I will retreat.", 1f);
                }
            }
        }

        public static void OnHoldPosition(IEnumerable<Entity> obj, int val)
        {
            foreach (Soldier soldier in obj.Where(o => o is Soldier))
            {
                //TODO this doesnt work with many selected
                if (val == 1 && soldier.soldierGuardingFocus == SoldierFocus.GuardCurrentPosition)
                {
                    soldier.soldierGuardingFocus = SoldierFocus.None;

                    //soldier.hasGuardTarget = false;
                    //soldier.guardTarget = soldier.GetPosition();
                    Gamesystem.Instance.GamespaceCanvas.AddMessage(soldier.GetPosition(), "I will pursue enemies.", 1f);
                }
                else if(soldier.soldierGuardingFocus != SoldierFocus.GuardCurrentPosition && val == 0)
                {
                    soldier.soldierGuardingFocus = SoldierFocus.GuardCurrentPosition;

                    //soldier.hasGuardTarget = true;
                    //soldier.guardTarget = soldier.GetPosition();
                    Gamesystem.Instance.GamespaceCanvas.AddMessage(soldier.GetPosition(), "I will hold position.", 1f);
                }
            }
        }
        
        public override bool CanGenerateAggressionInOthers()
        {
            if (hasColliderWithWallsDisabled)
            {
                // is on or inside walls
                return false;
            }
            
            return true;
        }

        /// <summary>
        /// sets the desired target (obtained by calling the func) as automatic shooting target.
        /// automatic shooting is done in this soldier's Update() method, not in AI Modules.
        /// </summary>
        public virtual void SetAutoShootTarget(Func<GameObject> target)
        {
            combat.SetAutoShootTarget(target);
        }

        /// <summary>
        /// sets weapon of the soldier.
        /// Does not upgrade visual appearance.
        /// </summary>
        public void SetSoldierType(SoldierType type)
        {
            this.soldierType = type;

            magazineAmmo = magazineCapacity;
        }

        public override string GetUiStatsDescription()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"HP: {hp} / {maxHp}");
            if(armor > 0) sb.AppendLine($"Armor: {armor} / {maxArmor}");
            
            sb.AppendLine($"Level: {level}");
            sb.AppendLine($"XP: {experience} / {ContentDatabase.Progress.levelUpExperienceRequired[level+1]}");

            sb.AppendLine($"Attack type: {attackType.ToString()}");
            sb.AppendLine($"Armor type: {armorType.ToString()}");

            if (armorStrength > 0)
            {
                sb.AppendLine($"Armor strength: {armorStrength}");
            }

            if(isReloading) sb.AppendLine($"reloading");

            return sb.ToString();
        }

        public override bool OnGoToOrder(Vector3 goToPosition)
        {
            var mousePos = Utils.GetMousePosition();
            var objectsAt = Utils.GetObjectsAtPosition(goToPosition, 0.2f);
            foreach (Collider2D coll in objectsAt)
            {
                if (coll != null && coll.gameObject != null)
                {
                    var entity = coll.gameObject.GetEntity();
                    if (entity != null && entity.isAlive)
                    {
                        var skillTriggerData = new SkillTriggerData()
                        {
                            target = entity
                        };

                        if (entity is Structure || entity is Trap)
                        {
                            if (!Utils.CheckPosOnSameTileAsMouse(entity, mousePos))
                            {
                                continue;
                            }
                        }
                        
                        foreach (EntitySkill skill in skillData.Values)
                        {
                            if (skill.CanUse(this, skillTriggerData) && skill.OnTrigger(this, TriggerType.GoToEntityClick, skillTriggerData) != TriggerResult.None)
                            {
                                return true;
                            }
                        }
                        
                        if (!this.IsFriendly(entity))
                        {
                            OverriddeAttackTarget(entity);
                            //Gamesystem.Instance.GamespaceCanvas.AddMessage(this.GetPosition(), "I'll kill him!", 1f);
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

        public override void OnDie(Entity killer)
        {
            base.OnDie(killer);
            
            if (reviveOnDie)
            {
                // It's possible, because there will be only one BaseCenter in scene at the time.
                Gamesystem.Instance.StartCoroutine(FindAnyObjectByType<BaseCenter>().ReviveHero(prefabId, this.level, this.reviveTime));
            }
        }

        public override bool CanChangeAttackTarget()
        {
            if (fixedAttackTargetByPlayer)
            {
                if (attackTarget != null && attackTarget.isAlive)
                {
                    return false;
                }
            }

            if (isAiming)
            {
                return false;
            }

            return true;
        }

        public override float GetMinDistanceToMoveCloserToAttack()
        {
            if (combat.HasAutoShootAttack())
            {
                return maxShootDistance - maxShootDistanceReductionInAttackOrder;
            }
            
            if (combat.HasMeleeAttack())
            {
                return meleeDistance - meleeDistanceReductionInAttackOrder;
            }
                
            return .5f;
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

        public override void RegisterObject(GameObject prefab)
        {
            Gamesystem.Instance.GameobjectHolder.soldiers.Add(this);
        }

        public override void UnregisterObject()
        {
            Gamesystem.Instance.GameobjectHolder.soldiers.Remove(this);
        }

        public override void OnSetCombat(CharacterCombat characterCombat, string combatName)
        {
            switch (soldierType)
            {
                case SoldierType.VanDinci:

                    var settings = Gamesystem.Instance.visualSettings.prefabVisualSettings[this.prefabId];
                    
                    SetVisuals(combatName);

                    if (settings.hideWeapon.TryGetValue(combatName, out bool hideWeapon))
                    {
                        if (weapon != null)
                        {
                            weapon.SetActive(!hideWeapon);
                        }    
                    }

                    if (characterCombat is ShootingSoldierCombat)
                    {
                        this.attackType = AttackType.StoneBullet;
                    }
                    else if (characterCombat is AnimationMeleeCombat)
                    {
                        this.attackType = AttackType.MeleeSmashing;
                    }
                    
                    break;
            }
        }

        public override void ResetVisuals()
        {
            switch (soldierType)
            {
                case SoldierType.VanDinci:
                    if (combat is HybridCharacterCombat hybridCombat)
                    {
                        SetVisuals(hybridCombat.activeCombat.GetCombatName());
                    }
                    
                    break;
            }
        }
    }
}
