using System;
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
using Assets.Scenes.Scripts.Data.Ai.Work;
using Assets.Scenes.Scripts.Data.Upgrades.Workers;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono.Entities.Traps;
using Assets.Scenes.Scripts.Mono.Rooms;
using Assets.Scenes.Scripts.Util;
using Newtonsoft.Json;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono.Entities.Characters
{
    public enum WorkerFocus
    {
        None,
        Automatic,
        ReloadTraps,
        CarryDeadZombies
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
        [JsonProperty] public int maximumCarryDeadBody = 3;

        [JsonProperty] public float carrySlowDown = 0.85f;

        public List<Entity> carrying = new List<Entity>();
        [JsonProperty] private List<long> carryingIds;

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

        public virtual void Carry(Entity target)
        {
            if (target != null)
            {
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
                entity.OnDropped();
            }
            
            carrying.Remove(entity);

            RecalculateMovementSpeed();
        }

        public bool IsLookingForWork()
        {
            return focus != WorkerFocus.None && activities.All(a => a.GetActivityType() != ActivityType.Work);
        }

        public void StopActivity(Type t)
        {
            foreach (var activity in activities.Where(a => a.GetType() == t))
            {
                activity.Terminate();
            }
        }

        public void RefreshWorkByChangedFocus(WorkerFocus previousFocus)
        {
            switch (focus)
            {
                case WorkerFocus.ReloadTraps:
                    //TODO vyparat z FindWork
                    break;
                case WorkerFocus.CarryDeadZombies:

                    if (!HasActivity(typeof(CarryDeadActivity)))
                    {
                        AddActivity(new CarryDeadActivity());
                    }

                    break;
            }

            if (focus != previousFocus)
            {
                if (previousFocus == WorkerFocus.ReloadTraps)
                {
                    StopActivity(typeof(ReloadTrapActivity));
                }

                if (previousFocus == WorkerFocus.CarryDeadZombies)
                {
                    StopActivity(typeof(CarryDeadActivity));
                }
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
            Ai.Modules.Add(new FindWorkModule( aiUpdateInterval));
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
            /*new CharacterAction
            {
                label = "Auto-work",
                onClick = OnAutoWork
            },*/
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
            new CharacterAction
            {
                defaultLabel = "Carry dead zombies",
                onClick = OnCarryDeadZombies
            }
        };

        private static void OnCarryDeadZombies(List<Character> obj, int val)
        {
            foreach (Worker worker in obj.Where(o => o is Worker))
            {
                var prevFocus = worker.focus;
                worker.focus = WorkerFocus.CarryDeadZombies;
                worker.RefreshWorkByChangedFocus(prevFocus);

                Gamesystem.Instance.GamespaceCanvas.AddMessage(worker.GetPosition(), "fuj", 1f);
            }
        }

        private static void OnAutoWork(List<Character> obj, int val)
        {
            foreach (Worker worker in obj.Where(o => o is Worker))
            {
                var prevFocus = worker.focus;
                worker.focus = WorkerFocus.Automatic;
                worker.RefreshWorkByChangedFocus(prevFocus);

                Gamesystem.Instance.GamespaceCanvas.AddMessage(worker.GetPosition(), "OK!", 1f);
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
                var prevFocus = worker.focus;
                worker.focus = WorkerFocus.ReloadTraps;
                worker.RefreshWorkByChangedFocus(prevFocus);

                Gamesystem.Instance.GamespaceCanvas.AddMessage(worker.GetPosition(), "I will load them up", 1f);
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

        public override string GetInfoPanelDescription()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"HP: {hp} / {maxHp}");
            sb.AppendLine($"Cost: ${dailyWage} / day");
            sb.AppendLine($"Focus: {focus.ToString()}");
            sb.AppendLine($"Can carry {maximumCarryDeadBody} dead zombies");

            return sb.ToString();
        }

        public override Vector3 GetCarryPoint()
        {
            return base.GetCarryPoint();
            //TODO vytvorit bod pred workerem
        }

        private bool ForceBringDeadZombie(Zombie zombie)
        {
            UnpauseActivities();

            if (GetActivity(typeof(CarryDeadActivity)) is CarryDeadActivity activity)
            {
                return activity.ForceSetBodyToCarry(this, zombie);
            }
            else
            {
                SetMainActivity(new CarryDeadActivity(this, zombie));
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

        public override bool OnGoToOrder(Vector3 goToPosition)
        {
            var roomAtPos = RoomUtils.GetRoomAtPosition(goToPosition);

            if (roomAtPos != null)
            {
                switch (roomAtPos.GetRoomType())
                {
                    case RoomType.ZombieStorage:
                    {
                        if (GetActivity(typeof(CarryDeadActivity)) is CarryDeadActivity activity)
                        {
                            UnpauseActivities();
                            if (activity.ForceBringDeadBodiesBack(this))
                            {
                                Message("I'll bring it back");
                                return true;
                            }
                        }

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
            new CarryTwoDeadUpgrade(), new CarryThreeDeadUpgrade()
        };

        public override void DrawContextMenuActions()
        {
            base.DrawContextMenuActions();

            foreach (Upgrade upgrade in CharUtils.GetAvailableUpgrades(this, availableUpgrades))
            {
                if (GUILayout.Button($"Upgrade: {upgrade.GetName()} ${upgrade.GetCost()}"))
                {
                    ApplyUpgrade(upgrade);
                    OnContextMenuAction();
                }
            }
        }

        public override void OnRetreat(bool panic)
        {
            base.OnRetreat(panic);

            StopWork();
        }
    }
}
