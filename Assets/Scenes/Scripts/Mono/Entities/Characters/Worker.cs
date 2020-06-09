using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Data.Ai;
using Assets.Scenes.Scripts.Data.Ai.Modules;
using Assets.Scenes.Scripts.Data.Ai.Modules.Other;
using Assets.Scenes.Scripts.Data.Ai.Modules.Zombie;
using System.Collections.Generic;
using Assets.Scenes.Scripts.Data.Ai.Modules.Worker;
using Assets.Scenes.Scripts.Data.Ai.Work;
using Assets.Scenes.Scripts.Mono.Entities.Traps;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono.Entities.Characters
{
    public class Worker : Player
    {
        public float aiUpdateInterval = 0.5f;
        public float visibilityRange = 15f;
        public float aggressionReduceInterval = 2f;
        public float meleeAttackInterval = 5f;

        public float workDistance = 0.75f;
        public float reloadTrapSpeed = 2f;

        public WorkerWork currentWork;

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
            Ai.Modules.Add(new HateSeenEnemyModule(ref aiUpdateInterval, ref visibilityRange));
            Ai.Modules.Add(new AttackMostHatedModule(ref aiUpdateInterval));
            Ai.Modules.Add(new KeepRotationAtAttackTargetModule(ref aiUpdateInterval));
            //Ai.Modules.Add(new KeepDistanceFromAttackTargetModule(aiUpdateInterval));
            //Ai.Modules.Add(new EvadeAttackTargetModule(aiUpdateInterval));
            //Ai.Modules.Add(new WanderModule(aiUpdateInterval));
            Ai.Modules.Add(new FleeFromAttackTargetModule(ref aiUpdateInterval));
            Ai.Modules.Add(new BackupMeleeAttackModule(ref aiUpdateInterval, ref meleeAttackInterval));
            Ai.Modules.Add(new FindWorkModule(ref aiUpdateInterval));
            Ai.Modules.Add(new ReloadTrapModule(ref aiUpdateInterval));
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
    }
}
