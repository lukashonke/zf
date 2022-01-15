//#define GAMA_DEBUG_STATE
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using _ProjectGama.Scripts.Common;
using _ProjectGama.Scripts.Common.Aiming;
using _ProjectGama.Scripts.Data.DamageModifiers;
using _ProjectGama.Scripts.Data.Effects.BuffEffects;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common.Attributes;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Data.Ai;
using Assets._ProjectGama.Scripts.Data.Ai.Modules;
using Assets._ProjectGama.Scripts.Data.AmmoEffects;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Actions;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters.Combat;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Mono.Movement.ZP;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Assets._ProjectGama.Scripts.Scriptable;
using Assets._ProjectGama.Scripts.Scriptable.Upgrade;
using Assets._ProjectGama.Scripts.Util;
using Assets._ProjectGama.Scripts.Util.Animation;
using DarkTonic.MasterAudio;
using FoW;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Pathfinding;
using Pathfinding.RVO;
using Pathfinding.Util;
using PathologicalGames;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using TMPro;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Serialization;
using AttackType = _ProjectGama.Scripts.Common.AttackType;
using Guid = System.Guid;
using Random = UnityEngine.Random;
using Tree = Assets._ProjectGama.Scripts.Mono.Entities.Environment.Tree;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Characters
{
    /// <summary>
    /// Represents a living entity - zombie, soldier, worker, etc.
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public abstract class Character : Entity
    {
        #region references 

        [FoldoutGroup("References")][Tooltip("AI of this entity.")] [Sirenix.OdinInspector.ReadOnly]
        public BaseAi Ai;
        
        [HideInInspector][FoldoutGroup("References")][Tooltip("Shows progress of casting.")]
        public StatusbarData castBar;
        
        [HideInInspector][FoldoutGroup("References")] public Collider2D colliderWithWalls; // if entity has a collider with layer ColliderWithWalls, it will be here

        [FoldoutGroup("References")]
        [Tooltip("VFX effect when character receives damage.")]
        public ParticleSystem receiveDamageEffect;

        [FoldoutGroup("References")]
        [Tooltip("VFX effect when character dies.")]
        public ParticleSystem onDieEffect;

        [HideInInspector][FoldoutGroup("References")][Sirenix.OdinInspector.ReadOnly]
        public FogOfWarUnit fowUnit;

        [FoldoutGroup("References")]
        [Tooltip("VFX effect when character receives damage with critical attack")]
        public ParticleSystem receiveCriticalDamageEffect;

        [FoldoutGroup("References")]
        [Tooltip("References to animations.")]
        public Dictionary<string, AnimationClip> animationReferences = new Dictionary<string, AnimationClip>();

        [HideInInspector]public GamaAnimator animator;
        [HideInInspector]public GamaPath gamaPath;
        [HideInInspector]public bool hasGamaPath;
        [HideInInspector]public Seeker seeker;
        [HideInInspector] protected SimpleSmoothModifier simpleSmoothModifier;
        [HideInInspector] protected RaycastModifier raycastModifier;
        [HideInInspector]public RVOController rvoController;
        [HideInInspector]public bool hasRvoController;
        [HideInInspector]public new SpriteRenderer renderer;
        [HideInInspector] public SpriteRenderer shadowRenderer;
        [HideInInspector][Tooltip("Objects spawned when this entity receives damage")] 
        public GameObject[] bloodPrefabs;

        [SoundGroup][FoldoutGroup("Sounds")] public string onSpotEnemySound;
        [SoundGroup] [FoldoutGroup("Sounds")] public string onVelocityDamageSound;
        [SoundGroup][FoldoutGroup("Sounds")] public string meleeStartSoundEffect;
        [SoundGroup] [FoldoutGroup("Sounds")] public string meleeHitFleshSoundEffect;
        [SoundGroup] [FoldoutGroup("Sounds")] public string meleeHitArmorSoundEffect;
        [SoundGroup] [FoldoutGroup("Sounds")] public string meleeHitWoodSoundEffect;
        [SoundGroup] [FoldoutGroup("Sounds")] public string meleeHitStoneSoundEffect;

        [SoundGroup] [FoldoutGroup("Sounds")] public string footstepsWood;
        [SoundGroup] [FoldoutGroup("Sounds")] public string footstepsStone;
        [SoundGroup] [FoldoutGroup("Sounds")] public string footstepsGrass;
        [SoundGroup] [FoldoutGroup("Sounds")] public string footstepsMud;

        #endregion

        [HideInInspector] [FoldoutGroup("References")] public StatusbarData meleeAttackBar;

        [JsonProperty][FoldoutGroup("Main")][Tooltip("Level of character")] 
        public int level = 1;

        [JsonProperty][FoldoutGroup("Main")][Tooltip("Current experience used for leveling")]
        public int experience = 0;

        [JsonProperty][FoldoutGroup("Main")][Tooltip("Current experience used for leveling")]
        public bool canLevelUp = false;

        [JsonProperty] [FoldoutGroup("Main")][Sirenix.OdinInspector.ReadOnly]
        public Vector3Int positionInt;

        [JsonProperty] [FoldoutGroup(Constants.balancePrefabTabName)][Tooltip("If this character dies, how long until it disappears.")][Upgradable]
        public float onDieIntervalTillDisappears = 60f;

        [FoldoutGroup("AI")][Tooltip("How much are other entities hated by this entity (measured in number of hate)")] 
        public Dictionary<Entity, int> AggressionPoints = new Dictionary<Entity, int>();
        [JsonProperty][HideInInspector] 
        public Dictionary<long, int> AggressionPointsSave = new Dictionary<long, int>();

        [FoldoutGroup("AI")][Tooltip("Current attack target of this entity")][Sirenix.OdinInspector.ReadOnly] 
        public Entity attackTarget;
        [JsonProperty][HideInInspector] 
        public long attackTargetId;
        [JsonProperty][FoldoutGroup("AI")][Sirenix.OdinInspector.ReadOnly][Tooltip("Distance between this entity and its attack target.")] 
        public float attackTargetDistance;

        [JsonProperty][FoldoutGroup("AI")][Tooltip("Position where a sound was last heard.")][Sirenix.OdinInspector.ReadOnly] 
        public Vector3? lastHeardSound;
        [JsonProperty][FoldoutGroup("AI")][Tooltip("How loud (in Db) was the last heard heard. See SoundConstants for value reference.")][Sirenix.OdinInspector.ReadOnly] 
        public int lastHeardSoundIntensity;

        [JsonProperty] [FoldoutGroup("AI")] [Tooltip("TODO")]
        public bool canSeeThroughDoor = false;
        
        [JsonProperty] [FoldoutGroup("AI")] [Tooltip("State of the AI thinking")]
        public AiStatus aiStatus;
        
        [FoldoutGroup("AI")] [Tooltip("")]
        public bool disableRvoOnIdle;

        [FoldoutGroup("Movement")][Tooltip("If this has a value, this character will slowly walk to this position")][Sirenix.OdinInspector.ReadOnly]
        public Vector3? randomWanderTarget = null;

        /// <summary>
        /// jake zvuky je schopen jeste slyset
        /// </summary>
        [JsonProperty][FoldoutGroup("AI")][Tooltip("How loud (in Db) must the sound be to be registered by this entity. Default value is 50Db.")] 
        public float hearSoundMinIntensity = 50; // 50db - well hearing zombie can hear 30db

        [JsonProperty] [FoldoutGroup("AI")] [Tooltip("Chance that a zombie will hear a sound. Max is 100.")]
        public int minHearSoundChance = 5;

        [JsonProperty] [FoldoutGroup("AI")] [Tooltip("For every 1 intensity above 'hearSoundMinIntensity', how much is the hearing chance increased.")]
        public float hearSoundChanceIncreasePerIntensityPoint = 1;

        [JsonProperty][FoldoutGroup("AI")][Sirenix.OdinInspector.ReadOnly][Tooltip("If true, this entity is currently following the noise it last heard.")] 
        public bool followingNoise = false;
        [JsonProperty][FoldoutGroup("AI")][Sirenix.OdinInspector.ReadOnly][Tooltip("If true, this entity is currently moving to some random near point.")] 
        public bool wandering = false;
        [JsonProperty][FoldoutGroup("AI")][Tooltip("If true, this entity is currently moving 'in rage' because it was recently hit by something and it doesn't see any enemy.")][Sirenix.OdinInspector.ReadOnly] 
        public bool isRandomRageMoving = false;

        [JsonProperty][FoldoutGroup("AI")][Sirenix.OdinInspector.ReadOnly][Tooltip("How many enemies this entity is currently seeing.")] 
        public int enemiesSeenCount = 0;

        [FoldoutGroup("AI")][Sirenix.OdinInspector.ReadOnly][Tooltip("Time until when this entity cannot move (from its own will).")] 
        public float aiMovementBlockedUntil;

        [FoldoutGroup("AI")][Tooltip("If true, character is stunned")][Sirenix.OdinInspector.ReadOnly]
        public bool isStunned;

        [FoldoutGroup("AI")][Tooltip("TODO")][Sirenix.OdinInspector.ReadOnly]
        public float sedatedUntil = 0;
        
        [FoldoutGroup("AI")][Tooltip("State of AI in terms of optimizations")]
        [NonSerialized] public AiOptimizationStatus currentAiOptimizationStatus;
        
        [FoldoutGroup("AI")][Tooltip("State of Physics in terms of optimizations")]
        [NonSerialized] public PhysicsOptimizationStatus currentPhysicsOptimizationStatus;
        
        [FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("TODO")]
        public int regenerateHpAmount = 1;
        
        [FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("In seconds.")]
        public float regenerateHpIntervalSec = 1f;
        
        [FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("How long (in seconds) since receiving damage until HP regen starts.")]
        public float regenerateHpDelaySinceReceivingDamage = 10f;

        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][HorizontalGroup("BALANCE/Speeds")][Tooltip("How fast is entity moving. Default val is 1.")] 
        public float moveSpeed;
        [JsonProperty][FoldoutGroup("Movement")][HorizontalGroup("Movement/Reseek")][Tooltip("How often to reseek a new path to the desired location. (min value)")] 
        public float minSeekPathPeriod = 0.3f;
        [JsonProperty][FoldoutGroup("Movement")][HorizontalGroup("Movement/Reseek")][Tooltip("How often to reseek a new path to the desired location. (max value)")]
        public float maxSeekPathPeriod = 1.5f;
        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][HorizontalGroup("BALANCE/Speeds")][Tooltip("How fast is entity rotating")] 
        public int rotationSpeed = 500;
        [JsonProperty][FoldoutGroup("Movement")][Tooltip("Movement speed is multiplied by this value. 1 means movement speed is not affected.")]
        public float currentMovementSpeedMultiplier = 1f;
        [JsonProperty][FoldoutGroup("Movement")][Tooltip("This value (positive or negative) is added to the movement speed. 0 means movement is not affected.")] 
        public float currentMovementSpeedAdd = 0f;
        [JsonProperty][FoldoutGroup("Movement")][Tooltip("Entities affecting movement speed of this entity and their multipliers.")] 
        public Dictionary<long, float> movementSpeedMultipliers = new Dictionary<long, float>();
        [FoldoutGroup("Movement")][Sirenix.OdinInspector.ReadOnly][Tooltip("Time when next check if the current move path is possible will be performed.")] 
        public float nextPathAccessibleCheck = 0f;
        [JsonProperty][FoldoutGroup("Movement")][Tooltip("How often to check if the current move path is possible.")] 
        public float pathAccessibleCheckInterval = .5f;
        
        [FoldoutGroup("Movement")][Tooltip("How often to check if the current move path is possible.")]
        public float moveSpeedEffectsMul = 1f;
        
        [FoldoutGroup("Movement")][Tooltip("How often to check if the current move path is possible.")]
        public float moveSpeedEffectsAdd = 0f;

        [JsonProperty][FoldoutGroup("Combat")][Tooltip("Contains logic of special combat behaviour specific to this character. Can be null.")]//[Sirenix.OdinInspector.ReadOnly]
        public CharacterCombat combat;
        
        [FoldoutGroup("Combat")] [BoxGroup("Combat/Melee")]
        public bool hasMeleeAttack = true;
        
        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][BoxGroup("BALANCE/Melee")][Tooltip("How long he needs to wait after melee attack before attacking again.")][ShowIf("hasMeleeAttack")]
        public float meleeAttackReuse = 1f;
        
        [HideInInspector][Tooltip("Time when next melee attack will be possible.")] 
        public float nextMeleeAttackTime = 0f;

        [FormerlySerializedAs("primaryAttackDistance")] [JsonProperty][FoldoutGroup("Combat")][Tooltip("Max distance in which seen enemies are considered as potential attack targets.")] 
        public float distanceToSetEnemyAsAttackTarget = 0.5f;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Melee")][Tooltip("How far can attack in melee")] [ShowIf("hasMeleeAttack")]
        public float meleeDistance = 0.5f;

        [JsonProperty] [FoldoutGroup("Combat")] [BoxGroup("Combat/Melee")] [Tooltip("When received attack order, what range to keep from the target, if distance is higher, soldier moves closer")] [ShowIf("hasMeleeAttack")]
        public float meleeDistanceReductionInAttackOrder = 0.3f;
        
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Melee")][Sirenix.OdinInspector.ReadOnly][Tooltip("If true, entity is currently melee attacking (and thus cannot move, etc.)")][ShowIf("hasMeleeAttack")]
        public bool isCurrentlyMeleeAttacking = false;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Melee")][Sirenix.OdinInspector.ReadOnly][Tooltip("")][ShowIf("hasMeleeAttack")]
        public bool isMovementStoppedDueToMeleeAttack = false;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Melee")][Sirenix.OdinInspector.ReadOnly][Tooltip("")][ShowIf("hasMeleeAttack")]
        public float isMovementStoppedDueToMeleeAttackTime;
        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][BoxGroup("BALANCE/Melee")][HorizontalGroup("BALANCE/Melee/MeleeDamage")][Tooltip("Damage dealt to target in successful melee attack.")][ShowIf("hasMeleeAttack")]
        public int meleeDamage = 10;
        
        public float meleeDamageMul = 1.0f;
        
        [Tooltip("max multiplier to Heat damage based on acumulated heat damage")]
        public float acumulatedHeatDamageMul = 2f;
        
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("BALANCE/Melee")][HorizontalGroup("BALANCE/Melee/MeleeDamage")][Tooltip("Random value added to the melee damage. Computed as random of interval <-value, +value>.")][ShowIf("hasMeleeAttack")]
        public int meleeDamageRandomAdd = 0;
        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][BoxGroup("BALANCE/Melee")][Tooltip("How long does a melee attack take.")][ShowIf("hasMeleeAttack")]
        public float meleeAttackDuration = .5f;
        [JsonProperty] [FoldoutGroup("Combat")] [BoxGroup("Combat/Melee Advanced Settings")] [Tooltip("How long has fixed rotation after melee attacking")][ShowIf("hasMeleeAttack")]
        public float meleeAttackFixedRotationDuration = 1f;
        [JsonProperty] [FoldoutGroup("Combat")] [BoxGroup("Combat/Melee Advanced Settings")] [Tooltip("From the total meleeAttackDuration, how long since a 'hit is made'. Only applies to some melee attack styles.")][ShowIf("hasMeleeAttack")]
        public float meleeAttackHitDuration = .4f;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Melee")][Sirenix.OdinInspector.ReadOnly][Tooltip("If true, this entity cannot attack.")]
        public bool attackingDisabled = false;

        [JsonProperty][FoldoutGroup("Combat")][Tooltip("If 1, attacks are 100% accurate, if 0 attacks never land.")]
        public float attackAccuracy = 1f;
        [JsonProperty][FoldoutGroup("Combat")][Tooltip("Value by which attackAccuracy is multiplied.")]
        public float attackAccuracyMul = 1f;
        [JsonProperty][FoldoutGroup("Combat")][Tooltip("Value which is added to attackAccuracy.")]
        public float attackAccuracyAdd = 0;

        [JsonProperty] [FoldoutGroup("Combat")] [Tooltip("TODO - 1 = no boost, 1.1 = 10% boost")][ShowIf("hasMeleeAttack")]
        public float meleeAttackSpeedMul = 1f;

        [JsonProperty] [FoldoutGroup("Combat")] [Tooltip("TODO - 0 = no reflect, 0.1 = 10% damage reflected")][ShowIf("hasMeleeAttack")]
        public float meleeReflectDamageMul = 0f;

        [JsonProperty][FoldoutGroup("Combat")][Tooltip("Chance that a dead body of this entity will stop a projectile if it passes thru")][PropertySpace(10, 0)]
        public int projectileCollideWithDeadBodyAndStopChance = 20;
        [JsonProperty][FoldoutGroup("Combat")][Tooltip("Chance that projectile passing thru this dead body will change projectile damage")] 
        public int projectileColliderWithDeadBodyAndAlterDamageChance = 100;
        [JsonProperty][FoldoutGroup("Combat")][Tooltip("Projectile damage is multiplied by this value if it passes thru this dead body")][PropertySpace(0, 10)]
        public float projectileCollideWithDeadBodyAlterMul = 0.8f;

        [JsonProperty][FoldoutGroup("Upgrades")][Tooltip("List of upgrades owned by this entity.")] 
        public HashSet<Purchasable> upgrades = new HashSet<Purchasable>();

        [JsonProperty][FoldoutGroup("Movement")][Tooltip("BlockedPath is a special object spawned in positions with multiple dead bodies. This is the entityId of the BlockedPath object which contains this dead body. Can be 0.")][Sirenix.OdinInspector.ReadOnly] 
        public long linkedPathBlockId;

        [JsonProperty][FoldoutGroup("Movement")][Tooltip("If true, entity cannot rotate on its own")] 
        public bool stopAutoRotation;

        [JsonProperty][FoldoutGroup("Movement")][Tooltip("If true, this entity is rooted and cannot move or rotate.")][Sirenix.OdinInspector.ReadOnly]
        public bool isRooted = false;

        private float isRootedUntil = 0;

        [FoldoutGroup("Movement")][StoreEntityReferenceUsing(nameof(rootedById))][Tooltip("Entity that has rooted this entity.")][Sirenix.OdinInspector.ReadOnly]
        public Entity rootedBy = null;
        [JsonProperty][HideInInspector] 
        public long rootedById;

        [JsonProperty][FoldoutGroup("Combat")][Tooltip("If true, this entity is bleeding and taking damage from it.")][Sirenix.OdinInspector.ReadOnly]
        public bool isBleeding = false;

        [JsonProperty][FoldoutGroup("Combat")][Tooltip("Amount of damage received every 'bleedInterval'")]
        public int bleedDamage = 1;

        [JsonProperty][FoldoutGroup("Combat")][Tooltip("How often is bleed damage received.")]
        public float bleedInterval = 2f;

        [JsonProperty][FoldoutGroup("Combat")][Tooltip("TODO")][Sirenix.OdinInspector.ReadOnly]
        public float bleedUntil = 0;

        [FoldoutGroup("Combat")][Sirenix.OdinInspector.ReadOnly][Tooltip("Time when next collision damage can occur.")]
        public float nextCollisionDamageTime;
        [JsonProperty][FoldoutGroup("Combat")][Tooltip("How often can collision damage be received.")]
        public float collisionDamageInterval = 1f;

        [FoldoutGroup("Main")][Tooltip("True to disable animations when they are not yet finished.")]
        public bool enableAnimator = true;

        [FoldoutGroup("Combat")][Tooltip("TODO")]
        public Dictionary<Type, DamageModifier> damageModifiers = new Dictionary<Type, DamageModifier>();

        [FoldoutGroup("Combat")][Tooltip("TODO")]
        public bool meleeAttackSchedulesEnd = false;

        [FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("TODO")][Required]
        public BaseAmmoEffect selectedAmmoEffect;
        
        [HideInInspector] public Structure structureStandingOn;
        
        [HideInInspector]
        public string currentVisualsName;

        [HideInInspector]
        public bool transformationCoroutineRunning = false;

        #region privates

        protected float rotationTargetDifference; // how many degrees are missing to be rotated against target

        private System.Action whenPathNotAccessible = null;
        private GraphNode moveTargetNode = null;
        protected Vector3? moveTargetPosition = null;
        private bool resetWhenPathNotAccessible = false;
        private bool forceThisPathUntilComplete = false;

        private float nextPathSeekTime = 0f;
        private float findFirstPathAt = 0f;

        private Func<Path> pathToFind = null;
        private bool forceFindPathNow;
        private bool resetPath;
        public Path currentPath;

        private MovementPathType pathToFindType;
        private MovementPathType currentPathType;
        
        private float nextRegenerateHp = 0;

        private List<GraphNode> claimedPathfindingNodes = new List<GraphNode>();

        private float deadBodyNotPickedUpTime = 0;
        public Color defaultSpriteColor;
        
        private bool isCastingSkill;
        private Skill currentCastingSkill;
        #endregion

        public Character()
        {
            
        }

        private int defaultFowMask;

        public override void Awake()
        {
            base.Awake();
            seeker = GetComponent<Seeker>();
            rvoController = GetComponent<RVOController>();
            hasRvoController = rvoController != null;
            renderer = GetComponent<SpriteRenderer>();

            fowUnit = GetComponent<FogOfWarUnit>();

            simpleSmoothModifier = GetComponent<SimpleSmoothModifier>();
            raycastModifier = GetComponent<RaycastModifier>();

            colliderWithWalls = GetComponentsInChildren<Collider2D>().FirstOrDefault(c => c.gameObject.layer == Utils.COLLIDER_WITH_WALLS_LAYER);

            canChangePathSmoothing = raycastModifier != null && simpleSmoothModifier != null;

            if (renderer != null)
            {
                this.defaultSpriteColor = renderer.material.color;
            }

            var shadowGo = transform.Find("Shadow");
            if (shadowGo != null)
            {
                shadowRenderer = shadowGo.gameObject.GetComponent<SpriteRenderer>();
            }

            // setup animator - two possibiliites (unity native spritesheet animation or Spine animation)
            var unityAnimator = GetComponent<Animator>();
            if (unityAnimator != null)
            {
                animator = new GamaUnityAnimator(unityAnimator, enableAnimator);
            }

            gamaPath = GetComponent<GamaPath>();
            hasGamaPath = gamaPath != null;
            bloodPrefabs = Gamesystem.References.bloodPrefabs;

            if (seeker != null)
            {
                seeker.pathCallback += PathFindFinishedCallback;
            }

            if (upgrades == null)
            {
                upgrades = new HashSet<Purchasable>();
            }

#if GAMA_DEBUG_STATE
            if (Constants.ShowDebugState)
            {
                debugText = new DebugText();
                debugText.Initialize(this.gameObject);
            }
#endif
        }

        public override void Start()
        {
            base.Start();

            if (renderer != null)
            {
                if (this is Soldier)
                {
                    renderer.sortingOrder = Random.Range(1000, 2000);
                }
                else
                {
                    renderer.sortingOrder = Random.Range(1, 999);
                }
            }
            
            if (statusbar != null)
            {
                castBar = statusbar.LoadBar(StatusbarTypes.Castbar, false);
            }
            
            SetSpeed(moveSpeed);

            if (Ai != null)
            {
                Ai.OnStart();
            }

            if (fowEvents != null) 
            {
                // entity accepts fog of war events - so make him invisible until fow makes him visible
                renderer.enabled = false;
                if (shadowRenderer != null)
                {
                    shadowRenderer.enabled = false;
                }
                currentlyVisibleDueToFow = false;
            }

            combat.Start();
            
            Gamestatus.Instance.OnEntityCreated(this);
        }

        public override void SaveReferences()
        {
            base.SaveReferences();

            if (attackTarget != null)
            {
                attackTargetId = attackTarget.GetEntityId();
            }

            AggressionPointsSave.Clear();
            AggressionPointsSave.AddRange(AggressionPoints.Where(kp => kp.Key != null).Select(kp => new KeyValuePair<long, int>(kp.Key.GetEntityId(), kp.Value)).ToList());
        }

        public override void RestoreReferences()
        {
            base.RestoreReferences();

            if (attackTargetId > 0)
            {
                SetAttackTarget(Gamesystem.Instance.GetEntityById(attackTargetId));
            }

            AggressionPoints.Clear();
            AggressionPoints.AddRange(AggressionPointsSave.Select(kp => new KeyValuePair<Entity, int>(Gamesystem.Instance.GetEntityById(kp.Key), kp.Value)).ToList());
            
            if (!isAlive)
            {
                RegisterDeadBodyForBlockedPath();
            }
        }
        
        public override void FixedUpdate()
        {
            base.FixedUpdate();

            if (!isAlive)
            {
                return;
            }

            combat.FixedUpdate();

            /*
            if (!stopAutoRotation)
            {
                //TODO call only for needed characters
                if (rotationTarget != null && !isRooted && CanRotateToRotationTarget())
                {
                    Quaternion newRotation = Quaternion.LookRotation(GetPosition() - rotationTarget.Value, Vector3.forward);
                    newRotation.x = 0;
                    newRotation.y = 0;

                    Quaternion nextRotation;
                    nextRotation = Quaternion.RotateTowards(this.transform.rotation, newRotation, rotationSpeed * Time.fixedDeltaTime);
                    SetTransformRotation(nextRotation);
                    
                    /*if (rb != null)
                    {
                        nextRotation = Quaternion.RotateTowards(this.rb.transform.rotation, newRotation, rotationSpeed * Time.fixedDeltaTime);
                        SetRotation(nextRotation);
                    }
                    else
                    {
                        nextRotation = Quaternion.RotateTowards(this.transform.rotation, newRotation, rotationSpeed * Time.fixedDeltaTime);
                        SetTransformRotation(nextRotation);
                    }#1#
                }
                else if (idleRotationTarget != null && idleRotationTarget.Value.target != null && currentPath == null && !isRooted)
                {
                    Quaternion newRotation = Quaternion.LookRotation(GetPosition() - idleRotationTarget.Value.target.Value, Vector3.forward);
                    newRotation.x = 0;
                    newRotation.y = 0;

                    /*rotationTargetDifference = Utils.RotationAngleDiff(this.transform.rotation, newRotation);
    
                    if (rotationTargetDifference < .5f && idleRotationTarget.Value.resetOnceRotated)
                    {
                        idleRotationTarget = null;
                    }#1#
                    
                    Quaternion nextRotation;
                    nextRotation = Quaternion.RotateTowards(this.transform.rotation, newRotation, rotationSpeed * Time.fixedDeltaTime);
                    SetTransformRotation(nextRotation);

                    /*if (rb != null)
                    {
                        nextRotation = Quaternion.RotateTowards(this.rb.transform.rotation, newRotation, rotationSpeed * Time.fixedDeltaTime);
                        SetRotation(nextRotation);
                    }
                    else
                    {
                        nextRotation = Quaternion.RotateTowards(this.transform.rotation, newRotation, rotationSpeed * Time.fixedDeltaTime);
                        SetTransformRotation(nextRotation);
                    }#1#

                }
            }*/
        }

        public virtual void OnTileChanged(Vector3Int newTile, Vector3Int oldTile)
        {
            if (CanWalkOnWalls())
            {
                var newWorldPos = TilemapUtils.TileCenter(newTile, Gamesystem.Instance.StructuresTilemap);
                //var oldWorldPos = TilemapUtils.TileCenter(oldTile, Gamesystem.Instance.StructuresTilemap);
            
                // Connect two nodes
                var newNode = AstarPath.active.GetNearest(newWorldPos, NNConstraint.None).node;
                //var oldNode = AstarPath.active.GetNearest(oldWorldPos, NNConstraint.None).node;

                bool isOnStairs = newNode.Tag == PathfindingSettings.stairsLayer;
                bool isOnWalkableWall = newNode.Tag == PathfindingSettings.walkableWallLayer;
                //bool wasOnStairs = oldNode.Tag == PathfindingConstants.stairsLayer;
                //bool wasOnWalkableWall = oldNode.Tag == PathfindingConstants.walkableWallLayer;

                if (isOnStairs || isOnWalkableWall)
                {
                    structureStandingOn = TilemapUtils.GetStructureAtTile(Gamesystem.Instance.GridInformation, newTile);
                    ToggleColliderWithWalls(false);
                }
                else //if(!isOnStairs && !isOnWalkableWall)
                {
                    structureStandingOn = null;
                    ToggleColliderWithWalls(true);
                }
            }
            
            Gamesystem.Instance.TileNotifier.NotifyCharacterTileChange(oldTile, newTile, this);
        }

        private bool firstTilePositionSet = false;

        public override void Update()
        {
#if GAMA_DEBUG_STATE
            if (Constants.ShowDebugState)
            {
                debugText.Update(this.gameObject);
            }
#endif

            if (!isAlive)
            {
                return;
            }

            base.Update();

            if (Ai != null)
            {
                Ai.OnUpdate();
            }

            if (!(this is Trap))
            {
                var currentPositionInt = Gamesystem.Instance.StructuresTilemap.WorldToCell(GetPosition());

                if (positionInt != currentPositionInt)
                {
                    if (firstTilePositionSet)
                    {
                        OnTileChanged(currentPositionInt, positionInt);            
                    }
                    
                    positionInt = currentPositionInt;
                    firstTilePositionSet = true;
                }
            }

            combat.Update();

            if (seeker != null && (!forceThisPathUntilComplete || forceFindPathNow))
            {
                if ((currentPath == null && Time.time > findFirstPathAt) // no path following now
                    || (Time.time > nextPathSeekTime && (currentPath == null || currentPath.IsDone())) // its time to repath
                    || resetPath // we want to abort the path
                    || forceFindPathNow) // we force change path
                {
                    forceFindPathNow = false;

                    if (resetPath) // we want to reset the path
                    {
                        if (gamaPath != null)
                        {
                            gamaPath.SetPath(null);
                        }
                        currentPath = null;
                        resetPath = false;
                        wandering = false;
                        followingNoise = false;
                        moveTargetNode = null;
                        moveTargetPosition = null;
                        whenPathNotAccessible = null;
                        pathToFindType = MovementPathType.Unknown;
                        currentPathType = MovementPathType.Unknown;

                        PathUnclaim();
                    }
                    else if (pathToFind != null) // we have a new path to find
                    {
                        nextPathSeekTime = Time.time + Random.Range(minSeekPathPeriod, maxSeekPathPeriod);

                        currentPath = pathToFind();

                        if (gamaPath != null)
                        {
                            gamaPath.SetPath(currentPath);
                        }
                        pathToFind = null;
                        currentPathType = pathToFindType;
                        pathToFindType = MovementPathType.Unknown;
                    }
                }

                if (currentPath != null && Time.time > nextPathAccessibleCheck && moveTargetNode != null)
                {
                    nextPathAccessibleCheck = Time.time + pathAccessibleCheckInterval;

                    //Debug.DrawLine(GetPosition(), (Vector3)moveTargetNode.position, Color.cyan, .5f);

                    if (!Utils.PathExists(GetPosition(), moveTargetNode) || !Utils.CanStepOn((Vector3) moveTargetNode.position))
                    {
                        if (whenPathNotAccessible != null)
                        {
                            whenPathNotAccessible();
                        }

                        if (resetWhenPathNotAccessible)
                        {
                            SetMoveTarget(null);
                        }
                    }
                }
            }

            //TODO footsteps

            if (animator != null && !(this is Trap))
            {
                if (isCurrentlyMeleeAttacking)
                {
                    animator.SetSpeed(1f);
                }
                else
                {
                    if (HasMoveTarget())
                    {
                        if (gamaPath != null)
                        {
                            if (gamaPath.velocity.sqrMagnitude <= 0.01)
                            {
                                animator.SetFloat("MovementSpeed", 0);
                                animator.SetSpeed(0);

                                HandleFootesteps(false);
                            }
                            else
                            {
                                animator.SetFloat("MovementSpeed", GetMoveSpeed());
                                animator.SetSpeed(Mathf.Max(0.6f, gamaPath.velocity.magnitude));

                                HandleFootesteps(true);
                            }
                        }
                    }
                    else
                    {
                        animator.SetFloat("MovementSpeed", 0);
                        animator.SetSpeed(1);

                        HandleFootesteps(false);
                    }
                }
            }
        }

        private bool isPlayingFootsteps = false;
        private float nextStepTime = 0;
        private float stepTimeInterval = 0.4f;

        private const bool playFootsteps = true;

        private void PlayFootstep()
        {
            if (this is Player && playFootsteps)
            {
                var tilemap = Gamesystem.Instance.CustomFloorsTilemap;
                var tilePos = tilemap.WorldToCell(GetPosition());

                var structure = TilemapUtils.GetStructureAtTile(Gamesystem.Instance.GridInformation, tilePos);

                if (structure != null && structure.GetMaterial() == StructureMaterial.Mud)
                {
                    MasterAudio.PlaySound3DAtTransformAndForget(footstepsMud, this.transform);
                    return;
                }

                var customFloor = tilemap.GetTile(tilePos);

                if (customFloor == null)
                {
                    MasterAudio.PlaySound3DAtTransformAndForget(footstepsGrass, this.transform);
                }
                else
                {
                    if (customFloor == Gamesystem.References.woodenFloorTile)
                    {
                        MasterAudio.PlaySound3DAtTransformAndForget(footstepsGrass, this.transform);
                    }
                    else
                    {
                        MasterAudio.PlaySound3DAtTransformAndForget(footstepsStone, this.transform);
                    }
                }
            }
        }

        private void HandleFootesteps(bool isMoving)
        {
            if (isMoving)
            {
                isPlayingFootsteps = true;

                if (nextStepTime < Time.time)
                {
                    nextStepTime = Time.time + stepTimeInterval;
                    PlayFootstep();
                }
            }
            else if (isPlayingFootsteps)
            {
                isPlayingFootsteps = false;

                MasterAudio.FadeOutSoundGroupOfTransform(this.transform, footstepsStone, 0.25f);
            }
        }

        /// <summary>
        /// movement speed is multiplied by this value if entity is carrying any other entites (such as carrying wood or dead body).
        /// </summary>
        public virtual float GetCarryMovementBonus()
        {
            return 1f;
        }

        public Path GetCurrentPath()
        {
            return currentPath;
        }

        public MovementPathType GetCurrentPathType()
        {
            return currentPathType;
        }

        public PathInterpolator GetCurrentPathInterpolator()
        {
            return gamaPath.interpolator;
        }

        /// <summary>
        /// sets a specific Pathfinding path to this entity to follow it
        /// </summary>
        /// <param name="pathFunc">function that returns the path to be set</param>
        /// <param name="forceChangePathNow">force path change ASAP - usually in the next game frame</param>
        public void SetPath(Func<Path> pathFunc, bool forceChangePathNow=false, MovementPathType pathType=MovementPathType.Unknown, bool? forceThisPathUntilComplete=null)
        {
            pathToFind = pathFunc;
            pathToFindType = pathType;
            resetPath = pathFunc == null;
            forceFindPathNow = forceChangePathNow;

            if (forceThisPathUntilComplete.HasValue)
            {
                this.forceThisPathUntilComplete = forceThisPathUntilComplete.Value;
            }
        }

        /// <summary>
        /// sets a position for this entity to move to
        /// </summary>
        /// <param name="target">func that returns position to move to</param>
        /// <param name="forceChangePathNow">force path change ASAP - usually in the next game frame</param>
        /// <param name="pathStartTime">delay in seconds before setting this path</param>
        /// <param name="pathNotAccessibleAction">If (in the future) path is not possible, this Action will be called</param>
        /// <param name="resetWhenNotAccessible">If (in the future) path is not possible, it will reset move target and the entity will stop</param>
        /// <param name="onlyWhenPathPossible">Check immediatelly before assigning this move target if path is possible. If not, return false and do nothing.</param>
        /// <param name="forceThisPathUntilComplete">If true, no other path will be possible to set until entity moves to the target. It can be overriden only with 'forceChangePathNow' parameter</param>
        /// <param name="idleRotationTarget">Target to rotate towards immediatelly after path is completed</param>
        /// <returns>false if path could not be set, otherwise true</returns>
        public virtual bool SetMoveTarget(Func<Vector3> target, bool forceChangePathNow=false, float? pathStartTime=null, System.Action pathNotAccessibleAction=null, bool resetWhenNotAccessible=false, bool onlyWhenPathPossible=false, bool forceThisPathUntilComplete=false, Func<IdleRotationTarget> idleRotationTarget=null, MovementPathType pathType=MovementPathType.Unknown, bool updatePathSmoothing=false)
        {
            if (isRooted) return false;

            if (this is Zombie zombie)
            {
                if (zombie.isClimbingWall && !forceChangePathNow) return false; // TODO zlepsit
            }

            bool alreadyAtDestination = false;

            if (gamaPath != null)
            {
                if (target != null && Utils.Dist2(GetPosition(), target()) < gamaPath.endReachedDistance)
                {
                    alreadyAtDestination = true;
                }
            }

            if (target != null && !alreadyAtDestination)
            {
                if (onlyWhenPathPossible)
                {
                    var targetPos = target();
                    if (!Utils.PathExists(GetPosition(), targetPos) || !Utils.CanStepOn(targetPos))
                    {
                        return false;
                    }
                }

                if (idleRotationTarget != null)
                {
                    this.idleRotationTarget = idleRotationTarget();
                }
                else
                {
                    this.idleRotationTarget = null;
                }

                pathToFindType = pathType;
                pathToFind = () =>
                {
                    var targetPos = target();

                    if (targetPos == Vector3.zero)
                    {

                    }

                    if (canChangePathSmoothing && !updatePathSmoothing)
                    {
                        ResetPathSmoothing();
                    }
                    else if(canChangePathSmoothing)
                    {
                        var distance = Utils.Dist1(GetPosition(), targetPos);
                        if (Utils.IsPathClear(this, targetPos, distance))
                        {
                            SetPathSmoothingType(PathSmoothingType.Raycast);
                        }
                        else
                        {
                            SetPathSmoothingType(PathSmoothingType.Default);
                        }
                    }

                    var p = ABPath.Construct(GetPosition(), targetPos, null);

                    if (this is Zombie z && IsClaimingPath())
                    {
                        p.claimedObject = this.GetEntityId();
                        p.entityClass = (int) z.zombieClass;
                        p.traversalProvider = Gamesystem.Instance.ZombieTraversalProvider;
                    }
                    else
                    {
                        p.claimedObject = 0;
                        p.entityClass = -1;
                    }

                    if (this is Player)
                    {
                        p.traversalProvider = Gamesystem.Instance.playerTraversalProvider;
                    }

                    /*if (physicalSize > 1)
                    { // TODO nefunguje uplne dobre
                        p.traversalProvider = GridShapeTraversalProvider.SquareShape(3);
                    }*/

                    moveTargetPosition = targetPos;
                    moveTargetNode = AstarPath.active.GetNearest(targetPos).node;
                    resetWhenPathNotAccessible = resetWhenNotAccessible;

                    this.forceThisPathUntilComplete = forceThisPathUntilComplete;

                    /*if(this is Player && IsClaimingPath())
                    {
                        p.claimedObject = this.gameObject;
                        p.traversalProvider = Gamesystem.Instance.PlayerTraversalProvider;
                    }*/

                    return p;
                };

                whenPathNotAccessible = pathNotAccessibleAction;
                
                forceFindPathNow = forceChangePathNow;
                resetPath = false;

                if (pathStartTime.HasValue)
                {
                    findFirstPathAt = Time.time + pathStartTime.Value;
                }

                if (pathType == MovementPathType.PlayerOrder)
                {
                    OnPlayerMovementTargetChange();
                }
            }
            else
            {
                pathToFindType = pathType;
                pathToFind = null;
                resetPath = true;

                forceFindPathNow = forceChangePathNow;

                if (forceFindPathNow)
                {
                    this.forceThisPathUntilComplete = false;
                }

                if (idleRotationTarget != null)
                {
                    this.idleRotationTarget = idleRotationTarget();
                }
                else
                {
                    this.idleRotationTarget = null;
                }

                if (pathType == MovementPathType.PlayerOrder)
                {
                    OnPlayerMovementTargetChange();
                }
            }

            return true;
        }
        
        public delegate void PlayerMovementTargetChangeDelegate(Entity entity);
        public event PlayerMovementTargetChangeDelegate PlayerMoveTargetChange;

        public virtual void OnPlayerMovementTargetChange()
        {
            PlayerMoveTargetChange?.Invoke(this);
        }

        public override void OnKill(Entity target)
        {
            base.OnKill(target);

            if (Ai != null)
            {
                Ai.ResetAggression(target);
            }
        }

        public override void OnDie(Entity killer)
        {
            base.OnDie(killer);

            this.gameObject.layer = 20; // dead body layer

            foreach (Collider2D child in GetComponentsInChildren<Collider2D>())
            {
                if (child.gameObject.layer != Utils.COLLIDER_WITH_WALLS_LAYER)
                {
                    // set layer of all child objects w colliders so these dont block over walls and other stuff
                    child.gameObject.layer = 20;
                    //child.isTrigger = true;
                }
            }

            Ai?.OnDie(killer);

            if (attackersCount > 0)
            {
                foreach (Entity attacker in attackers.ToArray())
                {
                    if (attacker is Character character)
                    {
                        character.OnAttackTargetDied(this);
                    }
                }
            }

            if (onDieEffect != null)
            {
                onDieEffect.Play(true);
            }

            PlaySound(onDieSound);

            if (renderer != null)
            {
                renderer.material = Gamesystem.References.deadMaterial;
                defaultMaterial = renderer.material;
                renderer.sortingOrder = -renderer.sortingOrder;
            }

            if (hasRvoController)
            {
                rvoController.enabled = false;
                hasRvoController = false;
                Destroy(rvoController);
            }

            //triggerCollider.isTrigger = true;
            //physicsCollider.isTrigger = true;

            SetAttackTarget(null);

            SetMoveTarget(null);

            if (animator != null)
            {
                animator.Destroy();
            }

            PathUnclaim();

            if (gamaPath != null)
            {
                gamaPath.canMove = false;
                gamaPath.ClearPath();
                Destroy(gamaPath);
            }

            if (seeker != null)
            {
                GetComponents<MonoModifier>().ForEach(m => Destroy(m));
                Destroy(seeker);
            }

            if (statusbar != null)
            {
                GameobjectHolder.Instance.RemoveStatusBar(statusbar);

                statusbar.DeleteMe();
                Destroy(statusbar);
            }

            RegisterDeadBodyForBlockedPath();

            StartCoroutine(DeadBodyDisappearCoroutine());
        }

        public virtual void OnAttackTargetDied(Entity attackTarget)
        {
            Ai?.OnAttackTargetDied(attackTarget);
        }

        private IEnumerator DeadBodyDisappearCoroutine()
        {
            while (true)
            {
                yield return new WaitForSeconds(5f);

                if (isAlive) break;

                if (carriedBy != null || (drawnById.HasValue && drawnById.Value > 0))
                {
                    // reset
                    deadBodyNotPickedUpTime = 0;
                }
                else
                {
                    deadBodyNotPickedUpTime += 5f;
                }

                if (deadBodyNotPickedUpTime >= onDieIntervalTillDisappears)
                {
                    OnDeadBodyDisappear();
                    DeleteMe();
                    break;
                }
            }
        }

        public virtual void OnDeadBodyDisappear()
        {

        }

        public override ReceiveDamageResult ReceiveDamage(int damage, Entity dealer, bool isCritical, Vector3 damageLocation, AttackType attackType)
        {
            if (attackType == AttackType.Heat && acumulatedHeatDamageMul > 1)
            {
                var mul = 1 + (acumulatedHeatDamage / (float) maxHp * (acumulatedHeatDamageMul - 1));
                damage = (int)(damage * mul);
            }
            
            var result = base.ReceiveDamage(damage, dealer, isCritical, damageLocation, attackType);

            if (!isAlive)
            {
                CreateDamageEffects(GetPosition(), dealer?.GetPosition(), damageLocation, isCritical);

                DisableMovement();
            }
            else
            {
                nextRegenerateHp = Time.time + regenerateHpDelaySinceReceivingDamage;
                
                if (meleeReflectDamageMul > 0 && dealer != null && dealer.isAlive && attackType.IsMeleeAttackType())
                {
                    var dmgToReflect = (int) (damage * meleeReflectDamageMul);

                    Utils.CalculateFinalDamage(ref dmgToReflect, false, attackType, dealer, this);

                    // reflect some of the damage
                    dealer.ReceiveDamage(dmgToReflect, this, false, dealer.GetPosition(), attackType);
                }

                CreateDamageEffects(GetPosition(), dealer?.GetPosition(), damageLocation, isCritical);

                if (renderer != null)
                {
                    StartCoroutine(EffectUtils.Flicker(renderer, renderer.material.color, Color.red, 0.04f, 0.1f));
                }

                if (dealer != null)
                {
                    if (Ai != null)
                    {
                        if (dealer.GetRepresentingEntity().CanGenerateAggressionInOthers())
                        {
                            Ai.AddAggression(dealer.GetRepresentingEntity(), damage, damage);
                        }
                    }
                }
                
                if (attackType == AttackType.Heat)
                {
                    acumulatedHeatDamage += damage;
                }
            }

            return result;
        }
        
        [NonSerialized] protected int acumulatedHeatDamage = 0;

        public virtual bool HasAnyAggressionPoints()
        {
            return AggressionPoints.Any();
        }

        public bool IsStunned()
        {
            return isStunned;
        }

        /// <summary>
        /// spawns blood or blood effects around the entity
        /// </summary>
        /// <param name="position">where to spawn it</param>
        public virtual void CreateDamageEffects(Vector3 position, Vector3? dealerPosition, Vector3 hitLocation, bool isCritical)
        {
            //Debug.DrawLine(hitLocation, hitLocation + new Vector3(0, 3, 0), Color.yellow, 2f);

            if (receiveDamageEffect != null)
            {
                if (dealerPosition.HasValue)
                {
                    Quaternion newRotation = Quaternion.LookRotation(Utils.GetDirectionVector(dealerPosition.Value, position), Vector3.forward);
                    newRotation.x = 0;
                    newRotation.y = 0;

                    if (isCritical)
                    {
                        receiveCriticalDamageEffect.transform.localRotation = newRotation;
                        receiveCriticalDamageEffect.transform.position= hitLocation;
                    }
                    else
                    {
                        receiveDamageEffect.transform.localRotation = newRotation;
                        receiveDamageEffect.transform.position = hitLocation;
                    }
                }

                if (isCritical)
                {
                    receiveCriticalDamageEffect.Play(true);
                }
                else
                {
                    receiveDamageEffect.Play(true);
                }
            }

            if (bloodPrefabs == null || bloodPrefabs.Length == 0) return;

            var bloodPrefab = bloodPrefabs[Random.Range(0, bloodPrefabs.Length - 1)];

            var blood = PoolManager.Pools[Pools.Effects].Spawn(bloodPrefab, position, Quaternion.Euler(0, 0, Random.Range(0, 359)));

            PoolManager.Pools[Pools.Effects].Despawn(blood.transform, Random.Range(30f, 60f));
        }

        public virtual bool CanBeginMeleeAttack(GameObject target)
        {
            if (IsCastingSkill()) return false;
            
            return combat.CanBeginMeleeAttack(target);
        }

        /// <summary>
        /// begins physical melee attack (starts animation, etc)
        /// </summary>
        /// <param name="target">target to attack</param>
        public virtual void BeginMeleeAttack(GameObject target)
        {
            if (!isCurrentlyMeleeAttacking)
            {
                //Debug.Log("begin melee attack at " + Time.time);
                combat.BeginMeleeAttack(target);

                if (combat.HasMeleeAttackAnimation())
                {
                    animator?.SetTrigger("MeleeAttack");
                }

                if (!combat.CombatHandlesMeleeAttackState())
                {
                    SetIsCurrentlyMeleeAttacking();
                    Invoke("ResetMeleeAttack", meleeAttackDuration * meleeAttackSpeedMul);
                }

                if (meleeAttackSchedulesEnd)
                {
                    Invoke("MeleeAttackHit", meleeAttackHitDuration);
                }
            }
        }

        public void MeleeAttackHit()
        {
            combat.MeleeAttackAnimationHit();
        }

        public void SetIsCurrentlyMeleeAttacking()
        {
            isCurrentlyMeleeAttacking = true;
        }

        public void ResetMeleeAttack()
        {
            if (combat.HasMeleeAttackAnimation())
            {
                if (animator != null)
                {
                    animator.ResetTrigger("MeleeAttack");
                }
            }

            isCurrentlyMeleeAttacking = false;

            nextMeleeAttackTime = Time.time + (meleeAttackReuse);
        }

        public void StopMovement()
        {
            SetMoveTarget(null, true);

            RefreshRotationToAttackTarget();
        }
        
        public bool CanRegenerateHp()
        {
            return nextRegenerateHp < Time.time;
        }

        public virtual bool CanRegenerateAtCurrentPosition()
        {
            return true;
        }
        
        public virtual void OnSetCombat(CharacterCombat characterCombat, string combatName)
        {
        }

        public virtual void SetVisuals(string name)
        {
            currentVisualsName = name;
            
            var settings = Gamesystem.Instance.visualSettings.prefabVisualSettings[this.prefabId];

            var sprite = settings.visuals[name];
            
            this.spriteRenderer.sprite = sprite;
        }

        public virtual void ResetVisuals()
        {
            //nothing, has to be set manually here
        }
        
        public virtual void RegenerateHp()
        {
            if (hp < maxHp)
            {
                if (acumulatedHeatDamage > 0)
                {
                    acumulatedHeatDamage -= regenerateHpAmount;
                    if (acumulatedHeatDamage < 0) acumulatedHeatDamage = 0;
                }
                
                hp += regenerateHpAmount;
                if (hp > maxHp)
                {
                    hp = maxHp;
                }

                UpdateHealthBar();
            }
        }

        protected virtual void RefreshRotationToAttackTarget()
        {
            
        }

        /// <summary>
        /// called when melee attack ANIMATION hit target (melee attack doesn't have to finished by now, its just the weapon hit the target)
        /// </summary>
        public virtual void MeleeAttackAnimationHit()
        {
            // handled by custom class
            combat.MeleeAttackAnimationHit();
        }

        /// <summary>
        /// called when this entity attacks another entity
        /// </summary>
        /// <param name="target">entity attacked</param>
        /// <param name="damage">damage that was dealt</param>
        public virtual void OnAttack(Entity target, int damage)
        {
            if (Ai != null)
            {
                this.Ai.OnAttack(target, damage);
            }
        }

        /// <summary>
        /// sets movement speed of this entity
        /// </summary>
        public void SetSpeed(float maxSpeed)
        {
            if (maxSpeed < 0) maxSpeed = 0;
            
            if (gamaPath != null)
            {
                gamaPath.maxSpeed = maxSpeed;
            }

            stepTimeInterval = 0.4f * maxSpeed;
        }

        public override void SetVisualScale(float scale)
        {
            this.transform.localScale = new Vector3(scale, scale, 1);
        }

        public override void SetVisible(bool b)
        {
            renderer.enabled = b;
            if (animator != null)
            {
                animator.SetVisible(b);
            }
        }

        /// <summary>
        /// make entity not able to attack at all
        /// </summary>
        public void DisableAttacking()
        {
            attackingDisabled = true;
        }

        /// <summary>
        /// make entity able to attack
        /// </summary>
        public void EnableAttacking()
        {
            attackingDisabled = false;
        }

        /// <summary>
        /// make entity not able to move at all using the movement script
        /// doesn't mean if cannot be pushed or carried around
        /// </summary>
        public void DisableMovement()
        {
            if (gamaPath != null)
            {
                gamaPath.maxSpeed = 0;
                gamaPath.canMove = false;
            }
        }

        /// <summary>
        /// enables movement script movement
        /// </summary>
        public void EnableMovement()
        {
            if (gamaPath != null)
            {
                gamaPath.maxSpeed = moveSpeed;
                gamaPath.canMove = true;
            }
        }

        public float GetMoveSpeed()
        {
            if (gamaPath != null)
            {
                return gamaPath.maxSpeed;
            }

            return 0f;
        }

        /// <summary>
        /// called when a pathfinding path was finished calculating
        /// </summary>
        public virtual void PathFindFinishedCallback(Path p)
        {
            PathUnclaim();
            
            //Message("" + p.GetTotalCost(), 5f);
            
            PathClaim(p);
        }

        public override void ApplyCollisionDamage(Entity collidedWith, float collisionVelocity, Collision2D collision)
        {
            base.ApplyCollisionDamage(collidedWith, collisionVelocity, collision);

            if (collisionVelocity > 2)
            {
                if (nextCollisionDamageTime < Time.time || !collidedWith.CollisionDamageHasReuse())
                {
                    var damage = collidedWith.GetCollisionDamage(this, collisionVelocity);
                    if (damage <= 0)
                    {
                        return;
                    }
                    
                    nextCollisionDamageTime = Time.time + collisionDamageInterval;

                    var angle = Utils.GetCollisionAngle(collision);

                    Utils.CalculateFinalDamage(ref damage, false, AttackType.PhysicalForce, this, collidedWith);

                    Debug.Log("collision damage " + damage + ", angle " + angle);

                    if (damage > 0 && Math.Abs(angle) > 95)
                    {
                        var hitPoint = collision.GetContact(0).point;

                        ReceiveDamage(damage, collidedWith, false, hitPoint, AttackType.PhysicalForce);

                        PlaySound(collidedWith.GetVelocityDamageSound() ?? onVelocityDamageSound);
                    }
                }

                Debug.Log("velocity collision " + collisionVelocity);
            }

        }

        public override void OnCollisionEnter2D(Collision2D collision)
        {
            base.OnCollisionEnter2D(collision);

            var collidedWith = collision.collider.gameObject.GetEntity();

            if (collidedWith == null && collision.collider.gameObject.transform.parent != null)
            {
                collidedWith = collision.collider.gameObject.transform.parent.gameObject.GetEntity();
            }

            if (collidedWith is Structure)
            {
                var velocity = collision.relativeVelocity.magnitude;

                ApplyCollisionDamage(collidedWith, velocity, collision);
            }
            else
            {
                //if (pushedByTrapTime + 1.5f > Time.time)
                {
                    var collisionBehaviour = collision.collider.gameObject.GetComponent<CollisionBehaviour>();

                    if (collisionBehaviour != null && collisionBehaviour.GetParent() != null)
                    {
                        var velocity = collision.relativeVelocity.magnitude;

                        Debug.Log($"Collision Enter: with: " + collision.gameObject.name + ", RELATIVE VEL: " + velocity + ", RB: " + collision.rigidbody?.velocity.magnitude + " (" + collision.rigidbody?.gameObject.name + "), Other RB: " + collision.otherRigidbody?.velocity.magnitude + "(" + collision.otherRigidbody?.gameObject.name + ")");
                        ApplyCollisionDamage(collisionBehaviour.GetParent(), velocity, collision);
                    }
                }
            }
        }

        public override void OnCollisionExit2D(Collision2D collision)
        {
            base.OnCollisionExit2D(collision);
        }

        public override void OnCollisionStay2D(Collision2D collision)
        {
            base.OnCollisionStay2D(collision);
        }

        public override void OnTriggerStay2D(Collider2D collision)
        {
            base.OnTriggerStay2D(collision);
        }

        public override void OnTriggerEnter2D(Collider2D collider)
        {
            base.OnTriggerEnter2D(collider);
        }

        public override void OnTriggerExit2D(Collider2D collision)
        {
            base.OnTriggerExit2D(collision);
        }

        public override void OnNotifiedCollisionEnter2D(NotifyParentAboutCollisions collision, Collision2D collision2D)
        {
            combat.OnNotifiedCollisionEnter2D(collision, collision2D);
        }

        public override void OnNotifiedCollisionExit2D(NotifyParentAboutCollisions collision, Collision2D collision2D)
        {
            combat.OnNotifiedCollisionExit2D(collision, collision2D);
        }

        public override void OnNotifiedCollisionStay2D(NotifyParentAboutCollisions collision, Collision2D collision2D)
        {
            combat.OnNotifiedCollisionStay2D(collision, collision2D);
        }

        public override void OnNotifiedTriggerStay2D(NotifyParentAboutCollisions notifyParentAboutCollisions, Collider2D collision)
        {
            combat.OnNotifiedTriggerStay2D(notifyParentAboutCollisions, collision);
        }

        public override void OnNotifiedTriggerExit2D(NotifyParentAboutCollisions notifyParentAboutCollisions, Collider2D collision)
        {
            combat.OnNotifiedTriggerExit2D(notifyParentAboutCollisions, collision);
        }

        public override void OnNotifiedTriggerEnter2D(NotifyParentAboutCollisions notifyParentAboutCollisions, Collider2D collision)
        {
            combat.OnNotifiedTriggerEnter2D(notifyParentAboutCollisions, collision);
        }

        /// <summary>
        /// recalculates movement speed by applying multiple modifiers to slow down, speed up, etc
        /// </summary>
        public virtual void RecalculateMovementSpeed()
        {
            SetSpeed((moveSpeed * (currentMovementSpeedMultiplier + currentMovementSpeedAdd) * GetCarryMovementBonus() * GetHappinessMovementMul() * GetStunMovementMul() * GetEffectsMovementMul()) + GetEffectsMovementAdd());
        }

        public virtual float GetHappinessMovementMul()
        {
            return 1f;
        }

        public virtual float GetStunMovementMul()
        {
            if (isStunned)
            {
                return 0.25f;
            }

            return 1f;
        }

        public virtual float GetEffectsMovementMul()
        {
            return moveSpeedEffectsMul;
        }

        public virtual float GetEffectsMovementAdd()
        {
            return moveSpeedEffectsAdd;
        }

        public enum AnimationEvents
        {
            AttackHit = 1,
            AttackFinished = 2,
            Shoot = 3
        }

        public int GetMeleeDamage()
        {
            return (int)(meleeDamage * meleeDamageMul) + Random.Range(-meleeDamageRandomAdd, meleeDamageRandomAdd);
        }

        /// <summary>
        /// callback from Unity Animation for when a specific animation event occurs
        /// </summary>
        public override void OnAnimationEvent(int eventId)
        {
            switch (eventId)
            {
                case (int) AnimationEvents.AttackHit:
                    MeleeAttackAnimationHit();
                    break;
                case (int) AnimationEvents.Shoot:
                    combat.OnAnimationEvent((AnimationEvents) eventId);
                    break;
                case (int) AnimationEvents.AttackFinished:

                    if (!combat.CombatHandlesMeleeAttackState())
                    {
                        ResetMeleeAttack();
                    }

                    animator.ResetTrigger("MeleeAttack");
                    break;
            }
        }

        public Vector3? GetRotationTarget()
        {
            if (!stopAutoRotation)
            {
                if (rotationTarget != null && !isRooted &&
                    CanRotateToRotationTarget())
                {
                    return rotationTarget.Value;
                }
                else if (idleRotationTarget != null &&
                         idleRotationTarget.Value.target != null && currentPath == null &&
                         !isRooted)
                {
                    return idleRotationTarget.Value.target.Value;
                }
            }

            return null;
        }

        /// <summary>
        /// returns true if this entity has a move target to move to
        /// </summary>
        public bool HasMoveTarget()
        {
            if (isRooted) return false;
            return pathToFind != null || currentPath != null;
        }

        public bool HasPathOfType(MovementPathType pathType)
        {
            return pathToFindType == pathType || currentPathType == pathType;
        }

        /// <summary>
        /// set main attack target of this entity. Entity will attempt to attack it if possible.
        /// </summary>
        public virtual void SetAttackTarget(Entity target, bool force=false)
        {
            if (!CanChangeAttackTarget() && !force)
            {
                return;
            }

            target = target?.GetAttackThisEntity();

            if (target != null)
            {
                this.attackTargetDistance = Utils.Dist1(target.GetBoundsPosition(GetPosition()), GetPosition());

                if (wandering)
                {
                    SetWandering(false);
                }
            }

            if (target == this.attackTarget)
            {
                return;
            };

            if (this.attackTarget != null)
            {
                this.attackTarget.attackers.Remove(this);
                this.attackTarget.attackersCount = this.attackTarget.attackers.Count;
            }

            this.attackTarget = target;

            if (target != null)
            {
                this.attackTargetDistance = Utils.Dist1(target.GetBoundsPosition(GetPosition()), GetPosition());
            }

            if (this.attackTarget != null)
            {
                this.attackTarget.attackers.Add(this);
                this.attackTarget.attackersCount = this.attackTarget.attackers.Count;
            }
        }
        
        /// <summary>
        /// called when this entity reaches desired movement target or simply completes a Pathfinding path
        /// </summary>
        public virtual void OnTargetReached()
        {
            if (Ai != null)
            {
                Ai.OnDestinationReached();
            }

            forceThisPathUntilComplete = false;
            currentPath = null;
            currentPathType = MovementPathType.Unknown;

            if (this is Player player)
            {
                player.UpdateOrderVisualization();
            }
            //TODO reset other parameters? like MoveTarget
        }

        /// <summary>
        /// if true, entity will rotate in the direction where its moving.
        /// Used for sprints - its weird to sprint rotated backwards.
        /// </summary>
        public void SetMovementAutorotation(bool value)
        {
            if (gamaPath != null)
            {
                this.gamaPath.enableRotation = value;
            }
        }

        public override IEnumerable<ContextAction> GetContextMenuActions()
        {
            return base.GetContextMenuActions().Union(
                new List<ContextAction>()
                {
                    new ContextAction
                    {
                        Label = "Kill",
                        Action = (e) =>
                        {
                            this.ReceiveDamage((this.hp + this.armor) * 100, null, true, GetPosition(), AttackType.Magic);
                        },
                        Icon = Gamesystem.References.killIcon,
                        closeInfoWindowAfterClick = true,
                    },
                    new ContextAction
                    {
                        Label = "Delete",
                        Action = (e) =>
                        {
                            DeleteMe();
                        },
                        Icon = Gamesystem.References.deleteIcon,
                        closeInfoWindowAfterClick = true,
                    },
                });
        }

        public override IEnumerable<string> GetAdminInfoPanel()
        {
            return base.GetAdminInfoPanel().Union(AggressionPoints.Select(ap => $"{ap.Key.name}: {ap.Value}").ToList());
        }

        /// <summary>
        /// add aggression points towards a 'target' entity
        /// </summary>
        /// <param name="target">towards who to add aggression</param>
        /// <param name="points">aggression points to add</param>
        /// <param name="firstAddPoints">if this AI doesnt have 'target' yet, this is the ammount of aggression that will be added</param>
        /// <param name="maxAggro">max number of aggression that can exist towards 'target'</param>
        /// <returns>0 = not added, 1 = added first aggro, 2 = added more aggro</returns>
        public virtual int AddAggression(Entity target, int points, int firstAddPoints, int? maxAggro=null)
        {
            if (this.Ai != null)
            {
                return this.Ai.AddAggression(target, points, firstAddPoints, maxAggro);
            }

            return 0;
        }

        public override int GetProjectileCollideWithDeadAndCancelBodyChance()
        {
            if (linkedPathBlockId > 0)
            {
                var pathBlock = Gamesystem.Instance.GetEntityById(linkedPathBlockId) as BlockedPath;
                if (pathBlock != null)
                {
                    return pathBlock.GetBlockProjectileChance();
                }
            }
            return projectileCollideWithDeadBodyAndStopChance;
        }

        public override int GetProjectileColliderWithDeadBodyAndAlterDamageChance()
        {
            return projectileColliderWithDeadBodyAndAlterDamageChance;
        }

        public override float GetProjectileCollideWithDeadBodyAlterMul()
        {
            return projectileCollideWithDeadBodyAlterMul;
        }

        /// <summary>
        /// sets this entity is randomly wandering the map
        /// </summary>
        public virtual void SetWandering(bool val)
        {
            wandering = val;
        }

        /// <summary>
        /// set this entity is following a noise it heard
        /// </summary>
        public virtual void SetFollowingNoise(bool val)
        {
            followingNoise = val;
        }

        /// <summary>
        /// 'claim' path.
        /// Used for example to calculate movement of horde of zombies - the more zombies claimed a certain path, the less likely are other zombies to claim the same path. Results in more natural movement.
        /// </summary>
        public void PathClaim(Path p)
        {
            var position = GetPosition();

            // first is the furthest - need to reverse the for loop

            for (var index = p.path.Count - 1; index >= 0; index--)
            {
                var node = p.path[index];

                if (Utils.Dist2(position, (Vector3) node.position) > PathfindingSettings.maxDistanceToClaimNodeStatic)
                {
                    // other nodes are too far to be claimed
                    break;
                }

                ((GridNode) node).AddClaimed(this.GetEntityId(), PathfindingSettings.penaltyPerClaimedNodeStatic);
                claimedPathfindingNodes.Add(node);
            }

            for (var index = 0; index < p.path.Count; index++)
            {
                var node = p.path[index];

                if (Utils.Dist2(position, (Vector3) node.position) > PathfindingSettings.maxDistanceToClaimNodeStatic)
                {
                    // other nodes are too far to be claimed
                    break;
                }

                ((GridNode) node).AddClaimed(this.GetEntityId(), PathfindingSettings.penaltyPerClaimedNodeStatic);
                claimedPathfindingNodes.Add(node);
            }

            if(this is ZombieBait) Debug.Log("=====");
        }

        public void PathUnclaim()
        {
            if (this is ZombieBait zb)
            {

            }

            for (var index = 0; index < claimedPathfindingNodes.Count; index++)
            {
                var node = claimedPathfindingNodes[index];
                ((GridNode) node).RemoveClaimed(this.GetEntityId(), PathfindingSettings.penaltyPerClaimedNodeStatic);
            }

            claimedPathfindingNodes.Clear();
        }

        /// <summary>
        /// returns true if this entity can 'claim' a path (call <see cref="PathClaim"/>)
        /// </summary>
        public virtual bool IsClaimingPath()
        {
            return false;
        }

        /// <summary>
        /// purchases and applies a single Upgrade to this entity - its bonuses.
        /// Upgrades are applied by cloning their 'template' instances and calling their Apply method.
        /// Returns false if player has not enought resources to purchase the upgrade.
        /// </summary>
        public override bool BuyAndApplyUpgrade(PurchasableWrapper upgrade, bool payCost=true)
        {
            if (base.BuyAndApplyUpgrade(upgrade, payCost))
            {
                if (upgrade.purchasable is ScriptableUpgrade scriptableUpgrade)
                {
                    if (!scriptableUpgrade.canBuyOnlyOneGlobally)
                    {
                        upgrades.Add(upgrade.purchasable);
                    }
                }
                else if (upgrade.purchasable is ScriptableEntityUpgrade scriptableEntityUpgrade)
                { 
                    upgrades.Add(upgrade.purchasable);
                }
                
                return true;
            }

            return false;
        }

        /// <summary>
        /// calculates is this attack was critical and modifies its damage
        /// </summary>
        /// <param name="projectile">projectile if attack was ranged, or null</param>
        /// <param name="damage">damage done</param>
        /// <param name="type">type of attack (melee or ranged)</param>
        /// <param name="hitEntity">entity attacked in this attack</param>
        /// <returns>true if attack was critical</returns>
        public virtual bool CalculateCritical(Projectile projectile, ref int damage, AttackType type, Entity hitEntity)
        {
            if (this is Worker worker && worker.harvestTarget == hitEntity)
            {
                return false;
            }

            var crit = CharUtils.CalculateIsCriticalAttack(this, type);
            if (crit)
            {
                damage = (int) Math.Round(damage * GetCriticalDamageMultiplier(type));
            }

            return crit;
        }

        public override void OnCarried()
        {
            base.OnCarried();

            UnregisterDeadBodyForBlockedPath();
        }

        public override void OnDropped()
        {
            base.OnDropped();

            RegisterDeadBodyForBlockedPath();
        }
        
        public override float GetAttackAccuracy()
        {
            return (attackAccuracy * attackAccuracyMul) + attackAccuracyAdd;
        }

        public virtual float GetRandomWanderDistanceDecreasePerSecond()
        {
            return 0;
        }

        public virtual void SetRandomWanderDistanceDecreasePerSecond(float f)
        {

        }

        /// <summary>
        /// returns true if dead body of this instance can be registered using <see cref="RegisterDeadBodyForBlockedPath"/> method
        /// </summary>
        public virtual bool CanRegisterDeadBodyForBlockedPath()
        {
            return false;
        }

        /// <summary>
        /// registers dead body. If many dead bodies are near in one position, it will spawn a special PathBlock object to restrict movement at that position.
        /// </summary>
        public virtual void RegisterDeadBodyForBlockedPath()
        {
            if (!CanRegisterDeadBodyForBlockedPath()) return;

            /*var node = AstarPath.active.GetNearest(GetPosition());
            var gridNode = (GridNode) node.node;

            int prevCount = gridNode.deadBodyCount;

            gridNode.AddDeadBody(GetSavedEntityId());*/

            //Gamesystem.Instance.RegisterDeadBody(gridNode, node.position, prevCount, gridNode.deadBodyCount, true);
            Gamesystem.Instance.RecalculateBlockedPathAtPosition(GetPosition(), this, true);

            StartCoroutine(RecalculatePathBlock());
        }

        private Vector3Int? previousTilePosition;

        private IEnumerator RecalculatePathBlock()
        {
            var waiter = new WaitForSeconds(1f);
            while (!isAlive && linkedPathBlockId > 0)
            {
                if (!previousTilePosition.HasValue)
                {
                    previousTilePosition = Gamesystem.Instance.StructuresTilemap.WorldToCell(GetPosition());
                    yield return waiter;
                }

                var cellPosition = Gamesystem.Instance.StructuresTilemap.WorldToCell(GetPosition());

                if (cellPosition != previousTilePosition.Value && linkedPathBlockId > 0)
                {
                    previousTilePosition = cellPosition;
                    Gamesystem.Instance.RecalculateBlockedPathAtPosition(GetPosition(), this, false);
                    Gamesystem.Instance.RecalculateBlockedPathAtPosition(GetPosition(), this, true);
                }

                yield return waiter;
            }
        }

        /// <summary>
        /// revert effect of 'RegisterDeadBody', for example when the dead body is carried by worker or deleted
        /// </summary>
        public virtual void UnregisterDeadBodyForBlockedPath()
        {
            if (!CanRegisterDeadBodyForBlockedPath()) return;

            /*var node = AstarPath.active.GetNearest(GetPosition());
            var gridNode = (GridNode) node.node;

            int prevCount = gridNode.deadBodyCount;

            gridNode.RemoveDeadBody(GetSavedEntityId());*/

            //Gamesystem.Instance.RegisterDeadBody(gridNode, node.position, prevCount, gridNode.deadBodyCount, false);
            Gamesystem.Instance.RecalculateBlockedPathAtPosition(GetPosition(), this, false);
        }

        public override Seeker GetSeeker()
        {
            return this.seeker;
        }

        public override void OnFogOfWarEnter()
        {
            base.OnFogOfWarEnter();

            //TODO vola se vzdy kdyz vstoupi dovnitr

            renderer.enabled = true;
            if (shadowRenderer != null)
            {
                shadowRenderer.enabled = true;
            }

            if (statusbar != null)
            {
                foreach (var kp in statusbar.statusBars)
                {
                    kp.Value.mainSr.enabled = true;
                    kp.Value.progressSr.enabled = true;
                }
            }
        }

        public override void OnFogOfWarExit()
        {
            base.OnFogOfWarExit();

            renderer.enabled = false;
            if (shadowRenderer != null)
            {
                shadowRenderer.enabled = false;
            }

            if (statusbar != null)
            {
                foreach (var kp in statusbar.statusBars)
                {
                    kp.Value.mainSr.enabled = false;
                    kp.Value.progressSr.enabled = false;
                }
            }
        }

        //TODO not used, use it?
        public virtual bool ShowInfoOnMouseHover()
        {
            return false;
        }

        /// <summary>
        /// chance that an attack is a critical attack. 
        /// </summary>
        public virtual int GetCriticalHitChance(AttackType type)
        {
            return 0;
        }

        /// <summary>
        /// damage is multiplied by this number if critical attack happens
        /// </summary>
        public virtual float GetCriticalDamageMultiplier(AttackType type)
        {
            return 1;
        }

        /// <summary>
        /// if true, this entity can hear sounds.
        /// </summary>
        public virtual bool CanHearSound()
        {
            //return Time.time > nextAcceptHearSoundTime; // might be buggy (eg first low sound then a big one)
            return true;
        }

        public virtual void StopTorque()
        {
            if (hasRb)
            {
                rb.angularVelocity = 0;
            }
        }

        public virtual void ApplyTorque(float torque)
        {
            if (hasRb)
            {
                rb.AddTorque(torque);
            }
        }

        public override void ApplyForce(Vector3 velocity)
        {
            if (hasRb)
            {
                rb.AddForce(velocity);
            }
        }

        public virtual Vector3 Velocity()
        {
            return gamaPath?.velocity ?? Vector3.zero;
        }

        public virtual Vector3 PathTarget()
        {
            return moveTargetPosition ?? Vector3.zero;
        }

        /// <summary>
        /// called when this entity hears a sound
        /// </summary>
        /// <param name="source">who created the sound</param>
        /// <param name="intensity">intensity of the sound in Db</param>
        public virtual void OnHearSound(Entity source, int intensity)
        {
            if (intensity <= hearSoundMinIntensity) return; // sound is too low for this zombie to perceive

            if (!lastHeardSound.HasValue // no previous sound heard
                || lastHeardSoundIntensity < intensity) // new sound is more intense than previous
            {
                int hearChance = (int) (minHearSoundChance + Math.Round((intensity - hearSoundMinIntensity) * hearSoundChanceIncreasePerIntensityPoint));

                if (Utils.ChanceCheck(hearChance))
                {
                    lastHeardSound = source.GetPosition(); // save source of sound position 
                    lastHeardSoundIntensity = intensity;
                }
            }
        }

        /// <summary>
        /// If rooted, this entity is rooted and cannot move or rotate
        /// </summary>
        /// <param name="rooted">rooted or not rooted</param>
        /// <param name="affector">who rooted this entity</param>
        public override void SetRooted(bool rooted, Entity affector, float until)
        {
            isRooted = rooted;

            if (rooted)
            {
                isRootedUntil = until;

                if (hasRb)
                {
                    this.rb.velocity = Vector2.zero;
                }
                
                DisableMovement();
                rootedBy = affector;
            }
            else
            {
                EnableMovement();
            }
        }

        public override void ToggleColliderWithWalls(bool enable)
        {
            if (enable == hasColliderWithWallsDisabled && colliderWithWalls != null)
            {
                colliderWithWalls.enabled = enable;
                hasColliderWithWallsDisabled = !enable;

                if (fowUnit != null)
                {
                    if (enable)
                    {
                        fowUnit.lineOfSightMask |= (1 << Utils.UNWALKABLE_LAYER);
                    }
                    else
                    {
                        fowUnit.lineOfSightMask &= ~(1 << Utils.UNWALKABLE_LAYER);
                    }
                }
            }
        }

        public virtual bool CanWalkOnWalls()
        {
            return false;
        }

        /// <summary>
        /// set AI movement is blocked until some time. Entity cannot move by itself until Time.time > this value
        /// </summary>
        public virtual void SetMovementBlockedUntil(float time)
        {
            aiMovementBlockedUntil = time;
        }

        public void SetBleeding(bool bleeding, float until, int bleedDamage, float bleedInterval)
        {
            if (!isAlive) return;

            if(bleeding != isBleeding)
            {
                this.isBleeding = bleeding;
                this.bleedUntil = until;
                this.bleedDamage = bleedDamage;
                this.bleedInterval = bleedInterval;
                if (bleeding) StartCoroutine(BleedCoroutine());
            }
        }

        public virtual string GetMeleeHitEntitySound(Entity e, bool isCritical)
        {
            if (e is Soldier soldier)
            {
                if (soldier.soldierType == SoldierType.Knight)
                {
                    return meleeHitArmorSoundEffect;
                }
                else
                {
                    return meleeHitFleshSoundEffect;
                }
            }
            else if (e is Structure || e is Trap || e is ZombieBait)
            {
                //TODO include Stone too
                return meleeHitWoodSoundEffect;
            }
            else if (e is Character)
            {
                return meleeHitFleshSoundEffect;
            }

            return meleeHitFleshSoundEffect;
        }

        private IEnumerator BleedCoroutine()
        {
            while(isAlive && isBleeding && Time.time < bleedUntil)
            {
                var finalDamage = bleedDamage;
                
                Utils.CalculateFinalDamage(ref finalDamage, false, AttackType.Bleed, this, null);

                if (finalDamage > 0)
                {
                    ReceiveDamage(finalDamage, null, false, GetPosition(), AttackType.Bleed);
                    Message("Bleeding!");    
                }
                
                yield return new WaitForSeconds(bleedInterval);
            }
        }

        public override bool PlayAdditionalEffectWhenThisEntityIsHit()
        {
            return false;
        }

        public virtual void PlayRandomSound()
        {
            
        }

        public virtual bool CanChangeAttackTarget()
        {
            return true;
        }

        public override HashSet<Purchasable> GetUpgrades()
        {
            return upgrades;
        }

        public void SedateUntil(float time)
        {
            if (time > 0)
            {
                Ai.ResetAggression();
                SetAttackTarget(null, true);
            }

            sedatedUntil = time;
        }

        public virtual void AddDamageModifier(DamageModifier modifier)
        {
            var type = modifier.GetType();

            if (damageModifiers.ContainsKey(type))
            {
                if (!damageModifiers[type].IsValid())
                {
                    damageModifiers.Remove(type);
                }
                else return;
            }

            damageModifiers.Add(type, modifier);
        }

        public override void DeleteMe()
        {
            base.DeleteMe();

            DespawnAttachedPooledObjects();

            if (linkedPathBlockId > 0)
            {
                Gamesystem.Instance.RecalculateBlockedPathAtPosition(this.GetPosition(), this, false);
            }

#if GAMA_DEBUG_STATE
            debugText.Delete();
#endif
        }

        public virtual bool CanWork()
        {
            return attackTarget == null && !isRooted && IsDefaultAiState();
        }

        private float nextModifierCheck = 0;
        
        

        public virtual void DoAnyBackgroundCheck()
        {
            var cellPos = Gamesystem.Instance.StructuresTilemap.WorldToCell(this.GetPosition());

            //TODO rozsirit i o skaly?
            if (!Utils.CanStepOn(cellPos, true) && !CanBeInsideWalls())
            {
                var center = TilemapUtils.TileCenter(cellPos, Gamesystem.Instance.StructuresTilemap);
                if (Utils.Dist2(center, GetPosition()) < 0.0625f) // less than 0.25 distance to tile center
                {
                    MoveToNextSafeTile();
                }
            }

            if (Time.time > nextModifierCheck)
            {
                nextModifierCheck = Time.time + 1f;
                ModifierCheck();
            }

            if (isRooted && isRootedUntil < Time.time)
            {
                SetRooted(false, null, 0);
            }

            if (hasColliderWithWallsDisabled)
            {
                if (structureStandingOn == null || !structureStandingOn.isAlive)
                {
                    structureStandingOn = null;
                    ToggleColliderWithWalls(false);
                }
            }
        }

        public bool DoAITick()
        {
            Ai?.OnAITick();
            
            return true;
        }
        
        public virtual void AddXp(int xp)
        {
        }

        public virtual void LevelUp(bool silent=false)
        {
        }

        public virtual void Burn()
        {
            //TODO any effect?
            this.DeleteMe();
        }

        protected virtual void ModifierCheck()
        {
            if (damageModifiers.Count > 0)
            {
                foreach (var kp in damageModifiers)
                {
                    if (!kp.Value.IsValid())
                    {
                        damageModifiers.Remove(kp.Key);
                        ModifierCheck();
                        break;
                    }
                }
            }
        }

        private NNConstraint cachedNNConstraint = NNConstraint.Default;

        public virtual void MoveToNextSafeTile()
        {
            cachedNNConstraint.tags = seeker.traversableTags & ~(Utils.wallLayerTag); ;

            var point = AstarPath.active.GetNearest(GetPosition(), cachedNNConstraint);
            var nodePos = (Vector3) point.node.position;

            if (hasRb)
            {
                this.rb.position = nodePos;
            }
            else
            {
                this.transform.position = nodePos;
            }
        }

        private PathSmoothingType currentPathSmoothing = PathSmoothingType.Default;
        private bool canChangePathSmoothing = false;

        public void SetPathSmoothingType(PathSmoothingType type)
        {
            if (canChangePathSmoothing)
            {
                currentPathSmoothing = type;
                switch (type)
                {
                    case PathSmoothingType.Default:
                        simpleSmoothModifier.enabled = true;
                        raycastModifier.enabled = false;
                        break;
                    case PathSmoothingType.Raycast:
                        simpleSmoothModifier.enabled = false;
                        raycastModifier.enabled = true;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(type), type, null);
                }
            }
        }

        public virtual PathSmoothingType GetDefaultPathSmoothing()
        {
            return PathSmoothingType.Default;
        }

        public void ResetPathSmoothing()
        {
            if (currentPathSmoothing != GetDefaultPathSmoothing())
            {
                SetPathSmoothingType(GetDefaultPathSmoothing());
            }
        }

        public override bool CanCastActiveSkill(Skill skill)
        {
            if (IsCastingSkill()) return false;

            if (IsStunned()) return false;

            return true;
        }
        
        public virtual void SetIsCastingSkill(bool b, Skill skill=null, float? castDuration=null, float? castStartAt=null)
        {
            isCastingSkill = b;
            currentCastingSkill = skill;

            if (castDuration.HasValue)
            {
                StartCastProgressBar(castDuration.Value, castStartAt);
            }

            if (!b)
            {
                AbortCastProgressBar();
            }
        }

        private bool updatingProgressBar = false;
        
        public virtual bool IsCastingSkill() => isCastingSkill;

        public virtual Skill GetCurrentCastingSkill() => currentCastingSkill;

        public void StartCastProgressBar(float duration, float? castStartAt)
        {
            if (castBar == null) return;
            
            StartCoroutine(CastProgressBar(duration, castStartAt));
        }
        
        const float castBarReloadRefreshRate = .05f;
        const int castbarReloadRefreshRateMs = (int) (castBarReloadRefreshRate * 1000);
        WaitForSeconds castBarWaiter = new WaitForSeconds(castBarReloadRefreshRate);

        private IEnumerator CastProgressBar(float duration, float? castStartAt)
        {
            string guid = Guid.NewGuid().ToString();
            
            updatingProgressBar = true;
            
            castBar.show = true;
            castBar.maxValue = (int) (duration*1000);
            castBar.value = castStartAt.HasValue ? (int) (castStartAt.Value * 1000) : 0;
            castBar.handlerId = guid;
            
            statusbar.Recalculate(castBar);
            
            while (duration > 0 && updatingProgressBar)
            {
                duration -= castBarReloadRefreshRate;

                castBar.value += castbarReloadRefreshRateMs;
                statusbar.Recalculate(castBar);

                yield return castBarWaiter;
                
                if (castBar.handlerId != guid)
                {
                    yield break;
                }
            }

            castBar.show = false;
            statusbar.Recalculate(castBar);

            updatingProgressBar = false;
        }

        public void AbortCastProgressBar()
        {
            updatingProgressBar = false;

            if (castBar != null)
            {
                castBar.show = false;
                statusbar.Recalculate(castBar);
            }
        }

        public bool IsDefaultAiState()
        {
            return aiStatus == AiStatus.Default;
        }

        public void SetAiStatus(AiStatus status)
        {
            aiStatus = status;

            if (this is Player player)
            {
                player.OnMentalStatusChange(player.mentalStatus);
            }
        }

        public override void OnSeenByEnemy(Entity seenBy)
        {
            base.OnSeenByEnemy(seenBy);
            
            SetOptimizationStatus(AiOptimizationStatus.TopPriority);
            SetOptimizationStatus(PhysicsOptimizationStatus.Default);
        }
        
        public void SetOptimizationStatus(AiOptimizationStatus status)
        {
            if (status == currentAiOptimizationStatus) return;

            switch (status)
            {
                case AiOptimizationStatus.TopPriority:
                    Ai.RecalculateModuleNextTimes(true);
                    break;
                case AiOptimizationStatus.MediumPriority:
                    Ai.RecalculateModuleNextTimes();
                    break;
                case AiOptimizationStatus.LowPriority:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
            currentAiOptimizationStatus = status;
        }

        public void SetOptimizationStatus(PhysicsOptimizationStatus status)
        {
            if (status == currentPhysicsOptimizationStatus) return;
            
            switch (status)
            {
                case PhysicsOptimizationStatus.Default:
                    if (hasRvoController)
                    {
                        rvoController.enabled = true;
                    }
                    break;
                case PhysicsOptimizationStatus.AwayAndMoving:
                    if (hasRvoController)
                    {
                        rvoController.enabled = true;
                    }
                    break;
                case PhysicsOptimizationStatus.AwayAndNotMoving:
                    if (hasRvoController)
                    {
                        rvoController.enabled = false;
                    }
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
            currentPhysicsOptimizationStatus = status;
        }

        public override Queues GetAiQueue()
        {
            switch (currentAiOptimizationStatus)
            {
                case AiOptimizationStatus.TopPriority:
                    return Queues.MonsterAiHighPriority;
                case AiOptimizationStatus.MediumPriority:
                    return Queues.MonsterAiMediumPriority;
                case AiOptimizationStatus.LowPriority:
                    return Queues.MonsterAiLowPriority;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public float GetAiModuleUpdateInterval(AiModule module)
        {
            if (module.HasFixedDuration()) return module.updateInterval;
            
            switch (currentAiOptimizationStatus)
            {
                case AiOptimizationStatus.TopPriority:
                    return module.updateInterval;
                case AiOptimizationStatus.MediumPriority:
                    return module.updateInterval * 2;
                case AiOptimizationStatus.LowPriority:
                    return module.updateInterval * 10;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public bool CanMoveByItself()
        {
            if (IsCastingSkill())
            {
                if (!currentCastingSkill.canMoveWhileCasting)
                {
                    return false;
                }
            }

            if (isMovementStoppedDueToMeleeAttack)
            {
                return false;
            }

            if (isMovementStoppedDueToMeleeAttackTime > Time.time)
            {
                return false;
            }

            return true;
        }

        public void SetMovementStoppedDueToMeleeAttack(bool val)
        {
            isMovementStoppedDueToMeleeAttack = val;
        }
        
        public void SetMovementStoppedDueToMeleeAttack(float blockedUntil)
        {
            isMovementStoppedDueToMeleeAttackTime = blockedUntil;
        }

        public virtual bool OnRightClickWhileSelected()
        {
            if (aiming != null)
            {
                if (aiming.OnRightClick(this) == ClickAimResult.StopAiming)
                {
                    StopAiming();
                    return true;
                }
            }

            return false;
        }
        
        public virtual bool OnLeftClickWhileSelected()
        {
            if (aiming != null)
            {
                if (aiming.OnLeftClick(this) == ClickAimResult.StopAiming)
                {
                    StopAiming();
                    return true;
                }
            }

            return false;
        }

        public override void OnEntityCreated()
        {
            base.OnEntityCreated();

            if (gamaPath != null || this is Trap)
            {
                GameobjectHolder.Instance.AddMovable(this);
            }
        }

        public override void OnEntityDestroyed()
        {
            base.OnEntityDestroyed();
            
            GameobjectHolder.Instance.RemoveMovable(this);
        }


#if GAMA_DEBUG_STATE

        public DebugText debugText;

        public void DebugState(string source, string state, float minDuration=1f, Color? color=null, float since=0)
        {
            this.debugText.DebugState(source, state, minDuration, color, since);
        }
#else
        public void DebugState(string source, string state, float minDuration=1f, Color? color=null, float since=0)
        {
        }
#endif
    }

    public enum LineStyle
    {
        Basic,
        Dashed
    }

    public struct IdleRotationTarget
    {
        public Vector3? target;
        public bool resetOnceRotated;
    }
}
