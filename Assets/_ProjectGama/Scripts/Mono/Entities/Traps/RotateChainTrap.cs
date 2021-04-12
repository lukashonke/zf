using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Data.Ai.Modules;
using Assets._ProjectGama.Scripts.Data.Upgrades.KaboomTrap;
using Assets._ProjectGama.Scripts.Data.Upgrades.RotateChainTrap;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Interfaces;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Traps
{
    [JsonObject(MemberSerialization.OptIn)]
    public class RotateChainTrap : ReloadingTrap, ICanFire
    {
        public List<GameObject> chains;

        [JsonProperty][FoldoutGroup("Trap")]
        public int damage = 5;

        [JsonProperty][FoldoutGroup("Trap")]
        public int motorSpeed = 1000;

        [JsonProperty][FoldoutGroup("Trap")]
        public int motorSpeedLimit = 10000;

        [JsonProperty][FoldoutGroup("Trap")]
        public float rotateDuration = 10f;

        [JsonProperty][FoldoutGroup("Trap")]
        public float damageDealInterval = 2f;

        [JsonProperty][FoldoutGroup("Trap")][Tooltip("If true, this trap was activated and to use it again, it needs to be reloaded.")]
        public bool fired = false;

        public float velocityPushForce = 50f;

        private float minReloadTime;

        public int chainsCount = 1;
        
        private Vector3 retracterdPosittion;
        private float status = 0f;
        private bool isRecracting = false;

        private GameObject chainTemplate;

        public RotateChainTrap()
        {

        }

        public override void Awake()
        {
            base.Awake();
            this.Initialize();
            this.fired = false;

            chainTemplate = transform.Find("Chain").gameObject;
            chainTemplate.SetActive(false);

            SetChains(chainsCount);
            
            if (reloadIndicator != null)
            {
                reloadIndicator.UpdateState(ReloadIndicator.ReloadState.Reloaded);
            }
        }

        public void SetChains(int count)
        {
            chains.Clear();

            foreach (Transform child in transform)
            {
                if (child.gameObject == chainTemplate) continue;

                if (child.gameObject.name.StartsWith("Chain"))
                {
                    Destroy(child.gameObject);
                }
            }

            for (int i = 0; i < count; i++)
            {
                var chain = Instantiate(chainTemplate, chainTemplate.transform.position, chainTemplate.transform.rotation, chainTemplate.transform.parent);
                chain.SetActive(true);
                chains.Add(chain);
            }
        }

        private static readonly List<Upgrade> availableUpgrades = new List<Upgrade>()
        {
            new RotateChainTrapHigherDamageUpgrade(),
            new RotateChainTrapLongerDurationUpgrade(),
            new RotateChainTrapMoreHitsUpgrade(),
            new RotateChainTrapUltraDamageUpgrade()
        };

        public override List<Upgrade> GetAvailableUpgrades()
        {
            return availableUpgrades;
        }

        public override Func<Vector3, Vector3, List<Vector3Int>> GetDefaultTriggerTilesFunc()
        {
            const int defaultColliderRange = 1;

            return (trapPosition, heading) =>
            {
                var tilemap = Gamesystem.Instance.StructuresTilemap;

                var trapPos = tilemap.WorldToCell(trapPosition);

                var toCheck = TilemapUtils.GetTilePositionsInRect(trapPos + new Vector3Int(-defaultColliderRange, -defaultColliderRange, 0),
                    trapPos + new Vector3Int(defaultColliderRange, defaultColliderRange, 0), false);

                List<Vector3Int> finalResult = new List<Vector3Int>();

                foreach (var pos in toCheck)
                {
                    if (Utils.CanBuildTrapTrigger(pos, trapPos, -1))
                    {
                        finalResult.Add(pos);
                    }
                }

                return finalResult;
            };
        }

        public override void Update()
        {
            base.Update();

            if(IsTriggered)
            {
                if(this.CanFire(Vector3.zero))
                {
                    StartCoroutine(RotateChainTrapHit());
                }
            }
        }

        private bool isRunning = false; // helper for check if trap is still running
        private float runningTime;

        private IEnumerator RotateChainTrapHit()
        {
            isRunning = true;
            runningTime = 0;
            minReloadTime = Time.time + 1f;

            foreach (GameObject chain in chains)
            {
                var hinge = chain.GetComponent<HingeJoint2D>();

                var motor = hinge.motor;

                motor.motorSpeed = this.motorSpeed; // set speed to motor
                motor.maxMotorTorque = this.motorSpeedLimit; // set speed limit
                hinge.useLimits = false;
                hinge.motor = motor; // assign motor back to hinge joint
                hinge.useMotor = true; // turn motor on 

                yield return new WaitForSeconds(0.3f);
            }
            
            while (runningTime < this.rotateDuration) // rotate for selected time duration
            {                 
                runningTime += 0.2f;
                yield return new WaitForSeconds(0.2f);
            }

            foreach (GameObject chain in chains)
            {
                var hinge = chain.GetComponent<HingeJoint2D>();

                hinge.useMotor = false; // turn off motor
            }


            isRunning = false;
            this.fired = true;
            
            if (fired)
            {
                SetUnloaded();
            }
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
        }

        public override bool CanReload()
        {
            return fired && minReloadTime < Time.time;
        }

        private void Initialize()
        {
            Ai = new Assets._ProjectGama.Scripts.Data.Ai.BaseAi(this, 0f);
            Ai.Modules = new List<AiModule>();
        }

        public override void StartReloading(float reloadDuration)
        {
            base.StartReloading(reloadDuration);
            this.isRecracting = true;
        }

        public override void Reload(bool sendMsg)
        {
            base.Reload(sendMsg);
            fired = false;
        }

        public bool CanFire(Vector3 target)
        {
            // TODO VZ Neumím té pasti nastavit aby byla Alive, zatím to tedy netestuji. 
            return !isRunning && /*isAlive &&*/ !fired;
        }


        public override string GetEntityUiTitle()
        {
            return $"Rotate Chain Trap";
        }

        public override string GetUiBriefDescription()
        {
            return $"Zombie transporter/slasher";
        }

        public override string GetUiStatsDescription()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"HP: {hp} / {maxHp}");
            sb.AppendLine($"Reloaded: {(fired ? "no" : "yes")}");
            return sb.ToString();
        }

        public override void OnTriggerEnter2D(Collider2D collider)
        {
            base.OnTriggerEnter2D(collider);
        }

        public void OnHandleTriggerCollision(Collider2D collider, Rigidbody2D chainRb)
        {
            var entity = collider.gameObject.GetCharacter();
            if (entity != null)
            {
                DealDamage(entity, chainRb, true);
            }
        }

        private float nextDealDamage;

        public void OnHandlePhysicsCollision(Collision2D collison, Rigidbody2D chainRb)
        {
            var entity = collison.gameObject.GetCharacter();

            if(entity != null)
            {
                DealDamage(entity, chainRb, false);
            }
        }

        private void DealDamage(Entity entity, Rigidbody2D chainRb, bool applyForce)
        {
            if (entity == this || entity.IsFriendly(this)) return;

            if (nextDealDamage < Time.time)
            {
                nextDealDamage = Time.time + damageDealInterval;

                if (applyForce)
                {
                    //moc dobre nefunguje 
                    //entity.ApplyForce(chainRb.velocity * velocityPushForce);
                }

                var finalDamage = this.damage;

                Utils.CalculateFinalDamage(ref finalDamage, false, attackType, entity, this);

                //if (!entity.isAlive) // entity doesnt have to be alive, it can hit dead bodies as well
                {
                    entity.ReceiveDamage(finalDamage, this, false, entity.GetPosition(), attackType);
                }
            }
        }

        public void Fire(Vector3 target)
        {
            throw new NotImplementedException();
        }
    }
}
