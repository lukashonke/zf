using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common.Attributes;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Data.Ai;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Mono.Movement.ZP;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using Pathfinding;
using Pathfinding.RVO;
using Sirenix.OdinInspector;
using UnityEngine;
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

        [FoldoutGroup("References")][Tooltip("AI of this entity.")] 
        public BaseAi Ai;

        [HideInInspector]protected Animator animator;
        [HideInInspector]protected ZombiePath2 zombiePath2;
        [HideInInspector]protected Seeker seeker;
        [HideInInspector]protected RVOController rvoController;
        [HideInInspector]protected new SpriteRenderer renderer;
        [HideInInspector][PropertyTooltip("Objects spawned when this entity receives damage")] 
        public GameObject[] bloodPrefabs;

        #endregion

        [JsonProperty][FoldoutGroup("Main")][PropertyTooltip("-Currently not used-")] 
        public int level = 1;

        [FoldoutGroup("AI")][PropertyTooltip("How much are other entities hated by this entity (measured in number of hate)")] 
        public Dictionary<Entity, int> AggressionPoints = new Dictionary<Entity, int>();
        [JsonProperty][HideInInspector] 
        public Dictionary<long, int> AggressionPointsSave = new Dictionary<long, int>();

        [FoldoutGroup("AI")][PropertyTooltip("Current attack target of this entity")] 
        public Entity attackTarget;
        [JsonProperty][HideInInspector] 
        public long attackTargetId;
        [JsonProperty][FoldoutGroup("AI")][ReadOnly][PropertyTooltip("Distance between this entity and its attack target.")] 
        public float attackTargetDistance;

        [JsonProperty][FoldoutGroup("AI")][PropertyTooltip("Position where a sound was last heard.")] 
        public Vector3? lastHeardSound;
        [JsonProperty][FoldoutGroup("AI")][PropertyTooltip("How loud (in Db) was the last heard heard. See SoundConstants for value reference.")] 
        public int lastHeardSoundIntensity;

        /// <summary>
        /// jake zvuky je schopen jeste slyset
        /// </summary>
        [JsonProperty][FoldoutGroup("AI")][PropertyTooltip("How loud (in Db) must the sound be to be registered by this entity. Default value is 50Db.")] 
        public float hearSoundMinIntensity = 50; // 50db - well hearing zombie can hear 30db

        [JsonProperty][FoldoutGroup("AI")][ReadOnly][PropertyTooltip("If true, this entity is currently following the noise it last heard.")] 
        public bool followingNoise = false;
        [JsonProperty][FoldoutGroup("AI")][ReadOnly][PropertyTooltip("If true, this entity is currently moving to some random near point.")] 
        public bool wandering = false;
        [JsonProperty][FoldoutGroup("AI")][Tooltip("If true, this entity is currently moving 'in rage' because it was recently hit by something and it doesn't see any enemy.")] 
        public bool isRandomRageMoving = false;

        [JsonProperty][FoldoutGroup("AI")][ReadOnly][PropertyTooltip("How many enemies this entity is currently seeing.")] 
        public int enemiesSeenCount = 0; // TODO pridat ukazatel pres StatusBar

        [FoldoutGroup("AI")][ReadOnly][PropertyTooltip("Time until when this entity cannot move (from its own will).")] 
        public float aiMovementBlockedUntil;
        
        [JsonProperty][FoldoutGroup("Movement")][HorizontalGroup("Movement/Speeds")][PropertyTooltip("How fast is entity moving. Default val is 1.")] 
        public float moveSpeed;
        [JsonProperty][FoldoutGroup("Movement")][HorizontalGroup("Movement/Reseek")][PropertyTooltip("How often to reseek a new path to the desired location. (min value)")] 
        public float minSeekPathPeriod = 0.3f;
        [JsonProperty][FoldoutGroup("Movement")][HorizontalGroup("Movement/Reseek")][PropertyTooltip("How often to reseek a new path to the desired location. (max value)")]
        public float maxSeekPathPeriod = 1.5f;
        [JsonProperty][FoldoutGroup("Movement")][HorizontalGroup("Movement/Speeds")][PropertyTooltip("How fast is entity rotating")] 
        public int rotationSpeed = 10;
        [JsonProperty][FoldoutGroup("Movement")][PropertyTooltip("Movement speed is multiplied by this value. 1 means movement speed is not affected.")]
        public float currentMovementSpeedMultiplier = 1f;
        [JsonProperty][FoldoutGroup("Movement")][PropertyTooltip("This value (positive or negative) is added to the movement speed. 0 means movement is not affected.")] 
        public float currentMovementSpeedAdd = 0f;
        [JsonProperty][FoldoutGroup("Movement")][PropertyTooltip("Entities affecting movement speed of this entity and their multipliers.")] 
        public Dictionary<long, float> movementSpeedMultipliers = new Dictionary<long, float>();
        [FoldoutGroup("Movement")][ReadOnly][PropertyTooltip("Time when next check if the current move path is possible will be performed.")] 
        public float nextPathAccessibleCheck = 0f;
        [JsonProperty][FoldoutGroup("Movement")][PropertyTooltip("How often to check if the current move path is possible.")] 
        public float pathAccessibleCheckInterval = .5f;

        [JsonProperty][FoldoutGroup("Combat")][PropertyTooltip("Max distance in which seen enemies are considered as potential attack targets.")] 
        public float primaryAttackDistance = 0.5f;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Melee")][PropertyTooltip("How far can attack in melee")] 
        public float meleeDistance = 0.5f;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Melee")][ReadOnly][PropertyTooltip("If true, entity is currently melee attacking (and thus cannot move, etc.)")] 
        public bool isCurrentlyMeleeAttacking = false;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Melee")][HorizontalGroup("Combat/Melee/MeleeDamage")][PropertyTooltip("Damage dealt to target in successful melee attack.")] 
        public int meleeDamage = 10;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Melee")][HorizontalGroup("Combat/Melee/MeleeDamage")][PropertyTooltip("Random value added to the melee damage. Computed as random of interval <-value, +value>.")] 
        public int meleeDamageRandomAdd = 1;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Melee")][PropertyTooltip("How long does a melee attack take.")] 
        public float meleeAttackDuration = .5f;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Melee")][ReadOnly][PropertyTooltip("If true, this entity cannot attack.")]
        public bool attackingDisabled = false;

        [JsonProperty][FoldoutGroup("Combat")][PropertyTooltip("Chance that a dead body of this entity will stop a projectile if it passes thru")][PropertySpace(10, 0)]
        public int projectileCollideWithDeadBodyAndStopChance = 20;
        [JsonProperty][FoldoutGroup("Combat")][PropertyTooltip("Chance that projectile passing thru this dead body will change projectile damage")] 
        public int projectileColliderWithDeadBodyAndAlterDamageChance = 100;
        [JsonProperty][FoldoutGroup("Combat")][PropertyTooltip("Projectile damage is multiplied by this value if it passes thru this dead body")][PropertySpace(0, 10)]
        public float projectileCollideWithDeadBodyAlterMul = 0.8f;

        [JsonProperty][FoldoutGroup("Upgrades")][PropertyTooltip("List of upgrades owned by this entity.")] 
        public List<Upgrade> upgrades = new List<Upgrade>();

        [JsonProperty][FoldoutGroup("Movement")][PropertyTooltip("BlockedPath is a special object spawned in positions with multiple dead bodies. This is the entityId of the BlockedPath object which contains this dead body. Can be 0.")] 
        public long blockedPathLinkedWithEntityId;

        [JsonProperty][FoldoutGroup("Movement")][PropertyTooltip("If true, this entity is rooted and cannot move or rotate.")]
        public bool isRooted = false;
        [FoldoutGroup("Movement")][StoreEntityReferenceUsing(nameof(rootedById))][PropertyTooltip("Entity that has rooted this entity.")]
        public Entity rootedBy = null;
        [JsonProperty][HideInInspector] 
        public long rootedById;

        [JsonProperty][PropertyTooltip("If true, this entity is bleeding and taking damage from it.")]
        public bool isBleeding = false;
        public int bleedDamage = 1;
        public float bleedInterval = 2f;

        public Entity myTrap;

        [FoldoutGroup("Combat")][ReadOnly][PropertyTooltip("Time when next collision damage can occur.")]
        public float nextCollisionDamageTime;
        [JsonProperty][FoldoutGroup("Combat")][PropertyTooltip("How often can collision damage be received.")]
        public float collisionDamageInterval = 1f;

        #region privates

        protected float rotationTargetDifference; // how many degrees are missing to be rotated against target

        private System.Action whenPathNotAccessible = null;
        private GraphNode moveTargetNode = null;
        private bool resetWhenPathNotAccessible = false;
        private bool forceThisPathUntilComplete = false;

        protected bool onHoverSelected;
        protected bool onEntityInfoOpened;
        protected bool hoverSelectedCalculactorActive;

        private float nextPathSeekTime = 0f;
        private float findFirstPathAt = 0f;
        private GameObject meleeAttackTarget;

        private Func<Path> pathToFind = null;
        private bool forceFindPathNow;
        private bool resetPath;
        protected Path currentPath;

        private Dictionary<LineRenderer, Func<Vector3[]>> lineRenderers;

        #endregion

        public Character()
        {
            
        }

        public override void Awake()
        {
            base.Awake();

            seeker = GetComponent<Seeker>();
            rvoController = GetComponent<RVOController>();
            renderer = GetComponent<SpriteRenderer>();
            animator = GetComponent<Animator>();
            zombiePath2 = GetComponent<ZombiePath2>();
            bloodPrefabs = Gamesystem.Instance.bloodPrefabs;

            if (seeker != null)
            {
                seeker.pathCallback += PathCallback;
            }
        }

        public override void Start()
        {
            base.Start();

            if (renderer != null)
            {
                renderer.sortingOrder = Random.Range(1, 1000);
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
                currentlyVisibleDueToFow = false;
            }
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
                RegisterDeadBody();
            }
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();

            if (!isAlive)
                return;

            if (rotationTarget != null && !isRooted)
            {
                Quaternion newRotation = Quaternion.LookRotation(GetPosition() - rotationTarget.Value, Vector3.forward);
                newRotation.x = 0;
                newRotation.y = 0;

                //rotationTargetDifference = Utils.RotationAngleDiff(this.transform.rotation, newRotation);

                var nextRotation = Quaternion.RotateTowards(this.transform.rotation, newRotation, rotationSpeed);

                SetRotation(nextRotation);

                //TODO zrusit kdyz se uz otoci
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
                }*/

                var nextRotation = Quaternion.RotateTowards(this.transform.rotation, newRotation, rotationSpeed);

                SetRotation(nextRotation);
            }
        }

        public override void Update()
        {
            if (!isAlive)
            {
                return;
            }

            /*if (forceWalkToTarget != null) {// TODO REMOVE!!! only for debug 
                SetMoveTarget(() => forceWalkToTarget.transform.position);
            }*/

            base.Update();

            if (Ai != null)
            {
                Ai.OnUpdate();
            }

            if (seeker != null && (!forceThisPathUntilComplete || forceFindPathNow))
            {
                if ((currentPath == null && Time.time > findFirstPathAt) // no path following now
                    || (Time.time > nextPathSeekTime && (currentPath == null || currentPath.IsDone())) // its time to repath
                    || resetPath // we want to abort the path
                    || forceFindPathNow) // we force change path
                {
                    forceFindPathNow = false;

                    PathUnclaim();

                    if (resetPath) // we want to reset the path
                    {
                        if (zombiePath2 != null)
                        {
                            zombiePath2.SetPath(null);
                        }
                        currentPath = null;
                        resetPath = false;
                        wandering = false;
                        followingNoise = false;
                        moveTargetNode = null;
                        whenPathNotAccessible = null;
                    }
                    else if (pathToFind != null) // we have a new path to find
                    {
                        nextPathSeekTime = Time.time + Random.Range(minSeekPathPeriod, maxSeekPathPeriod);

                        currentPath = pathToFind();

                        if (zombiePath2 != null)
                        {
                            zombiePath2.SetPath(currentPath);
                        }
                        pathToFind = null;
                    }
                }

                if (currentPath != null && Time.time > nextPathAccessibleCheck && moveTargetNode != null)
                {
                    nextPathAccessibleCheck = Time.time + pathAccessibleCheckInterval;

                    if (!Utils.PathExists(GetPosition(), moveTargetNode))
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

            if (animator != null)
            {
                if (isCurrentlyMeleeAttacking)
                {
                    animator.speed = 1f;
                }
                else
                {
                    if (HasMoveTarget())
                    {
                        if (zombiePath2 != null)
                        {
                            if (zombiePath2.velocity.sqrMagnitude <= 0.01)
                            {
                                animator.SetFloat("MovementSpeed", 0);
                                animator.speed = 0;
                            }
                            else
                            {
                                animator.SetFloat("MovementSpeed", GetSpeed());
                                animator.speed = Mathf.Max(0.6f, zombiePath2.velocity.magnitude);
                            }
                        }
                    }
                    else
                    {
                        animator.SetFloat("MovementSpeed", 0);
                        animator.speed = 1;
                    }
                }
            }


            if (lineRenderers != null)
            {
                foreach (var kp in lineRenderers)
                {
                    var val = kp.Value();
                    kp.Key.positionCount = val.Length;
                    kp.Key.SetPositions(val);
                }
            }
        }

        public virtual float GetCarryMovementBonus()
        {
            return 1f;
        }

        public void SetPath(Func<Path> p, bool forceNow=false)
        {
            pathToFind = p;
            resetPath = p == null;
            forceFindPathNow = forceNow;
        }

        public bool SetMoveTarget(Func<Vector3> target, bool forceChangePath=false, float? pathStartTime=null, System.Action pathNotAccessibleAction=null, bool resetWhenNotAccessible=false, bool onlyWhenPathPossible=false, bool forceThisPathUntilComplete=false, Func<IdleRotationTarget> idleRotationTarget=null)
        {
            if (isRooted) return false;

            if (this is Zombie zombie)
            {
                if (zombie.isClimbingWall && !forceChangePath) return false; // TODO zlepsit
            }

            bool alreadyAtDestination = false;

            if (zombiePath2 != null)
            {
                if (target != null && Utils.Dist2(GetPosition(), target()) < zombiePath2.endReachedDistance)
                {
                    alreadyAtDestination = true;
                }
            }

            if (target != null && !alreadyAtDestination)
            {
                if (onlyWhenPathPossible)
                {
                    if (!Utils.PathExists(GetPosition(), target()))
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

                pathToFind = () =>
                {
                    var targetPos = target();

                    var p = ABPath.Construct(GetPosition(), targetPos, null);

                    if (this is Zombie && IsClaimingPath())
                    {
                        p.claimedObject = this.GetEntityId();
                        p.traversalProvider = Gamesystem.Instance.ZombieTraversalProvider;
                    }
                    else
                    {
                        p.claimedObject = 0;
                    }

                    if (this is Player)
                    {
                        p.traversalProvider = Gamesystem.Instance.SoldierTraversalProvider;
                    }

                    moveTargetNode = AstarPath.active.GetNearest(targetPos).node;
                    resetWhenPathNotAccessible = resetWhenNotAccessible;

                    this.forceThisPathUntilComplete = forceThisPathUntilComplete;

                    /*if(this is Player && IsClaimingPath())
                    {
                        p.claimedObject = this.gameObject;
                        p.traversalProvider = Gamesystem.Instance.SoldierTraversalProvider;
                    }*/

                    return p;
                };

                whenPathNotAccessible = pathNotAccessibleAction;
                
                forceFindPathNow = forceChangePath;
                resetPath = false;

                if (pathStartTime.HasValue)
                {
                    findFirstPathAt = Time.time + pathStartTime.Value;
                }
            }
            else
            {
                pathToFind = null;
                resetPath = true;

                if (idleRotationTarget != null)
                {
                    this.idleRotationTarget = idleRotationTarget();
                }
                else
                {
                    this.idleRotationTarget = null;
                }
            }

            return true;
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

            GetComponent<SpriteRenderer>().material = Gamesystem.Instance.deadMaterial;
            defaultMaterial = GetComponent<SpriteRenderer>().material;

            if (rvoController != null)
            {
                rvoController.enabled = false;
            }

            triggerCollider.isTrigger = true;

            SetAttackTarget(null);

            SetMoveTarget(null);

            if (animator != null)
            {
                Destroy(animator);
            }

            PathUnclaim();

            if (zombiePath2 != null)
            {
                zombiePath2.canMove = false;
            }

            RegisterDeadBody();
        }

        public override void ReceiveDamage(int damage, Entity dealer)
        {
            base.ReceiveDamage(damage, dealer);

            if (!isAlive)
            {
                DisableMovement();
            }
            else
            {
                if (dealer != null)
                {
                    DoBleed(GetPosition());

                    if (Ai != null)
                    {
                        if (dealer.GetRepresentingEntity().CanGenerateAggressionInOthers())
                        {
                            Ai.AddAggression(dealer.GetRepresentingEntity(), damage, damage*10);
                        }
                    }
                }
            }
        }

        public void DoBleed(Vector3 position)
        {
            if (bloodPrefabs == null || bloodPrefabs.Length == 0) return;

            var bloodPrefab = bloodPrefabs[Random.Range(0, bloodPrefabs.Length - 1)];

            var blood = Gamesystem.CreateObject(bloodPrefab, position, Quaternion.Euler(270, 0, 0), false);

            GameObject.Destroy(blood, Random.Range(30f, 60f));
        }

        public void BeginMeleeAttack(GameObject target)
        {
            if (!isCurrentlyMeleeAttacking)
            {
                /*if (rvoController != null)
                {
                    rvoController.locked = true;
                }*/

                isCurrentlyMeleeAttacking = true;
                meleeAttackTarget = target;
                animator?.SetTrigger("MeleeAttack");

                Invoke("ResetMeleeAttack", meleeAttackDuration);
            }
        }

        public void ResetMeleeAttack()
        {
            isCurrentlyMeleeAttacking = false;
        }

        public virtual void MeleeAttackHit()
        {
            /*if (rvoController != null)
            {
                rvoController.locked = false;
            }*/

            if (isCurrentlyMeleeAttacking && meleeAttackTarget != null && isAlive)
            {
                var targetEntity = meleeAttackTarget.GetEntity();
                if (targetEntity != null)
                {
                    var dist = Utils.Dist1(this.GetPosition(), targetEntity.GetBoundsPosition(this.GetPosition()));

                    int damage = meleeDamage + Random.Range(-meleeDamageRandomAdd, meleeDamageRandomAdd);

                    if (dist <= meleeDistance)
                    {
                        CalculateCritical(null, ref damage, AttackType.Melee, targetEntity);

                        targetEntity.ReceiveDamage(damage, this);
                        OnDealDamage(targetEntity, damage);

                        if (this is Worker worker && worker.harvestTarget == targetEntity)
                        {
                            if (targetEntity is Tree tree)
                            {
                                EmitSound(tree.harvestSoundEmited);
                            }
                        }
                    }

                    this.OnAttack(targetEntity, damage);
                }
            }
        }

        public void OnAttack(Entity target, int damage)
        {
            if (Ai != null)
            {
                this.Ai.OnAttack(target, damage);
            }
        }

        public virtual void OnDealDamage(Entity targetEntity, int damage)
        {

        }

        public void SetSpeed(float maxSpeed)
        {
            if (zombiePath2 != null)
            {
                zombiePath2.maxSpeed = maxSpeed;
            }
        }

        public void DisableAttacking()
        {
            attackingDisabled = true;
        }

        public void EnableAttacking()
        {
            attackingDisabled = false;
        }

        public void DisableMovement()
        {
            if (zombiePath2 != null)
            {
                zombiePath2.maxSpeed = 0;
                zombiePath2.canMove = false;
            }
        }

        public void EnableMovement()
        {
            if (zombiePath2 != null)
            {
                zombiePath2.maxSpeed = moveSpeed;
                zombiePath2.canMove = true;
            }
        }

        public float GetSpeed()
        {
            if (zombiePath2 != null)
            {
                return zombiePath2.maxSpeed;
            }

            return 0f;
        }

        private void PathCallback(Path p)
        {
            PathClaim(p);
        }

        public override void ApplyCollisionDamage(Entity collidedWith, float velocity)
        {
            base.ApplyCollisionDamage(collidedWith, velocity);

            if (velocity > 2)
            {
                if (nextCollisionDamageTime < Time.time)
                {
                    nextCollisionDamageTime = Time.time + collisionDamageInterval;

                    var damage = collidedWith.GetCollisionDamage(velocity);

                    if (damage > 0)
                    {
                        ReceiveDamage(damage, collidedWith);
                    }
                }
            }

            Debug.Log("velocity collision " + velocity);
        }

        public override void OnCollisionEnter2D(Collision2D collision)
        {
            base.OnCollisionEnter2D(collision);

            var collidedWith = collision.collider.gameObject.GetEntity();
            if (collidedWith is Structure)
            {
                var velocity = collision.relativeVelocity.magnitude;

                ApplyCollisionDamage(collidedWith, velocity);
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

        public virtual void RecalculateMovementSpeed()
        {
            SetSpeed(moveSpeed * (currentMovementSpeedMultiplier + currentMovementSpeedAdd) * GetCarryMovementBonus());
        }

        enum AnimationEvents
        {
            AttackHit = 1,
            AttackFinished = 2
        }

        public override void OnAnimationEvent(int eventId)
        {
            switch (eventId)
            {
                case (int) AnimationEvents.AttackHit:
                    MeleeAttackHit();
                    break;
                case (int) AnimationEvents.AttackFinished:
                    isCurrentlyMeleeAttacking = false;
                    animator.ResetTrigger("MeleeAttack");
                    break;
            }
        }

        public bool HasMoveTarget()
        {
            if (isRooted) return false;
            return pathToFind != null || currentPath != null;
        }

        public void SetAttackTarget(Entity target)
        {
            target = target?.GetAttackThisEntity();

            if (target != null)
            {
                this.attackTargetDistance = Utils.Dist1(target.GetPosition(), GetPosition());
            }

            if (target == this.attackTarget)
            {
                return;
            };

            if (this.attackTarget != null)
            {
                this.attackTarget.attackers.Remove(this);
            }

            this.attackTarget = target;

            if (target != null)
            {
                this.attackTargetDistance = Utils.Dist1(target.GetPosition(), GetPosition());
            }

            if (this.attackTarget != null)
            {
                this.attackTarget.attackers.Add(this);
            }
        }

        public virtual void OnTargetReached()
        {
            if (Ai != null)
            {
                Ai.OnDestinationReached();
            }

            forceThisPathUntilComplete = false;
            currentPath = null;
            //TODO reset other parameters? like MoveTarget
        }

        public void SetMovementAutorotation(bool value)
        {
            if (zombiePath2 != null)
            {
                this.zombiePath2.enableRotation = value;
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
                            this.ReceiveDamage(this.hp * 100, null);
                        },
                        Icon = Gamesystem.Instance.killIcon,
                        closeInfoWindowAfterClick = true,
                    },
                    new ContextAction
                    {
                        Label = "Delete",
                        Action = (e) =>
                        {
                            DeleteMe();
                        },
                        Icon = Gamesystem.Instance.deleteIcon,
                        closeInfoWindowAfterClick = true,
                    },
                });
        }

        public override IEnumerable<string> GetAdminInfoPanel()
        {
            return base.GetAdminInfoPanel().Union(AggressionPoints.Select(ap => $"{ap.Key.name}: {ap.Value}").ToList());
        }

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

        public void SetMeleeAttacking(bool val)
        {
            /*if (rvoController != null)
            {
                //rvoController.locked = val;
            }*/
        }

        public virtual void RefreshWork()
        {

        }

        public virtual void SetWandering(bool val)
        {
            wandering = val;
        }

        public virtual void SetFollowingNoise(bool val)
        {
            followingNoise = val;
        }

        private List<GraphNode> claimed = new List<GraphNode>();

        public void PathClaim(Path p)
        {
            foreach (var node in p.path)
            {
                ((GridNode)node).AddClaimed(this.GetEntityId(), PathfindingConstants.PenaltyPerClaimedNode);
                claimed.Add(node);
            }
        }

        public void PathUnclaim()
        {
            foreach (var node in claimed)
            {
                ((GridNode)node).RemoveClaimed(this.GetEntityId(), PathfindingConstants.PenaltyPerClaimedNode);
            }
            claimed.Clear();
        }

        public virtual bool IsClaimingPath()
        {
            return false;
        }

        /*public virtual void AssignWork(WorkerWork work)
        {
        }

        public virtual void ResetWork()
        {
        }*/

        public virtual void ApplyUpgrade(Upgrade upgrade)
        {
            foreach (ItemCost cost in upgrade.GetResourceCost())
            {
                if (!Gamesystem.Instance.Status.HasResource(cost.ammount, cost.resource))
                {
                    return;
                }                
            }

            foreach (ItemCost cost in upgrade.GetResourceCost())
            {
                Gamesystem.Instance.Status.Pay(cost.ammount, false, cost.resource);
            }

            upgrades.Add(upgrade.Clone());
            upgrade.Apply(this);
        }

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

                Gamesystem.Instance.GamespaceCanvas.AddMessage(hitEntity.GetPosition(), "Critical!", 1f);
            }

            return crit;
        }

        public override void OnCarried()
        {
            base.OnCarried();

            UnregisterDeadBody();
        }

        public override void OnDropped()
        {
            base.OnDropped();

            RegisterDeadBody();
        }

        public virtual bool CanRegisterDeadBody()
        {
            return false;
        }

        public virtual void RegisterDeadBody()
        {
            if (!CanRegisterDeadBody()) return;

            /*var node = AstarPath.active.GetNearest(GetPosition());
            var gridNode = (GridNode) node.node;

            int prevCount = gridNode.deadBodyCount;

            gridNode.AddDeadBody(GetSavedEntityId());*/

            //Gamesystem.Instance.RegisterDeadBody(gridNode, node.position, prevCount, gridNode.deadBodyCount, true);
            Gamesystem.Instance.RecalculateBlockedPathAtPosition(GetPosition());
        }

        public virtual void UnregisterDeadBody()
        {
            if (!CanRegisterDeadBody()) return;

            /*var node = AstarPath.active.GetNearest(GetPosition());
            var gridNode = (GridNode) node.node;

            int prevCount = gridNode.deadBodyCount;

            gridNode.RemoveDeadBody(GetSavedEntityId());*/

            //Gamesystem.Instance.RegisterDeadBody(gridNode, node.position, prevCount, gridNode.deadBodyCount, false);
            Gamesystem.Instance.RecalculateBlockedPathAtPosition(GetPosition());
        }

        public override Seeker GetSeeker()
        {
            return this.seeker;
        }

        //TODO add func to create vector and then update position in Update()
        public virtual LineRenderer AddLine(Func<Vector3[]> pointsFunc, LineStyle style)
        {
            if(lineRenderers == null) lineRenderers = new Dictionary<LineRenderer, Func<Vector3[]>>();

            var go = Instantiate(Gamesystem.Instance.lineDefault, this.gameObject.transform);

            var points = pointsFunc();

            var line = go.GetComponent<LineRenderer>();
            line.positionCount = points.Length;
            line.SetPositions(points);
            lineRenderers.Add(line, pointsFunc);

            switch (style)
            {
                case LineStyle.Basic:
                {
                    /*line.materials = new[] {Gamesystem.Instance.lineMaterial};
                    line.numCornerVertices = 8;
                    line.textureMode = LineTextureMode.Tile;
                    line.startWidth = 0.5f;
                    line.endWidth = 0.5f;
                    line.startColor = new Color(0, 14, 36, 200);
                    line.endColor = new Color(0, 14, 36, 200);
                    line.shadowCastingMode = ShadowCastingMode.Off;
                    line.allowOcclusionWhenDynamic = false;
                    line.lightProbeUsage = LightProbeUsage.Off;
                    line.reflectionProbeUsage = ReflectionProbeUsage.Off;
                    line.shadowBias = 0;*/
                    break;
                }
            }

            return line;
        }

        public virtual void RemoveLine(LineRenderer line)
        {
            lineRenderers.Remove(line);
            Destroy(line.gameObject);

            if (lineRenderers.Count == 0) lineRenderers = null;
        }

        public virtual void RemoveLines()
        {
            if (lineRenderers == null) return;

            foreach (var kp in lineRenderers)
            {
                Destroy(kp.Key.gameObject);
            }

            lineRenderers.Clear();
            lineRenderers = null;
        }

        public override void OnFogOfWarEnter()
        {
            base.OnFogOfWarEnter();

            //TODO vola se vzdy kdyz vstoupi dovnitr

            renderer.enabled = true;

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

            if (statusbar != null)
            {
                foreach (var kp in statusbar.statusBars)
                {
                    kp.Value.mainSr.enabled = false;
                    kp.Value.progressSr.enabled = false;
                }
            }
        }

        protected IEnumerator OnHoverSelectedEnumerator()
        {
            hoverSelectedCalculactorActive = true;
            while (onHoverSelected || onEntityInfoOpened || IsSelectedByPlayer)
            {
                yield return OnHoverSelectedTick();

                yield return new WaitForSeconds(.3f);
            }

            hoverSelectedCalculactorActive = false;

            RemoveLines();
        }

        protected virtual IEnumerator OnHoverSelectedTick()
        {
            return null;
        }

        public virtual bool HasHoverSelectedInfo()
        {
            return false;
        }

        public override void OnMouseHovered(bool selected)
        {
            base.OnMouseHovered(selected);

            this.onHoverSelected = selected;

            if (!hoverSelectedCalculactorActive)
            {
                StartCoroutine(OnHoverSelectedEnumerator());
            }
        }

        public override void OnEntityContextMenuOpen(bool opened)
        {
            base.OnEntityContextMenuOpen(opened);

            this.onEntityInfoOpened = opened;

            if (!hoverSelectedCalculactorActive)
            {
                StartCoroutine(OnHoverSelectedEnumerator());
            }
        }

        public override void OnSelectedByPlayer(bool selected)
        {
            base.OnSelectedByPlayer(selected);

            if (!hoverSelectedCalculactorActive)
            {
                StartCoroutine(OnHoverSelectedEnumerator());
            }
        }

        public virtual bool CanHearSound()
        {
            //return Time.time > nextAcceptHearSoundTime; // might be buggy (eg first low sound then a big one)
            return true;
        }

        public virtual int GetCriticalHitChance(AttackType type)
        {
            return 0;
        }

        public virtual float GetCriticalDamageMultiplier(AttackType type)
        {
            return 1;
        }

        public virtual void OnHearSound(Entity source, int intensity)
        {
            if (intensity <= hearSoundMinIntensity) return; // sound is too low for this zombie to perceive

            if (!lastHeardSound.HasValue // no previous sound heard
                || lastHeardSoundIntensity < intensity) // new sound is more intense than previous
            {
                lastHeardSound = source.GetPosition(); // save source of sound position 
                lastHeardSoundIntensity = intensity;
                //nextAcceptHearSoundTime = Time.time + hearSoundAcceptInterval; // if he hears too many noises at the same time, ignores the rest
            }
        }

        public override void SetRooted(bool rooted, Entity affector)
        {
            isRooted = rooted;

            if (rooted)
            {
                if (this.rb != null)
                {
                    this.rb.velocity = Vector2.zero;
                }
                DisableMovement();
                myTrap = affector;
            }
            else
            {
                EnableMovement();
            }
        }

        public virtual void SetMovementBlockedUntil(float time)
        {
            aiMovementBlockedUntil = time;
        }

        public void SetBleeding(bool bleeding)
        {
            if(bleeding != isBleeding)
            {
                this.isBleeding = bleeding;
                if (bleeding) StartCoroutine(BleedCoroutine());
            }
        }

        private IEnumerator BleedCoroutine()
        {
            while(isAlive && isBleeding)
            {
                ReceiveDamage(bleedDamage, null);
                Message("Bleeding!");
                yield return new WaitForSeconds(bleedInterval);
            }
        }

    }

    public enum LineStyle
    {
        Basic
    }

    public struct IdleRotationTarget
    {
        public Vector3? target;
        public bool resetOnceRotated;
    }
}
