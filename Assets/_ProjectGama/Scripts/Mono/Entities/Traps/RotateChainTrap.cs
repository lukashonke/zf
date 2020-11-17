using Assets._ProjectGama.Scripts.Data.Ai.Modules;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Interfaces;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps.RotateChainTrapUtils;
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
    [FoldoutGroup("References")] [PropertyTooltip("Chain to slash enemies into pieces.")]
    public ChainOfRotateTrap chain;

    [JsonProperty] [FoldoutGroup("Trap")][PropertyTooltip("If true, this trap was activated and to use it again, it needs to be reloaded.")]
    public bool fired = false;


    private float minReloadTime;
    private Vector3 retracterdPosittion;

    private float status = 0f;
    private bool isRecracting = false;

    public RotateChainTrap()
    {

    }

    public void Awake()
    {
        base.Awake();
        this.Initialize();
        this.fired = false;
        chain = GetComponentInChildren<ChainOfRotateTrap>();
    }

    public override List<Vector3Int> GetDefaultTriggerTiles()
    {
        var tilemaps = new Tilemap[]
        {
            Gamesystem.Instance.StructuresTilemap, 
            Gamesystem.Instance.TerrainTilemap,
            //Gamesystem.Instance.TrapsTilemap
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

    public void Update()
    {
        base.Update();

        if(IsTriggered && isAlive)
        {
            if(CanFire(Vector3.zero))
            {
                Fire(Vector3.zero);
            }
        }
    }

    public void FixedUpdate()
    {
        base.FixedUpdate();

        // TODO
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
        return isAlive && !fired;
    }

    public bool CanFire(GameObject target)
    {
        throw new System.NotImplementedException();
    }

    public void Fire(Vector3 target)
    {
        minReloadTime = Time.time + 1f;
        var heading = GetForwardVector(0);
        chain.rb.velocity = heading * 100;
        chain.SwitchCollider(true);
        fired = true;
    }


    public void Fire(GameObject target)
    {
        throw new System.NotImplementedException();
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

    public void OnHandleTriggerCollision(Collider2D collider)
    {
        throw new NotImplementedException();
    }

    public void OnHandlePhysicsCollision(Collision2D collision)
    {
        var character = collision.collider.gameObject.GetCharacter();
        //if (character != null && character.IsAlive && collision.relativeVelocity.sqrMagnitude > 4)
        //{
        //    character.SetMovementBlockedUntil(Time.time + .5f);
        //}
    }
}
