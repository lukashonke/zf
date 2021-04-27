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
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Data.Upgrades.ArrowTrap;
using Assets._ProjectGama.Scripts.Data.Upgrades.KaboomTrap;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using DarkTonic.MasterAudio;
using EZCameraShake;
using PathologicalGames;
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

    public int projectilesShotOnExplosion = 0;
    public int projectilesShotTimes = 0;

    public float stunDuration = 0;

    private float runningTime = 0f;

    public bool kaboomOnlyIfLowHp = true;
    
    public AttackType projectileAttackType;

    [FoldoutGroup("References")] [Tooltip("Prefab of projectile for shooting.")]
    public GameObject projectile;

    private int nextHpToShotOutProjectiles = 0;
    private bool isNotKaboomedYet = true;

    public override void Start()
    {
        base.Start();

        nextHpToShotOutProjectiles = maxHp;
    }

    public override void Update()
    {
        base.Update();

        if (this.IsTriggered)
        {
            StartCoroutine(this.FireWarning());
        }


        if (!kaboomOnlyIfLowHp && IsTriggered)
        {
            if (this.CanFire(Vector3.zero))
            {
                StartCoroutine(this.Kaboom(false));
            }
        }
    }

    private static readonly List<Upgrade> availableUpgrades = new List<Upgrade>()
    {
        new KaboomHp2Upgrade(),
        new KaboomHp4Upgrade(),

        new KaboomPiercingUpgrade(),
        new KaboomProjectileUpgrade(),
    };

    public override List<Upgrade> GetAvailableUpgrades()
    {
        return availableUpgrades;
    }

    public override ReceiveDamageResult ReceiveDamage(int damage, Entity dealer, bool isCritical, Vector3 damageLocation, AttackType attackType)
    {
        var res = base.ReceiveDamage(damage, dealer, isCritical, damageLocation, attackType);

        if (hp < nextHpToShotOutProjectiles && projectilesShotTimes > 0)
        {
            FireProjectilesAround();

            nextHpToShotOutProjectiles -= maxHp / projectilesShotTimes;
        }

        if (kaboomOnlyIfLowHp && this.hp < this.lowestHealtToKaboom && CanFire(dealer.GetPosition()))
        {
            StartCoroutine(Kaboom(true));
        }

        return res;
    }

    // I'm very sorry for this method.... 
    private IEnumerator FireWarning()
    {
        var effects = this.GetComponentsInChildren<ParticleSystem>();
        List<ParticleSystem> fireEffects = new List<ParticleSystem>();

        foreach (var ef in effects)
        {
            if (ef.name == "Fire") fireEffects.Add(ef);
        }

        fireEffects.ForEach(fe => fe.Play(true));

        while (this.isNotKaboomedYet)
        {
            yield return null;
        }

        fireEffects.ForEach(fe => fe.Stop(true));
    }

    private IEnumerator Kaboom(bool immediatelly)
    {
        // init vars
        this.isRunning = true;
        this.isNotKaboomedYet = false;

        // ...and for this code...
        var effects = this.GetComponentsInChildren<ParticleSystem>();
        ParticleSystem kaboomEffect = new ParticleSystem();

        foreach (var ef in effects)
        {
            if (ef.name == "Kaboom")
            {
                kaboomEffect = ef;
            }
            else
            {
                ef.Play(false);
            }
        }

        

        if (!immediatelly)
        {
            while (runningTime < this.timeToKaboom && this.hp > this.lowestHealtToKaboom)
            {
                runningTime += 0.2f;
                yield return new WaitForSeconds(0.2f);
            }
        }

        // KABOOOOOM
        kaboomEffect.Play(true);
        SoundManager.PlaySound(kaboomSound);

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
                var damage = this.kaboomDamage;

                Utils.CalculateFinalDamage(ref damage, false, AttackType.PhysicalExplosion, zombie, this);

                zombie.ReceiveDamage(damage, this, false, zombie.GetPosition(), AttackType.PhysicalExplosion);

                if (stunDuration > 0 && zombie.isAlive) // if still alive
                {
                    //TODO apply stun
                }
            }
        }

        // waaaaaaaait for it..........
        while(kaboomEffect.isPlaying)
        {
            yield return new WaitForSeconds(0.2f);
        }

        // and delete object
        this.DeleteMe();
    }

    private void FireProjectilesAround()
    {
        var spread = 360f / projectilesShotOnExplosion;
        var angle = (spread - projectilesShotOnExplosion) / 2f;

        for (int i = 0; i < projectilesShotOnExplosion; i++)
        {
            FireOneProjectile(GetForwardVector(angle));

            angle += spread;
        }
    }

    private void FireOneProjectile(Vector3 heading)
    {
        var projectileInstance = PoolManager.Pools[Pools.Projectiles].Spawn(this.projectile, this.GetPosition(), this.transform.rotation, null).gameObject;

        var rb = projectileInstance.GetComponent<Rigidbody2D>();
        var arrowCollider = projectileInstance.GetComponent<Collider2D>();
        var projectile = projectileInstance.GetComponent<Projectile>();

        projectile.Initialize();

        projectile.team = this.team;
        projectile.owner = this;
        projectile.attackType = projectileAttackType;
        
        projectile.ResetIgnoredColliders();
        
        projectile.IgnoreCollider(this.GetComponent<Collider2D>());

        rb.velocity = heading * projectile.speed;
    }

    public override string GetEntityUiTitle()
    {
        return $"Kaboom Trap";
    }

    public override string GetUiBriefDescription()
    {
        return "Monsters attack this trap if they see it. Then this trap explodes.";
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
