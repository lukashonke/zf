using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Content;
using Assets._ProjectGama.Scripts.Content.Skills;
using Assets._ProjectGama.Scripts.Common.Attributes;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Data.Ai;
using Assets._ProjectGama.Scripts.Data.Ai.Activities;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Actions;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Scriptable;
using Assets._ProjectGama.Scripts.Util;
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
        
        [FoldoutGroup("References")][Sirenix.OdinInspector.ReadOnly]
        public GameObject attackTargetVisualiser;
        
        [FoldoutGroup("References")][ReadOnly]
        public GameObject movementPathVisualiser;

        [SoundGroup][FoldoutGroup("Sounds")] public string onSelectedSound;
        [SoundGroup][FoldoutGroup("Sounds")] public string onOrderSound;

        [JsonProperty][FoldoutGroup("AI")][Tooltip("Chance to panic per single zombie seen")][ReadOnly] 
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
        
        [JsonProperty][FoldoutGroup("AI")][Tooltip("How often is Update() method called in activites.")] 
        public float activityUpdateInterval = .5f;

        [JsonProperty][FoldoutGroup("AI")][Tooltip("List of activities running on this entity.")] 
        public List<Activity> activities = new List<Activity>();
        
        //[HideInInspector]
        public List<PlayerOrder> skillActions;

        [JsonProperty][FoldoutGroup("AI")][Tooltip("If true, activities are currently paused and not running.")][ReadOnly] 
        public bool isPausingActivities = false;

        [HideInInspector][Tooltip("If melee attack status bar is shown.")] 
        public bool meleeBarShown = false;

        [JsonProperty][FoldoutGroup("Health")][Tooltip("TODO")]
        public float delayToResurrectZombie = 5f;

        [FoldoutGroup("AI")][Tooltip("TODO")]
        public bool fleeTowardsSafeZone = false;

        [FoldoutGroup("Obsolete")][Tooltip("TODO")]
        public bool isUnhappy;
        
        [FoldoutGroup("Main")][Tooltip("Sends a notification whenever this player is leveled up.")]
        public bool notifyPlayerWhenLevelUp = false;

        [FoldoutGroup("Movement")][Tooltip("TODO")]
        public float happinessMovementMul = 1f;
        
        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("How many zombies can attack this soldier. If more zombies are attacking this player, other zombies will ignore him.")]
        public int maxAttackers = 10;
        
        /// <summary>The unit's skills by skill id; runtime state, never saved.</summary>
        [NonSerialized][ShowInInspector][FoldoutGroup("Main")][Tooltip("Skill instances with their data")]
        public Dictionary<string, EntitySkill> skillData = new Dictionary<string, EntitySkill>();
        
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Melee")][Tooltip("Upon hitting in melee attack, players movement will be blocked for this duration.")][ShowIf("hasMeleeAttack")]
        public float blockMovementOnMeleeAttackHitDuration;
        
        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("When enemies are closer than this distance, the soldier will auto attack them (go to them and fight them).")]
        public float maxDistanceToAutoAttackEnemy = 5f;

        private bool visualiseOrderCoroutineRunning = false;
        protected bool visualiseOrder;
        
        protected bool fixedAttackTargetByPlayer = false;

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
                meleeBar = statusbar.LoadBar(StatusbarTypes.MeleeBar, false);
            }

            Gamestatus.Instance.RecalculatePlayerPopulation();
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
        
        public void AddSkill(EntitySkill skill, bool rebuildSkills=false)
        {
            if (skillData.ContainsKey(skill.skill.id))
            {
                // already has it 
                return;
            }

            foreach (EntitySkill existingSkill in skillData.Values)
            {
                if (existingSkill.actionGridIndex == skill.actionGridIndex)
                {
                    if (GetCurrentCastingSkill() == existingSkill.skill)
                    {
                        existingSkill.OnCancel(this, CancelType.Force);
                    }
                    
                    skillData.Remove(existingSkill.skill.id);
                    break;
                }
            }
            
            skill.Initialize(this);
            
            skillData.Add(skill.skill.id, skill);
            
            if (rebuildSkills)
            {
                BuildSkills();
            }
        }

        public void BuildSkills()
        {
            if (skillActions == null) skillActions = new List<PlayerOrder>();
            else skillActions.Clear();
            
            foreach (EntitySkill skill in skillData.Values)
            {
                if (!skill.actionGridIndex.HasValue) continue;
                
                var order = new PlayerSkillOrder()
                {
                    skill = skill,
                    preferedSlotIndex = skill.actionGridIndex.Value,
                    icon = skill.skill.defaultIcon ? skill.skill.defaultIcon : Gamesystem.References.genericIcon,
                    defaultLabel = skill.skill.skillName,
                    defaultDescription = $"{skill.skill.description}{System.Environment.NewLine}{System.Environment.NewLine}Shortcut: [{skill.hotkey.GetHotkeyUiName()}]"
                };

                skillActions.Add(order);    
            }
        }

        public EntitySkill GetEntitySkill(SkillDef skill)
        {
            if (skillData.TryGetValue(skill.id, out var entitySkill))
            {
                return entitySkill;
            }

            return null;
        }

        public override void AddXp(int xp)
        {
            if (!canLevelUp) return;
            
            experience += xp;

            while (true)
            {
                var experienceForNextLevel = Gamesystem.Instance.progressSettings.levelUpExperienceRequired[level + 1];

                if (experienceForNextLevel <= experience)
                {
                    LevelUp();
                }
                else
                {
                    break;
                }
            }
        }

        public override void LevelUp(bool silent=false)
        {
            if (!canLevelUp) return;
            
            level ++;

            if (!silent)
            {
                Message("Level up!");
            }

            bool anySkillAdded = false;

            var skillInfo = Gamesystem.Instance.progressSettings.GetProgressInfo(this.prefabId);
            if (skillInfo != null)
            {
                foreach (SkillInfoUnlock skillUnlock in skillInfo.skillUnlocks)
                {
                    if (skillUnlock.levelRequired == this.level)
                    {
                        AddSkill(Gamesystem.Instance.SkillSystem.CreateEntitySkill(this, skillUnlock.skillId, skillUnlock.slot, skillUnlock.hotkey));
                        anySkillAdded = true;
                    }
                }
                
                foreach (var upgradeUnlock in skillInfo.upgradeUnlocks)
                {
                    if (upgradeUnlock.levelRequired == this.level)
                    {
                        //TODO save this somewhere?
                        ContentDatabase.Get<EntityUpgradeDef>(upgradeUnlock.upgradeId).Apply(this);
                    }
                }
            }

            if (anySkillAdded)
            {
                BuildSkills();
                
                if (notifyPlayerWhenLevelUp && !silent)
                {
                    Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Info, Guid.NewGuid().GetHashCode(), $"{GetEntityUiTitle()} leveled up and gained new skill!", $"{GetEntityUiTitle()}'s level is now {level}", 10f, Gamesystem.Instance.visualSettings.GetPrefabIcon(prefabId));
                }
            }
            else
            {
                if (notifyPlayerWhenLevelUp && !silent)
                {
                    Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Info, Guid.NewGuid().GetHashCode(), $"{GetEntityUiTitle()} leveled up!", $"{GetEntityUiTitle()}'s level is now {level}", 10f, Gamesystem.Instance.visualSettings.GetPrefabIcon(prefabId));
                }
            }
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
        public virtual void OnMentalStatusChange(SoldierMentalStatus status)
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

            if (killer != null && killer is Zombie zombie && (zombie.zombieClass.IsZombieType()))
            {
                Invoke("ResurrectSoldierAsZombie", delayToResurrectZombie);
            }

            Gamestatus.Instance.RecalculatePlayerPopulation();
        }

        public override void DeleteMe()
        {
            base.DeleteMe();

            Gamestatus.Instance.RecalculatePlayerPopulation();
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

        public virtual bool CanBeControlledByPlayer()
        {
            return true;
        }

        /// <summary>
        /// called when player right clicks and issues an order to a selected Player.
        /// Used to handle actions when clicked specific objects (such as when clicked at tree, order player to chop it down)
        /// </summary>
        /// <returns>true if order was handled by this method and no further action should be done to handle the order, otherwise false</returns>
        public virtual bool OnGoToOrder(Vector3 goToPosition)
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
                        if (entity is Structure || entity is Trap)
                        {
                            if (!Utils.CheckPosOnSameTileAsMouse(entity, mousePos))
                            {
                                continue;
                            }
                        }
                        
                        if (!this.IsFriendly(entity))
                        {
                            OverriddeAttackTarget(entity);
                            return true;
                        }
                    }
                }
            }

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

        public void AbortPlayerMoveOrderIfAny()
        {
            if (GetCurrentPath() != null)
            {
                var pathType = GetCurrentPathType();
                if (pathType == MovementPathType.PlayerOrder || pathType == MovementPathType.AutoMoveCloser)
                {
                    StopMovement();
                }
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
        
        public override void OnAttack(Entity target, int damage)
        {
            base.OnAttack(target, damage);
            
            //Debug.Log("on attack at " + Time.time);

            if (blockMovementOnMeleeAttackHitDuration > 0)
            {
                SetMovementStoppedDueToMeleeAttack(Time.time + blockMovementOnMeleeAttackHitDuration);
            }
        }

        public override bool CanBurn()
        {
            return true;
        }

        public virtual void CheckHasRequirements()
        {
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

        public override bool CanRegenerateAtCurrentPosition()
        {
            // player regenerates HP only when near Obelisks
            return Gamesystem.Instance.TileNotifier.CanBuildOn(Gamesystem.Instance.StructuresTilemap.WorldToCell(GetPosition()));
        }

        public override bool CanWalkOnWalls()
        {
            return true;
        }
        
        protected void OverriddeAttackTarget(Entity target)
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
        
        public override void OnKill(Entity target)
        {
            base.OnKill(target);

            if (fixedAttackTargetByPlayer && attackTarget != null && target == attackTarget)
            {
                fixedAttackTargetByPlayer = false;
                UpdateOrderVisualization();    
            }
        }
        
        public virtual void DeleteOrderVisualisers()
        {
            if (movementPathVisualiser != null)
            {
                Destroy(movementPathVisualiser);
            }

            if (attackTargetVisualiser != null)
            {
                Destroy(attackTargetVisualiser);
            }
        }
        
        public virtual bool HasOrdersToVisualize()
        {
            return fixedAttackTargetByPlayer || HasPathOfType(MovementPathType.PlayerOrder);
        }
        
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

                if (attackTarget != null)
                {
                    attackTarget.HasKillIndicator = false;
                }
            }
        }

        public void OnHotkeyDown(Hotkeys hotkey)
        {
            if (skillData != null)
            {
                foreach (EntitySkill skill in skillData.Values)
                {
                    if (skill.hotkey == hotkey)
                    {
                        var triggerData = new SkillTriggerData()
                        {

                        };

                        if (skill.CanUse(this, triggerData))
                        {
                            skill.OnTrigger(this, TriggerType.ClickOnSkill, triggerData);
                            //skill.skillUiOrder.RefreshIn(skill.skill.castDuration + skill.skill.reuseDelay + 0.1f);
                        }
                    }
                }
            }
        }
        
        private static void OnStop(List<Entity> obj, int val)
        {
            foreach (Player soldier in obj.Where(o => o is Player))
            {
                soldier.StopMovement();
            }
        }
        
        public override int GetMaxAttackers()
        {
            return maxAttackers;
        }
        
        public bool HasFixedAttackTargetByPlayer()
        {
            return fixedAttackTargetByPlayer;
        }
        
        public virtual float GetMinDistanceToMoveCloserToAttack()
        {
            if (combat.HasMeleeAttack())
            {
                return meleeDistance - meleeDistanceReductionInAttackOrder;
            }
                
            return .5f;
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

            return true;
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
                        defaultLabel = "Stop Movement",
                        defaultDescription = "Shortcut: S",
                        onClick = OnStop,
                        icon = Gamesystem.References.orderStopIcon
                    },
                };
            }

            return actions.ToList();
        }
    }
}
