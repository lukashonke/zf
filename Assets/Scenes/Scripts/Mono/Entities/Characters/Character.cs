using System;
using System.Linq;
using System.Text;
using System.Threading;
using Assets.Scenes.Scripts.Data;
using Assets.Scenes.Scripts.Data.Ai;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono.Movement;
using Assets.Scenes.Scripts.Util;
using Pathfinding;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Scenes.Scripts.Mono.Entities.Characters
{
    public abstract class Character : Entity
    {
        #region references 

        [SerializeField] protected BaseAi Ai;
        public Animator animator;
        public CustomAiPath aiPath;
        public GameObject[] bloodPrefabs;
        public Seeker seeker;

        public Path currentPath;

        #endregion
        #region configurables

        public float attackDistance = 0.5f;
        public bool isAttacking = false;
        public int meleeDamage = 1;
        public float seekPathPeriod = 0.5f;
        public int rotationSpeed = 10;
        public bool canDealCorpseDamage = false;

        // max = 1000%
        public int criticalHitChance = 100;
        public float criticalDamageMultiplier = 10;

        #endregion

        #region privates

        private bool calculatingPath = false;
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
        }

        public override void Start()
        {
            base.Start();
            Ai.OnStart(this);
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
        }

        public override void DealDamage(int damage, Entity dealer, bool dealCorpseDamage)
        {
            base.DealDamage(damage, dealer, dealCorpseDamage);

            if (!isAlive)
            {
                if (aiPath != null)
                {
                    aiPath.maxSpeed = 0;
                }
            }
            else
            {
                if (dealer != null)
                {
                    DoBleed(dealer.GetPosition());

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
            if (rotationTarget != null)
            {
                Quaternion newRotation = Quaternion.LookRotation(GetPosition() - rotationTarget.Value, Vector3.forward);
                newRotation.x = 0;
                newRotation.y = 0;

                var nextRotation = Quaternion.RotateTowards(this.transform.rotation, newRotation, rotationSpeed);

                SetRotation(nextRotation);
            }

            if (Ai != null && Ai.MoveTarget != null)
            {
                if (seeker != null && (!calculatingPath || Time.time > nextPathSeekTime))
                {
                    nextPathSeekTime += seekPathPeriod;
                    calculatingPath = true;
                    seeker.StartPath(GetPosition(), Ai.MoveTarget.Value, OnPathComplete);
                }
            }
        }

        public void BeginMeleeAttack(GameObject target)
        {
            if (!isAttacking)
            {
                isAttacking = true;
                meleeAttackTarget = target;
                animator.SetTrigger("MeleeAttack");
            }
        }

        public virtual void MeleeAttackHit()
        {
            if (isAttacking && meleeAttackTarget != null)
            {
                var targetEntity = meleeAttackTarget.GetEntity();
                if (targetEntity != null)
                {
                    var dist = Utils.Dist(this.GetPosition(), targetEntity.GetBoundsPosition(this.GetPosition()));

                    int dealtDamage = 0;

                    if (dist <= attackDistance)
                    {
                        targetEntity.DealDamage(meleeDamage, this, this.canDealCorpseDamage);
                        OnDealDamage(targetEntity, meleeDamage);
                        dealtDamage = meleeDamage;
                    }

                    this.Ai.OnAttack(this, targetEntity, dealtDamage);
                }
            }
        }

        public virtual void OnDealDamage(Entity targetEntity, int damage)
        {

        }

        public void SetSpeed(float maxSpeed)
        {
            gameObject.GetComponent<CustomAiPath>().maxSpeed = maxSpeed;
        }

        public override void Update()
        {
            base.Update();

            Ai.OnUpdate(this);
        }

        public void SetIsMoving(bool isMoving, float speed)
        {
            if (animator != null)
            {
                if (isMoving)
                {
                    animator.SetFloat("MovementSpeed", speed);
                }
                else
                {
                    animator.SetFloat("MovementSpeed", 0f);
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
                    isAttacking = false;
                    animator.ResetTrigger("MeleeAttack");
                    break;
            }
        }

        public void ResetMoveTarget(Vector3 target)
        {
            calculatingPath = false;

            nextPathSeekTime = 0f;

            this.Ai.MoveTarget = target;
        }

        public void OnPathComplete(Path p)
        {
            this.currentPath = p;

            SetIsMoving(true, aiPath.maxSpeed);
        }

        public void OnTargetReached()
        {
            calculatingPath = false;

            Ai.MoveTarget = null;

            SetIsMoving(false, 0f);
        }

        public void SetMovementAutorotation(bool value)
        {
            this.aiPath.enableRotation = value;
        }

        public override void DrawContextMenuActions()
        {
            base.DrawContextMenuActions();

            if (GUILayout.Button("Kill"))
            {
                this.DealDamage(1000000, null, false);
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

        public virtual void AddAggression(Entity attacker, int points, int firstAddPoints, int? maxAggro=0)
        {
            if (this.Ai != null)
            {
                this.Ai.AddAggression(attacker, points, firstAddPoints, maxAggro);
            }
        }
    }
}
