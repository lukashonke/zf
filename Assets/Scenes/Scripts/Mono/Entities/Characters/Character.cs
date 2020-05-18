using System;
using System.Linq;
using System.Threading;
using Assets.Scenes.Scripts.Data;
using Assets.Scenes.Scripts.Data.Ai;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono.Movement;
using Pathfinding;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Scenes.Scripts.Mono.Entities.Characters
{
    public abstract class Character : Entity
    {
        [SerializeField] 
        protected BaseAi Ai;

        public Animator animator;

        public CustomAiPath aiPath;

        public GameObject[] bloodPrefabs;

        public float attackDistance = 0.5f;
        public bool isAttacking = false;
        public int meleeDamage = 1;

        private bool calculatingPath = false;
        private float nextActionTime = 0f;
        private float period = 0.5f;

        private GameObject meleeAttackTarget;

        public Character()
        {
            
        }

        public override void Start()
        {
            base.Start();
            Ai.OnStart(this);

            var healthbar = this.gameObject.GetComponent<Healthbar>();
            if (healthbar != null)
            {
                healthbar.curHealth = Hp;
                healthbar.maxHealth = Hp;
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

        public override void DealDamage(int damage, Entity dealer)
        {
            base.DealDamage(damage, dealer);

            var healthbar = this.gameObject.GetComponent<Healthbar>();
            if (healthbar != null)
            {
                healthbar.curHealth = Hp;
            }

            if (!isAlive)
            {
                this.GetComponent<CustomAiPath>().maxSpeed = 0;
            }
            else
            {
                DoBleed(dealer.GetPosition());
            }
        }

        public void DoBleed(Vector3 position)
        {
            if (bloodPrefabs == null && bloodPrefabs.Length > 0) return;

            var bloodPrefab = bloodPrefabs[Random.Range(0, bloodPrefabs.Length - 1)];

            var blood = Instantiate(bloodPrefab, position, Quaternion.Euler(270, 0, 0));

            GameObject.Destroy(blood, Random.Range(30f, 60f));
        }

        public override void FixedUpdate()
        {
            if (Ai != null && Ai.MoveTarget != null)
            {
                Seeker seeker = GetComponent<Seeker>();

                if (seeker != null && !calculatingPath || Time.time > nextActionTime)
                {
                    nextActionTime += period;
                    calculatingPath = true;
                    seeker.StartPath(transform.position, Ai.MoveTarget.Value, OnPathComplete);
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

        public void MeleeAttackHit()
        {
            if (isAttacking && meleeAttackTarget != null)
            {
                var targetEntity = meleeAttackTarget.GetEntity();
                if (targetEntity != null)
                {
                    var dist = Utils.Utils.Dist(this.GetPosition(), targetEntity.GetPosition());

                    if (dist <= attackDistance)
                    {
                        targetEntity.DealDamage(meleeDamage, this);
                    }
                }
            }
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

            nextActionTime = 0f;

            this.Ai.MoveTarget = target;
        }

        public void OnPathComplete(Path p) 
        {
            SetIsMoving(true, aiPath.maxSpeed);
        }

        public void OnTargetReached()
        {
            calculatingPath = false;

            SetIsMoving(false, 0f);
        }
    }
}
