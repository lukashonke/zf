using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Sirenix.OdinInspector;
using UnityEngine;

public class BearTrap : ReloadingTrap
{
    [SerializeField][FoldoutGroup("Trap")]
    public float TrapDuraion = 10f;

    [SerializeField][FoldoutGroup("Images")]
    public Sprite reloadedSprite;

    [SerializeField][FoldoutGroup("Images")]
    public Sprite shootedSprite;

    private bool isRealoaded = true;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    
    public override void StartReloading(float reloadDuration)
    {
        base.StartReloading(reloadDuration);
    }

    public override void Reload(bool sendMsg)
    {
        base.Reload(sendMsg);
        this.isRealoaded = true;
        this.renderer.sprite = this.reloadedSprite;
    }

    public override void OnTriggerEnter2D(Collider2D collider)
    {
        base.OnTriggerEnter2D(collider);
        var entity = collider.gameObject.GetCharacter();

        if (this.isRealoaded)
        {
            if (!this.IsTriggered && entity is Zombie)
            {
                this.renderer.sprite = this.shootedSprite;
                entity.SetRooted(true, this, Time.time + this.TrapDuraion);
                entity.SetBleeding(true, this.TrapDuraion, bleedDamage, bleedInterval);
                entity.Message("Uggggrrrr....bear trap :(");
                this.isRealoaded = false;
            }
        }
    }
}
