using System;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Interfaces;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Util;
using CartoonFX;
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Assets._ProjectGama.Scripts.Common;
using EZCameraShake;
using UnityEngine;
using UnityEngine.Tilemaps;
using Random = UnityEngine.Random;

public class BlowupManTrap : Trap, ICanFire
{
    [JsonProperty]
    [FoldoutGroup("Trap")]
    [Tooltip("How much aggression is given to the enemies.")]
    public int aggroGenerated = 10;
    [JsonProperty]
    [FoldoutGroup("Trap")]
    [Tooltip("How often this bait sends pulses to enemies around to attract them to attack this bait.")]
    public float baitSendInterval = 5f;
    [JsonProperty]
    [FoldoutGroup("Trap")]
    [Tooltip("Random number added or substracted to the send interval.")]
    public float baitSendIntervalRandom = 1f;
    [JsonProperty]
    [FoldoutGroup("Trap")]
    [Tooltip("How far enemies are affected by this zombie bait.")]
    public float range = 15;

    [JsonProperty]
    [FoldoutGroup("Trap")]
    [Tooltip("If false, this trap is disabled and not generating hate.")]
    public bool generateHate = true;

    [JsonProperty]
    [FoldoutGroup("Trap")]
    public float timeToKaboom = 10f;

    [JsonProperty]
    [FoldoutGroup("Trap")]
    public float kabooomRange = 2;

    [JsonProperty]
    [FoldoutGroup("Trap")]
    public int kaboomDamage = 100;

    [JsonProperty]
    [FoldoutGroup("Trap")]
    public float lowestHealtToKaboom = 50;

    private bool isRunning = false;
    private float runningTime = 0f;

    public bool kaboomOnlyIfLowHp = true;

    // Start is called before the first frame update
    private void Start()
    {
        base.Start();
        StartCoroutine(SignalAggression());
    }

    // Update is called once per frame
    private void Update()
    {
        base.Update();

        if (!kaboomOnlyIfLowHp && IsTriggered)
        {
            if (this.CanFire(Vector3.zero))
            {
                StartCoroutine(this.Kaboom(false));
            }
        }
    }

    public override void Awake()
    {
        base.Awake();
    }

    public override void RegisterObject(GameObject prefab)
    {
        GameobjectHolder.Instance.AddGenericObject(this);
    }

    public override void UnregisterObject()
    {
        GameobjectHolder.Instance.RemoveGenericObject(this);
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

    public override ReceiveDamageResult ReceiveDamage(int damage, Entity dealer, bool isCritical, Vector3 damageLocation)
    {
        var res = base.ReceiveDamage(damage, dealer, isCritical, damageLocation);

        if (kaboomOnlyIfLowHp && this.hp < this.lowestHealtToKaboom && CanFire(dealer.GetPosition()))
        {
            StartCoroutine(Kaboom(true));
        }

        return res;
    }

    private IEnumerator Kaboom(bool immediatelly)
    {
        // init vars
        this.isRunning = true;

        if (!immediatelly)
        {
            while (runningTime < this.timeToKaboom && this.hp > this.lowestHealtToKaboom)
            {
                runningTime += 0.2f;
                yield return new WaitForSeconds(0.2f);
            }
        }

        // KABOOOOOM
        var effect = this.GetComponentInChildren<ParticleSystem>();
        effect.Play(true);

        // Camera shake
        CameraShaker.Instance.ShakeOnce(4f, 4f, .1f, 1f);

        var spriteRenderer = this.GetComponent<SpriteRenderer>(); 
        spriteRenderer.enabled = false; // hide image
        
        // deal some damage
        var nearby = Utils.GetObjectsAtPosition(GetPosition(), this.kabooomRange);
        
        foreach(Collider2D collider in nearby) 
        {
            var zombie = collider.gameObject.GetZombie();
            if(zombie != null && zombie.isAlive)
            {
                zombie.ReceiveDamage(this.kaboomDamage, this, false, zombie.GetPosition());
            }
        }

        // waaaaaaaait for it..........
        while(effect.isPlaying)
        {
            yield return new WaitForSeconds(0.2f);
        }

        // and delete object
        this.DeleteMe();
    }

    private IEnumerator SignalAggression()
    {
        yield return new WaitForSeconds(1f);

        while (isAlive)
        {
            var node = Utils.GetNodeAtPos(GetPosition());
            var aggroIfPathExists = aggroGenerated;
            var aggroIfPathNotExists = (int)(aggroGenerated * 0.9f);

            var nearby = Utils.GetObjectsAtPosition(GetPosition(), range);
            foreach (Collider2D collider in nearby)
            {
                var zombie = collider.gameObject.GetZombie();
                if (zombie != null && zombie.isAlive)
                {
                    if (Utils.PathExists(zombie.GetPosition(), node))
                    {
                        zombie.AddAggression(this, aggroIfPathExists, aggroIfPathExists, aggroIfPathExists);
                    }
                    else
                    {
                        zombie.AddAggression(this, aggroIfPathNotExists, aggroIfPathNotExists, aggroIfPathNotExists);
                    }
                }
            }

            yield return new WaitForSeconds(baitSendInterval + Random.Range(-baitSendIntervalRandom, baitSendIntervalRandom));
        }
    }

    public override string GetEntityUiTitle()
    {
        return $"Blow-up Man Trap";
    }

    public override string GetUiBriefDescription()
    {
        return "Kaboooooom trap!.";
    }

    public override string GetUiStatsDescription()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"HP: {hp} / {maxHp}");
        return sb.ToString();
    }

    public void Fire(Vector3 target)
    {
        throw new System.NotImplementedException();
    }

    public bool CanFire(Vector3 target)
    {
        return !isRunning;
    }
}
