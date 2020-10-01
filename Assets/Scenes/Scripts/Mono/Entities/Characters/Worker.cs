using System;
using System.Collections;
using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Data.Ai;
using Assets.Scenes.Scripts.Data.Ai.Modules;
using Assets.Scenes.Scripts.Data.Ai.Modules.Other;
using Assets.Scenes.Scripts.Data.Ai.Modules.Zombie;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Assets.Scenes.Scripts.Data;
using Assets.Scenes.Scripts.Data.Ai.Activities;
using Assets.Scenes.Scripts.Data.Ai.Modules.Soldiers;
using Assets.Scenes.Scripts.Data.Ai.Modules.Worker;
using Assets.Scenes.Scripts.Data.Ai.Orchestrator;
using Assets.Scenes.Scripts.Data.Upgrades.Workers;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono.Entities.Item;
using Assets.Scenes.Scripts.Mono.Entities.Structures;
using Assets.Scenes.Scripts.Mono.Entities.Traps;
using Assets.Scenes.Scripts.Mono.Rooms;
using Assets.Scenes.Scripts.Util;
using Newtonsoft.Json;
using Pathfinding;
using UnityEngine;
using Tree = Assets.Scenes.Scripts.Mono.Entities.Environment.Tree;

namespace Assets.Scenes.Scripts.Mono.Entities.Characters
{
    public enum WorkerFocus
    {
        None,
        ReloadTraps,
        TransportResources,
        Woodcutter, // TODO kdyz neexistuje storage worker, tak bude nosit drevo?
    }

    //TODO switch na roli workera

    public enum WoodcuttingPolicy // TODO switch for this
    {
        CarryToClosestStorageBox,
        DoNothingWhenClosestIsFull
    }

    public enum CarrierPolicy // TODO switch for this
    {
        CarryZombies,
        CarryResources,
        CarryAll
    }

    [JsonObject(MemberSerialization.OptIn)]
    public class Worker : Player
    {
        [Space(10f)]
        [Header("Worker settings")]

        [JsonProperty] public float aiUpdateInterval = 0.5f;
        [JsonProperty] public float visibilityRange = 15f;
        [JsonProperty] public float aggressionReduceInterval = 2f;
        [JsonProperty] public float meleeAttackInterval = 5f;

        [JsonProperty] public float workDistance = 0.75f;
        [JsonProperty] public float reloadTrapSpeed = 2f;

        [JsonProperty] public WorkerFocus focus = WorkerFocus.None;
        [JsonProperty] public int maximumCarry = 3;

        [JsonProperty] public float carrySlowDown = 0.85f;

        [JsonProperty] public float harvestHitInterval = 1f;

        [JsonProperty] public WoodcuttingPolicy woodcuttingPolicy = WoodcuttingPolicy.CarryToClosestStorageBox;
        [JsonProperty] public CarrierPolicy carrierPolicy = CarrierPolicy.CarryAll;

        [JsonProperty] public OrchestratorData orchestratorData = new OrchestratorData();

        public List<Entity> carrying = new List<Entity>();
        [JsonProperty] private List<long> carryingIds;

        public GameObject cart;

        public Entity harvestTarget; // TODO add restore/save

        public Worker()
        {
            this.team = Team.Settlers;
        }

        public override void SaveReferences()
        {
            base.SaveReferences();

            if (carrying.Any())
            {
                carryingIds = new List<long>();
                carryingIds.AddRange(carrying.Select(c => c.GetSavedEntityId()));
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

        public void SetHarvestTarget(Entity target)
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
                    Carry(drop);
                }

                this.harvestTarget = null;
            }
        }

        public virtual void Carry(Entity target)
        {
            if (target != null)
            {
                if (this.cart != null)
                {
                    if (!cart.activeSelf)
                    {
                        cart.SetActive(true);
                    }
                }

                target.SetCarriedBy(this);
                target.OnCarried();
                carrying.Add(target);
            }

            RecalculateMovementSpeed();
        }

        public override float GetCarryMovementBonus()
        {
            if (carrying.Any())
            {
                return carrySlowDown;
            }

            return 1f;
        }

        public virtual void Drop(Entity entity, Vector3 position, Room room, bool removePhysics)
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

            if (carrying.Count == 0 && this.cart != null)
            {
                if (cart.activeSelf)
                {
                    cart.SetActive(false);
                }
            }

            RecalculateMovementSpeed();
        }

        public bool HasNoWork()
        {
            return focus == WorkerFocus.None; // && activities.All(a => a.GetActivityType() != ActivityType.Work);
        }

        public void StopActivity(Type t)
        {
            foreach (var activity in activities.Where(a => a.GetType() == t))
            {
                activity.Terminate();
            }
        }

        public override void Awake()
        {
            base.Awake();

            Initialize();
        }

        public override void Start()
        {
            base.Start();
        }

        private void Initialize()
        {
            Ai = new PlayerAi(this, aggressionReduceInterval, activityUpdateInterval);
            Ai.Modules = new List<AiModule>();
            Ai.Modules.Add(new HateSeenEnemyModule( aiUpdateInterval,  visibilityRange));
            Ai.Modules.Add(new AttackMostHatedModule( aiUpdateInterval));
            Ai.Modules.Add(new KeepRotationAtAttackTargetModule( aiUpdateInterval));
            //Ai.Modules.Add(new KeepDistanceFromAttackTargetModule(aiUpdateInterval));
            //Ai.Modules.Add(new EvadeAttackTargetModule(aiUpdateInterval));
            //Ai.Modules.Add(new WanderModule(aiUpdateInterval));
            Ai.Modules.Add(new FleeFromAttackTargetModule( aiUpdateInterval));
            Ai.Modules.Add(new BackupMeleeAttackModule( aiUpdateInterval,  meleeAttackInterval));
            Ai.Modules.Add(new HarvestResourceModule(aiUpdateInterval));
            //Ai.Modules.Add(new FindWorkModule( aiUpdateInterval));
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
        }

        // Update is called once per frame
        public override void Update()
        {
            base.Update();
        }

        public override void DeleteMe(bool destroyGameobject=true)
        {
            base.DeleteMe(destroyGameobject);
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

        public override void RefreshWork()
        {
            base.RefreshWork();
            //ResetWork();
        }

        public void AnimationEvent(int eventId)
        {
            this.OnAnimationEvent(eventId);
        }

        private static CharacterAction[] actions = new CharacterAction[]
        {
            new CharacterAction
            {
                defaultLabel = "Do nothing",
                onClick = OnDoNothing
            },
            new CharacterAction
            {
                defaultLabel = "Pause work",
                onClick = OnWaitHere,
                getText = (ch) => (((Worker)ch).isPausingActivities ? "Continue work" : "Pause work"),
                getValue = (ch) => (((Worker)ch).isPausingActivities ? 1 : 0),
            },
            new CharacterAction
            {
                defaultLabel = "Reload traps",
                onClick = OnReloadTraps
            },
            new CharacterAction // TODO remove replace with dropdown
            {
                defaultLabel = "Cut wood",
                onClick = OnCutWood
            },
            new CharacterAction
            {
                defaultLabel = "Transport resources",
                onClick = OnTransportResources
            },
        };

        public virtual void SetWork(WorkerFocus focus)
        {
            UnpauseActivities();

            if (this.focus == focus)
            {
                return;
            }

            this.focus = focus;

            switch (focus)
            {
                case WorkerFocus.ReloadTraps:
                {
                    //SetMainActivity(new ReloadTrapActivity(null));
                    break;
                }
                case WorkerFocus.TransportResources:
                {
                    //SetMainActivity(new CarryStuffActivity());
                    break;
                }
                case WorkerFocus.Woodcutter: // TODO
                {
                    //SetMainActivity(new ChopDownTreeActivityOLD());
                    break;
                }
            }
        }

        private static void OnTransportResources(List<Character> obj, int val)
        {
            foreach (Worker worker in obj.Where(o => o is Worker))
            {
                worker.SetWork(WorkerFocus.TransportResources);

                Gamesystem.Instance.GamespaceCanvas.AddMessage(worker.GetPosition(), "I will carry stuff around.", 1f);
            }
        }

        private static void OnDoNothing(List<Character> obj, int val)
        {
            foreach (Worker worker in obj.Where(o => o is Worker))
            {
                worker.focus = WorkerFocus.None;
                worker.StopWork();

                Gamesystem.Instance.GamespaceCanvas.AddMessage(worker.GetPosition(), "I'll relax", 1f);
            }
        }

        private static void OnWaitHere(List<Character> obj, int val)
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

        private static void OnReloadTraps(List<Character> obj, int val)
        {
            foreach (Worker worker in obj.Where(o => o is Worker))
            {
                worker.SetWork(WorkerFocus.ReloadTraps);

                Gamesystem.Instance.GamespaceCanvas.AddMessage(worker.GetPosition(), "I will load them up", 1f);
            }
        }

        private static void OnCutWood(List<Character> obj, int val)
        {
            foreach (Worker worker in obj.Where(o => o is Worker))
            {
                worker.SetWork(WorkerFocus.Woodcutter);

                Gamesystem.Instance.GamespaceCanvas.AddMessage(worker.GetPosition(), "I will cut wood", 1f);
            }
        }

        public static List<CharacterAction> GetActions()
        {
            return actions.ToList();
        }

        public override string GetInfoPanelTitle()
        {
            return $"Worker (Lv{level})";
        }

        public override string GetInfoPanelStatsDescription()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"HP: {hp} / {maxHp}");
            sb.AppendLine($"Cost: ${dailyWage} / day");
            sb.AppendLine($"Focus: {focus.ToString()}");
            sb.AppendLine($"Can carry {maximumCarry} dead zombies");

            return sb.ToString();
        }

        public override Vector3 GetCarryPoint()
        {
            if (this.cart.IsActive())
            {
                return this.cart.transform.position;
            }

            return base.GetCarryPoint();
        }

        private bool ForceBringDeadZombie(Zombie zombie)
        {
            UnpauseActivities();

            if (GetActivity(typeof(PickupZombieActivity)) is PickupZombieActivity activity)
            {
                return activity.AddZombieToCarry(this, zombie, false);
            }
            else
            {
                SetMainActivity(new PickupZombieActivity(this, new List<Zombie>() { zombie }, false));
                return true;
            }
        }

        private bool ForceReloadTrap(Trap trap)
        {
            UnpauseActivities();

            if (GetActivity(typeof(ReloadTrapActivity)) is ReloadTrapActivity activity)
            {
                return activity.AddTrap(trap, this);
            }
            else
            {
                SetMainActivity(new ReloadTrapActivity(trap));
                return true;
            }
        }

        private bool ForceCarryResource(Resource resource)
        {
            UnpauseActivities();

            if (GetActivity(typeof(CarryResourceToStorageActivityOLD)) is CarryResourceToStorageActivityOLD activity)
            {
                return activity.ForceSetResourceToCarry(this, resource);
            }
            else
            {
                SetMainActivity(new CarryResourceToStorageActivityOLD(this, new List<Resource>() { resource }));
                return true;
            }
        }

        private bool ForceChopDownTree(Tree tree)
        {
            UnpauseActivities();

            SetMainActivity(new ChopDownTreeActivity(this, tree));
            return true;
        }

        private bool ForceCarryFromStorageBox(StorageBox box)
        {
            UnpauseActivities();

            SetMainActivity(new RetrieveResourceFromStorageActivity(this, box));
            return true;
        }

        private bool ForceCarryToStorageBox(StorageBox box)
        {
            UnpauseActivities();

            if (this.carrying.Any())
            {
                SetMainActivity(new CarryResourceToStorageActivity(box));
                return true;
            }

            return false;
        }

        public override bool OnGoToOrder(Vector3 goToPosition)
        {
            var roomAtPos = RoomUtils.GetRoomAtPosition(goToPosition);

            if (roomAtPos != null)
            {
                switch (roomAtPos.GetRoomType())
                {
                    case RoomType.ZombieStorage:
                    {
                        /*if (GetActivity(typeof(CarryZombiesActivityOLD)) is CarryZombiesActivityOLD activity)
                        {
                            UnpauseActivities();
                            if (activity.ForceBringDeadBodiesBack(this))
                            {
                                Message("I'll bring it back");
                                return true;
                            }
                        }*/

                        break;
                    }
                }
            }

            var colliders = Utils.GetObjectsAtPosition(goToPosition);
            foreach (Collider2D collider in colliders)
            {
                if (collider.GetEntity() is Zombie zombie && !zombie.isAlive && zombie.carriedBy == null)
                {
                    if (ForceBringDeadZombie(zombie))
                    {
                        Message("I'll carry it");
                        return true;
                    }
                }
                else if (collider.GetEntity() is Trap trap && trap.isAlive)
                {
                    if (!trap.assignedWorkers.Any() || trap.assignedWorkers.Contains(this))
                    {
                        if (ForceReloadTrap(trap))
                        {
                            Message("I'll reload it");
                            return true;
                        }
                    }
                }
                else if (collider.GetEntity() is Resource resource && resource.carriedBy == null)
                {
                    if (ForceCarryResource(resource))
                    {
                        Message("I'll bring it to the storage.");
                        return true;
                    }
                }
                else if (collider.GetEntity() is Tree tree)
                {
                    if (ForceChopDownTree(tree))
                    {
                        Message("I'll chop it down.");
                        return true;
                    }
                }
                else if (collider.GetEntity() is LargeWoodStorageBox woodBox)
                {
                    if (ForceCarryFromStorageBox(woodBox))
                    {
                        Message("I'll move it to the main storage.");
                        return true;
                    }
                }
                else if (collider.GetEntity() is LargeCorpseStorageBox corpseBox)
                {
                    if (ForceCarryToStorageBox(corpseBox))
                    {
                        Message("I'll move it to the storage.");
                        return true;
                    }
                }
                else if (collider.GetEntity() is StorageBox box)
                {
                    if (ForceCarryToStorageBox(box))
                    {
                        Message("I'll bring it back.");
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
            isPausingActivities = true;
        }

        private static readonly List<Upgrade> availableUpgrades = new List<Upgrade>()
        {
            new CarryTenDeadUpgrade()
        };

        public override List<Upgrade> GetAvailableUpgrades()
        {
            return availableUpgrades;
        }

        public override void OnRetreat(bool panic)
        {
            base.OnRetreat(panic);

            StopWork();
        }

        public override string GetDropdownLabel(int dropdownIndex)
        {
            switch (dropdownIndex)
            {
                case 1:
                {
                    return "Role";
                }
                case 2:
                {
                    switch (this.focus)
                    {
                        case WorkerFocus.None:
                            break;
                        case WorkerFocus.ReloadTraps:
                            break;
                        case WorkerFocus.TransportResources:
                            return "Policy";
                        case WorkerFocus.Woodcutter:
                            break;
                    }
                    return null;
                }
                default: return "";
            }
        }

        public override IEnumerable<DropdownItem> GetDropdownItems(int dropdownIndex)
        {
            switch (dropdownIndex)
            {
                case 1:
                {
                    return new[]
                    {
                        new DropdownItem
                        {
                            name = "None",
                            value = WorkerFocus.None,
                            selected = this.focus == WorkerFocus.None
                        }, 
                        new DropdownItem
                        {
                            name = "Transporter",
                            value = WorkerFocus.TransportResources,
                            selected = this.focus == WorkerFocus.TransportResources
                        }, 
                        new DropdownItem
                        {
                            name = "Woodcutter",
                            value = WorkerFocus.Woodcutter,
                            selected = this.focus == WorkerFocus.Woodcutter
                        },
                        new DropdownItem
                        {
                            name = "Trap reloader",
                            value = WorkerFocus.ReloadTraps,
                            selected = this.focus == WorkerFocus.ReloadTraps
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
                        case WorkerFocus.TransportResources:
                            return new[]
                            {
                                new DropdownItem
                                {
                                    name = "Carry all",
                                    value = CarrierPolicy.CarryAll,
                                    selected = this.carrierPolicy == CarrierPolicy.CarryAll
                                }, 
                                new DropdownItem
                                {
                                    name = "Carry zombies",
                                    value = CarrierPolicy.CarryZombies,
                                    selected = this.carrierPolicy == CarrierPolicy.CarryZombies
                                }, 
                                new DropdownItem
                                {
                                    name = "Carry resources",
                                    value = CarrierPolicy.CarryResources,
                                    selected = this.carrierPolicy == CarrierPolicy.CarryResources
                                },
                            };
                        case WorkerFocus.Woodcutter:
                            break;
                    }

                    return null;
                }
                default: return null;
            }
        }

        public override void OnDropdownChange(int dropdownIndex, DropdownItem item)
        {
            switch (dropdownIndex)
            {
                case 1:
                {
                    SetWork((WorkerFocus) item.value);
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
                        case WorkerFocus.TransportResources:
                            carrierPolicy = (CarrierPolicy) item.value;
                            break;
                        case WorkerFocus.Woodcutter:
                            break;
                    }
                    break;
                }
                default: throw new NotImplementedException("No dropdown of index " + dropdownIndex);
            }
        }

        private IEnumerator OnHoverSelectedCalculator()
        {
            hoverSelectedCalculactorActive = true;

            while (onHoverSelected || onEntityInfoOpened || IsSelected)
            {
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
                        }

                        break;
                    }
                    case WorkerFocus.Woodcutter:
                    {
                        List<StorageBox> allBoxes = new List<StorageBox>();

                        if (Gamesystem.Instance.GameobjectSelector.structures.TryGetValue(typeof(LargeWoodStorageBox),
                            out var woodBoxes))
                        {
                            allBoxes.AddRange(woodBoxes.Cast<StorageBox>());
                        }

                        if(Gamesystem.Instance.GameobjectSelector.structures.TryGetValue(typeof(StorageBox), out var smallBoxes))
                        {
                            allBoxes.AddRange(smallBoxes.Cast<StorageBox>());
                        }

                        if (Gamesystem.Instance.GameobjectSelector.structures.TryGetValue(typeof(LargeStorageBox),
                            out var largeBoxes))
                        {
                            allBoxes.AddRange(largeBoxes.Cast<StorageBox>());
                        }

                        var position = this.GetPosition();

                        var freeBoxes = allBoxes.OfType<StorageBox>().Where(b => b.IsFree() && b.isAlive).ToList();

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
                    case WorkerFocus.TransportResources:
                    {
                        //TODO
                        break;
                    }
                }

                yield return new WaitForSeconds(1f);
            }

            hoverSelectedCalculactorActive = false;

            RemoveLines();
        }

        private bool onHoverSelected;
        private bool onEntityInfoOpened;

        private bool hoverSelectedCalculactorActive;

        public override void OnHoverSelected(bool selected)
        {
            base.OnHoverSelected(selected);

            this.onHoverSelected = selected;

            if (!hoverSelectedCalculactorActive)
            {
                StartCoroutine(OnHoverSelectedCalculator());
            }
        }

        public override void OnEntityInfoOpen(bool b)
        {
            base.OnEntityInfoOpen(b);

            this.onEntityInfoOpened = b;

            if (!hoverSelectedCalculactorActive)
            {
                StartCoroutine(OnHoverSelectedCalculator());
            }
        }

        public override void OnSelected(bool selected)
        {
            base.OnSelected(selected);

            if (!hoverSelectedCalculactorActive)
            {
                StartCoroutine(OnHoverSelectedCalculator());
            }
        }
    }
}
