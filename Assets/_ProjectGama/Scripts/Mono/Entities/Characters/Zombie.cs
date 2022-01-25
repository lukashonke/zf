using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common.Attributes;
using Assets._ProjectGama.Scripts.Data.Ai;
using Assets._ProjectGama.Scripts.Data.Ai.Modules;
using Assets._ProjectGama.Scripts.Data.Ai.Modules.Other;
using Assets._ProjectGama.Scripts.Data.Ai.Modules.Soldiers;
using Assets._ProjectGama.Scripts.Data.Ai.Modules.Zombies;
using Assets._ProjectGama.Scripts.Data.AmmoEffects;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters.Combat;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Assets._ProjectGama.Scripts.Mono.Scenarios;
using Assets._ProjectGama.Scripts.Util;
using DarkTonic.MasterAudio;
using Mono.CSharp;
using Newtonsoft.Json;
using Pathfinding;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Characters
{
    [JsonObject(MemberSerialization.OptIn)]
    public class Zombie : Character
    {
        [FoldoutGroup("References")][HideInInspector]
        public StatusbarData zombieRageBar;

        [SoundGroup][FoldoutGroup("Sounds")] public string onZombieRandomSound;

        [JsonProperty][FoldoutGroup("AI")][Tooltip("How often are AI modules updated. Lower value means more responsive AI.")]
        public float aiUpdateInterval = 0.5f;
        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("Max distance in which other entities can be seen.")]
        public float visibilityRange = 5f;
        [JsonProperty][FoldoutGroup("AI")][Tooltip("All historically hated entities are continously 'forgotten' by decreasing their hatred value. This interval specifies how often is hatred reduced. Lower value means if forgets hated objects more quickly.")]
        public float aggressionReduceInterval = 3f;

        [JsonProperty] [FoldoutGroup("AI")] [Tooltip("TODO")]
        private AttackWaveGroup scriptedWaveGroup = null;

        private AttackWaveGroupBehaviourStep scriptedBehaviour;

        [JsonProperty] [FoldoutGroup("AI")] [Tooltip("TODO")]
        public float maxWanderDistance = 5f;

        [FoldoutGroup(Constants.balancePrefabTabName)][Upgradable] [Tooltip("TODO")]
        public int experienceAwarded = 0;

        [FoldoutGroup(Constants.balancePrefabTabName)][Upgradable] [Tooltip("If 0, experience is only awarded if the soldier deals any damage to this zombie. If > 0, experience is given to all soldiers near the zombie in this distance.")]
        public float experienceAwardedRadius = 20f;

        [FoldoutGroup("AI/Random Aggressivity")]
        public bool randomAggressivityEnable = true;

        [FoldoutGroup("AI/Random Aggressivity")]
        public float randomAggressivityScheduleWanderToBuildingsMinTime = 60;
        
        [FoldoutGroup("AI/Random Aggressivity")]
        public float randomAggressivityScheduleWanderToBuildingsMaxTime = 1800;

        [FoldoutGroup("AI/Random Aggressivity")]
        public bool randomAggressivityDoSlowlyWanderCloserToPlayer = false;
        [FoldoutGroup("AI/Random Aggressivity")]
        public bool randomAggressivityDoSlowlyWanderToAnyBuildings = true;

        [FoldoutGroup("AI/Random Aggressivity")]
        [Title("0 = 0%, 1000 = 100%")]
        public int randomAggressivityChancePerSecondToAttackInsteadOfCrawl = 10;

        [FoldoutGroup("AI/Random Aggressivity")]
        [NonSerialized] 
        public float randomAggressivityScheduleChangeTime;
        
        [JsonProperty]
        [FoldoutGroup("AI")]
        [Tooltip("TODO")]
        public bool slowlyWanderCloserToPlayer = false;

        [JsonProperty]
        [FoldoutGroup("AI")]
        [Tooltip("TODO")]
        public bool slowlyWanderToAnyBuildings = false;

        [JsonProperty] [FoldoutGroup("AI")] [Tooltip("TODO")]
        public float slowlyWanderToAnyStructureRadius = 0f;

        [JsonProperty]
        [FoldoutGroup("AI")]
        [Tooltip("TODO")]
        public float wanderCloserToPlayerDistancePerSecond = 0.016f;

        [FoldoutGroup("AI")] [Tooltip("TODO")]
        public int attackWaveGroupBehaviourIndex = 0;

        [FoldoutGroup("Combat")][BoxGroup("Combat/Rampage")][Tooltip("List of entities that were selected as zombie rampage targets.")]
        public List<Entity> rampageAttackTargets;
        [JsonProperty][HideInInspector]
        public List<long> rampageAttackTargetsSave;

        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Rampage")][Tooltip("How often is rampage AI module updated.")]
        public float rampageUpdateInterval = 1f;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Rampage")][Tooltip("If distance between this zombie and its attack target is reduced by this ammount, it will reset zombie rampage buildup status.")]
        public float howMuchCloserPerTickToNotRampage = 0.25f;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Rampage")][Tooltip("Circle radius in which zombie rampage targets are selected.")]
        public float rampageCircleRadius = 9;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Rampage")][Tooltip("Minimum amount of aggression each rampage target receives in this zombie's AI. However aggression is usually 'currently most hated enemy * 2'.")]
        public int minRampageAggroToAdd = 30;

        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Rampage")][Tooltip("If this zombie cannot get any closer to its attack target for this long, it will go rampage. If it moves a bit closer, the counter resets.")]
        public float rampageThresholdSeconds = 15f;

        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Rampage")][Tooltip("If true, zombie is currently zombie rampaging.")][ReadOnly]
        public bool isRampaging = false;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Rampage")][Tooltip("How much percent is building zombie rampage. When it reaches 100%, zombie will go rampage.")][ReadOnly]
        public float rampagePercent = 0f;

        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Rampage")][Tooltip("If false, this zombie cannot go zombie rampage.")]
        public bool canRampage = true;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Rampage")][Tooltip("If true, when zombie goes rampage, he will destroy nearby objects.")]
        public bool canRampageDestroy = true;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Rampage")][Tooltip("If true, when zombie goes rampage, he will attempt to climb nearest walls.")]
        public bool canRampageClimbWalls = false;

        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][BoxGroup("BALANCE/Melee")][Tooltip("Critical change of melee attack. Max is 1000.")]
        public int criticalHitChance = 10;
        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][BoxGroup("BALANCE/Melee")][Tooltip("If critical hit, damage is multiplied by this value.")]
        public float criticalDamageMultiplier = 10;

        [JsonProperty][FoldoutGroup("Combat")][Tooltip("If true, this dead zombie was moved to zombie storage by workers.")][ReadOnly]
        public bool isInZombieStorage = false;
        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("How much money is received if player kills this monster.")]
        public int MinGoldReward = 8;
        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("How much money is received if player kills this monster.")]
        public int MaxGoldReward = 12;
        
        public float goldAwardedBoostPercent = 0;

        
        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("How much monster essence is received if player extracts this dead body.")]
        public int essenceAwarded = 0;

        [HideInInspector]
        public int essenceAwardedValue => (int) (essenceAwarded * (1 + essenceAwardedBoostPercent/100f));
        public float essenceAwardedBoostPercent = 0;
        
        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("TODO")]
        public float extractEssenceDuration = 1;
        
        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("TODO")]
        public float burnDuration = 1;

        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("TODO")]
        public int burnGoldAwarded = 0;
        
        [JsonProperty][FoldoutGroup("Combat")][Tooltip("When zombie is idle and roams around randomly, this is the position his random movement 'sort of' aim to. In time, he will there.")][ReadOnly]
        public Vector3? randomPathAim;

        [JsonProperty] [FoldoutGroup("Combat")] [Tooltip("TODO")]
        public bool predictTargetMovement;

        [JsonProperty][FoldoutGroup("Combat")][Tooltip("If true, this zombie is a 'leader' and if all nearby zombies will have the same attack target as this zombie.")]
        public bool isZombieLeader;
        [JsonProperty][FoldoutGroup("Combat")][Tooltip("If this zombie is a 'leader', this is the max distance in which other zombies will be affected.")]
        public float zombieLeadRange = 5f;

        [JsonProperty][FoldoutGroup("Main")][Tooltip("Main class of the zombie. This is to categorize zombies in zombie storage.")]
        public MonsterClass zombieClass;

        [FoldoutGroup("Main")][Tooltip("Number representing how strong this monster is. Can affect targetting of traps which are set to target strongest first.")]
        public int strengthIndex;

        [FoldoutGroup("Combat")][Tooltip("If true, this zombie was recently damaged but the zombie has no attack target.")][ReadOnly]
        public bool damagedByUnknownTarget = false;

        [FoldoutGroup("Combat")] [Tooltip("TODO")]
        public float lastDamagedbyUnknownTargetTime;

        [FoldoutGroup("Combat")] [Tooltip("TODO")]
        public float lastDamagedTime;

        [FoldoutGroup("Combat")][Tooltip("Position of the attacker who damaged this zombie while it had no attack target.")]
        public Vector3? damagedByUnknownTargetPos = null;

        [HideInInspector]public Entity damagedByUnknownTargetEntity;

        [FoldoutGroup("Combat")] [Tooltip("TODO")][ReadOnly]
        public bool wasSuckedInByTrap = false;

        // --- climbing

        [JsonProperty][FoldoutGroup("Obsolete")][BoxGroup("Obsolete/Climb Walls")][Tooltip("If true, this zombie is currently trying to climb a wall (not on it yet).")]
        public bool isClimbingWall = false;
        [JsonProperty][FoldoutGroup("Obsolete")][BoxGroup("Obsolete/Climb Walls")][Tooltip("If true, this zombie has climbed and is currently on a wall.")]
        public bool isOnWall = false; 
        [JsonProperty][FoldoutGroup("Obsolete")][BoxGroup("Obsolete/Climb Walls")][Tooltip("If true, this zombie has climbed a wall and can now climb down.")]
        public bool canClimbDown = false;
        [JsonProperty][FoldoutGroup("Obsolete")][BoxGroup("Obsolete/Climb Walls")][Tooltip("Position where the zombie will be able to climb down from the wall. Selected using pathfinding.")]
        public Vector3? climbDownPlace;


        [JsonProperty][FoldoutGroup("Obsolete")][BoxGroup("Obsolete/Climb Walls")][Tooltip("How long does it take this zombie to climb a wall when all condititions are met.")]
        public float climbUpDuration = 2f;
        [JsonProperty][FoldoutGroup("Obsolete")][BoxGroup("Obsolete/Climb Walls")][Tooltip("How long does it take this zombie to climb down from a wall when all conditions are met.")]
        public float climbDownDuration = .5f;
        [JsonProperty][FoldoutGroup("Obsolete")][BoxGroup("Obsolete/Climb Walls")][Tooltip("How many zombies must be around this zombie in order to be able to climb a wall. The idea is the zombies help themselves to climb a wall, like in World War Z.")]
        public int minZombiesAroundToClimb = 10;
        
        [FoldoutGroup("Combat")] [Tooltip("TODO")]
        public float pushBackSurroundingOnAttackForce = 50f;

        [FoldoutGroup("Combat")] [Tooltip("TODO")]
        public int meleePushNearbyCountObjects = 3;

        [FoldoutGroup("Sounds")] [Tooltip("TODO")] public float randomSoundMinInterval = 5f;
        [FoldoutGroup("Sounds")] [Tooltip("TODO")] public float randomSoundMaxInterval = 15f;

        [FoldoutGroup("Main")] [Tooltip("TODO")]
        public bool sellOnDieAutomatically = false;

        [FoldoutGroup("Main")] [Tooltip("TODO")]
        public int activityPointsWhenKilled;

        [FoldoutGroup("Combat")] [Tooltip("TODO")][ReadOnly]
        public HashSet<Entity> wasAttackedBy = new HashSet<Entity>();


        [FoldoutGroup("Main")] [Tooltip("TODO")]
        public bool hasDrainedSoul = false;

        [NonSerialized] public List<Structure> nearbyStructures;

        public Zombie()
        {
            this.team = Team.Zombies;
        }

        public override void Awake()
        {
            base.Awake();

            if (combat == null)
            {
                combat = new GenericMeleeCombat(this);
            }

            if (randomAggressivityEnable)
            {
                randomAggressivityScheduleChangeTime = Random.Range(randomAggressivityScheduleWanderToBuildingsMinTime, randomAggressivityScheduleWanderToBuildingsMaxTime);
            }

            Initialize();
            
            SetRandomWanderDistanceDecreasePerSecond(wanderCloserToPlayerDistancePerSecond);
        }

        public override void Start()
        {
            base.Start();

            if (hasRvoController && Gamesystem.Instance.pathfindingSettings.rvoControllerFlow > 0)
            {
                rvoController.flowFollowingStrength = Gamesystem.Instance.pathfindingSettings.rvoControllerFlow;
            }

            if (statusbar != null)
            {
                zombieRageBar = statusbar.LoadBar(StatusbarTypes.ZombieRage, false);
                zombieRageBar.maxValue = 100;

                meleeAttackBar = statusbar.LoadBar(StatusbarTypes.MeleeBar, false);
            }
        }

        public override void SaveReferences()
        {
            base.SaveReferences();

            if (rampageAttackTargets != null)
            {
                rampageAttackTargetsSave = new List<long>();
                rampageAttackTargetsSave.AddRange(rampageAttackTargets.Where(a => a != null).Select(a => a.GetEntityId()));
            }
        }

        public override void RestoreReferences()
        {
            base.RestoreReferences();

            if (rampageAttackTargetsSave != null && rampageAttackTargetsSave.Any())
            {
                rampageAttackTargets = new List<Entity>();
                rampageAttackTargets.AddRange(rampageAttackTargetsSave.Select(t => Gamesystem.Instance.GetEntityById(t)));
            }

            if (isClimbingWall || isOnWall)
            {
                SetWalkOnWall(true);
                GoToPositionToClimbDown(climbDownPlace);
            }
        }

        private void Initialize()
        {
            Ai = new ZombieAi(this, aggressionReduceInterval);
            Ai.Modules = new List<AiModule>();
            Ai.Modules.Add(new HateSeenEnemyModule(1f, visibilityRange, Utils.zombiesSeeLayerIncludingBuildingMask));
            //Ai.Modules.Add(new FollowMostHatedModule(ref aiUpdateInterval));
            Ai.Modules.Add(new AttackClosestModule(aiUpdateInterval, false, 
                () => this.isRampaging // check if reachable only if rampaging to destroy nearby reachable wall
, false));
            Ai.Modules.Add(new FollowAttackTargetModule(aiUpdateInterval, predictTargetMovement));

            if (combat.HasMeleeAttack())
            {
                Ai.Modules.Add(new MeleeAttackModule(0.2f));
            }

            /*if (canRampage)
            {
                Ai.Modules.Add(new ZombieRampageModule(rampageUpdateInterval));
            }*/

            Ai.Modules.Add(new ScriptedAiModule(aiUpdateInterval));

            Ai.Modules.Add(new LeadZombieModule(aiUpdateInterval));

            Ai.Modules.Add(new RandomWanderModule(1f, true));

            Ai.Modules.Add(new FollowNoiseModule(aiUpdateInterval));

            //Ai.Modules.Add(new RandomSoundModule(aiUpdateInterval, randomSoundMinInterval, randomSoundMaxInterval));

            Ai.Modules.Add(new RandomRageMovementWhenDamagedModule(aiUpdateInterval));

            //TODO too op - starts destroying some wall randomly
            //Ai.Modules.Add(new DestroyNearbyTouchingStructures(aiUpdateInterval));

            Ai.Modules.Add(new DestroyStructuresOnPath(1f));
            
            Ai.Modules.Add(new HealthRegenerationModule(regenerateHpIntervalSec));
        }
        
        public override void OnTargetReached()
        {
            base.OnTargetReached();

            /*if (isClimbingWall) // TODO lepe rozpoznat ze je na kraji strechy?
            {
                //ClimbDown();
            }*/
        }

        public override void RegisterObject(GameObject prefab)
        {
            Gamesystem.Instance.GameobjectHolder.zombies.Add(this);
        }

        public override void UnregisterObject()
        {
            Gamesystem.Instance.GameobjectHolder.zombies.Remove(this);
        }

        public override void OnKill(Entity target)
        {
            base.OnKill(target);

            if (isRampaging)
            {
                ResetRampage();
            }
        }

        public override void SetCarriedBy(Entity entity)
        {
            base.SetCarriedBy(entity);

            if (isRooted || rootedBy != null)
            {
                this.SetRooted(false, null, 0);
            }
        }

        public override void DeleteMe()
        {
            base.DeleteMe();
        }

        public override void OnEnable()
        {
            base.OnEnable();
        }
 
        public override void OnDisable()
        {
            base.OnDisable();
            //Gamesystem.Instance.GameobjectSelector.zombies.Remove(this);
        }

        public int GetGoldAwarded(bool rnd=true)
        {
            if(rnd) return (int) (Random.Range(MinGoldReward, MaxGoldReward) * (1 + goldAwardedBoostPercent/100f));
            return (int) ((MinGoldReward + MaxGoldReward) / 2f * (1 + goldAwardedBoostPercent/100f));
        }

        public override void OnDie(Entity killer)
        {
            base.OnDie(killer);

            if (activityPointsWhenKilled > 0)
            {
                Gamestatus.Instance.AddActivityPoints(activityPointsWhenKilled, true);
            }

            if (sellOnDieAutomatically)
            {
                Gamestatus.Instance.AddResource(GetGoldAwarded(), GameResource.Money, true, true);
                //Gamestatus.Instance.SellZombie(zombieClass, ZombieCorpseDamage.Undamaged, 1, false);
            }

            if (experienceAwarded > 0)
            {
                if (experienceAwardedRadius > 0)
                {
                    Collider2D[] buffer = new Collider2D[512];

                    var count = Utils.GetObjectsAtPosition(GetPosition(), buffer, experienceAwardedRadius, 1 << Utils.SOLDIERS_LAYER);
                    for (int i = 0; i < count; i++)
                    {
                        var collider = buffer[i];

                        var entity = collider.gameObject.GetEntity();
                        if (entity is Character ch && !ch.IsFriendly(this))
                        {
                            ch.AddXp(experienceAwarded);
                        }
                    }
                }
                else if (wasAttackedBy != null)
                {
                    foreach (Entity entity in wasAttackedBy)
                    {
                        if (entity is Character ch)
                        {
                            ch.AddXp(experienceAwarded);
                        }
                    }
                }
            }
        }

        public override void SetWandering(bool val)
        {
            base.SetWandering(val);

            if (val)
            {
                currentMovementSpeedAdd = -0.5f;
            }
            else
            {
                currentMovementSpeedAdd = 0f;
            }

            RecalculateMovementSpeed();
        }

        public override void SetFollowingNoise(bool val)
        {
            base.SetFollowingNoise(val);

            if (val)
            {
                currentMovementSpeedAdd = -0.2f;
            }
            else
            {
                currentMovementSpeedAdd = 0f;
            }

            RecalculateMovementSpeed();
        }

        public override bool IsClaimingPath()
        {
            return true;
        }

        private Collider2D[] buffer = new Collider2D[255];

        public override void BeginMeleeAttack(GameObject target)
        {
            base.BeginMeleeAttack(target);

            if (pushBackSurroundingOnAttackForce > 0)
            {
                var aroundCount = Utils.GetObjectsAtPosition(this.GetPosition(), buffer, physicalSize / 2f);

                for (int i = 0; i < Math.Min(aroundCount, meleePushNearbyCountObjects); i++)
                {
                    var collider = buffer[i];
                    var entity = collider.GetEntity();
                    if (entity is Character ch && entity != this && ch.IsFriendly(this))
                    {
                        ch.ApplyForce(this.GetForwardVector().normalized * -1 * pushBackSurroundingOnAttackForce);
                    }
                }
            }
        }

        /// <summary>
        /// reset zombie rampage status
        /// </summary>
        public void ResetRampage()
        {
            rampagePercent = 0f;
            isRampaging = false;
            Ai.ForgetRampageAttackTargets();

            if (zombieRageBar != null)
            {
                if (zombieRageBar.shown)
                {
                    zombieRageBar.show = false;

                    statusbar.Recalculate(zombieRageBar);
                }
            }
        }

        public override void OnDropped()
        {
            base.OnDropped();
            
            isInZombieStorage = true;
        }

        public virtual void DeleteZombieAsSold()
        {
            Gamesystem.Instance.GamespaceCanvas.AddMessage(GetPosition(), "Dead body sold", 1f);

            DeleteMe();
        }

        /// <summary>
        /// starts coroutine to climb a wall specified by 'target' entity
        /// </summary>
        public void AttemptClimbWall(Entity target)
        {
            if (isClimbingWall)
            {
                return;
            }

            StartCoroutine(ClimbWallCoroutine(target));
        }

        /// <summary>
        /// switches pathfinding parameters to use pathfinding for zombies that are on the walls
        /// </summary>
        public virtual void SetWalkOnWall(bool isOnWall)
        {
            if (seeker == null) return;

            ResetRampage();

            bool usePenalties = true;

            if (isOnWall)
            {
                triggerCollider.enabled = false; // set collision layer instead

                if (hasRvoController)
                {
                    rvoController.enabled = false;
                }

                if (usePenalties)
                {
                    seeker.tagPenalties[0] = 1000000;
                    seeker.tagPenalties[2] = 0;
                }
                else
                {
                    seeker.traversableTags /= Utils.wallLayerTag;
                    seeker.traversableTags = seeker.traversableTags & (~Utils.groundLayerTags);    
                }
            }
            else
            {
                triggerCollider.enabled = true;

                if (hasRvoController)
                {
                    rvoController.enabled = true;
                }

                if (usePenalties)
                {
                    seeker.tagPenalties[0] = 0;
                    seeker.tagPenalties[2] = 1000000;
                }
                else
                {
                    seeker.traversableTags /= Utils.groundLayerTags;
                    seeker.traversableTags = seeker.traversableTags & (~Utils.wallLayerTag);                        
                }
            }
        }

        private Collider2D[] wallToClimbBuffer= new Collider2D[2048];

        /// <summary>
        /// returns wall that can be climbed by this zombie.
        /// Returns null if it cant climb
        /// </summary>
        private Wall GetWallToClimb()
        {
            var positionsCount = Utils.GetObjectsAtPosition(GetPosition(), wallToClimbBuffer, .5f);

            int count = 0;
            Wall structureToClimb = null;

            for (int i = 0; i < positionsCount; i++)
            {
                Collider2D position = buffer[i];

                var entity = position.GetEntity();
                if (entity != null && entity != this)
                {
                    if (entity is Wall)
                    {
                        structureToClimb = (Wall)entity;
                    }
                    else if (entity is Zombie zombie && !zombie.isOnWall)
                    {
                        count++;
                    }
                }
            }

            if (count >= minZombiesAroundToClimb)
            {
                return structureToClimb;
            }

            return null;
        }

        private bool ClimbCoroutineCanRun()
        {
            return isAlive;
        }

        /// <summary>
        /// main coroutine for climbing up wall
        /// </summary>
        private IEnumerator ClimbWallCoroutine(Entity target)
        {
            isClimbingWall = true;
            canClimbDown = false;

            var start = target.GetBoundsPosition(this.GetPosition());

            SetMoveTarget(() => start, true);

            while (ClimbCoroutineCanRun() && Utils.Dist1(this.GetPosition(), start) > 0.2f)
            {
                yield return new WaitForSeconds(0.25f);
            }

            if (!ClimbCoroutineCanRun() || !isRampaging) yield break;

            Structure s;
            while (ClimbCoroutineCanRun() && isRampaging)
            {
                SetMoveTarget(() => target.GetPosition(), true); // TODO tohle je divny

                yield return new WaitForSeconds(Random.Range(.5f, 5f));

                s = GetWallToClimb();
                if (s != null)
                {
                    break;
                }
            }

            if (!ClimbCoroutineCanRun() || !isRampaging)
            {
                isClimbingWall = false;
                yield break;
            }

            isOnWall = true;
            SetWalkOnWall(true);

            var constraint = new NNConstraint();
            constraint.tags = Utils.wallLayerTag;

            var nearestWallNode = AstarPath.active.GetNearest(GetPosition(), constraint);
            var nextTarget = nearestWallNode.position;

            float climbProgress = 0;

            while (ClimbCoroutineCanRun())
            {
                climbProgress += Time.deltaTime;

                var climbPercent = climbProgress / climbUpDuration;

                if (climbPercent > 1.25f) // TODO tohle nefunguje uplne dobre
                {
                    this.transform.position = nextTarget;
                    break;
                }
                else
                {
                    var direction = nextTarget - GetPosition();
                    this.transform.position = this.transform.position + (direction * climbPercent);
                }

                yield return new WaitForFixedUpdate();
            }

            if (attackTarget != null)
            {
                SetMoveTarget(() => attackTarget.GetPosition(), true);
                this.climbDownPlace = attackTarget.GetPosition();
            }

            canClimbDown = true;

            var c = new NNConstraint();
            c.tags = Utils.groundLayerTags;

            yield return new WaitForSeconds(1f);

            while (ClimbCoroutineCanRun() && isClimbingWall)
            {
                yield return new WaitForFixedUpdate();

                var pos = GetPosition();
                var nearest = AstarPath.active.GetNearest(pos);

                //Debug.Log("nearest tag " + nearest.node.Tag);

                if (nearest.node.Tag == 1)
                {
                    //TODO lepe zavolat ClimbDown a spustit coroutine jakoze slejza
                    ClimbDown();
                    break;
                }

                if (!HasMoveTarget())
                {
                    GoToPositionToClimbDown();
                }
            }
        }

        /// <summary>
        /// find position where zombie can climb down from the wall and go there
        /// </summary>
        private void GoToPositionToClimbDown(Vector3? posToClimbDown=null)
        {
            if (!posToClimbDown.HasValue) // no position to climb down given - find one
            {
                var c = new NNConstraint();
                c.tags = Utils.groundLayerTags;

                var n = AstarPath.active.GetNearest(GetPosition(), c);

                climbDownPlace = n.position;
            }

            SetMoveTarget(() => climbDownPlace.Value, true);
        }

        /// <summary>
        /// coroutine to climb down from the wall
        /// </summary>
        private void ClimbDown()
        {
            if (isClimbingWall && canClimbDown)
            {
                StartCoroutine(ClimbDownCoroutine());
            }
        }

        /// <summary>
        /// main coroutine for climbing down from wall
        /// </summary>
        private IEnumerator ClimbDownCoroutine()
        {
            SetMoveTarget(null, true);

            var constraint = new NNConstraint();
            constraint.tags = Utils.groundLayerTags;

            var node = AstarPath.active.GetNearest(GetPosition(), constraint);
            var nextTarget = node.position;

            SetWalkOnWall(false);

            while (ClimbCoroutineCanRun() && Utils.Dist1(this.GetPosition(), nextTarget) > 0.1f)
            {
                var direction = nextTarget - GetPosition();
                this.transform.position = this.transform.position + (direction.normalized * Time.fixedDeltaTime);

                yield return new WaitForFixedUpdate();
            }

            isOnWall = false;

            isClimbingWall = false;
        }

        public override int GetCriticalHitChance(AttackType attackType)
        {
            return criticalHitChance;
        }

        public override float GetCriticalDamageMultiplier(AttackType type)
        {
            return criticalDamageMultiplier;
        }

        public override float GetRandomWanderDistanceDecreasePerSecond()
        {
            if (Gamestatus.Instance.environmentState == EnvironmentState.Day) return 0;
            
            return currentWanderCloserToPlayerDistancePerSecond;
        }

        public void SetScriptedGroup(AttackWaveGroup group) => this.scriptedWaveGroup = @group;

        public AttackWaveGroup GetScriptedGroup() => scriptedWaveGroup;

        public void SetScriptedBehaviour(AttackWaveGroupBehaviourStep scriptedBehaviour) => this.scriptedBehaviour = scriptedBehaviour;

        public AttackWaveGroupBehaviourStep GetScriptedBehaviour() => scriptedBehaviour;

        private float currentWanderCloserToPlayerDistancePerSecond;
        public override void SetRandomWanderDistanceDecreasePerSecond(float f)
        {
            currentWanderCloserToPlayerDistancePerSecond = f;
        }

        public override IEnumerable<string> GetAdminInfoPanel()
        {
            return base.GetAdminInfoPanel().Union(new[]
            {
                $"isRampaging: {isRampaging}"
            });
        }

        public override string GetUiStatsDescription()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"HP: {hp} / {maxHp}");
            if (armor > 0) sb.AppendLine($"Armor: {armor} / {maxArmor}");
            
            sb.AppendLine($"XP reward: {experienceAwarded}");
            sb.AppendLine($"Gold reward: {GetGoldAwarded(false)}");
            sb.AppendLine($"Extraction: {essenceAwardedValue} essence");
            
            sb.AppendLine($"Attack type: {attackType.ToString()}");
            sb.AppendLine($"Armor type: {armorType.ToString()}");

            if (armorStrength > 0)
            {
                sb.AppendLine($"Armor strength: {armorStrength}");
            }

            if (isRooted) sb.AppendLine($"Rooted");
            if (IsStunned()) sb.AppendLine($"Stunned");

            return sb.ToString();
        }

        public override void OnDeadBodyDisappear()
        {
            base.OnDeadBodyDisappear();
        }

        public override bool CanBurn()
        {
            return true;
        }

        /// <summary>
        /// When zombie is idle and roams around randomly, this is the position his random movement 'sort of' aim to. In time, he will there.
        /// </summary>
        public Vector3? GetRandomPathAim()
        {
            return randomPathAim;
        }

        public override bool CanRegisterDeadBodyForBlockedPath()
        {
            return true;
        }

        public override void PlayRandomSound()
        {
            if (attackTarget != null)
            {
                //TODO different intensity
            }

            PlaySound(onZombieRandomSound);
        }

        /// <summary>
        /// set how much percent is built until zombie goes rampage. 0 is none, 1 is 100%.
        /// 1 means zombie goes rampage.
        /// </summary>
        public void SetRampagePercent(float val)
        {
            this.rampagePercent = val;

            if (zombieRageBar != null)
            {
                if (rampagePercent > 0f)
                {
                    zombieRageBar.show = true;
                    zombieRageBar.value = (int) (val * 100);
                    statusbar.Recalculate(zombieRageBar);
                }
                else
                {
                    zombieRageBar.show = false;
                    statusbar.Recalculate(zombieRageBar);
                }
            }
        }

        public override ReceiveDamageResult ReceiveDamage(int damage, Entity dealer, bool isCritical, Vector3 damageLocation, AttackType attackType)
        {
            var result = base.ReceiveDamage(damage, dealer, isCritical, damageLocation, attackType);

            if (wasAttackedBy == null) wasAttackedBy = new HashSet<Entity>();
            if (dealer != null && !wasAttackedBy.Contains(dealer.GetRepresentingEntity()))
            {
                wasAttackedBy.Add(dealer?.GetRepresentingEntity());
            }

            if (attackTarget == null)
            {
                damagedByUnknownTarget = true;
                lastDamagedbyUnknownTargetTime = Time.time;
                damagedByUnknownTargetPos = dealer?.GetPosition();
                damagedByUnknownTargetEntity = dealer?.GetRepresentingEntity();
            }

            lastDamagedTime = Time.time;

            return result;
        }

        public virtual void SetSoulDrained(bool b)
        {
            this.hasDrainedSoul = b;

            if (b)
            {
                if (renderer != null)
                {
                    renderer.material = Gamesystem.References.entityDrainedSoulMaterial;
                }
            }
        }

        public override void OnEnvironmentStateChange(EnvironmentState newState, EnvironmentState? previousState = null)
        {
            base.OnEnvironmentStateChange(newState, previousState);

            if (GetCurrentPathType() == MovementPathType.ScriptedAiPath)
            {
                StopMovement();
            }
        }

        public override void UpdateAiWhenEnteredFow(bool insideFow)
        {
            base.UpdateAiWhenEnteredFow(insideFow);
        }

        public override void DoAnyBackgroundCheck()
        {
            base.DoAnyBackgroundCheck();

            AiOptimizationStatus aiStatus;
            PhysicsOptimizationStatus physicsStatus;
            
            // monster is actively attacking some player
            if (AggressionPoints.Any() || attackTarget != null)
            {
                aiStatus = AiOptimizationStatus.TopPriority;
                physicsStatus = PhysicsOptimizationStatus.Default;
            }
            // monster is moving towards player, but is not seen by player
            else if((scriptedWaveGroup != null && scriptedWaveGroup.behaviour.behaviour != AttackWaveGroupBehaviour.Idle && scriptedWaveGroup.behaviour.behaviour != AttackWaveGroupBehaviour.Guard)
                    || (scriptedBehaviour != null && scriptedBehaviour.behaviour != AttackWaveGroupBehaviour.Idle && scriptedBehaviour.behaviour != AttackWaveGroupBehaviour.Guard) 
                    //|| slowlyWanderCloserToPlayer || (slowlyWanderToAnyBuildings && randomWanderTarget.HasValue)
                    || HasMoveTarget())
            {
                aiStatus = AiOptimizationStatus.MediumPriority;
                physicsStatus = PhysicsOptimizationStatus.AwayAndMoving;
            }
            // monster is passively standing on the map somewhere
            else
            {
                aiStatus = AiOptimizationStatus.LowPriority;
                physicsStatus = PhysicsOptimizationStatus.AwayAndNotMoving;
            }

            SetOptimizationStatus(aiStatus);
            SetOptimizationStatus(physicsStatus);

            if (randomAggressivityEnable && randomAggressivityScheduleChangeTime < Time.time)
            {
                if (randomAggressivityDoSlowlyWanderCloserToPlayer)
                {
                    slowlyWanderCloserToPlayer = true;
                }

                if (randomAggressivityDoSlowlyWanderToAnyBuildings)
                {
                    slowlyWanderToAnyBuildings = true;
                }
            }
        }

        public override bool IsAiFullyEnabled()
        {
            return true;
        }

        public bool IsScriptedAiModuleAllowed()
        {
            return Gamestatus.Instance.environmentState != EnvironmentState.Day;
        }
    }
}
