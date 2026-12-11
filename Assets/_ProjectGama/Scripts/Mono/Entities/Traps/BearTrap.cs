using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Data.Ai.Modules;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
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

    /*[SerializeField] [FoldoutGroup("Trap")]
    public float bleedGiveDuration = 20f;

    [SerializeField] [FoldoutGroup("Trap")]
    public int bleedGiveDamage = 5;

    [SerializeField] [FoldoutGroup("Trap")]
    public float bleedGiveInterval = 2;*/

    private Animator animator;
    private bool isLoaded = true;

    public List<Effect> effects = new List<Effect>();

    // Odin migration twin: holds a native copy of the Odin field above until Odin is removed.
    [HideInInspector][SerializeReference] public List<Effect> effectsNative = new List<Effect>();

    public override void Awake()
    {
        base.Awake();
        
        Ai = new Assets._ProjectGama.Scripts.Data.Ai.BaseAi(this, 0f);
        Ai.Modules = new List<AiModule>();
    }

    public override void Start()
    {
        base.Start();
        this.animator = GetComponent<Animator>();
    }

    public override bool CanReload()
    {
        return !this.isLoaded;
    }

    public override void StartReloading(float reloadDuration)
    {
        base.StartReloading(reloadDuration);
    }

    public override void Reload(bool sendMsg)
    {
        base.Reload(sendMsg);
        this.isLoaded = true;
        this.animator.SetTrigger("reloading");
    }

    public override void OnTriggerEnter2D(Collider2D collider)
    {
        base.OnTriggerEnter2D(collider);
        var entity = collider.gameObject.GetCharacter();
        
        Debug.Log("collision");

        if (this.isLoaded)
        {
            if (!this.IsFriendly(entity))
            {
                if (effects.Any())
                {
                    foreach (var effect in effects)
                    {
                        entity.GetEffects().AddEffect(entity, effect, effect.CreateStackId(this.GetEntityId()), this);
                    }
                }

                StartCoroutine(MoveToTrap(entity));
                
                this.animator.SetTrigger("shooting");
                entity.SetRooted(true, this, Time.time + this.immobilizeDuration);
                //entity.SetBleeding(true, Time.time + this.bleedGiveDuration, this.bleedDamage, bleedInterval);
                
                Gamesystem.Instance.TextManager.Add($"CLAP!", entity.GetPosition(), TextManagerKeys.keyDebuff);
                
                this.isLoaded = false;
                SetUnloaded();
            }
        }
    }

    private IEnumerator MoveToTrap(Entity entity)
    {
        var from = entity.GetPosition();
        var to = GetPosition();

        var speed = 15;
        float progress = 0;

        var waiter = new WaitForFixedUpdate();

        while (progress < 1)
        {
            yield return waiter;
            
            progress += Time.fixedDeltaTime * speed;
            entity.rb.MovePosition(Vector3.Lerp(from, to, progress));
        }
    }
    
    public override Func<Vector3, Vector3, List<Vector3Int>> GetDefaultTriggerTilesFunc()
    {
        return (trapPosition, heading) =>
        {
            List<Vector3Int> finalResult = new List<Vector3Int>();

            return finalResult;
        };
    }

    public override string GetUiStatsDescription()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"HP: {hp} / {maxHp}");
        sb.AppendLine($"Reloaded: {(isLoaded ? "yes" : "no")}");

        return sb.ToString();
    }
}
