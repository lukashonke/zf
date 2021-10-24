using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Util;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealingWell : Structure
{
    public int visibilityRangeTiles = 7;
    public int maxHealingPotential = 10;
    public int minHealingPotential = 1;
    private Entity currentlyHealing = null;

    // only for debug, harm first. set testWithHarming to true
    public bool testWithHarming = false;
    private bool isBuilt = true;

    
    // Start is called before the first frame update
    void Start()
    {
        base.Start();
        StartCoroutine(HealAlliesCoroutine());
    }

    public override void Awake()
    {
        base.Awake();

        //doesnt work without
        //this.isAlive = true;
    }

    private Collider2D[] buffer = new Collider2D[2048];
    private IEnumerator HealAlliesCoroutine()
    {
        var waiter = new WaitForSeconds(1f);
        while (isBuilt)
        {
            SpotAllies();
            yield return waiter;
        }
    }
    private void SpotAllies()
    {
        var colliderCount = Physics2D.OverlapCircleNonAlloc(GetPosition(), visibilityRangeTiles, buffer, Utils.seeLayerMask);
        var isCurrentlyHealingEntityNearby =  false;

        for (int i = 0; i < colliderCount; i++)
        {
            Collider2D colllider = buffer[i];

            if (colllider.gameObject == null)
            {
                continue;
            }

            Entity targetEntity = colllider.gameObject.GetEntity();

            if (targetEntity.healedBy != null && targetEntity.healedBy != this)
            {
                continue;
            }

            isCurrentlyHealingEntityNearby = true;
            targetEntity.healedBy = this;
            currentlyHealing = targetEntity;

            if (targetEntity == null || targetEntity == this || !targetEntity.isAlive || !targetEntity.IsVisibleInFogOfWar())
            {
                continue;
            }

            if (targetEntity is Zombie)
            {
                continue;
            }
            
            //if (!Utils.CanSee(targetEntity.GetPosition(), GetPosition()))
            //{
            //    continue;
            //}

            if(targetEntity.healthbar != null)
            {
                // only for debug, harm first. set testWithHarming to true
                if (targetEntity.hp == targetEntity.maxHp && testWithHarming)
                {
                    SetHealth(targetEntity, 30);
                }

                if (targetEntity.maxHp > targetEntity.healthbar.curHealth)
                {
                    if (targetEntity.maxHp > (targetEntity.healthbar.curHealth + maxHealingPotential))
                    {                        
                        AddHealth(targetEntity, maxHealingPotential);
                    }
                    else
                    {
                        SetHealth(targetEntity, targetEntity.maxHp);
                    }
                }
            }
        }

        if (!isCurrentlyHealingEntityNearby)
        {
            DetachHealedEntity();
        }
    }

    private void DetachHealedEntity()
    {
       
    }

    private static void SetHealth(Entity targetEntity, int amount)
    {
        targetEntity.hp = amount;
        targetEntity.healthbar.SetHp(amount);
    }
    private static void AddHealth(Entity targetEntity, int amount)
    {
        var newAmount = targetEntity.hp + amount;
        SetHealth(targetEntity, newAmount);
    }
}
