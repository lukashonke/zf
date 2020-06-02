using System;
using System.Linq;
using System.Text;
using System.Threading;
using Assets.Scenes.Scripts.Data;
using Assets.Scenes.Scripts.Data.Ai;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono.Entities.Projectiles;
using Assets.Scenes.Scripts.Mono.Movement;
using Assets.Scenes.Scripts.Mono.Movement.ZP;
using Assets.Scenes.Scripts.Util;
using JetBrains.Annotations;
using Pathfinding;
using Pathfinding.RVO;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Scenes.Scripts.Mono.Entities.Characters
{
    public abstract class Character : Entity
    {
        #region references 

        protected BaseAi Ai;
        public Animator animator;
        public CustomAiPath aiPath;
        public CustomAiPathLerp aiPathLerp;
        public ZombiePath zombiePath;
        public GameObject[] bloodPrefabs;
        public Seeker seeker;
        public RVOController rvoController;
        public SpriteRenderer renderer;

        public float deadBodySlowOthersMul = 0.5f;

        public Entity AttackTarget;
        public float moveSpeed = 1f;

        private Path pathToFind = null;
        private bool forceFindPathNow;
        private bool resetPath;
        public Path currentPath;

        #endregion
        #region configurables

        public float primaryAttackDistance = 0.5f;
        public float meleeDistance = 0.5f;
        public bool isCurrentlyAttacking = false;
        public int meleeDamage = 10;
        public float seekPathPeriod = 0.5f;
        public int rotationSpeed = 10;
        public bool canDealCorpseDamage = false;

        public bool isMeleeAttacking = false;

        public bool wandering = false;

        // max = 1000%
        public int primaryCriticalHitChance = 100;
        public float primaryCriticalDamageMultiplier = 10;
        public int meleeCriticalHitChance = 100;
        public float meleeCriticalDamageMultiplier = 10;

        public float currentMovementSpeedMultiplier = 1f;
        public float currentMovementBoost = 0f;

        public int projectileCollideWithDeadBodyAndStopChance = 20;
        public int projectileColliderWithDeadBodyAndAlterDamageChance = 100;
        public float projectileCollideWithDeadBodyAlterMul = 0.8f;

        #endregion

        #region privates

        private float nextPathSeekTime = 0f;
        private GameObject meleeAttackTarget;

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
                Ai.OnStart(this);
            }
        }

        public override void OnCollisionEnter2D(Collision2D collision)
        {
            base.OnCollisionEnter2D(collision);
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

            var collisionEntity = collider.gameObject.GetCharacter();
            if (collisionEntity != null && !collisionEntity.isAlive)
            {
                currentMovementSpeedMultiplier = Math.Max(0.25f,
                    currentMovementSpeedMultiplier - collisionEntity.deadBodySlowOthersMul);

                RecalculateMovementSpeed();
            }
        }

        public override void OnTriggerExit2D(Collider2D collision)
        {
            base.OnTriggerExit2D(collision);

            //TODO neni mozna spolehlive zavolano

            var collisionEntity = collision.gameObject.GetCharacter();
            if (collisionEntity != null && !collisionEntity.isAlive)
            {
                currentMovementSpeedMultiplier = Math.Min(1f,
                    currentMovementSpeedMultiplier + collisionEntity.deadBodySlowOthersMul);

                RecalculateMovementSpeed();
            }
        }

        public void RecalculateMovementSpeed()
        {
            SetSpeed(moveSpeed * (currentMovementSpeedMultiplier + currentMovementBoost));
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

            GetComponent<SpriteRenderer>().color = Color.red;

            if (rvoController != null)
            {
                rvoController.enabled = false;
            }

            collider.isTrigger = true;

            SetAttackTarget(null);

            SetMoveTarget(null);
        }

        public override void ReceiveDamage(int damage, Entity dealer, bool dealCorpseDamage)
        {
            base.ReceiveDamage(damage, dealer, dealCorpseDamage);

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

            var blood = Instantiate(bloodPrefab, position, Quaternion.Euler(270, 0, 0));

            GameObject.Destroy(blood, Random.Range(30f, 60f));
        }

        public override void FixedUpdate()
        {
            if (!isAlive)
                return;

            if (rotationTarget != null)
            {
                Quaternion newRotation = Quaternion.LookRotation(GetPosition() - rotationTarget.Value, Vector3.forward);
                newRotation.x = 0;
                newRotation.y = 0;

                var nextRotation = Quaternion.RotateTowards(this.transform.rotation, newRotation, rotationSpeed);

                SetRotation(nextRotation);

                //TODO zrusit kdyz se uz otoci
            }
        }

        public void BeginMeleeAttack(GameObject target)
        {
            if (!isCurrentlyAttacking)
            {
                /*if (rvoController != null)
                {
                    rvoController.locked = true;
                }*/
                isCurrentlyAttacking = true;
                meleeAttackTarget = target;
                animator.SetTrigger("MeleeAttack");
            }
        }

        public virtual void MeleeAttackHit()
        {
            /*if (rvoController != null)
            {
                rvoController.locked = false;
            }*/

            if (isCurrentlyAttacking && meleeAttackTarget != null && isAlive)
            {
                var targetEntity = meleeAttackTarget.GetEntity();
                if (targetEntity != null)
                {
                    var dist = Utils.DistSqr(this.GetPosition(), targetEntity.GetBoundsPosition(this.GetPosition()));

                    int damage = meleeDamage;

                    if (dist <= meleeDistance)
                    {
                        var crit = CharUtils.CalculateIsCritical(this, AttackType.Melee);
                        if (crit)
                        {
                            damage = (int) Math.Round(damage * this.meleeCriticalDamageMultiplier);

                            Gamesystem.Instance.GamespaceCanvas.AddMessage(targetEntity.GetPosition(), "Critical!", 1f);
                        }

                        targetEntity.ReceiveDamage(damage, this, this.canDealCorpseDamage);
                        OnDealDamage(targetEntity, damage);
                    }

                    this.OnAttack(targetEntity, damage);
                }
            }
        }

        public void OnAttack(Entity target, int damage)
        {
            if (Ai != null)
            {
                this.Ai.OnAttack(this, target, damage);
            }
        }

        public virtual void OnDealDamage(Entity targetEntity, int damage)
        {

        }

        public void SetSpeed(float maxSpeed)
        {
            if (aiPath != null)
            {
                aiPath.maxSpeed = maxSpeed;
            }
            if (zombiePath != null)
            {
                zombiePath.maxSpeed = maxSpeed;
            }
            if (aiPathLerp != null)
            {
                aiPathLerp.speed = maxSpeed;
            }
        }

        public void DisableMovement()
        {
            if (aiPath != null)
            {
                aiPath.maxSpeed = 0;
                //aiPath.enabled = false;
                //animator.enabled = false;
                /*aiPath.canMove = false;
                aiPath.enableRotation = false;*/
            }

            if (zombiePath != null)
            {
                zombiePath.maxSpeed = 0;
            }
            if (aiPathLerp != null)
            {
                aiPathLerp.speed = 0;
                /*aiPathLerp.enabled = false;
                animator.enabled = false;
                aiPathLerp.canMove = false;
                aiPathLerp.enableRotation = false;*/
            }
        }

        public float GetSpeed()
        {
            if (aiPath != null)
            {
                return aiPath.maxSpeed;
            }

            if (zombiePath != null)
            {
                return zombiePath.maxSpeed;
            }
            if (aiPathLerp != null)
            {
                return aiPathLerp.speed;
            }

            return 0f;
        }

        public void SetPath(Path p, bool forceNow=false)
        {
            pathToFind = p;
            resetPath = p == null;
            forceFindPathNow = forceNow;
        }

        public void SetMoveTarget(Vector3? target, bool forceNow=false)
        {
            //Debug.Log("set move target");

            if (target.HasValue)
            {
                pathToFind = ABPath.Construct(GetPosition(), target.Value, null);
                forceFindPathNow = forceNow;
                resetPath = false;
            }
            else
            {
                pathToFind = null;
                resetPath = true;
            }
        }

        public override void Update()
        {
            base.Update();

            if (Ai != null)
            {
                Ai.OnUpdate(this);
            }

            if (seeker != null)
            {
                if (currentPath == null // no path following now
                    || Time.time > nextPathSeekTime // its time to repath
                    || resetPath // we want to abort the path
                    || forceFindPathNow) // we force change path
                {
                    forceFindPathNow = false;

                    if (resetPath) // we want to reset the path
                    {
                        zombiePath.SetPath(null);
                        currentPath = null;
                        resetPath = false;
                        wandering = false;
                    }
                    else if (pathToFind != null) // we have a new path to find
                    {
                        nextPathSeekTime = Time.time + seekPathPeriod;

                        currentPath = pathToFind;
                        zombiePath.SetPath(pathToFind);
                        pathToFind = null;
                    }
                }

                /*if (pathToFind != null)
                {
                    if (!calculatingPath)
                    {
                        calculatingPath = true;
                        seeker.StartPath(pathToFind, OnCustomPathComplete);
                    }
                }
                else if (MoveTarget != null)
                {
                    if ((!calculatingPath || Time.time > nextPathSeekTime))
                    {
                        nextPathSeekTime += seekPathPeriod;
                        calculatingPath = true;
                        //zombiePath.SetPath(ABPath.Construct(GetPosition(), MoveTarget.Value, OnPathComplete));
                        seeker.StartPath(GetPosition(), MoveTarget.Value, OnPathComplete);
                    }
                }*/
            }

            if (animator != null)
            {
                if (isCurrentlyAttacking)
                {
                    animator.speed = 1f;
                }
                else
                {
                    if (zombiePath != null && HasMoveTarget())
                    {
                        if (zombiePath.velocity.sqrMagnitude <= 0.01)
                        {
                            animator.SetFloat("MovementSpeed", 0);
                            animator.speed = 0;
                        }
                        else
                        {
                            animator.SetFloat("MovementSpeed", GetSpeed());
                            animator.speed = Mathf.Max(0.6f, zombiePath.velocity.magnitude);
                        }
                    }
                    else
                    {
                        animator.SetFloat("MovementSpeed", 0);
                        animator.speed = 1;
                    }
                }
            }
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
                    isCurrentlyAttacking = false;
                    animator.ResetTrigger("MeleeAttack");
                    break;
            }
        }

        public bool HasMoveTarget()
        {
            return pathToFind != null || currentPath != null;
        }

        public void SetAttackTarget(Entity target)
        {
            if (AttackTarget != null)
            {
                AttackTarget.attackers.Remove(this);
            }

            AttackTarget = target;

            if (AttackTarget != null)
            {
                AttackTarget.attackers.Add(this);
            }
        }

        public void OnTargetReached()
        {
            if (Ai != null)
            {
                Ai.OnDestinationReached(this);
            }

            currentPath = null;
        }

        public void SetMovementAutorotation(bool value)
        {
            if (aiPath != null)
            {
                this.aiPath.enableRotation = value;
            }
            if (zombiePath != null)
            {
                this.zombiePath.enableRotation = value;
            }
            if (aiPathLerp != null)
            {
                this.aiPathLerp.enableRotation = value;
            }
        }

        public override void DrawContextMenuActions()
        {
            base.DrawContextMenuActions();

            if (GUILayout.Button("Kill"))
            {
                this.ReceiveDamage(1000000, null, false);
                OnContextMenuAction();
            }

            if (GUILayout.Button("Delete"))
            {
                DeleteMe();
                OnContextMenuAction();
            }

            StringBuilder sb = new StringBuilder();

            foreach (var kp in Ai.AggressionPoints)
            {
                sb.AppendLine(kp.Key.name + ": " + kp.Value);
            }

            GUILayout.TextArea(sb.ToString());
        }

        public virtual void AddAggression(Entity target, int points, int firstAddPoints, int? maxAggro=null)
        {
            if (this.Ai != null)
            {
                this.Ai.AddAggression(target, points, firstAddPoints, maxAggro);
            }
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
            isMeleeAttacking = val;

            if (rvoController != null)
            {
                //rvoController.locked = val;
            }
        }

        public virtual void RefreshWork()
        {

        }

        public virtual void SetWandering(bool val)
        {
            wandering = val;
        }
    }
}
