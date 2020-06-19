using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Data.Ai;
using Assets.Scenes.Scripts.Data.Ai.Modules;
using Assets.Scenes.Scripts.Data.Ai.Modules.Other;
using Assets.Scenes.Scripts.Data.Ai.Modules.Zombie;
using Assets.Scenes.Scripts.Data.Ai.Modules.Zombies;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Util;
using Newtonsoft.Json;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Scenes.Scripts.Mono.Entities.Characters
{
    [JsonObject(MemberSerialization.OptIn)]
    public class Zombie : Character
    {
        [ES3NonSerializable][JsonIgnore] public List<Entity> rampageAttackTargets;
        [JsonProperty]public List<long> rampageAttackTargetsSave;

        [JsonProperty]public float meleeAttackInterval = 1f;
        [JsonProperty]public float aiUpdateInterval = 0.5f;
        [JsonProperty]public float rampageUpdateInterval = 1f;
        [JsonProperty]public float visibilityRange = 5f;
        [JsonProperty]public float aggressionReduceInterval = 3f;

        [JsonProperty]public float howMuchCloserPerTickToNotRampage = 0.25f;
        [JsonProperty]public float rampageCircleRadius = 9;
        [JsonProperty]public int minRampageAggroToAdd = 30;

        [JsonProperty]public float rampageThresholdSeconds = 15f;

        [JsonProperty]public bool isRampaging = false;
        [JsonProperty]public float rampagePercent = 0f;

        [JsonProperty] public long? markedCarriedById = null;
        [JsonProperty] public bool isInZombieStorage = false;
        [JsonProperty] public int sellValue = 1000;

        [JsonProperty] public bool canRampage = true;
        [JsonProperty] public bool canClimbWalls = false;

        [JsonProperty] public Vector3? randomPathAim;

        public Zombie()
        {
            this.team = Team.Zombies;
        }

        public override void SaveReferences()
        {
            base.SaveReferences();

            if (rampageAttackTargets != null)
            {
                rampageAttackTargetsSave = new List<long>();
                rampageAttackTargetsSave.AddRange(rampageAttackTargets.Where(a => a != null).Select(a => a.GetSavedEntityId()));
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

        public override void RegisterObject(GameObject prefab)
        {
            Gamesystem.Instance.GameobjectSelector.zombies.Add(this);
        }

        public override void UnregisterObject()
        {
            Gamesystem.Instance.GameobjectSelector.zombies.Remove(this);
        }

        public override void OnKill(Entity target)
        {
            base.OnKill(target);

            if (isRampaging)
            {
                ResetRampage();
            }
        }

        public override void OnDealDamage(Entity targetEntity, int damage)
        {
            base.OnDealDamage(targetEntity, damage);
        }

        private void Initialize()
        {
            Ai = new BaseAi(this, aggressionReduceInterval);
            Ai.Modules = new List<AiModule>();
            Ai.Modules.Add(new HateSeenEnemyModule(aiUpdateInterval, visibilityRange));
            //Ai.Modules.Add(new FollowMostHatedModule(ref aiUpdateInterval));
            Ai.Modules.Add(new AttackClosestModule(aiUpdateInterval, false, 
                () => this.isRampaging // check if reachable only if rampaging to destroy nearby reachable wall
                ));
            Ai.Modules.Add(new FollowAttackTargetModule(aiUpdateInterval));
            Ai.Modules.Add(new MeleeAttackModule(aiUpdateInterval, meleeAttackInterval));

            if (canRampage)
            {
                Ai.Modules.Add(new ZombieRampageModule(rampageUpdateInterval, rampageThresholdSeconds, howMuchCloserPerTickToNotRampage, rampageCircleRadius,  minRampageAggroToAdd, meleeDistance));
            }

            Ai.Modules.Add(new Wander2Module(aiUpdateInterval));
            //Ai.Modules.Add(new ModifyGraphNodesModule(ref aiUpdateInterval));
        }

        //TODO prelejzani zdi

        public override void FixedUpdate()
        {
            base.FixedUpdate();
        }

        // Update is called once per frame
        public override void Update()
        {
            base.Update();

            /*if (Ai.AttackTarget != null)
            {
                Ai.AttackTarget.GetBoundsPosition(this.GetPosition());
            }*/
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

            //Gamesystem.Instance.GameobjectSelector.zombies.Remove(this);
        }

        public override void SetWandering(bool val)
        {
            base.SetWandering(val);

            if (val)
            {
                currentMovementBoost = -0.5f;
            }
            else
            {
                currentMovementBoost = 0f;
            }
            RecalculateMovementSpeed();
        }

        public override void DrawContextMenuActions()
        {
            base.DrawContextMenuActions();

            GUILayout.TextArea($"IsRampaging: " + isRampaging);
        }

        public override bool IsClaimingPath()
        {
            return true;
        }

        public void ResetRampage()
        {
            rampagePercent = 0f;
            isRampaging = false;
            Ai.ForgetRampageAttackTargets();
        }

        public override void OnDay()
        {
            base.OnDay();

            GetComponent<LightingCollider2D>().enabled = false;
        }

        public override void OnNight()
        {
            base.OnNight();

            GetComponent<LightingCollider2D>().enabled = true;
        }

        public virtual void SellZombie()
        {
            Gamesystem.Instance.GamespaceCanvas.AddMessage(GetPosition(), "Dead body sold", 1f);

            Gamesystem.Instance.Status.AddMoney(sellValue);

            DeleteMe();
        }

        public void ScheduleBeSold(float afterTime)
        {
            StartCoroutine(BeSold(afterTime));
        }

        private IEnumerator BeSold(float afterTime)
        {
            yield return new WaitForSeconds(afterTime);

            SellZombie();
        }

        
        public override string GetInfoPanelTitle()
        {
            return $"Zombie (Lv{level})";
        }

        public override string GetInfoPanelDescription()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"HP: {hp} / {maxHp}");
            sb.AppendLine($"Kill reward: ${sellValue}");

            return sb.ToString();
        }

        public Vector3? GetRandomPathAim()
        {
            return randomPathAim;
        }
    }
}
