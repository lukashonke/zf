using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data.Ai;
using Assets._ProjectGama.Scripts.Data.Ai.Activities;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Actions;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using DarkTonic.MasterAudio;
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Characters
{
    /// <summary>
    /// represents an entity that can is controlled by player - worker or soldier
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public abstract class Player : Character
    {
        [HideInInspector][FoldoutGroup("References")]public StatusbarData stressBar;
        [HideInInspector][FoldoutGroup("References")]public StatusbarData meleeBar;

        [SoundGroup][FoldoutGroup("Sounds")] public string onSelectedSound;
        [SoundGroup][FoldoutGroup("Sounds")] public string onOrderSound;

        [JsonProperty][FoldoutGroup("AI")][Tooltip("Chance to panic per single zombie seen")] 
        public SoldierMentalStatus mentalStatus;

        [JsonProperty][FoldoutGroup("AI")][Tooltip("Chance to panic per single zombie seen")] 
        public float panicChancePerSingleZombie = 5f;

        [JsonProperty][FoldoutGroup("AI")][Tooltip("Chance to fast retreat if enemy is too close")] 
        public float fastRetreatChance = 100f;

        [JsonProperty][FoldoutGroup("AI")][Tooltip("distance between soldier and his attack target when soldier will start retreating (he will slowly walk backwards, still shooting at target)")] 
        public float retreatDistance = 3;

        [JsonProperty][FoldoutGroup("AI")][Tooltip("distance between soldier and his attack target when soldier will start retreating QUICKLY (means he will turn around and run away)")] 
        public float fastRetreatDistance = 1.5f;

        [JsonProperty][FoldoutGroup("AI")][Tooltip("if panic is triggered, how long will it last")] 
        public float panicDuration = 10f;

        [JsonProperty][FoldoutGroup("AI")][Tooltip("how long does a fast retreat (run away) take")] 
        public float fastRetreatDuration = 3f;

        [JsonProperty][FoldoutGroup("AI")][Tooltip("how long does a retreat take")] 
        public float retreatDuration = 0f;

        [JsonProperty][FoldoutGroup("AI")][Tooltip("Max distance in which this worker can still closely interract with something.")] 
        public float interractionDistance = 0.5f;

        [JsonProperty] [FoldoutGroup("AI")] [Tooltip("The soldier is ordered to retreat if zombie gets too close.")]
        public bool isAllowingRetreat = true;

        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Melee")][Tooltip("How often can melee attack.")] 
        public float meleeAttackInterval = 5f;

        [JsonProperty][FoldoutGroup("Main")][Tooltip("Daily cost of this soldier, in money.")] 
        public int dailyWage = 0;

        [JsonProperty] [FoldoutGroup("Main")] [Tooltip("Daily ammount of food eaten.")]
        public int foodConsumed = 1;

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

        [JsonProperty] [Tooltip("TODO")]
        public float delayToResurrectZombie = 5f;

        [FoldoutGroup("AI")][Tooltip("TODO")]
        public bool fleeTowardsSafeZone = false;

        [FoldoutGroup("Obsolete")][Tooltip("TODO")]
        public bool usesBed = false;
        [FoldoutGroup("Obsolete")][Tooltip("TODO")]
        public Bed assignedBed;
        [FoldoutGroup("Obsolete")][Tooltip("TODO")]
        public long assignedBedId;

        [FoldoutGroup("Obsolete")][Tooltip("TODO")]
        public bool isUnhappy;
        [FoldoutGroup("Health")][Tooltip("TODO")]
        public int regenerateHpAmount = 1;
        [FoldoutGroup("Health")][Tooltip("TODO")]
        public float regenerateHpInterval = 1f;

        [FoldoutGroup("Movement")][Tooltip("TODO")]
        public float happinessMovementMul = 1f;

        [FoldoutGroup("Health")][Tooltip("TODO")]
        public float regenerateHpDelaySinceSeenZombie = 5f;
        private float nextRegenerateHp = 0;

        [FoldoutGroup("Obsolete")][Tooltip("TODO")]
        public int daysNotPaid = 0;
        [FoldoutGroup("Obsolete")][Tooltip("TODO")]
        public int daysNotFed = 0;

        [FoldoutGroup("Obsolete")][Tooltip("TODO")]
        public int timeWillBePaidAndFed = 0;
        [FoldoutGroup("Obsolete")][Tooltip("TODO")]
        public int payAndFeedIntervalGameSeconds = 86400;

        [FoldoutGroup("Obsolete")][Tooltip("TODO")]
        public float noBedApplyPenaltyDelaySeconds = 600f;

        private float nextApplyNoBedPenalty = 0;

        private bool visualiseOrderCoroutineRunning = false;
        protected bool visualiseOrder;

        public override void Awake()
        {
            base.Awake();

            timeWillBePaidAndFed = (int) (Gamesystem.Instance.DayNightManager.GetTimeInGameSeconds() + payAndFeedIntervalGameSeconds);
        }

        public override void Start()
        {
            base.Start();

            if (statusbar != null)
            {
                stressBar = statusbar.LoadBar(StatusbarTypes.Stress, false);
                meleeBar = statusbar.LoadBar(StatusbarTypes.MeleeBar, false);
            }

            Gamestatus.Instance.OnPlayersChange();

            if (usesBed)
            {
                TryToFindBed();

                if (assignedBed == null)
                {
                    nextApplyNoBedPenalty = Time.time + noBedApplyPenaltyDelaySeconds;
                }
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

        /// <summary>
        /// stop All activities of type Work
        /// </summary>
        public void StopWorkActivities()
        {
            foreach (var activity in activities.Where(a => a.GetActivityType() == ActivityType.Work))
            {
                activity.Terminate();
            }
        }

        /// <summary>
        /// stops All activities
        /// </summary>
        public void StopActivities()
        {
            foreach (var activity in activities)
            {
                activity.Terminate();
            }
        }

        /// <summary>
        /// sets the specified Activity as the new activity of this entity and stops all previous activities
        /// </summary>
        public void SetMainActivity(Activity a)
        {
            StopActivities();
            ((PlayerAi)this.Ai).AddActivity(this, a);
        }

        /// <summary>
        /// sets the specified Activity as the new activity of this entity and stops all previous activities of type Work
        /// </summary>
        public void SetMainWorkActivity(Activity a)
        {
            StopWorkActivities();
            ((PlayerAi)this.Ai).AddActivity(this, a);
        }

        /// <summary>
        /// adds (and starts) activity to this entity
        /// </summary>
        public void AddActivity(Activity a)
        {
            ((PlayerAi)this.Ai).AddActivity(this, a);
        }

        /// <summary>
        /// returns true if player has an activity of type 't'
        /// </summary>
        public bool HasActivity(Type t)
        {
            //TODO optimize
            return this.activities.Any(a => a.GetType() == t);
        }

        /// <summary>
        /// stops activity(s) of type if player has that activity
        /// </summary>
        public void StopActivity(Type t)
        {
            foreach (var activity in activities.Where(a => a.GetType() == t))
            {
                activity.Terminate();
            }
        }

        /// <summary>
        /// returns activity of type 't' or null if entity does not have this activity
        /// </summary>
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

        /// <summary>
        /// sets mental status of soldier and updates according stats.
        /// Eg of status: Retreat, FastRetreat (sprint away), Panic,...
        /// </summary>
        public virtual void SetMentalStatus(SoldierMentalStatus status)
        {
            if (isAlive)
            {
                this.mentalStatus = status;

                OnMentalStatusChange(status);
            }
        }

        /// <summary>
        /// updates stats according to new mental status
        /// </summary>
        protected virtual void OnMentalStatusChange(SoldierMentalStatus status)
        {
            if (status == SoldierMentalStatus.Panic)
            {
                currentMovementSpeedAdd = 0.25f;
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
            else if (status == SoldierMentalStatus.Retreat)
            {
                currentMovementSpeedAdd = -0.25f;
                RecalculateMovementSpeed();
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

        /// <summary>
        /// turns of 'Flashlight' object of player - used in night
        /// </summary>
        public void SetFlashlightEnabled(bool enabled)
        {
            foreach (Transform o in gameObject.transform)
            {
                if (o.gameObject.name == "Flashlight")
                {
                    o.gameObject.SetActive(enabled);
                    break;
                }
            }
        }

        public override void OnDie(Entity killer)
        {
            base.OnDie(killer);

            if (!usesBed)
            {
                Invoke("ResurrectSoldierAsZombie", delayToResurrectZombie);
            }

            UnassignBed();

            Gamestatus.Instance.OnPlayersChange();
        }

        public override void DeleteMe()
        {
            base.DeleteMe();

            Gamestatus.Instance.OnPlayersChange();
        }

        public void ResurrectSoldierAsZombie()
        {
            if (!isAlive && carriedBy == null)
            {
                Gamesystem.CreateObject(Gamesystem.References.zombiePrefab, GetPosition(), transform.rotation, true);

                DeleteMe();
            }
        }

        public override bool IsClaimingPath()
        {
            return true;
        }

        public override void OnDay()
        {
            base.OnDay();

            /*if (GetComponent<LightCollider2D>() != null)
                GetComponent<LightCollider2D>().enabled = false;*/
            //SetFlashlightEnabled(false);
        }

        public override void OnNight()
        {
            base.OnNight();

            /*if (GetComponent<LightCollider2D>() != null)
                GetComponent<LightCollider2D>().enabled = true;*/
            //SetFlashlightEnabled(true);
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

        /// <summary>
        /// called when player right clicks and issues an order to a selected Player.
        /// Used to handle actions when clicked specific objects (such as when clicked at tree, order player to chop it down)
        /// </summary>
        /// <returns>true if order was handled by this method and no further action should be done to handle the order, otherwise false</returns>
        public virtual bool OnGoToOrder(Vector3 goToPosition)
        {
            return false;
        }

        /// <summary>
        /// temporarily pauses all activities. Means Update method of activites will not be called.
        /// Activites can resume later.
        /// </summary>
        public virtual void PauseActivities(bool val)
        {
            this.isPausingActivities = val;

            if (val)
            {   
                SetMoveTarget(null, true);
            }
        }

        /// <summary>
        /// pay resources required for this soldier every day
        /// </summary>
        public virtual bool PayDailyWage(bool updateDaysNotPaid)
        {
            if (dailyWage <= 0) return true;
            if (!Gamestatus.Instance.Pay(dailyWage, false))
            {
                if (updateDaysNotPaid)
                {
                    daysNotPaid++;
                }
                return false;
            }
            else
            {
                if (updateDaysNotPaid)
                {
                    daysNotPaid = 0;
                }
                return true;
            }
        }

        public virtual bool Feed(bool updateDaysNotFed)
        {
            if (foodConsumed == 0)
            {
                return true;
            }

            if (!Gamestatus.Instance.Pay(foodConsumed, false, GameResource.Food))
            {
                if (updateDaysNotFed)
                {
                    daysNotFed++;
                }
                return false;
            }
            else
            {
                if (updateDaysNotFed)
                { 
                    daysNotFed = 0;
                }
                return true;
            }
        }
        
        public void AbortPlayerMoveOrderIfAny()
        {
            if (GetCurrentPath() != null && GetCurrentPathType() == MovementPathType.PlayerOrder)
            {
                StopMovement();
            }
        }

        public void OnManualOrder()
        {
            AbortPlayerMoveOrderIfAny();
        }

        public override void PlayOnSelectedSound()
        {
            PlaySound(onSelectedSound);
        }

        public virtual void PlayOrderSound()
        {
            PlaySound(onOrderSound);
        }

        public override bool CanRegisterDeadBodyForBlockedPath()
        {
            return true;
        }

        public override bool CanWork()
        {
            if (this is Worker worker)
            {
                if (worker.isCurrentlyGettingAwayFromDangerousArea) return false;
            }

            return attackTarget == null && mentalStatus == SoldierMentalStatus.None && !isRooted;
        }

        public void TryToFindBed()
        {
            var bed = Gamestatus.Instance.FindFreeBed();
            if (bed != null)
            {
                bed.assignedPlayers.Add(this);
                assignedBed = bed;
            }
        }

        public void UnassignBed()
        {
            if (assignedBed != null)
            {
                assignedBed.assignedPlayers.Remove(this);
                assignedBed = null;
                nextApplyNoBedPenalty = Time.time + noBedApplyPenaltyDelaySeconds;
            }
        }

        public virtual void CheckHasRequirements()
        {
            if (Gamesystem.Instance.DayNightManager.GetTimeInGameSeconds() >= timeWillBePaidAndFed)
            {
                timeWillBePaidAndFed = (int) (Gamesystem.Instance.DayNightManager.GetTimeInGameSeconds() + payAndFeedIntervalGameSeconds);

                PayDailyWage(true);
                Feed(true);
                return;
            }

            if (daysNotFed > 0 || daysNotPaid > 0)
            {
                if (daysNotFed > 0)
                {
                    if(Feed(false))
                    {
                        daysNotFed = 0;
                    }
                }

                if (daysNotPaid > 0)
                {
                    if (PayDailyWage(false))
                    {
                        daysNotPaid = 0;
                    }
                }

                if (daysNotFed > 0 || daysNotPaid > 0)
                {
                    SetUnhappy(true);
                }
                else
                {
                    SetUnhappy(false);
                }
            }
            else 
            {
                SetUnhappy(false);
            }
        }

        public override float GetHappinessMovementMul()
        {
            return happinessMovementMul;
        }

        public virtual void SetUnhappy(bool b)
        {
            isUnhappy = b;

            if (isUnhappy)
            {
                //happinessMovementMul = 0.75f;
                RecalculateMovementSpeed();
            }
            else
            {
                //happinessMovementMul = 1f;
                RecalculateMovementSpeed();
            }
        }

        public bool CanRegenerateHp()
        {
            if (attackTarget != null)
            {
                nextRegenerateHp = Time.time + regenerateHpDelaySinceSeenZombie;
                return false;
            }

            //TODO make better
            return !isUnhappy && attackTarget == null && nextRegenerateHp < Time.time;
        }

        public void RegenerateHp()
        {
            if (hp < maxHp)
            {
                hp += regenerateHpAmount;
                if (hp > maxHp)
                {
                    hp = maxHp;
                }

                if (healthbar != null)
                {
                    healthbar.SetHp(hp);
                    healthbar.SetArmor(armor);
                }
            }
        }

        public virtual bool CanAutomaticallyRetreat()
        {
            return isAllowingRetreat && !HasPathOfType(MovementPathType.PlayerOrder);
        }

        private IEnumerator VisualiseOrderCoroutine()
        {
            visualiseOrderCoroutineRunning = true;

            while (visualiseOrder)
            {
                VisualiseOrderTick();

                yield return null;
            }

            DeleteOrderVisualisers();

            visualiseOrderCoroutineRunning = false;
        }

        public virtual void DeleteOrderVisualisers()
        {
            if (movementPathVisualiser != null)
            {
                Destroy(movementPathVisualiser);
            }
        }

        public GameObject movementPathVisualiser;

        protected virtual void VisualiseOrderTick()
        {
            if (HasPathOfType(MovementPathType.PlayerOrder) && moveTargetPosition.HasValue && IsSelectedByPlayer)
            {
                if (movementPathVisualiser == null)
                {
                    movementPathVisualiser = Instantiate(Gamesystem.References.moveToIndicator, moveTargetPosition.Value, Quaternion.identity);
                }
                else
                {
                    movementPathVisualiser.transform.position = moveTargetPosition.Value;
                }
            }
            else if (movementPathVisualiser != null)
            {
                Destroy(movementPathVisualiser);
            }
        }

        public virtual bool HasOrdersToVisualize()
        {
            return HasPathOfType(MovementPathType.PlayerOrder);
        }

        public virtual void UpdateOrderVisualization()
        {
            if (HasOrdersToVisualize())
            {
                visualiseOrder = true;
            }
            else
            {
                visualiseOrder = false;
            }

            if (visualiseOrder && !visualiseOrderCoroutineRunning)
            {
                StartCoroutine(VisualiseOrderCoroutine());
            }
        }
        
        public override bool CanWalkOnWalls()
        {
            return true;
        }
        
        private static void OnStop(List<Entity> obj, int val)
        {
            foreach (Player soldier in obj.Where(o => o is Player))
            {
                soldier.StopMovement();
            }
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
                        preferedSlotIndex = 0,
                        defaultLabel = "Stop Movement [S]",
                        onClick = OnStop,
                        icon = Gamesystem.References.orderStopIcon
                    },
                };
            }

            return actions.ToList();
        }
    }
}
