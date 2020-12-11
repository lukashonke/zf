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
using UnityEngine;
using UnityEngine.Tilemaps;


[JsonObject(MemberSerialization.OptIn)]
public class RotateChainTrap : ReloadingTrap, ICanFire
{
    [FoldoutGroup("References")]
    public ChainTrapBase trapBase;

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

    [JsonProperty][FoldoutGroup("Trap")][PropertyTooltip("If true, this trap was activated and to use it again, it needs to be reloaded.")]
    public bool fired = false;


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
        this.trapBase = GetComponentInChildren<ChainTrapBase>();
        this.chains = GetComponentsInChildren<Chain>();
    }

    public override List<Vector3Int> GetDefaultTriggerTiles()
    {
        var tilemaps = new Tilemap[]
        {
            Gamesystem.Instance.StructuresTilemap,
            Gamesystem.Instance.TerrainTilemap
        };

        const int defaultColliderRange = 1;

        var tilePos = Gamesystem.Instance.StructuresTilemap.WorldToCell(GetPosition());

        var toCheck = TilemapUtils.GetTilePositionsInRect(tilePos + new Vector3Int(-defaultColliderRange, -defaultColliderRange, 0),
            tilePos + new Vector3Int(defaultColliderRange, defaultColliderRange, 0), false);

        List<Vector3Int> finalResult = new List<Vector3Int>();

        foreach (var pos in toCheck)
        {
            bool add = true;
            foreach (var tilemap in tilemaps)
            {
                var tile = tilemap.GetTile(pos);
                if (tile != null)
                {
                    add = false;
                    break;
                }
            }

            if (add)
            {
                finalResult.Add(pos);
            }
        }

        return finalResult;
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
       
        var hinge = trapBase.GetComponent<HingeJoint2D>();      
        var motor = hinge.motor;
        
        motor.motorSpeed = this.motorSpeed; // set speed to motor
        motor.maxMotorTorque = this.motorSpeedLimit; // set speed limit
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
        return !isRunning /*&& isAlive*/ && !fired;
    }

    public void Fire(Vector3 target)
    {
        minReloadTime = Time.time + 1f;
        var heading = GetForwardVector(0);
        fired = true;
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
        sb.AppendLine($"Reloaded: {(fired ? "yes" : "no")}");
        return sb.ToString();
    }

    public override void OnTriggerEnter2D(Collider2D collider)
    {
        base.OnTriggerEnter2D(collider);
        Debug.Log("past sepnula");
    }

    public void OnHandleTriggerCollision(Collider2D collider)
    {

    }

    private float nextDealDamage;

    public void OnHandlePhysicsCollision(Collision2D collison)
    {
        var entity = collison.gameObject.GetCharacter();

        if(entity != null)
        {
            if(nextDealDamage < Time.time)
            {
                nextDealDamage = Time.time + damageDealInterval;
                entity.ReceiveDamage(this.damage, this, false, entity.GetPosition());
            }       
        }
    }
}
