using Assets._ProjectGama.Scripts.Data.Ai.Modules;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Interfaces;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using UnityEngine;
using UnityEngine.Tilemaps;


[JsonObject(MemberSerialization.OptIn)]
public class RotateChainTrap : ReloadingTrap, ICanFire
{
    [FoldoutGroup("References")]
    public IEnumerable<Chain> chains;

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

    private Vector3 retracterdPosittion;
    private float status = 0f;
    private bool isRecracting = false;

    public RotateChainTrap()
    {

    }

    public override void Awake()
    {
        base.Awake();
        this.Initialize();
        this.fired = false;
        this.chains = GetComponentsInChildren<Chain>();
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
       
        var hinge = this.GetComponent<HingeJoint2D>();      
        var motor = hinge.motor;
        
        motor.motorSpeed = this.motorSpeed; // set speed to motor
        motor.maxMotorTorque = this.motorSpeedLimit; // set speed limit
        hinge.useLimits = false;
        hinge.motor = motor; // assign motor back to hinge joint
        hinge.useMotor = true; // turn motor on 

        while (runningTime < this.rotateDuration) // rotate for selected time duration
        {                 
            runningTime += 0.2f;
            yield return new WaitForSeconds(0.2f);
        }

        hinge.useMotor = false; // turn off motor
        isRunning = false;
        this.fired = true;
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

    public override void StartReloading(float workerReloadTrapSpeedMul)
    {
        base.StartReloading(workerReloadTrapSpeedMul);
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
        Debug.Log("past sepnula");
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

            Utils.CalculateFinalDamage(ref finalDamage, false, AttackType.Melee, entity, this);

            //if (!entity.isAlive) // entity doesnt have to be alive, it can hit dead bodies as well
            {
                entity.ReceiveDamage(finalDamage, this, false, entity.GetPosition());
            }
        }
    }

    public void Fire(Vector3 target)
    {
        throw new NotImplementedException();
    }
}
