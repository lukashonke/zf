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

public class BlowupManTrap : DecoyTrap
{
    [JsonProperty]
    [FoldoutGroup("Trap")]
    public float timeToKaboom = 10f;

    [JsonProperty]
    [FoldoutGroup("Trap")]
    public float kabooomRange = 2;

    [JsonProperty]
    [FoldoutGroup("Trap")]
    public int kaboomDamage = 100;

    [SoundGroup]
    [FoldoutGroup("Sounds")]
    [Tooltip("TODO")]
    public string kaboomSound;

    [JsonProperty]
    [FoldoutGroup("Trap")]
    public float lowestHealtToKaboom = 50;

    private bool isRunning = false;
    private float runningTime = 0f;

    public bool kaboomOnlyIfLowHp = true;

    // Update is called once per frame
    public override void Update()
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

        PlaySound(kaboomSound);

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

    public bool CanFire(Vector3 target)
    {
        return !isRunning;
    }
}
