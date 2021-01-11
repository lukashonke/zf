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
using DarkTonic.MasterAudio;
using EZCameraShake;
using UnityEngine;
using UnityEngine.Tilemaps;
using Random = UnityEngine.Random;

public class DecoyTrap : Trap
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
    [FoldoutGroup("Combat")]
    [Tooltip("How many zombies can attack this trap. If more zombies are attacking this trap, other zombies will ignore him.")]
    public int maxAttackers = 10;

    [JsonProperty]
    [FoldoutGroup("Trap")]
    [Tooltip("If false, this trap is disabled and not generating hate.")]
    public bool generateHate = true;

    public override void Start()
    {
        base.Start();

        if (generateHate)
        {
            StartCoroutine(SignalAggression());
        }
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

    public override int GetMaxAttackers()
    {
        return maxAttackers;
    }

    public override bool CanBeAttacked()
    {
        return true;
    }

    public override string GetEntityUiTitle()
    {
        return $"Decoy Trap";
    }

    public override string GetUiBriefDescription()
    {
        return "Monsters attack this trap if they see it.";
    }

    public override string GetUiStatsDescription()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"HP: {hp} / {maxHp}");
        return sb.ToString();
    }
}
