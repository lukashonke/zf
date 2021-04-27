using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using UnityEngine;
using UnityEngine.Serialization;

public class BearTrap : ReloadingTrap
{
    [SerializeField][FoldoutGroup("Trap")]
    public float immobilizeDuration = 10f;

    [SerializeField] [FoldoutGroup("Trap")]
    public float bleedGiveDuration = 20f;

    [SerializeField] [FoldoutGroup("Trap")]
    public int bleedGiveDamage = 5;

    [SerializeField] [FoldoutGroup("Trap")]
    public float bleedGiveInterval = 2;

    [SerializeField][FoldoutGroup("Images")]
    public Sprite reloadedSprite;

    [SerializeField][FoldoutGroup("Images")]
    public Sprite shootedSprite;

    private bool isReloaded = true;

    public override void Start()
    {
        base.Start();
    }

    public override bool CanReload()
    {
        return !this.isReloaded;
    }

    public override void StartReloading(float reloadDuration)
    {
        base.StartReloading(reloadDuration);
    }

    public override void Reload(bool sendMsg)
    {
        base.Reload(sendMsg);
        this.isReloaded = true;
        this.renderer.sprite = this.reloadedSprite;
    }

    public override void OnTriggerEnter2D(Collider2D collider)
    {
        base.OnTriggerEnter2D(collider);
        var entity = collider.gameObject.GetCharacter();

        if (this.isReloaded)
        {
            if (!this.IsTriggered && entity is Zombie)
            {
                this.renderer.sprite = this.shootedSprite;
                entity.SetRooted(true, this, Time.time + this.immobilizeDuration);
                entity.SetBleeding(true, Time.time + this.bleedGiveDuration, this.bleedDamage, bleedInterval);
                
                Gamesystem.Instance.TextManager.Add($"CLAP!", entity.GetPosition(), TextManagerKeys.keyDebuff);
                
                this.isReloaded = false;
            }
        }
    }

    public override string GetEntityUiTitle()
    {
        return "Bear Trap";
    }

    public override string GetUiBriefDescription()
    {
        return "Traps single enemy for " + immobilizeDuration + " seconds and makes them bleed. Needs to be reloaded by worker.";
    }

    public override string GetUiStatsDescription()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"HP: {hp} / {maxHp}");
        sb.AppendLine($"Reloaded: {(isReloaded ? "yes" : "no")}");

        return sb.ToString();
    }
}
