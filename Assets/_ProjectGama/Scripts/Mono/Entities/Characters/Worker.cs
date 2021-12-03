using System;
using System.CodeDom;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using _ProjectGama.Scripts.Common;
using _ProjectGama.Scripts.Mono.Entities.Structures.Buildings;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common.Attributes;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Data.Ai;
using Assets._ProjectGama.Scripts.Data.Ai.Activities;
using Assets._ProjectGama.Scripts.Data.Ai.Modules;
using Assets._ProjectGama.Scripts.Data.Ai.Modules.Other;
using Assets._ProjectGama.Scripts.Data.Ai.Modules.Soldiers;
using Assets._ProjectGama.Scripts.Data.Ai.Modules.Worker;
using Assets._ProjectGama.Scripts.Data.Ai.Orchestrator;
using Assets._ProjectGama.Scripts.Data.Upgrades.Workers;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Actions;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters.Combat;
using Assets._ProjectGama.Scripts.Mono.Entities.Environment;
using Assets._ProjectGama.Scripts.Mono.Entities.Item;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Assets._ProjectGama.Scripts.Mono.Scenarios;
using Assets._ProjectGama.Scripts.Util;
using DarkTonic.MasterAudio;
using Newtonsoft.Json;
using Pathfinding;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.PlayerLoop;
using Tree = Assets._ProjectGama.Scripts.Mono.Entities.Environment.Tree;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Characters
{
    public enum WorkerFocus
    {
        None,

        /// <summary>
        /// workers role is to reload traps
        /// </summary>
        ReloadTraps,

        /// <summary>
        /// workers role is to transport resources and dead zombies
        /// </summary>
        TransportAndBuild,

        /// <summary>
        /// workers role is to cut wood
        /// </summary>
        Woodcutter,

        /// <summary>
        /// works in a workshop
        /// </summary>
        WorkshopWorker,

        /// <summary>
        /// mines a rock
        /// </summary>
        Miner,

        /// <summary>
        /// gathers or creates food
        /// </summary>
        FoodGatherer,

        CarryCorpse,

        MonsterExtractor
    }

    public enum MinerPolicy
    {
        MineAll,
        MineStone,
        MineExplosium
    }

    public enum WorkshopWorkerPolicy
    {
        CraftArrow,
        CraftStoneAmmo
    }

    public enum FoodGathererPolicy
    {
        All,
        Farm,
        FindFood
    }

    public enum WoodcuttingPolicy // TODO UI switch for this
    {
        /// <summary>
        /// worker carries harvested wood to any nearby storage box.
        /// </summary>
        CarryToClosestStorageBox,

        /// <summary>
        /// worker carries harvested wood ONLY to the nearest storage box. If its full, worker stops working.
        /// This is to prevent him from going through potentially dangerous areas.
        ///
        /// TODO implement this 
        /// </summary>
        DoNothingWhenClosestIsFull
    }

    public enum CarrierPolicy
    {
        /// <summary>
        /// worker carries resources only
        /// </summary>
        CarryResources,

        /// <summary>
        /// worker carries all - dead zombies and resources
        /// </summary>
        DoAll,

        Build
    }

    public enum CarryCorpsePolicy
    {
        CarryCollectedByTrap,

        CarryAll,

        SkipZombies
    }

    /// <summary>
    /// worker is bought by player and is for doing all non-combat activities in player's base
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public class Worker : Player
    {
        [HideInInspector][FoldoutGroup("References")]public StatusbarData workBar;

        [SoundGroup] [FoldoutGroup("Sounds")] public string onCarrySound;
        [SoundGroup] [FoldoutGroup("Sounds")] public string onDropSound;
        [SoundGroup] [FoldoutGroup("Sounds")] public string onCraftStartSound;
        [SoundGroup] [FoldoutGroup("Sounds")] public string onCraftFinishSound;

        [JsonProperty][FoldoutGroup("AI")][Tooltip("How often are AI modules updated. Lower value means more responsive AI.")]
        public float aiUpdateInterval = 0.5f;

        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("Max distance in which other entities can be seen.")]
        public float visibilityRange = 7f;
        [JsonProperty][FoldoutGroup("AI")][Tooltip("All historically hated entities are continously 'forgotten' by decreasing their hatred value. This interval specifies how often is hatred reduced. Lower value means if forgets hated objects more quickly.")]
        public float aggressionReduceInterval = 2f;

        [JsonProperty] [FoldoutGroup("AI")] [Tooltip("TODO")]
        public bool avoidPathsToDangerousAreas = false;
        [JsonProperty] [FoldoutGroup("AI")] [Tooltip("TODO")]
        public bool avoidWorkInDangerousAreas = false;

        [FoldoutGroup("AI")] [Tooltip("TODO")]
        public bool isCurrentlyGettingAwayFromDangerousArea = false;

        [JsonProperty] [FoldoutGroup("AI")] [Tooltip("TODO")]
        public int avoidDangerousAreasLookAhead = 4;

        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Melee")][Tooltip("Critical hit chance when attacking. Max is 1000.")]
        public int criticalHitChance = 200;
        [JsonProperty][FoldoutGroup("Combat")][BoxGroup("Combat/Melee")][Tooltip("If critical hit, damage is multiplied by this value.")]
        public float criticalDamageMultiplier = 5;

        [JsonProperty][FoldoutGroup("Worker")][Tooltip("Max distance in which this worker can still closely work. Eg. reload a trap.")] 
        public float workDistance = 0.75f;
        [JsonProperty][FoldoutGroup("Worker")][Tooltip("Duration it takes to reload a trap is multiplied by this number. 1 means no change.")]
        public float reloadTrapSpeedMul = 1f;

        [JsonProperty][FoldoutGroup("Worker")][Tooltip("Current focus (role) of the worker. Defines what kind of automatic work this worker is doing. Eg. woodcutting, transporting resources, reloading traps, etc.")]
        public WorkerFocus focus = WorkerFocus.None;
        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("Max number of items that can be carried by this worker.")]
        public int maximumCarry = 50;

        [JsonProperty][FoldoutGroup("Worker")][Tooltip("How much is worker slowed down if it carries anything. 1 = by 0%, 0.3 = by 70%")]
        public float carrySlowDown = 1f;

        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("How often is it hitting harvested resource (eg. hitting tree with axe).")]
        public float harvestHitInterval = 1f;

        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable]
        public float woodHarvestHitInterval = 1f;
        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable]
        public float stoneHarvestHitInterval = 1f;
        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable]
        public float ironHarvestHitInterval = 1f;
        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable]
        public float explosiumHarvestHitInterval = 1f;
        
        [JsonProperty] [FoldoutGroup("Worker")] [Tooltip("How far can be to harvest resource.")]
        public float harvestDistance = 0.5f;

        [JsonProperty] [FoldoutGroup("Worker")] [Tooltip("1.0 = default, 1.1=+10%")]
        public float workerConstructionSpeed = 1.0f;

        [JsonProperty][FoldoutGroup("Worker")][Tooltip("Policy for woodcutters.")]
        public WoodcuttingPolicy woodcuttingPolicy = WoodcuttingPolicy.CarryToClosestStorageBox;
        [JsonProperty][FoldoutGroup("Worker")][Tooltip("Policy for resource.")]
        public CarrierPolicy carrierPolicy = CarrierPolicy.DoAll;
        [JsonProperty] [FoldoutGroup("Worker")] [Tooltip("Policy for workshop workers.")]
        public WorkshopWorkerPolicy workshopWorkerPolicy = WorkshopWorkerPolicy.CraftArrow;
        [JsonProperty] [FoldoutGroup("Worker")] [Tooltip("Policy for corpse carriers.")]
        public CarryCorpsePolicy corpseCarryPolicy = CarryCorpsePolicy.CarryCollectedByTrap;

        [JsonProperty]
        [FoldoutGroup("Worker")]
        [Tooltip("Policy for miners.")]
        public MinerPolicy minerPolicy = MinerPolicy.MineAll;

        [JsonProperty][FoldoutGroup("Worker")][Tooltip("Additional data used for AI Activity Orchestrator.")]
        public OrchestratorData orchestratorData = new OrchestratorData();

        [FoldoutGroup("Worker")][Tooltip("List of entities this worker is carrying.")]
        public List<Entity> carrying = new List<Entity>();
        [JsonProperty][HideInInspector] private List<long> carryingIds;

        [FoldoutGroup("Worker")][Tooltip("Targeted resource to be harvested by this worker.")]
        public Entity harvestTarget; // TODO add restore/save

        [FoldoutGroup("Worker")] [Tooltip("Maximum distance in which worker can build.")]
        public float maxBuildDistance = 2f;

        [FoldoutGroup("AI")] [Tooltip("TODO")]
        public Oven assignedOven;
        [FoldoutGroup("AI")] [Tooltip("TODO")]
        public long assignedOvenId; // TODO use

        [FoldoutGroup("AI")] [Tooltip("TODO")]
        public MonsterExtractor assignedMonsterExtractor;
        [FoldoutGroup("AI")] [Tooltip("TODO")]
        public long assignedMonsterExtractorId; // TODO use

        [FoldoutGroup("AI")] [Tooltip("TODO")]
        public WorkshopBench workshopBench; // TODO save / restore
        [FoldoutGroup("AI")] [Tooltip("TODO")]
        public long workshopBenchId; // TODO use

        [FoldoutGroup("References")]
        public GameObject carryingInfoTemplate;
        [FoldoutGroup("References")]
        public List<CarryingInfo> carryingInfo = new List<CarryingInfo>();

        public Worker()
        {
            this.team = Team.Player;
        }

        public override void Awake()
        {
            base.Awake();

            carryingInfoTemplate.SetActive(false);
            UpdateCarryingInfo();

            if (combat == null)
            {
                combat = new GenericMeleeCombat(this);
            }

            Initialize();
        }

        public override void Start()
        {
            base.Start();

            if (statusbar != null)
            {
                workBar = statusbar.LoadBar(StatusbarTypes.Work, false);
            }

            if (Constants.workerAutofindNearbytraps)
            {
                AutofindNearbyTrapToReload();
            }
        }

        private void Initialize()
        {
            Ai = new PlayerAi(this, aggressionReduceInterval, activityUpdateInterval);
            Ai.Modules = new List<AiModule>();
            Ai.Modules.Add(new HateSeenEnemyModule( aiUpdateInterval,  visibilityRange, Utils.playerSeeLayerIncludingBuildingMask));
            Ai.Modules.Add(new AttackMostHatedModule( aiUpdateInterval));
            Ai.Modules.Add(new KeepRotationAtAttackTargetModule( aiUpdateInterval));
            //Ai.Modules.Add(new KeepDistanceFromAttackTargetModule(aiUpdateInterval));
            //Ai.Modules.Add(new EvadeAttackTargetModule(aiUpdateInterval));
            //Ai.Modules.Add(new WanderModule(aiUpdateInterval));
            Ai.Modules.Add(new FleeFromAttackTargetModule( aiUpdateInterval));

            if (combat.HasMeleeAttack())
            {
                Ai.Modules.Add(new SoldierMeleeAttackModule(aiUpdateInterval));
            }

            Ai.Modules.Add(new PlayerRequirementModule(5f));
            Ai.Modules.Add(new HealthRegenerationModule(regenerateHpIntervalSec));

            Ai.Modules.Add(new CheckPathSafeModule(.5f));
            //Ai.Modules.Add(new FindWorkModule( aiUpdateInterval));
        }

        public override void SaveReferences()
        {
            base.SaveReferences();

            if (carrying.Any())
            {
                carryingIds = new List<long>();
                carryingIds.AddRange(carrying.Select(c => c.GetEntityId()));
            }
        }

        public override void RestoreReferences()
        {
            base.RestoreReferences();

            if (carryingIds != null && carryingIds.Any())
            {
                carrying.AddRange(carryingIds.Select(Gamesystem.Instance.GetEntityById));
            }

            RecalculateMovementSpeed();
        }

        /// <summary>
        /// set entity this worker will attempt to get close and harvest (eg. Tree)
        /// </summary>
        public virtual void SetHarvestTarget(Entity target)
        {
            this.harvestTarget = target;
        }

        public override void OnKill(Entity target)
        {
            base.OnKill(target);

            if (target == this.harvestTarget)
            {
                var drop = target.DropOnKill();
                if (drop != null)
                {
                    foreach (var entity in drop)
                    {
                        if (CanStillCarry())
                        {
                            Carry(entity);
                        }
                    }
                }

                this.harvestTarget = null;
            }
        }

        public class CarryingInfo
        {
            public GameResource? resource;
            public PrefabIds? zombieId;

            public int ammount;
            public GameObject go;

            public bool toKeep = false;

            public void Refresh()
            {

            }
        }

        public void UpdateCarryingInfo()
        {
            //TODO lower number of updates

            foreach (var grouping in carrying.OfType<Resource>().GroupBy(r => r.GetResourceType()))
            {
                var count = grouping.Sum(r => r.amount);
                var currentInfo = carryingInfo.FirstOrDefault(c => c.resource == grouping.Key);

                if (currentInfo == null)
                {
                    var newInfo = new CarryingInfo()
                    {
                        ammount = count,
                        resource = grouping.Key,
                        go = Instantiate(carryingInfoTemplate, carryingInfoTemplate.transform.localPosition,
                            carryingInfoTemplate.transform.localRotation),
                        toKeep = true
                    };

                    newInfo.go.SetActive(true);

                    newInfo.go.GetComponentInChildren<TextMeshPro>().text = count + "x";
                    newInfo.go.GetComponentInChildren<SpriteRenderer>().sprite = grouping.Key.GetResourceIcon();
                    newInfo.go.GetComponentInChildren<KeepPosition>().target = this.transform;

                    carryingInfo.Add(newInfo);
                }
                else if (currentInfo.resource == grouping.Key)
                {
                    if (currentInfo.ammount != count)
                    {
                        currentInfo.go.GetComponentInChildren<TextMeshPro>().text = count + "x";
                    }

                    currentInfo.toKeep = true;
                }
            }

            foreach (var grouping in carrying.OfType<Zombie>().GroupBy(z => z.prefabId))
            {
                var count = grouping.Count();
                var currentInfo = carryingInfo.FirstOrDefault(c => c.zombieId == grouping.Key);

                if (currentInfo == null)
                {
                    var newInfo = new CarryingInfo()
                    {
                        ammount = count,
                        zombieId = grouping.Key,
                        go = Instantiate(carryingInfoTemplate, carryingInfoTemplate.transform.localPosition,
                            carryingInfoTemplate.transform.localRotation),
                        toKeep = true
                    };

                    newInfo.go.SetActive(true);

                    newInfo.go.GetComponentInChildren<TextMeshPro>().text = count + "x";
                    newInfo.go.GetComponentInChildren<SpriteRenderer>().sprite =
                        Gamesystem.Instance.visualSettings.GetPrefabIcon(grouping.Key);
                    newInfo.go.GetComponentInChildren<KeepPosition>().target = this.transform;

                    carryingInfo.Add(newInfo);
                }
                else if (currentInfo.zombieId == grouping.Key)
                {
                    if (currentInfo.ammount != count)
                    {
                        currentInfo.go.GetComponentInChildren<TextMeshPro>().text = count + "x";
                    }

                    currentInfo.toKeep = true;
                }
            }

            foreach (CarryingInfo info in carryingInfo.Where(t => !t.toKeep))
            {
                Destroy(info.go);
            }

            carryingInfo = carryingInfo.Where(tk => tk.toKeep).ToList();
            foreach (CarryingInfo info in carryingInfo)
            {
                info.toKeep = false;
            }
        }

        /// <summary>
        /// this worker will carry the targeted entity
        /// </summary>
        public virtual void Carry(Entity target)
        {
            if (target != null)
            {
                if (target == mainDrawNearTarget)
                {
                    mainDrawNearTarget = null;
                }

                target.SetCarriedBy(this);
                target.OnCarried();
                carrying.Add(target);
            }

            UpdateCarryingInfo();

            RecalculateMovementSpeed();
        }

        public void AbortPathAsUnsafe()
        {
            StopMovement();

            Message("It's dangerous!");
        }

        public override bool SetMoveTarget(Func<Vector3> target, bool forceChangePathNow = false, float? pathStartTime = null,
            Action pathNotAccessibleAction = null, bool resetWhenNotAccessible = false, bool onlyWhenPathPossible = false,
            bool forceThisPathUntilComplete = false, Func<IdleRotationTarget> idleRotationTarget = null,
            MovementPathType pathType = MovementPathType.Unknown, bool updatePathSmoothing = false)
        {
            if (target != null && pathType != MovementPathType.PlayerOrder && CanCurrentlyAvoidPathToDangerousAreas()) // manual order does no checks
            {
                var targetPos = target();

                var targetPosInt = Gamesystem.Instance.StructuresTilemap.WorldToCell(targetPos);

                if (!Gamesystem.Instance.TileNotifier.IsTileSafe(targetPosInt))
                {
                    return false;
                }
            }

            return base.SetMoveTarget(target, forceChangePathNow, pathStartTime, pathNotAccessibleAction, resetWhenNotAccessible, onlyWhenPathPossible, forceThisPathUntilComplete, idleRotationTarget, pathType, updatePathSmoothing);
        }

        public override void PathFindFinishedCallback(Path p)
        {
            base.PathFindFinishedCallback(p);

            if (CanCurrentlyAvoidPathToDangerousAreas() && !CheckCurrentPathIsSafe())
            {
                AbortPathAsUnsafe();
            }
        }

        public bool CheckCurrentPathIsSafe()
        {
            var maxDistanceToLookAhead2 = avoidDangerousAreasLookAhead * avoidDangerousAreasLookAhead;
            var position = GetPosition();
            var tilemap = Gamesystem.Instance.StructuresTilemap;

            var currentPath = GetCurrentPath();
            if (currentPath != null && GetCurrentPathType() != MovementPathType.PlayerOrder)
            {
                if (currentPath is ABPath abPath)
                {
                    bool pathSafe = true;

                    if (!Utils.CheckPositionSafe(abPath.endPoint))
                    {
                        pathSafe = false;
                    }

                    for (var index = 0; index < abPath.path.Count; index++)
                    {
                        var node = abPath.path[index];
                        var nodePos = (Vector3)node.position;

                        if (Utils.Dist2(position, nodePos) > maxDistanceToLookAhead2)
                        {
                            // other nodes are too far to be checked
                            return true;
                        }

                        var nodePosInt = tilemap.WorldToCell(nodePos);

                        if (!Gamesystem.Instance.TileNotifier.IsTileSafe(nodePosInt))
                        {
                            pathSafe = false;
                            break;
                        }
                    }

                    return pathSafe;
                }
            }

            return true;
        }

        public bool IsTryingToAvoidPathsToDangerousAreas()
        {
            return (avoidPathsToDangerousAreas && GetCurrentPathType() != MovementPathType.PlayerOrder) && CanWork();
        }

        public bool IsTryingToAvoidWorkInDangerousAreas()
        {
            return (avoidWorkInDangerousAreas && GetCurrentPathType() != MovementPathType.PlayerOrder) && CanWork();
        }

        public bool CanCurrentlyAvoidWorkInDangerousAreas()
        {
            if (!IsTryingToAvoidWorkInDangerousAreas()) return false;

            if (IsInDangerousPosition()) return false;

            if (isCurrentlyGettingAwayFromDangerousArea) return false;

            return true;
        }

        public bool CanCurrentlyAvoidPathToDangerousAreas()
        {
            if(!IsTryingToAvoidPathsToDangerousAreas()) return false;

            if (IsInDangerousPosition()) return false;

            if (isCurrentlyGettingAwayFromDangerousArea) return false;

            return true;
        }

        public bool CheckIfSafeToWorkAtPosition(Vector3 position)
        {
            if (!CanCurrentlyAvoidWorkInDangerousAreas()) return true;

            return Utils.CheckPositionSafe(position);
        }

        public bool IsInDangerousPosition()
        {
            var node = AstarPath.active.GetNearest(GetPosition());
            if (node.node is GridNode n)
            {
                if (n.isDangerous)
                {
                    return true;
                }
            }

            return false;
        }

        public virtual int GetCarryingResourceAmount(GameResource resource)
        {
            int count = 0;

            foreach (Entity entity in carrying)
            {
                if (entity is Resource res)
                {
                    if (res.GetResourceType() == resource)
                    {
                        count += res.amount;
                    }
                }
            }

            return count;
        }
        
        public GameResource? GetFirstCarriedResource()
        {
            foreach (Entity entity in carrying)
            {
                if (entity is Resource res)
                {
                    return res.GetResourceType();
                }
            }

            return null;
        }

        public virtual bool CarryingAnythingExceptResourceOfType(params GameResource[] resourceToExclude)
        {
            foreach (Entity entity in carrying)
            {
                if (entity is Resource res)
                {
                    if (!resourceToExclude.Contains(res.GetResourceType()))
                    {
                        return true;
                    }
                }
                else
                {
                    return true;
                }
            }
            return false;
        }

        public bool CanStillCarry()
        {
            return GetTotalCarried() < maximumCarry;
        }

        public int GetTotalCarried()
        {
            int size = 0;
            foreach (Entity entity in this.carrying)
            {
                size += GetCarryEntityCapacityMultiplier(entity);
            }
            return size;
        }

        public override float GetCarryMovementBonus()
        {
            if (carrying.Any())
            {
                return carrySlowDown;
            }

            return 1f;
        }

        /// <summary>
        /// drop a carried entity on the specified position
        /// </summary>
        /// <param name="entity">entity to be dropped</param>
        /// <param name="position">position where to drop it</param>
        /// <param name="removePhysics">if true, remove physics of the dropped item</param>
        public virtual void Drop(Entity entity, Vector3 position, bool removePhysics)
        {
            if (entity != null)
            {
                entity.SetCarriedBy(null);
                entity.transform.position = position;
                if (removePhysics)
                {
                    entity.RemovePhysics();
                }
                else
                {
                    entity.AddPhysics();
                }
                
                entity.OnDropped();
            }

            carrying.Remove(entity);

            UpdateCarryingInfo();

            RecalculateMovementSpeed();
        }

        public bool HasNoFocus()
        {
            return focus == WorkerFocus.None; // && activities.All(a => a.GetActivityType() != ActivityType.Work);
        }

        public override void OnMentalStatusChange(SoldierMentalStatus status)
        {
            base.OnMentalStatusChange(status);

            if (status == SoldierMentalStatus.Panic || status == SoldierMentalStatus.FastRetreat || !IsDefaultAiState())
            {
                StopWorkActivities();
            }
        }

        private bool CanPickupDeadZombies()
        {
            return this.focus == WorkerFocus.CarryCorpse && this.CanStillCarry();
        }

        public override void OnTriggerEnter2D(Collider2D collider)
        {
            base.OnTriggerEnter2D(collider);

            if (CanPickupDeadZombies())
            {
                var entity = collider.GetEntity();
                if (entity != null && entity is Zombie zombie && !zombie.isAlive && zombie.carriedBy == null)
                {
                    Carry(mainDrawNearTarget);
                    PlayZombiePickupSound();
                }
            }
        }

        public override void OnCollisionEnter2D(Collision2D collision)
        {
            base.OnCollisionEnter2D(collision);

            if (CanPickupDeadZombies())
            {
                var entity = collision.gameObject.GetEntity();
                if (entity != null && entity is Zombie zombie && !zombie.isAlive && zombie.carriedBy == null)
                {
                    Carry(mainDrawNearTarget);
                    PlayZombiePickupSound();
                }
            }
        }

        private List<Entity> drawNearby = new List<Entity>();
        public Entity mainDrawNearTarget = null;

        public float drawNearDistance = 5f;
        public float drawNearDistance2 = 6f;
        public float drawNearForce = 5;
        public bool isDrawingNear;
        public float pickupDistance = .5f;

        public int drawNearRaycastCount = 32;
        public int drawMearAnglePerCast = 1;

        private float nextDrawNearRaycastTime = 0;
        private float drawNearRaycastInterval = 0.2f;

        private float nextDrawNearCalculationTime = 0;
        private float drawNearCalculationInterval = 0.1f;

        public void SetMainDrawNearTarget(Entity e)
        {
            mainDrawNearTarget = e;
            drawNearby.Add(e);
        }

        public void SetIsDrawingNear(bool b)
        {
            if (!isDrawingNear && b)
            {
                isDrawingNear = b;
                DisableMovement();
            }
            else if (!b && isDrawingNear)
            {
                isDrawingNear = b;
                EnableMovement();
            }
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();

            if (this.focus == WorkerFocus.CarryCorpse && Time.time > nextDrawNearCalculationTime)
            {
                nextDrawNearCalculationTime = Time.time + drawNearCalculationInterval;

                if (drawNearby.Count > 0)
                {
                    var from = GetPosition();

                    if (Time.time > nextDrawNearRaycastTime)
                    {
                        nextDrawNearRaycastTime = Time.time + drawNearRaycastInterval;

                        const int zombieCapacityMultiplier = 1;

                        int canDraw = (maximumCarry - GetTotalCarried()) / zombieCapacityMultiplier;

                        if (canDraw > 0)
                        {
                            for (int i = 0; i < drawNearRaycastCount; i++)
                            {
                                if (canDraw <= 0) break;

                                var all = Physics2D.RaycastAll(from, GetForwardVector((i - drawNearRaycastCount / 2) * drawMearAnglePerCast), drawNearDistance2);

                                foreach (RaycastHit2D hit2D in all)
                                {
                                    if (canDraw <= 0) break;

                                    var entity = hit2D.collider.gameObject.GetEntity();
                                    if (entity != null && entity is Zombie zombie && !zombie.isAlive && !zombie.isInZombieStorage && Utils.CanCarry(zombie, this))
                                    {
                                        if (mainDrawNearTarget != zombie && zombie.markedCarriedById == null)
                                        {
                                            canDraw--;
                                            zombie.markedCarriedById = GetEntityId();
                                            zombie.SetDrawnBy(GetEntityId());

                                            drawNearby.Add(zombie);

                                            zombie.UnregisterDeadBodyForBlockedPath();
                                        }
                                    }
                                }
                            }
                        }
                    }

                    bool deleteAny = false;
                    bool drawingAny = false;

                    foreach (Entity entity in drawNearby)
                    {
                        var dist = Utils.Dist2(from, entity.GetBoundsPosition(from));

                        if (dist < drawNearDistance2 * drawNearDistance2
                            && entity.markedCarriedById == GetEntityId()
                            && !entity.isAlive
                            && entity.carriedBy == null
                            && (entity is Zombie zombie && !zombie.isInZombieStorage && Utils.CanCarry(zombie, this)))
                        {
                            if (!drawingAny)
                            {
                                drawingAny = true;
                                SetIsDrawingNear(true);
                                SetRotationTarget(entity.GetPosition());
                            }

                            entity.SetDrawnBy(GetEntityId());

                            MoveTowardsOrPickup(dist, from, entity);
                        }
                        else
                        {
                            if (mainDrawNearTarget != entity)
                            {
                                entity.markedCarriedById = null;
                                entity.SetDrawnBy(null);
                                deleteAny = true;

                                if (entity is Character character && character.carriedBy == null)
                                {
                                    character.RegisterDeadBodyForBlockedPath();
                                }
                            }
                        }
                    }

                    if (deleteAny)
                    {
                        foreach (var e in drawNearby.Where(z => z.markedCarriedById != GetEntityId()))
                        {
                            e.SetDrawnBy(null);
                        }

                        drawNearby = drawNearby.Where(z => z.markedCarriedById == GetEntityId()).ToList();
                    }

                    SetIsDrawingNear(drawingAny);
                }
            }
        }

        private void MoveTowardsOrPickup(float dist, Vector3 sourcePosition, Entity e)
        {
            if (dist < pickupDistance*pickupDistance)
            {
                Carry(e);
                PlayZombiePickupSound();
            }
            else
            {
                Vector3 direction = (e.GetPosition() - sourcePosition).normalized;
                e.rb.AddForce(direction * -1 * drawNearForce);
            }
        }

        public override void OnDie(Entity killer)
        {
            base.OnDie(killer);

            if (drawNearby.Count > 0)
            {
                foreach (Entity entity in drawNearby)
                {
                    entity.markedCarriedById = null;
                    entity.SetDrawnBy(null);

                    //TODO respawn him

                    if (entity is Character character)
                    {
                        character.RegisterDeadBodyForBlockedPath();
                    }
                }
            }

            drawNearby.Clear();
        }

        // Update is called once per frame
        public override void Update()
        {
            base.Update();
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

            //Gamesystem.Instance.GameobjectSelector.selectables.Remove(this);
        }

        public virtual void OnHarvestHit(Entity harvestTarget)
        {
            var drop = harvestTarget.OnHarvestBeingHit(this);
            if (drop != null)
            {
                foreach (var entity in drop)
                {
                    if (CanStillCarry())
                    {
                        Carry(entity);
                    }
                }
            }
        }

        public virtual void OnHarvestPickup(Entity harvestTarget)
        {
            var drop = this.harvestTarget.OnHarvestedPickup(this);
            if (drop != null)
            {
                foreach (var entity in drop)
                {
                    if (CanStillCarry())
                    {
                        Carry(entity);
                    }
                }
            }
        }

        /// <summary>
        /// sets new worker focus and stops all previous work activities
        /// </summary>
        public virtual void SetWorkFocus(WorkerFocus focus)
        {
            UnpauseActivities();

            if (this.focus == focus)
            {
                return;
            }

            StopWorkActivities();
            ClearWorkFocus();

            this.focus = focus;
        }

        public override void DoAnyBackgroundCheck()
        {
            base.DoAnyBackgroundCheck();
            // this can happen if a bg job to find eg. oven was running and user quickly switched between two jobs

            if (focus != WorkerFocus.FoodGatherer && assignedOven != null)
            {
                SetAssignedOven(null);
            }

            if (focus != WorkerFocus.WorkshopWorker && workshopBench != null)
            {
                workshopBench.assignedWorker = null;
                workshopBench = null;
            }

            if (focus != WorkerFocus.MonsterExtractor && assignedMonsterExtractor != null)
            {
                assignedMonsterExtractor.assignedWorker = null;
                assignedMonsterExtractor = null;
            }
        }

        public virtual void ClearWorkFocus()
        {
            if (workshopBench != null)
            {
                workshopBench.assignedWorker = null;
                workshopBench = null;
            }

            SetAssignedOven(null);

            if (assignedMonsterExtractor != null)
            {
                assignedMonsterExtractor.assignedWorker = null;
                assignedMonsterExtractor = null;
            }
        }

        public void SetAssignedOven(Oven oven)
        {
            if (assignedOven == oven) return;

            if (assignedOven != null)
            {
                assignedOven.assignedWorker = null;
            }

            assignedOven = oven;

            if (assignedOven != null)
            {
                assignedOven.assignedWorker = this;
            }

            Gamestatus.Instance.UpdatePopulationLimit();
        }

        private static void OnDoNothing(List<Entity> obj, int val)
        {
            foreach (Worker worker in obj.Where(o => o is Worker))
            {
                worker.SetWorkFocus(WorkerFocus.None);

                Gamesystem.Instance.GamespaceCanvas.AddMessage(worker.GetPosition(), "I'll relax", 1f);
            }
        }

        private static void OnWaitHere(List<Entity> obj, int val)
        {
            foreach (Worker worker in obj.Where(o => o is Worker))
            {
                worker.PauseActivities(val == 1 ? false : true);

                if (val == 0)
                {
                    Gamesystem.Instance.GamespaceCanvas.AddMessage(worker.GetPosition(), "I'll wait", 1f);
                }
                else
                {
                    Gamesystem.Instance.GamespaceCanvas.AddMessage(worker.GetPosition(), "I'll continue", 1f);
                }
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
                        preferedSlotIndex = 1,
                        defaultLabel = "Stop Work",
                        onClick = OnDoNothing,
                        icon = Gamesystem.References.orderStopIcon
                    },
                    new PlayerOrder
                    {
                        preferedSlotIndex = 2,
                        defaultLabel = "Pause work",
                        onClick = OnWaitHere,
                        getLabelFunc = (ch) => (((Worker)ch).isPausingActivities ? "Continue work" : "Pause work"),
                        getValue = (ch) => (((Worker)ch).isPausingActivities ? 1 : 0),
                        icon = Gamesystem.References.orderPauseWorkIcon,
                        iconFunc = (ch) => (((Worker)ch).isPausingActivities ? Gamesystem.References.orderContinueWorkIcon : Gamesystem.References.orderPauseWorkIcon),
                    },
                    /*new PlayerOrder
                    {
                        preferedSlotIndex = 2,
                        defaultLabel = "Avoid dangerous work",
                        onClick = OnAvoidDanger,
                        getLabelFunc = (ch) =>
                        {
                            var worker = (Worker) ch;

                            if (worker.avoidPathsToDangerousAreas && worker.avoidWorkInDangerousAreas)
                            {
                                return "Ignore danger";
                            }
                            else if (worker.avoidWorkInDangerousAreas)
                            {
                                return "Avoid dangerous areas and work";
                            }
                            else
                            {
                                return "Avoid dangerous work";
                            }
                        },
                        getValue = (ch) =>
                        {
                            var worker = (Worker) ch;

                            if (worker.avoidPathsToDangerousAreas && worker.avoidWorkInDangerousAreas)
                            {
                                return 0; // avoiduje nebezpecny work i cesty
                            }
                            else if (worker.avoidWorkInDangerousAreas)
                            {
                                return 2; // avoiduje jen nebezpecny work
                            }
                            else
                            {
                                return 1; // neavoiduje nic
                            }
                        },
                        icon = Gamesystem.References.killIcon,
                        iconFunc = (ch) =>
                        {
                            var worker = (Worker) ch;

                            if (worker.avoidPathsToDangerousAreas && worker.avoidWorkInDangerousAreas)
                            {
                                //TODO rozdilne ikony
                                return Gamesystem.References.killIcon;
                            }
                            else if (!worker.avoidPathsToDangerousAreas)
                            {
                                return Gamesystem.References.killIcon;
                            }
                            else
                            {
                                return Gamesystem.References.killIcon;
                            }
                        }
                    },*/
                };
            }

            return actions.ToList();
        }

        private static void OnAvoidDanger(List<Entity> obj, int val)
        {
            foreach (Worker worker in obj.Where(o => o is Worker))
            {
                switch (val)
                {
                    case 0:
                    {
                        worker.avoidWorkInDangerousAreas = false;
                        worker.avoidPathsToDangerousAreas = false;

                        Gamesystem.Instance.GamespaceCanvas.AddMessage(worker.GetPosition(), "I will avoid danger.", 1f);
                        break;
                    }
                    case 1:
                    {
                        worker.avoidWorkInDangerousAreas = true;
                        worker.avoidPathsToDangerousAreas = false;

                        Gamesystem.Instance.GamespaceCanvas.AddMessage(worker.GetPosition(), "I will avoid dangerous work.", 1f);
                        break;
                    }
                    case 2:
                    {
                        worker.avoidWorkInDangerousAreas = true;
                        worker.avoidPathsToDangerousAreas = true;

                        Gamesystem.Instance.GamespaceCanvas.AddMessage(worker.GetPosition(), "I will avoid dangerous work and areas.", 1f);
                        break;
                    }
                }
            }
        }

        public override string GetEntityUiTitle()
        {
            return $"Worker";
        }

        public override string GetUiStatsDescription()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"HP: {hp} / {maxHp}");
            if (armor > 0) sb.AppendLine($"Armor: {armor} / {maxArmor}");
            sb.AppendLine($"Focus: {focus.GetWorkerFocusName()}");

            sb.AppendLine($"Armor type: {armorType.ToString()}");

            if (armorStrength > 0)
            {
                sb.AppendLine($"Armor strength: {armorStrength}");
            }

            return sb.ToString();
        }

        private bool ForceBringDeadZombie(Zombie zombie)
        {
            Gamesystem.Instance.ActivityOrchestrator.AddWorkerManualOrder(this, () =>
            {
                UnpauseActivities();
                
                OnManualOrder();

                if (GetActivity(typeof(PickupZombieActivity)) is PickupZombieActivity activity)
                {
                    return activity.AddZombieToCarry(this, zombie, false, true);
                }
                else
                {
                    //TODO kdyz uz neco nese, odnes to 

                    // if worker has no work focus yet, set his focus to transporting resources
                    if (focus != WorkerFocus.CarryCorpse)
                    {
                        Message("I will be carrying dead bodies", 1f, .5f);

                        SetWorkFocus(WorkerFocus.CarryCorpse);

                        carrierPolicy = CarrierPolicy.DoAll;
                    }

                    SetMainWorkActivity(new PickupZombieActivity(this, new List<Zombie>() { zombie }, true));

                    return true;
                }
            });

            return true;
        }
        
        private bool ForceClickConstructionEntity(ConstructionEntity constructionEntity, bool makeOnlyTrap)
        {
            if (!Gamesystem.Instance.MapEditor.automaticContinousConstruction) return false;
            
            Gamesystem.Instance.ActivityOrchestrator.AddWorkerManualOrder(this, () =>
            {
                UnpauseActivities();
                
                OnManualOrder();

                var entity = constructionEntity.prefab.GetEntity();
                if (entity is Trap)
                {
                    UnpauseActivities();

                    if (focus != WorkerFocus.ReloadTraps)
                    {
                        Message("I will be reloading traps", 1f, .5f);
                        SetWorkFocus(WorkerFocus.ReloadTraps);
                    }

                    OnManualOrder();

                    if (GetActivity(typeof(ReloadTrapActivity)) is ReloadTrapActivity activity)
                    {
                        return activity.AddOrRemoveTrapBeingConstructed(constructionEntity, this, makeOnlyTrap);
                    }
                    else
                    {
                        SetMainWorkActivity(new ReloadTrapActivity(constructionEntity, this));
                        return true;
                    }
                }

                return false;
            });

            return true;
        }

        public bool ForceReloadTrap(Trap trap, bool makeOnlyTrap, bool forceNow=false, bool onlyIfNotBeingReloadedAlready=false)
        {
            Func<bool> order = () =>
            {
                UnpauseActivities();

                if (onlyIfNotBeingReloadedAlready)
                {
                    if (trap.assignedWorkers.Any())
                    {
                        return false;
                    }
                }

                if (focus != WorkerFocus.ReloadTraps)
                {
                    Message("I will be reloading traps", 1f, .5f);
                    SetWorkFocus(WorkerFocus.ReloadTraps);
                }

                OnManualOrder();

                if (GetActivity(typeof(ReloadTrapActivity)) is ReloadTrapActivity activity)
                {
                    return activity.AddOrRemoveTrap(trap, this, makeOnlyTrap);
                }
                else
                {
                    SetMainWorkActivity(new ReloadTrapActivity(trap));
                    return true;
                }
            };

            if (forceNow)
            {
                return order();
            }

            Gamesystem.Instance.ActivityOrchestrator.AddWorkerManualOrder(this, order);

            return true;
        }

        private bool ForceCarryResource(Resource resource)
        {
            Gamesystem.Instance.ActivityOrchestrator.AddWorkerManualOrder(this, () =>
            {
                UnpauseActivities();
                
                OnManualOrder();

                if (GetActivity(typeof(PickupResourceActivity)) is PickupResourceActivity activity)
                {
                    return activity.AddResourceToPickup(this, resource);
                }
                else
                {
                    SetMainWorkActivity(new PickupResourceActivity(this, new List<Resource>() { resource }));
                    return true;
                }
            });

            return true;
        }

        private bool ForceChopDownTree(Tree tree)
        {
            if (!tree.isAlive || !tree.CanBeHarvested())
            {
                return false;
            }

            /*if (!Gamestatus.Instance.CanMine(GameResource.Wood))
            {
                Message($"We have no {GameResource.Wood} resource collector!");
                return true;
            }*/
            
            Gamesystem.Instance.ActivityOrchestrator.AddWorkerManualOrder(this, () =>
            {
                UnpauseActivities();

                if (focus != WorkerFocus.Woodcutter)
                {
                    SetWorkFocus(WorkerFocus.Woodcutter);
                    Message("I will be cutting trees", 1f, .5f);
                }
                
                OnManualOrder();

                SetMainWorkActivity(new HarvestActivity(this, tree));

                return true;
            });

            return true;
        }

        private bool ForceCollectNearestResource(ResourceCollector collector)
        {
            Gamesystem.Instance.ActivityOrchestrator.AddWorkerManualOrder(this, () =>
            {
                UnpauseActivities();

                var buffer = new Collider2D[1024];

                var count = Utils.GetObjectsAtPosition(collector.GetPosition(), buffer, 15f, Utils.resourcesLayer);

                List<Entity> entitiesToHarvest = new List<Entity>();

                for (int i = 0; i < count; i++)
                {
                    var coll = buffer[i];

                    var entity = coll.GetEntity();

                    if (entity != null && collector.CanHarvest(entity))
                    {
                        entitiesToHarvest.Add(entity);
                    }
                }

                StartCoroutine(Utils.FindEntityWithShortestPath(this, collector.GetPosition(), entitiesToHarvest.ToArray(), (target) =>
                {
                    if (target != null && this != null && isAlive)
                    {
                        if (target is Tree tree)
                        {
                            ForceChopDownTree(tree);
                            OnManualOrder();
                        }
                        else if (target is Rock rock)
                        {
                            ForceMineRock(rock);
                            OnManualOrder();
                        }
                    }
                }));

                return true;
            });

            return true;
        }

        private bool ForceMineRock(Rock rock)
        {
            /*if (!Gamestatus.Instance.CanMine(rock.resource))
            {
                Message($"We have no {rock.resource} resource collector!");
                return true;
            }*/
            
            Gamesystem.Instance.ActivityOrchestrator.AddWorkerManualOrder(this, () =>
            {
                UnpauseActivities();

                if (focus != WorkerFocus.Miner)
                {
                    SetWorkFocus(WorkerFocus.Miner);

                    Message("I will be mining.", 1f, .5f);
                }
                
                OnManualOrder();

                SetMainWorkActivity(new HarvestActivity(this, rock));

                return true;
            });

            return true;
        }

        private bool ForceFruitBush(FruitBush bush)
        {
            Gamesystem.Instance.ActivityOrchestrator.AddWorkerManualOrder(this, () =>
            {
                UnpauseActivities();

                if (focus != WorkerFocus.FoodGatherer)
                {
                    SetWorkFocus(WorkerFocus.FoodGatherer);

                    Message("I will be gathering food.", 1f, .5f);
                }
                
                OnManualOrder();

                SetMainWorkActivity(new HarvestActivity(this, bush));

                return true;
            });

            return true;
        }

        private bool ForceCarryFromStorageBox(StorageBox box)
        {
            Gamesystem.Instance.ActivityOrchestrator.AddWorkerManualOrder(this, () =>
            {
                UnpauseActivities();
                
                OnManualOrder();

                SetMainWorkActivity(new RetrieveResourceFromStorageActivity(this, box));
                return true;
            });

            return true;
        }

        private bool ForceCarryToStorageBox(StorageBox box)
        {
            Gamesystem.Instance.ActivityOrchestrator.AddWorkerManualOrder(this, () =>
            {
                UnpauseActivities();

                if (this.carrying.Any())
                {
                    OnManualOrder();
                    
                    SetMainWorkActivity(new CarryResourceToStorageActivity(box));
                    return true;
                }
                else
                {
                    if (box is CorpseStorageBox && focus != WorkerFocus.CarryCorpse)
                    {
                        Message("I will be carrying dead bodies", 1f, .5f);
                        
                        OnManualOrder();

                        SetWorkFocus(WorkerFocus.CarryCorpse);

                        carrierPolicy = CarrierPolicy.DoAll;

                        return true;
                    }
                }

                return false;
            });

            return true;
        }

        private bool ForceWorkInFarmCropField(CropField cropField)
        {
            /*if (assignedOven == null)
            {
                var foundOven = Gamesystem.Instance.ActivityOrchestrator.foodGathererOrchestrator.GetFreeOven();
                if (foundOven == null)
                {
                    Message("There are no free Ovens.");
                    return true;
                }
            }*/

            Gamesystem.Instance.ActivityOrchestrator.AddWorkerManualOrder(this, () =>
            {
                UnpauseActivities();
                
                OnManualOrder();
                
                if (assignedOven == null)
                {
                    var foundOven = Gamesystem.Instance.ActivityOrchestrator.foodGathererOrchestrator.GetFreeOven();
                    if (foundOven == null)
                    {
                        Message("There are no free Ovens.");
                        return false;
                    }

                    SetWorkFocus(WorkerFocus.FoodGatherer);

                    SetAssignedOven(foundOven);
                }
                return true;
            });

            return true;
        }

        private bool ForceWorkInFarmOven(Oven preferredOven)
        {
            Gamesystem.Instance.ActivityOrchestrator.AddWorkerManualOrder(this, () =>
            {
                UnpauseActivities();
                if (preferredOven != null && assignedOven == preferredOven)
                {
                    // uz tu pracuje
                    return true;
                }

                if (assignedOven != null)
                {
                    SetAssignedOven(null);
                }

                var foundOven = Gamesystem.Instance.ActivityOrchestrator.foodGathererOrchestrator.GetFreeOven(preferredOven);
                if (foundOven == null)
                {
                    foundOven = Gamesystem.Instance.ActivityOrchestrator.foodGathererOrchestrator.GetFreeOven();

                    if (foundOven == null)
                    {
                        Message("There are no free Ovens.");
                        return false;
                    }
                }
                
                OnManualOrder();

                SetWorkFocus(WorkerFocus.FoodGatherer);

                SetAssignedOven(foundOven);

                return true;
            });

            return true;
        }

        private bool ForceWorkInMonsterExtractor(MonsterExtractor prefered)
        {
            Gamesystem.Instance.ActivityOrchestrator.AddWorkerManualOrder(this, () =>
            {
                UnpauseActivities();
                if (prefered != null && assignedMonsterExtractor == prefered)
                {
                    // uz tu pracuje
                    return true;
                }

                if (assignedMonsterExtractor != null)
                {
                    assignedMonsterExtractor.assignedWorker = null;
                    assignedMonsterExtractor = null;
                }

                var foundExtractor = Gamesystem.Instance.ActivityOrchestrator.monsterExtractorOrchestrator.GetFreeMonsterExtractor(prefered);
                if (foundExtractor == null)
                {
                    foundExtractor = Gamesystem.Instance.ActivityOrchestrator.monsterExtractorOrchestrator.GetFreeMonsterExtractor();

                    if (foundExtractor == null)
                    {
                        Message("There are no free Extractors.");
                        return false;
                    }
                }
                
                OnManualOrder();

                SetWorkFocus(WorkerFocus.MonsterExtractor);

                assignedMonsterExtractor = foundExtractor;
                foundExtractor.assignedWorker = this;

                return true;
            });

            return true;
        }

        private bool ForceWorkInWorkshopBench(WorkshopBench preferedWorkshopBench)
        {
            Gamesystem.Instance.ActivityOrchestrator.AddWorkerManualOrder(this, () =>
            {
                UnpauseActivities();
                if (preferedWorkshopBench != null && workshopBench == preferedWorkshopBench)
                {
                    // uz tu pracuje
                    return true;
                }

                if (workshopBench != null)
                {
                    workshopBench.assignedWorker = null;
                    workshopBench = null;
                }
                
                OnManualOrder();

                var freeBench = Gamesystem.Instance.ActivityOrchestrator.workshopOrchestrator.GetWorkshopBenchToWorkAt(preferedWorkshopBench);
                if (freeBench != null)
                {
                    SetWorkFocus(WorkerFocus.WorkshopWorker);

                    this.workshopBench = freeBench;
                    this.workshopBench.assignedWorker = this;
                }
                else
                {
                    freeBench = Gamesystem.Instance.ActivityOrchestrator.workshopOrchestrator.GetWorkshopBenchToWorkAt();

                    if (freeBench != null)
                    {
                        SetWorkFocus(WorkerFocus.WorkshopWorker);

                        this.workshopBench = freeBench;
                        this.workshopBench.assignedWorker = this;
                    }
                    else
                    {
                        Message("There are no free Workshop benches.");
                        return false;
                    }
                }

                return true;
            });

            return true;
        }

        public override void OnPlayerMovementTargetChange()
        {
            base.OnPlayerMovementTargetChange();

            UpdateOrderVisualization();
        }

        public override bool OnGoToOrder(Vector3 goToPosition)
        {
            //var roomAtPos = RoomUtils.GetRoomAtPosition(goToPosition);

            //if (roomAtPos != null)
            //{
            //    switch (roomAtPos.GetRoomType())
            //    {
            //        case RoomType.ZombieExtractor:
            //        {
            //            /*if (GetActivity(typeof(CarryZombiesActivityOLD)) is CarryZombiesActivityOLD activity)
            //            {
            //                UnpauseActivities();
            //                if (activity.ForceBringDeadBodiesBack(this))
            //                {
            //                    Message("I'll bring it back");
            //                    return true;
            //                }
            //            }*/

            //            break;
            //        }
            //    }
            //}

            var colliders = Utils.GetObjectsAtPosition(goToPosition);
            foreach (Collider2D collider in colliders)
            {
                var colliderEntity = collider.GetEntity();
                
                if (colliderEntity is Zombie zombie && !zombie.isAlive && zombie.carriedBy == null)
                {
                    if (ForceBringDeadZombie(zombie))
                    {
                        Message("I'll carry it");
                        return true;
                    }
                }
                else if (colliderEntity is Trap trap && trap.isAlive)
                {
                    if (!trap.assignedWorkers.Any() || trap.assignedWorkers.Contains(this))
                    {
                        bool ctrl = Input.GetKey(KeyCode.LeftControl);

                        if (ForceReloadTrap(trap, !ctrl))
                        {
                            Message("I'll reload it");
                            return true;
                        }
                    }
                }
                else if (colliderEntity is Resource resource && resource.carriedBy == null)
                {
                    if (ForceCarryResource(resource))
                    {
                        Message("I'll bring it to the storage.");
                        return true;
                    }
                }
                else if (colliderEntity is Tree tree)
                {
                    if (ForceChopDownTree(tree))
                    {
                        //Message("I'll chop it down.");
                        return true;
                    }
                }
                else if (colliderEntity is Rock rock)
                {
                    if (ForceMineRock(rock))
                    {
                        //Message("I'll mine it.");
                        return true;
                    }
                }
                else if (colliderEntity is ResourceCollector collector)
                {
                    if (ForceCollectNearestResource(collector))
                    {
                        //Message("I'll mine it.");
                        return true;
                    }
                }
                else if (colliderEntity is FruitBush bush)
                {
                    if (ForceFruitBush(bush))
                    {
                        Message("I'll mine it.");
                        return true;
                    }
                }
                else if (colliderEntity is CorpseStorageBox corpseBox)
                {
                    if (ForceCarryToStorageBox(corpseBox))
                    {
                        Message("I'll move it to the storage.");
                        return true;
                    }
                }
                else if (colliderEntity is StorageBox box)
                {
                    if (ForceCarryToStorageBox(box))
                    {
                        Message("I'll bring it back.");
                        return true;
                    }
                }
                else if (collider.GetConstructionEntity() is ConstructionEntity entity)
                {
                    bool ctrl = Input.GetKey(KeyCode.LeftControl);

                    if (ForceClickConstructionEntity(entity, !ctrl))
                    {
                        //Message("I'll build it.");
                        return true;
                    }
                }
                else if (colliderEntity is CropField field)
                {
                    if (ForceWorkInFarmCropField(field))
                    {
                        Message("I'll farm stuff");
                        return true;
                    }
                }
                else if (colliderEntity is Oven oven)
                {
                    if (ForceWorkInFarmOven(oven))
                    {
                        Message("I'll farm stuff");
                        return true;
                    }
                }
                else if (colliderEntity is MonsterExtractor extractor)
                {
                    if (ForceWorkInMonsterExtractor(extractor))
                    {
                        Message("I'll extract monsters.");
                        return true;
                    }
                }
                else if (colliderEntity is WorkshopBench workshopBench)
                {
                    if (ForceWorkInWorkshopBench(workshopBench))
                    {
                        Message("I'll craft stuff.");
                        return true;
                    }
                }
            }

            if (HasWorkActivity())
            {
                PauseActivities();
            }

            return false;
        }

        private void UnpauseActivities()
        {
            if (isPausingActivities)
            {
                isPausingActivities = false;
            }
        }

        private void PauseActivities()
        {
            if (!isPausingActivities)
            {
                Message("Pausing work");
            }

            isPausingActivities = true;
        }

        public override int GetCriticalHitChance(AttackType attackType)
        {
            return criticalHitChance;
        }

        public override float GetCriticalDamageMultiplier(AttackType type)
        {
            return criticalDamageMultiplier;
        }

        public override string GetContextMenuDropdownLabel(int dropdownIndex)
        {
            switch (dropdownIndex)
            {
                case 1:
                {
                    return "Focus";
                }
                case 2:
                {
                    switch (this.focus)
                    {
                        case WorkerFocus.None:
                            break;
                        case WorkerFocus.ReloadTraps:
                            break;
                        case WorkerFocus.CarryCorpse:
                            return "Policy";
                            break;
                        case WorkerFocus.MonsterExtractor:
                            break;
                        case WorkerFocus.TransportAndBuild:
                            return "Policy";
                        case WorkerFocus.Woodcutter:
                            return "Policy";
                        case WorkerFocus.Miner:
                            return "Policy";
                        case WorkerFocus.WorkshopWorker:
                            return "Policy";
                        case WorkerFocus.FoodGatherer:
                            break;
                    }
                    return null;
                }
                default: return "";
            }
        }

        public override IEnumerable<DropdownItem> GetContextMenuDropdownItems(int dropdownIndex)
        {
            switch (dropdownIndex)
            {
                case 1:
                {
                    return new[]
                    {
                        new DropdownItem
                        {
                            name = WorkerFocus.None.GetWorkerFocusName(),
                            value = WorkerFocus.None,
                            selected = this.focus == WorkerFocus.None
                        }, 
                        new DropdownItem
                        {
                            name = WorkerFocus.TransportAndBuild.GetWorkerFocusName(),
                            value = WorkerFocus.TransportAndBuild,
                            selected = this.focus == WorkerFocus.TransportAndBuild
                        }, 
                        new DropdownItem
                        {
                            name = WorkerFocus.CarryCorpse.GetWorkerFocusName(),
                            value = WorkerFocus.CarryCorpse,
                            selected = this.focus == WorkerFocus.CarryCorpse
                        },
                        new DropdownItem
                        {
                            name = WorkerFocus.MonsterExtractor.GetWorkerFocusName(),
                            value = WorkerFocus.MonsterExtractor,
                            selected = this.focus == WorkerFocus.MonsterExtractor
                        },
                        new DropdownItem
                        {
                            name = WorkerFocus.Woodcutter.GetWorkerFocusName(),
                            value = WorkerFocus.Woodcutter,
                            selected = this.focus == WorkerFocus.Woodcutter
                        },
                        new DropdownItem
                        {
                            name = WorkerFocus.Miner.GetWorkerFocusName(),
                            value = WorkerFocus.Miner,
                            selected = this.focus == WorkerFocus.Miner
                        },
                        new DropdownItem
                        {
                            name = WorkerFocus.ReloadTraps.GetWorkerFocusName(),
                            value = WorkerFocus.ReloadTraps,
                            selected = this.focus == WorkerFocus.ReloadTraps
                        },
                        new DropdownItem
                        {
                            name = WorkerFocus.WorkshopWorker.GetWorkerFocusName(),
                            value = WorkerFocus.WorkshopWorker,
                            selected = this.focus == WorkerFocus.WorkshopWorker
                        },
                        new DropdownItem
                        {
                            name = WorkerFocus.FoodGatherer.GetWorkerFocusName(),
                            value = WorkerFocus.FoodGatherer,
                            selected = this.focus == WorkerFocus.FoodGatherer
                        },
                    };
                }
                case 2:
                {
                    switch (this.focus)
                    {
                        case WorkerFocus.None:
                            break;
                        case WorkerFocus.ReloadTraps:
                            break;
                        case WorkerFocus.CarryCorpse:
                            return new[]
                            {
                                new DropdownItem
                                {
                                    name = "Carry collected by Trap",
                                    value = CarryCorpsePolicy.CarryCollectedByTrap,
                                    selected = this.corpseCarryPolicy == CarryCorpsePolicy.CarryCollectedByTrap
                                },
                                new DropdownItem
                                {
                                    name = "Carry all monsters",
                                    value = CarryCorpsePolicy.CarryAll,
                                    selected = this.corpseCarryPolicy == CarryCorpsePolicy.CarryAll
                                },
                                new DropdownItem
                                {
                                    name = "Skip zombies",
                                    value = CarryCorpsePolicy.SkipZombies,
                                    selected = this.corpseCarryPolicy == CarryCorpsePolicy.SkipZombies
                                }
                            };
                        case WorkerFocus.TransportAndBuild:
                            return new[]
                            {
                                new DropdownItem
                                {
                                    name = "Build & Carry",
                                    value = CarrierPolicy.DoAll,
                                    selected = this.carrierPolicy == CarrierPolicy.DoAll
                                }, 
                                new DropdownItem
                                {
                                    name = "Build",
                                    value = CarrierPolicy.Build,
                                    selected = this.carrierPolicy == CarrierPolicy.Build
                                }, 
                                new DropdownItem
                                {
                                    name = "Carry resources",
                                    value = CarrierPolicy.CarryResources,
                                    selected = this.carrierPolicy == CarrierPolicy.CarryResources
                                },
                            };
                        case WorkerFocus.Woodcutter:
                        case WorkerFocus.FoodGatherer:
                            break;
                        case WorkerFocus.WorkshopWorker:
                            return new[]
                            {
                                new DropdownItem
                                {
                                    name = "Craft Arrows",
                                    value = WorkshopWorkerPolicy.CraftArrow,
                                    selected = this.workshopWorkerPolicy == WorkshopWorkerPolicy.CraftArrow
                                },
                                new DropdownItem
                                {
                                    name = "Craft Stone ammo",
                                    value = WorkshopWorkerPolicy.CraftStoneAmmo,
                                    selected = this.workshopWorkerPolicy == WorkshopWorkerPolicy.CraftStoneAmmo
                                },
                            };
                        case WorkerFocus.Miner:
                            return new[]
                            {
                                new DropdownItem
                                {
                                    name = "Mine all",
                                    value = MinerPolicy.MineAll,
                                    selected = this.minerPolicy == MinerPolicy.MineAll
                                },
                                new DropdownItem
                                {
                                    name = "Mine stone",
                                    value = MinerPolicy.MineStone,
                                    selected = this.minerPolicy == MinerPolicy.MineStone
                                },
                                new DropdownItem
                                {
                                    name = "Mine sulfur",
                                    value = MinerPolicy.MineExplosium,
                                    selected = this.minerPolicy == MinerPolicy.MineExplosium
                                },
                            };
                    }

                    return null;
                }
                default: return null;
            }
        }

        public override void OnContextMenuDropdownChange(int dropdownIndex, DropdownItem item)
        {
            switch (dropdownIndex)
            {
                case 1:
                {
                    SetWorkFocus((WorkerFocus) item.value);
                    break;
                }
                case 2:
                {
                    switch (this.focus)
                    {
                        case WorkerFocus.None:
                            break;
                        case WorkerFocus.ReloadTraps:
                            break;
                        case WorkerFocus.CarryCorpse:
                            corpseCarryPolicy = (CarryCorpsePolicy)item.value;
                            break;
                        case WorkerFocus.MonsterExtractor:
                            break;
                        case WorkerFocus.TransportAndBuild:
                            carrierPolicy = (CarrierPolicy) item.value;
                            break;
                        case WorkerFocus.Woodcutter:
                            break;
                        case WorkerFocus.WorkshopWorker:
                            workshopWorkerPolicy = (WorkshopWorkerPolicy)item.value;
                            break;
                        case WorkerFocus.Miner:
                            minerPolicy = (MinerPolicy)item.value;
                            break;
                        case WorkerFocus.FoodGatherer:
                            break;
                    }
                    break;
                }
                default: throw new NotImplementedException("No dropdown of index " + dropdownIndex);
            }
        }

        public override bool ShowInfoOnMouseHover()
        {
            return true;
        }

        public void PlayCraftStartSound(GameResource resource)
        {
            //TODO zohlednit resource
            PlaySound(onCraftStartSound);
        }

        public void PlayCraftFinishedSound(GameResource resource)
        {
            //TODO zohlednit resource
            PlaySound(onCraftFinishSound);
        }

        public void PlayPickupSound(GameResource resource)
        {
            PlaySound(onCarrySound);
        }
        
        public void PlayZombiePickupSound()
        {
            PlaySound(onCarrySound);
        }

        public void PlayDropSound()
        {
            PlaySound(onDropSound);
        }

        public void SetCanWalkThroughForest(bool b)
        {
            //seeker.
        }

        public override void RegisterObject(GameObject prefab)
        {
            Gamesystem.Instance.GameobjectHolder.workers.Add(this);
        }

        public override void UnregisterObject()
        {
            Gamesystem.Instance.GameobjectHolder.workers.Remove(this);
        }

        public int GetCarryEntityCapacityMultiplier(Entity entity)
        {
            if (entity is Resource resource)
            {
                return resource.GetCarryCapacityMultiplier();
            }

            return 1;
        }

        public GameResource GetWorkshopCraftedResource()
        {
            switch (workshopWorkerPolicy)
            {
                case WorkshopWorkerPolicy.CraftArrow:
                    return GameResource.ImprovedArrow;
                case WorkshopWorkerPolicy.CraftStoneAmmo:
                    return GameResource.ImprovedStoneBullet;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        protected override IEnumerator OnHoverSelectedTick()
        {
            base.OnHoverSelectedTick();

            switch (focus)
            {
                case WorkerFocus.ReloadTraps:
                {
                    RemoveLines();
                    var activity = activities.OfType<ReloadTrapActivity>().FirstOrDefault();

                    if (activity != null)
                    {
                        foreach (Trap trap in activity.assignedTraps)
                        {
                            AddLine(() =>
                            {
                                if (trap != null)
                                {
                                    return new Vector3[] {this.GetPosition(), trap.GetPosition()};
                                }
                                return new Vector3[0];
                            }, LineStyle.Basic);
                        }

                        if (activity.toReloadQueue != null)
                        {
                            foreach (ConstructionEntity entity in activity.toReloadQueue)
                            {
                                AddLine(() =>
                                {
                                    if (entity != null)
                                    {
                                        return new Vector3[] {this.GetPosition(), entity.transform.position};
                                    }
                                    return new Vector3[0];
                                }, LineStyle.Basic);
                            }
                        }
                    }
                    
                    //TODO scheduled reload - dashed line?

                    break;
                }
                case WorkerFocus.Woodcutter:
                case WorkerFocus.Miner:
                {
                    List<StorageBox> allBoxes = new List<StorageBox>();

                    if(Gamesystem.Instance.GameobjectHolder.structures.TryGetValue(typeof(StorageBox), out var smallBoxes))
                    {
                        allBoxes.AddRange(smallBoxes.Cast<StorageBox>());
                    }

                    /*if (Gamesystem.Instance.GameobjectHolder.structures.TryGetValue(typeof(LargeStorageBox),
                        out var largeBoxes))
                    {
                        allBoxes.AddRange(largeBoxes.Cast<StorageBox>());
                    }*/
                    
                    var carriedResource = GetFirstCarriedResource();

                    var position = this.GetPosition();

                    var freeBoxes = allBoxes.OfType<StorageBox>().Where(b => b.IsFree() && b.isAlive && (carriedResource == null || b.CanCollectResource(carriedResource.Value))).ToList();

                    var potentialTargets = freeBoxes.Select(ab => new { s = ab, pos = ab.GetPosition()}).ToList();

                    var mp = MultiTargetPath.Construct(position, potentialTargets.Select(pt => pt.pos).ToArray(), null, null);
                    mp.pathsForAll = true;

                    Utils.CopySeekerSettingsToPath(this, mp);

                    //mp.pathsForAll = true;
                    AstarPath.StartPath(mp);
                    yield return this.StartCoroutine(mp.WaitForPath());

                    var closestPathIndex = mp.chosenTarget;

                    if (closestPathIndex > -1)
                    {
                        var dropBox = (StorageBox) potentialTargets[closestPathIndex].s;
                        RemoveLines();
                        AddLine(() =>
                        {
                            if(gameObject == null || dropBox == null) return new Vector3[0];

                            return new Vector3[] {this.GetPosition(), dropBox.GetPosition()};
                        }, LineStyle.Basic);
                    }

                    break;
                }
                case WorkerFocus.TransportAndBuild:
                {
                    //TODO ukazat sipkou kam ponese

                    //TODO
                    break;
                }
                case WorkerFocus.WorkshopWorker:
                {
                    if (workshopBench != null)
                    {
                        RemoveLines();
                        AddLine(() =>
                        {
                            if(workshopBench == null) return new Vector3[0];

                            return new Vector3[] {this.GetPosition(), workshopBench.transform.position};
                        }, LineStyle.Basic);
                    }

                    break;
                }
            }
        }

        public Trap currentOperatingTrap;

        public void SetOperatingTrap(Trap loadingTrap)
        {
            if (loadingTrap == this.currentOperatingTrap) return;

            if (currentOperatingTrap != null)
            {
                currentOperatingTrap.SetBeingOperatedBy(null);
            }

            this.currentOperatingTrap = loadingTrap;

            if (currentOperatingTrap != null)
            {
                currentOperatingTrap.SetBeingOperatedBy(this);
            }
        }
        
        private void AutofindNearbyTrapToReload()
        {
            var objects = Utils.GetObjectsAtPosition(GetPosition(), 2f);
            foreach (Collider2D o in objects.OrderBy(s => Utils.Dist2(s.transform.position, GetPosition())))
            {
                if (this.focus != WorkerFocus.ReloadTraps)
                {
                    if (o.gameObject != null && o.gameObject.GetEntity() is Trap trap)
                    {
                        ForceReloadTrap(trap, false, true, true);
                    }
                }
            }
        }
    }
}