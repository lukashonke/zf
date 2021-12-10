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
using EventHandling;
using Newtonsoft.Json;
using NodeCanvas.BehaviourTrees;
using NodeCanvas.Framework;
using PathologicalGames;
using Sirenix.OdinInspector;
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
        [FoldoutGroup("References")][Tooltip("Child object where projectiles are spawned.")]
        public GameObject muzzle;
        [FoldoutGroup("References")]
        [FoldoutGroup("References")][Tooltip("VFX effect when soldier shoots.")]
        public ParticleSystem shootEffect;
        [FoldoutGroup("References")][Tooltip("Weapon soldier holds if separated from soldiers animations.")]
        public GameObject weapon;

        [SoundGroup][FoldoutGroup("Sounds")][Tooltip("TODO")] public string shotSound;
        [SoundGroup][FoldoutGroup("Sounds")] public string reloadSound;
        [SoundGroup][FoldoutGroup("Sounds")] public string reloadFinishSound;

        [HideInInspector][FoldoutGroup("References")][Tooltip("Shows progress of aiming.")]
        public StatusbarData aimBar;
        [HideInInspector][FoldoutGroup("References")][Tooltip("Shows progress of reloading.")]
        public StatusbarData reloadBar;
        
        [FoldoutGroup("References")][Sirenix.OdinInspector.ReadOnly]
        public GameObject attackTargetVisualiser;
        
        [FoldoutGroup(Constants.balancePrefabTabName)][Tooltip("List of skills this unit has")]
        public List<SkillSlot> skills;

        [JsonProperty][FoldoutGroup("AI")][Tooltip("All historically hated entities are continously 'forgotten' by decreasing their hatred value. This interval specifies how often is hatred reduced. Lower value means if forgets hated objects more quickly.")]
        public float aggressionReduceInterval = 2f;
        [JsonProperty][FoldoutGroup("AI")][Tooltip("How often are AI modules updated. Lower value means more responsive AI.")]
        public float aiUpdateInterval = 0.5f;
        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("Max distance in which other entities can be seen.")]
        public float visibilityRange = 7f;

        [JsonProperty][FoldoutGroup("Combat")][Tooltip("Specifies if soldier is automatically rotated towards its attack target when it fires.")]
        public bool instantRotateTowardsTargetBeforeFiring = false;

        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("How many zombies can attack this soldier. If more zombies are attacking this player, other zombies will ignore him.")]
        public int maxAttackers = 10;

        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("When enemies are closer than this distance, the soldier will auto attack them (go to them and fight them).")]
        public float maxDistanceToAutoAttackEnemy = 5f;

        [JsonProperty] [FoldoutGroup(Constants.balancePrefabTabName)] [Upgradable] [Tooltip("Revive time for hero.")]
        public float heroReviveTime = 60f;
        

        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][BoxGroup("BALANCE/Melee")][Tooltip("Critical change of melee attack. Max is 1000.")][ShowIf("hasMeleeAttack")]
        public int meleeCriticalHitChance = 0;
        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][BoxGroup("BALANCE/Melee")][Tooltip("If melee critical hit, damage is multiplied by this value.")][ShowIf("hasMeleeAttack")]
        public float meleeCriticalDamageMultiplier = 4;
        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][BoxGroup("BALANCE/Ranged")][Tooltip("If ranged critical hit, damage is multiplied by this value.")][ShowIf("hasRangedAttack")]
        public float rangedCriticalDamageMultiplier = 4;

        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][Tooltip("Movement speed is decreased by this value when soldier is aiming at attack target.")][ShowIf("hasRangedAttack")]
        public float aimingMovementSpeedPenalty = 1f;
        [JsonProperty][FoldoutGroup("Combat")][Tooltip("Soldier's order to guard or patrol.")]
        public SoldierFocus soldierGuardingFocus;

        [JsonProperty][FoldoutGroup("Combat")][Tooltip("If true, soldier will attempt to stay in 'guard target' location. He can run away from enemies tho if needed, but then he will return.")]
        public bool hasGuardTarget = false;
        [JsonProperty][FoldoutGroup("Combat")][Tooltip("The position to be guarded")]
        public Vector3 guardTarget;

        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][Tooltip("True if this soldier has ranged attack.")]
        public bool hasRangedAttack = true;
        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][BoxGroup("BALANCE/Ranged")][Tooltip("When automatic fire (machine gun) is opened, how often will it fire. 0.2 means 5 rounds/sec.")][ShowIf("hasRangedAttack")][ShowIf("canFullAutoFire")]
        public float fullAutoShootInterval = 0.2f;
        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable] [BoxGroup("BALANCE/Ranged")][Tooltip("How long it takes to reload gun (restore magazine to its max capacity).")][ShowIf("hasRangedAttack")]
        public float reloadDuration = 5f;

        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable] [BoxGroup("BALANCE/Ranged")][Tooltip("TODO")][ShowIf("hasRangedAttack")]
        public float reloadDurationMul = 1f;

        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable] [BoxGroup("BALANCE/Ranged")][Tooltip("TODO")][ShowIf("hasRangedAttack")]
        public float aimDurationMul = 1f;

        [FoldoutGroup("Combat")] [Tooltip("TODO")][ShowIf("hasRangedAttack")]
        public bool canReloadWhileMoving = true;

        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable] [BoxGroup("BALANCE/Ranged")][Tooltip("How many rounds can be in magazine.")][ShowIf("hasRangedAttack")]
        public int magazineCapacity = 10;
        [JsonProperty][FoldoutGroup("Combat")] [BoxGroup("Combat/Ranged")][Tooltip("How many rounds are currently in magazine.")][ShowIf("hasRangedAttack")]
        public int magazineAmmo = 10;

        [FoldoutGroup("Combat")] [Tooltip("TODO")][Sirenix.OdinInspector.ReadOnly]
        public BaseAmmoEffect loadedAmmoEffect;

        [FoldoutGroup("Combat")] [Tooltip("TODO")][ShowIf("hasRangedAttack")]
        public bool usesAmmo = true;

        [FoldoutGroup("Combat")][HideInInspector][Tooltip("If true, the soldier is currently reloading and cannot fire.")][ShowIf("hasRangedAttack")][Sirenix.OdinInspector.ReadOnly]
        public bool isReloading = false;

        [JsonProperty] [FoldoutGroup("Combat")] [BoxGroup("Combat/Ranged")] [Tooltip("When received attack order, what range to keep from the target, if distance is higher, soldier moves closer")] [ShowIf("hasRangedAttack")]
        public float maxShootDistanceReductionInAttackOrder = 0.5f;
        
        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][BoxGroup("BALANCE/Ranged")][Tooltip("Base damage done by projectiles fired by this soldier.")][ShowIf("hasRangedAttack")]
        public int shootDamage = 10;
        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][BoxGroup("BALANCE/Ranged")][Tooltip("Random add or subtract from damage.")][ShowIf("hasRangedAttack")]
        public int shootDamageRandomAdd = 0;
        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][BoxGroup("BALANCE/Ranged")][Tooltip("How far can the soldier shoot.")][ShowIf("hasRangedAttack")]
        public float maxShootDistance = 10f;

        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][Tooltip("Soldier can shoot only if he's rotated toward its attack target. This is the maximum angle difference between soldier and its attack target. Lower value means the soldier takes more time to shoot as he needs to rotate more precisely.")][ShowIf("hasRangedAttack")]
        public float maxAngleToShoot = 8f;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][Tooltip("The soldier is ordered to hold fire and not shoot.")][ShowIf("hasRangedAttack")]
        public bool isHoldingFire = false;

        [JsonProperty] [FoldoutGroup(Constants.balancePrefabTabName)][Upgradable] [BoxGroup("BALANCE/Ranged")] [Tooltip("How many enemies can the projectile pierce.")][ShowIf("hasRangedAttack")]
        public int projectilePierceCount = 1;

        [JsonProperty] [FoldoutGroup(Constants.balancePrefabTabName)][Upgradable] [BoxGroup("BALANCE/Ranged")] [Tooltip("Chance that projectile pierces more than one enemy.")][ShowIf("hasRangedAttack")]
        public int projectilePierceChance = 0;

        [JsonProperty] [FoldoutGroup(Constants.balancePrefabTabName)][Upgradable] [BoxGroup("BALANCE/Ranged")] [Tooltip("How much the chance decreases to pierce another enemy if an enemy was already pierced.")][ShowIf("hasRangedAttack")]
        public int pierceChanceDecreaseWhenPenetrated = 0;

        [FormerlySerializedAs("currentWeapon")] [JsonProperty][FoldoutGroup("Combat")][Tooltip("Weapon of the soldier.")]
        public SoldierType soldierType;

        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][BoxGroup("BALANCE/Ranged")][Tooltip("How much noise is emited by this soldier when it shoots. The stronger is the noise, the further it travels.")][ShowIf("hasRangedAttack")]
        public int shootEmitNoiseIntensity = 150;

        [FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][Tooltip("Curve which sais how long it takes to aim based on distance to attack target.")][ShowIf("hasRangedAttack")]
        public AnimationCurve aimingDurationCurve;
        [FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][Tooltip("Curve which sais how much accuracy is decreased based on distance to attack target.")][ShowIf("hasRangedAttack")]
        public AnimationCurve aimEffectivityReductionPerRange;
        [FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][Tooltip("Curve which sais how much critical chance is decreased based on distance to attack target.")][ShowIf("hasRangedAttack")]
        public AnimationCurve critRateEffectivityReductionPerRange;
        [FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][Tooltip("Only when fully automatic fire. Curve which sais how much accuracy is decreased based on distance to attack target.")][ShowIf("hasRangedAttack")][ShowIf("canFullAutoFire")]
        public AnimationCurve fullAutoAimEffectivityReductionPerRange;
        [FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][Tooltip("Only when fully automatic fire. Curve which sais how much critical chance is decreased based on distance to attack target.")][ShowIf("hasRangedAttack")][ShowIf("canFullAutoFire")]
        public AnimationCurve fullAutoCritRateEffectivityReductionPerRange;

        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][MaxValue(1000)][Tooltip("Minimum accuracy of every projectile. Max value is 1000 (100% hit chance always).")][ShowIf("hasRangedAttack")]
        public int minRangedAccuracy = 1000;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][MaxValue(1000)][Tooltip("Minimum critical chance of every projectile. Max value is 1000 (100% hit chance always).")][ShowIf("hasRangedAttack")]
        public int minRangedCritRate = 0;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][Tooltip("When shooting-aiming (no automatic fire), this is the minimum duration the soldier needs to aim before it can shoot.")][ShowIf("hasRangedAttack")]
        public float minAimingDuration = 0.1f;
        
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][Tooltip("Player orders to soldier's fire mode. Default value is 'AI' - AI manages its shooting mode.")][ShowIf("hasRangedAttack")]
        public FireMode forcedFireMode = FireMode.AI;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][Tooltip("Current soldier's fire mode.")][ShowIf("hasRangedAttack")]
        public FireMode currentFireMode;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][Tooltip("If semiauto (burst) fire is selected, how many shots are fired.")][ShowIf("hasRangedAttack")][ShowIf("canBurstFire")]
        public int semiautoFireRounds = 3;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][Tooltip("How much is each consecutive burst fire round's hit and critical chance reduced. First round shot is not affected by this. Second round is affected by this once value once. Third round is affectd two times. Etc.")][ShowIf("hasRangedAttack")][ShowIf("canBurstFire")]
        public int burstFireReduceChancePerNextShot = 100;

        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][Tooltip("If the distance between soldier and attack target is lower than this value, soldier will swap to burst fire.")][ShowIf("hasRangedAttack")][ShowIf("canBurstFire")]
        public float distanceToSwapBurstFire = -1;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][Tooltip("If the distance between soldier and attack target is lower than this value, soldier will swap to fully automatic fire.")][ShowIf("hasRangedAttack")][ShowIf("canFullAutoFire")]
        public float distanceToSwapFullAuto = -1;

        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][Tooltip("If true, soldier can swap to automatic fire.")][ShowIf("hasRangedAttack")]
        public bool canFullAutoFire;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][Tooltip("If true, soldier can swap to semiauto (burst) fire.")][ShowIf("hasRangedAttack")]
        public bool canBurstFire;

        [FoldoutGroup("Combat")][BoxGroup("Combat/Ranged")][Tooltip("If true, soldier is currently aiming.")][ShowIf("hasRangedAttack")][Sirenix.OdinInspector.ReadOnly]
        public bool isAiming;

        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Melee")][Tooltip("Upon hitting in melee attack, players movement will be blocked for this duration.")][ShowIf("hasMeleeAttack")]
        public float blockMovementOnMeleeAttackHitDuration;

        private bool fixedAttackTargetByPlayer = false;
        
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
                    AddSkill(Gamesystem.Instance.SkillSystem.CreateEntitySkill(this, skill.skill, skill.isVisibleInGrid ? skill.actionGridSlot : (int?)null, skill.hotkey));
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

            Ai.Modules.Add(new PlayerRequirementModule(5f));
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

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            
            Debug.DrawRay(GetPosition(), Velocity(), Color.gray);
        }

        // Update is called once per frame
        public override void Update()
        {
            base.Update();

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
                        onClick = OnGuard,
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

        public static void OnGuard(IEnumerable<Entity> obj, int val)
        {
            foreach (Soldier soldier in obj.Where(o => o is Soldier))
            {
                //TODO this doesnt work with many selected
                if (val == 1 && soldier.soldierGuardingFocus == SoldierFocus.GuardCurrentPosition)
                {
                    soldier.soldierGuardingFocus = SoldierFocus.None;

                    //soldier.hasGuardTarget = false;
                    //soldier.guardTarget = soldier.GetPosition();
                    Gamesystem.Instance.GamespaceCanvas.AddMessage(soldier.GetPosition(), "I will not guard position", 1f);
                }
                else if(soldier.soldierGuardingFocus != SoldierFocus.GuardCurrentPosition && val == 0)
                {
                    soldier.soldierGuardingFocus = SoldierFocus.GuardCurrentPosition;

                    //soldier.hasGuardTarget = true;
                    //soldier.guardTarget = soldier.GetPosition();
                    Gamesystem.Instance.GamespaceCanvas.AddMessage(soldier.GetPosition(), "I will guard this position", 1f);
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

        public override string GetEntityUiTitle()
        {
            switch (soldierType)
            {
                case SoldierType.Crossbowman:
                    return "Crossbowman";
                case SoldierType.Blunderbussman:
                    return "Blunderbussman";
                case SoldierType.Bowman:
                    return "Archer";
                case SoldierType.Spearman:
                    return "Spearman";
                case SoldierType.Knight:
                    return "Knight";
                case SoldierType.Scientist:
                    return "Scientist";
                case SoldierType.VanDinci:
                    return "Van Dinci";
                default:
                    return "Soldier";
            }
        }

        public override string GetUiBriefDescription()
        {
            return "Soldier takes care of stuff when all lines of defences fail.";
        }

        public override string GetUiStatsDescription()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"HP: {hp} / {maxHp}");
            if(armor > 0) sb.AppendLine($"Armor: {armor} / {maxArmor}");
            
            sb.AppendLine($"Level: {level}");
            sb.AppendLine($"XP: {experience} / {Gamesystem.Instance.progressSettings.levelUpExperienceRequired[level+1]}");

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

        private void OverriddeAttackTarget(Entity target)
        {
            SetAttackTarget(target, true);

            fixedAttackTargetByPlayer = true;

            AbortPlayerMoveOrderIfAny();

            UpdateOrderVisualization();

            // hate new target so much to attack it
            /*var mostHated = Ai.GetMostHatedEntity();
            int aggroToAdd = 0;

            if (mostHated.Key != null)
            {
                aggroToAdd = mostHated.Value * 2;
            }

            aggroToAdd = Math.Max(1500, aggroToAdd);

            Ai.AddAggression(target, aggroToAdd, aggroToAdd);*/
        }

        public override void OnPlayerMovementTargetChange()
        {
            base.OnPlayerMovementTargetChange();

            // move order resets previous attack order
            fixedAttackTargetByPlayer = false;

            UpdateOrderVisualization();
        }

        public override void OnDie(Entity killer)
        {
            base.OnDie(killer);
            
            if (soldierType == SoldierType.VanDinci)
            {
                // It's possible, because there will be only one BaseCenter in scene at the time.
                StartCoroutine(FindObjectOfType<BaseCenter>().ReviveHero(PrefabIds.VanDinci, this.heroReviveTime));
            }
        }

        public override void OnKill(Entity target)
        {
            base.OnKill(target);

            if (fixedAttackTargetByPlayer && attackTarget != null && target == attackTarget)
            {
                fixedAttackTargetByPlayer = false;
                UpdateOrderVisualization();    
            }
        }

        protected override void VisualiseOrderTick()
        {
            base.VisualiseOrderTick();

            if (fixedAttackTargetByPlayer && attackTarget != null && attackTarget.isAlive && IsSelectedByPlayer)
            {
                if (attackTargetVisualiser == null)
                {
                    if (!attackTarget.HasKillIndicator)
                    {
                        attackTargetVisualiser = Instantiate(Gamesystem.References.markKillIndicator, attackTarget.GetPosition(), Quaternion.identity);
                        attackTarget.HasKillIndicator = true;
                    }
                }
                else
                {
                    attackTargetVisualiser.transform.position = attackTarget.GetPosition();
                }
            }
            else if (attackTargetVisualiser != null)
            {
                Destroy(attackTargetVisualiser);
                attackTarget.HasKillIndicator = false;
            }
        }

        public override void DeleteOrderVisualisers()
        {
            base.DeleteOrderVisualisers();

            if (attackTargetVisualiser != null)
            {
                Destroy(attackTargetVisualiser);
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

        public override bool HasOrdersToVisualize()
        {
            return fixedAttackTargetByPlayer || HasPathOfType(MovementPathType.PlayerOrder);
        }

        public bool HasFixedAttackTargetByPlayer()
        {
            return fixedAttackTargetByPlayer;
        }

        public float GetMinDistanceToMoveCloserToAttack()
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

        public override int GetMaxAttackers()
        {
            return maxAttackers;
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

        public override void OnAttack(Entity target, int damage)
        {
            base.OnAttack(target, damage);
            
            //Debug.Log("on attack at " + Time.time);

            if (blockMovementOnMeleeAttackHitDuration > 0)
            {
                SetMovementStoppedDueToMeleeAttack(Time.time + blockMovementOnMeleeAttackHitDuration);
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
