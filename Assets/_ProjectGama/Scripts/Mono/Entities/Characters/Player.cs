using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data.Ai;
using Assets._ProjectGama.Scripts.Data.Ai.Activities;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Characters
{
    /// <summary>
    /// represents an entity that can is controlled by player - worker or soldier
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public class Player : Character
    {
        [HideInInspector][FoldoutGroup("References")]public StatusbarData stressBar;
        [HideInInspector][FoldoutGroup("References")]public StatusbarData meleeBar;

        [JsonProperty][FoldoutGroup("AI")][Tooltip("Chance to panic per single zombie seen")] 
        public SoldierMentalStatus mentalStatus;

        [JsonProperty][FoldoutGroup("AI")][Tooltip("Chance to panic per single zombie seen")] 
        public float panicChancePerSingleZombie = 5f;

        [JsonProperty][FoldoutGroup("AI")][Tooltip("Chance to fast retreat if enemy is too close")] 
        public float fastRetreatChance = 100f;

        [JsonProperty][FoldoutGroup("AI")][Tooltip("Max distance in which this worker can still closely interract with something.")] 
        public float interractionDistance = 0.5f;

        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Melee")][Tooltip("How often can melee attack.")] 
        public float meleeAttackInterval = 5f;

        [JsonProperty][FoldoutGroup("Main")][Tooltip("Daily cost of this soldier, in money.")] 
        public int dailyWage = 1000;

        [JsonProperty][FoldoutGroup("AI")][Tooltip("How often is Update() method called in activites.")] 
        public float activityUpdateInterval = .5f;

        [JsonProperty][FoldoutGroup("AI")][Tooltip("List of activities running on this entity.")] 
        public List<Activity> activities = new List<Activity>();

        [JsonProperty][FoldoutGroup("AI")][Tooltip("If true, activities are currently paused and not running.")] 
        public bool isPausingActivities = false;

        [HideInInspector][Tooltip("Time when next melee attack will be possible.")] 
        public float nextMeleeAttackTime = 0f;
        [HideInInspector][Tooltip("If melee attack status bar is shown.")] 
        public bool meleeBarShown = false;

        public override void Awake()
        {
            base.Awake();
        }

        public override void Start()
        {
            base.Start();

            if (statusbar != null)
            {
                stressBar = statusbar.LoadBar(StatusbarTypes.Stress, false);
                meleeBar = statusbar.LoadBar(StatusbarTypes.MeleeReload, false);
            }
        }

        public override void Update()
        {
            base.Update();

            if (meleeBarShown)
            {
                if (!meleeBar.shown)
                {
                    meleeBar.show = true;
                    meleeBar.maxValue = (int) (meleeAttackInterval * 1000);
                    meleeBar.value = 0;
                }

                meleeBar.value += (int) (Time.deltaTime * 1000);

                if (meleeBar.value >= meleeBar.maxValue)
                {
                    meleeBar.show = false;
                    meleeBarShown = false;
                }

                statusbar.Recalculate(meleeBar);
            }
        }

        public void StopWork()
        {
            foreach (var activity in activities.Where(a => a.GetActivityType() == ActivityType.Work))
            {
                activity.Terminate();
            }
        }

        public void SetMainActivity(Activity a)
        {
            StopWork();
            ((PlayerAi)this.Ai).AddActivity(this, a);
        }

        public void AddActivity(Activity a)
        {
            ((PlayerAi)this.Ai).AddActivity(this, a);
        }

        public bool HasActivity(Type t)
        {
            //TODO optimize
            return this.activities.Any(a => a.GetType() == t);
        }

        public Activity GetActivity(Type t)
        {
            //TODO optimize
            return this.activities.FirstOrDefault(a => a.GetType() == t);
        }

        public bool HasCombatActivity()
        {
            return this.activities.Any(a => a.GetActivityType() == ActivityType.Combat);
        }

        public bool HasWorkActivity()
        {
            return this.activities.Any(a => a.GetActivityType() == ActivityType.Work);
        }

        public override void OnCollisionEnter2D(Collision2D collision)
        {
            base.OnCollisionEnter2D(collision);

            var colliderGo = collision.gameObject;

            if (colliderGo != null)
            {
                var colliderEntity = colliderGo.GetEntity();
                if (colliderEntity != null)
                {
                    if (colliderEntity is Door door)
                    {
                        if (!door.opened)
                        {
                            door.Open();
                        }
                    }
                }
            }
        }

        public void SetSoldierStatus(SoldierMentalStatus status)
        {
            if (isAlive)
            {
                this.mentalStatus = status;

                OnMentalStatusChange(status);
            }
        }

        public virtual void OnMentalStatusChange(SoldierMentalStatus status)
        {
            if (status == SoldierMentalStatus.Panic)
            {
                currentMovementSpeedAdd = 0.6f;
                RecalculateMovementSpeed();

                if (stressBar != null)
                {
                    stressBar.maxValue = 1000;
                    stressBar.value = 1000;
                    stressBar.show = true;
                    statusbar.Recalculate(stressBar);
                }
            }
            else if (status == SoldierMentalStatus.FastRetreat)
            {
                currentMovementSpeedAdd = 0.5f;
                RecalculateMovementSpeed();

                if (stressBar != null)
                {
                    stressBar.maxValue = 0;
                    stressBar.value = 0;
                    stressBar.show = false;
                    statusbar.Recalculate(stressBar);
                }
            }
            else
            {
                currentMovementSpeedAdd = 0;
                RecalculateMovementSpeed();

                if (stressBar != null)
                {
                    stressBar.maxValue = 0;
                    stressBar.value = 0;
                    stressBar.show = false;
                    statusbar.Recalculate(stressBar);
                }
            }
        }

        public void SetFlashlight(bool val)
        {
            foreach (Transform o in gameObject.transform)
            {
                if (o.gameObject.name == "Flashlight")
                {
                    o.gameObject.SetActive(val);
                    break;
                }
            }
        }

        public override bool IsClaimingPath()
        {
            return true;
        }

        public override void RegisterObject(GameObject prefab)
        {
            Gamesystem.Instance.GameobjectHolder.players.Add(this);
        }

        public override void UnregisterObject()
        {
            Gamesystem.Instance.GameobjectHolder.players.Remove(this);
        }

        public override void OnDay()
        {
            base.OnDay();

            GetComponent<LightingCollider2D>().enabled = true;
            SetFlashlight(false);
        }

        public override void OnNight()
        {
            base.OnNight();

            GetComponent<LightingCollider2D>().enabled = true;
            SetFlashlight(true);
        }

        public override void SaveReferences()
        {
            base.SaveReferences();

            if (activities != null)
            {
                foreach (Activity activity in activities)
                {
                    activity.SaveReferences(this);
                }
            }
        }

        public override void RestoreReferences()
        {
            base.RestoreReferences();

            RecalculateMovementSpeed();

            if (activities != null)
            {
                foreach (Activity activity in activities)
                {
                    activity.RestoreReferences(this);
                    activity.OnStart(this);
                }

                ((PlayerAi)Ai).LoadActivities(this);
            }
        }

        public virtual bool OnGoToOrder(Vector3 goToPosition)
        {
            return false;
        }

        public virtual void PauseActivities(bool val)
        {
            this.isPausingActivities = val;

            if (val)
            {
                SetMoveTarget(null, true);
            }
        }

        public virtual void PayDailyWage()
        {
            Gamestatus.Instance.Pay(dailyWage, true);
        }

        public virtual void OnRetreat(bool panic)
        {

        }

        public override bool CanRegisterDeadBody()
        {
            return true;
        }
    }
}
