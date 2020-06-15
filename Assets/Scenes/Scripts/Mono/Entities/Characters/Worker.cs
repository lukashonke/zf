using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Data.Ai;
using Assets.Scenes.Scripts.Data.Ai.Modules;
using Assets.Scenes.Scripts.Data.Ai.Modules.Other;
using Assets.Scenes.Scripts.Data.Ai.Modules.Zombie;
using System.Collections.Generic;
using System.Linq;
using Assets.Scenes.Scripts.Data;
using Assets.Scenes.Scripts.Data.Ai.Modules.Soldiers;
using Assets.Scenes.Scripts.Data.Ai.Modules.Worker;
using Assets.Scenes.Scripts.Data.Ai.Work;
using Assets.Scenes.Scripts.Mono.Entities.Traps;
using Newtonsoft.Json;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono.Entities.Characters
{
    public enum WorkerFocus
    {
        None,
        Automatic,
        ReloadTraps
    }

    [JsonObject(MemberSerialization.OptIn)]
    public class Worker : Player
    {
        [JsonProperty] public float aiUpdateInterval = 0.5f;
        [JsonProperty] public float visibilityRange = 15f;
        [JsonProperty] public float aggressionReduceInterval = 2f;
        [JsonProperty] public float meleeAttackInterval = 5f;

        [JsonProperty] public float workDistance = 0.75f;
        [JsonProperty] public float reloadTrapSpeed = 2f;

        [JsonProperty] public WorkerFocus focus = WorkerFocus.None;
        [JsonProperty] public WorkerWork currentWork;

        public Worker()
        {
            this.team = Team.Settlers;
        }

        public override void SaveReferences()
        {
            base.SaveReferences();

            if (currentWork != null)
            {
                currentWork.SaveReferences(this);
            }
        }

        public override void RestoreReferences()
        {
            base.RestoreReferences();

            if (currentWork != null)
            {
                currentWork.RestoreReferences(this);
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
            Ai = new BaseAi(this, aggressionReduceInterval);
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
            Ai.Modules.Add(new ReloadTrapModule( aiUpdateInterval));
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

        public override void AssignWork(WorkerWork work)
        {
            if (currentWork != null)
            {
                currentWork.Release(this);
                currentWork = null;
            }

            if (work != null)
            {
                currentWork = work;
                currentWork.Assign(this);
            }
        }

        public override void ResetWork()
        {
            if (currentWork != null)
            {
                currentWork.Release(this);
                currentWork = null;
            }
        }

        public T GetWork<T>() where T : WorkerWork
        {
            if (currentWork == null) return default(T);

            return currentWork is T ? (T) currentWork : default(T);
        }

        public override void RefreshWork()
        {
            base.RefreshWork();

            ResetWork();
        }

        public void AnimationEvent(int eventId)
        {
            this.OnAnimationEvent(eventId);
        }

        private static CharacterAction[] actions = new CharacterAction[]
        {
            new CharacterAction
            {
                label = "Auto-work",
                onClick = OnAutoWork
            },
            new CharacterAction
            {
                label = "Do nothing",
                onClick = OnDoNothing
            },
            new CharacterAction
            {
                label = "Reload traps",
                onClick = OnReloadTraps
            }
        };

        private static void OnAutoWork(List<Character> obj)
        {
            foreach (Worker worker in obj.Where(o => o is Worker))
            {
                worker.focus = WorkerFocus.Automatic;
                worker.ResetWork();

                Gamesystem.Instance.GamespaceCanvas.AddMessage(worker.GetPosition(), "OK!", 1f);
            }
        }

        private static void OnDoNothing(List<Character> obj)
        {
            foreach (Worker worker in obj.Where(o => o is Worker))
            {
                worker.focus = WorkerFocus.None;
                worker.ResetWork();

                Gamesystem.Instance.GamespaceCanvas.AddMessage(worker.GetPosition(), "I'll relax", 1f);
            }
        }

        private static void OnReloadTraps(List<Character> obj)
        {
            foreach (Worker worker in obj.Where(o => o is Worker))
            {
                worker.focus = WorkerFocus.ReloadTraps;
                worker.ResetWork();

                Gamesystem.Instance.GamespaceCanvas.AddMessage(worker.GetPosition(), "I will load them up", 1f);
            }
        }

        public static List<CharacterAction> GetActions()
        {
            return actions.ToList();
        }
    }
}
