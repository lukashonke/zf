using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using UnityEngine;

public class BearTrap : ReloadingTrap
{
    [SerializeField][FoldoutGroup("Trap")]
    public float TrapDuration = 10f;

    [SerializeField][FoldoutGroup("Images")]
    public Sprite ReloadedSprite;

    [SerializeField][FoldoutGroup("Images")]
    public Sprite ShootedSprite;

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
        this.renderer.sprite = this.ReloadedSprite;
    }

    public override void OnTriggerEnter2D(Collider2D collider)
    {
        base.OnTriggerEnter2D(collider);
        var entity = collider.gameObject.GetCharacter();

        if (this.isReloaded)
        {
            if (!this.IsTriggered && entity is Zombie)
            {
                this.renderer.sprite = this.ShootedSprite;
                entity.SetRooted(true, this, Time.time + this.TrapDuration);
                entity.SetBleeding(true, this.TrapDuration, bleedDamage, bleedInterval);
                entity.Message("Uggggrrrr....bear trap :(");
                this.isReloaded = false;
            }
        }
    }

    public override string GetUiBriefDescription()
    {
        // TODO Brief description for Bear Trap
        return "TODO";
    }

    public override string GetUiStatsDescription()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"HP: {hp} / {maxHp}");
        sb.AppendLine($"Reloaded: {(isReloaded ? "yes" : "no")}");

        return sb.ToString();
    }
}
