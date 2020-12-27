using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlowupManTrap : Character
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
    }

    public override void RegisterObject(GameObject prefab)
    {
        GameobjectHolder.Instance.AddGenericObject(this);
    }

    public override void UnregisterObject()
    {
        GameobjectHolder.Instance.RemoveGenericObject(this);
    }

    public override string GetEntityUiTitle()
    {
        return $"Blow-up Man Trap";
    }

    public override string GetUiBriefDescription()
    {
        return "Kaboooooom trap!.";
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


}
