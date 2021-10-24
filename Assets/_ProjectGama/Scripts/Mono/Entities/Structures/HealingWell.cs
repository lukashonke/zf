using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Util;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class HealingWell : Structure
{
    public int visibilityRangeTiles = 7;
    public int maxHealingPotential = 10;
    public int minHealingPotential = 1;
    private List<Entity> currentlyHealedEntities = new List<Entity>();

    // only for debug, harm first. set testWithHarming to true
    public bool testWithHarming = false;

    void Start()
    {
        base.Start();
        StartCoroutine(HealAlliesCoroutine());
    }

    public override void Awake()
    {
        base.Awake();
    }

    private Collider2D[] buffer = new Collider2D[2048];
    private IEnumerator HealAlliesCoroutine()
    {
        var waiter = new WaitForSeconds(1f);
        while (isAlive)
        {
            SpotAllies();
            yield return waiter;
        }
    }
    private void SpotAllies()
    {
        var colliderCount = Physics2D.OverlapCircleNonAlloc(GetPosition(), visibilityRangeTiles, buffer, Utils.seeLayerMask);
        var validEntitiesNearby = new List<Entity>();
        
        for (int i = 0; i < colliderCount; i++)
        {
            Collider2D colllider = buffer[i];

            if (colllider.gameObject == null)
            {
                continue;
            }

            var targetEntity = colllider.gameObject.GetEntity();

            if (targetEntity.healedBy != null && targetEntity.healedBy != this)
            {
                continue;
            }

            if (targetEntity == null || targetEntity == this || !targetEntity.isAlive || !targetEntity.IsVisibleInFogOfWar())
            {
                continue;
            }

            //for now healing wells can't heal each other
            if (targetEntity is Zombie && targetEntity is HealingWell)
            {
                continue;
            }

            //if (!Utils.CanSee(targetEntity.GetPosition(), GetPosition()))
            //{
            //    continue;
            //}

            validEntitiesNearby.Add(targetEntity);
            targetEntity.healedBy = this;

            if (!currentlyHealedEntities.Contains(targetEntity))
            {
                currentlyHealedEntities.Add(targetEntity);
            }

            if (targetEntity.healthbar != null)
            {
                #region TestingPurposes
                // only for debug, harm first. set testWithHarming to true
                if (targetEntity.hp == targetEntity.maxHp && testWithHarming)
                {
                    SetHealth(targetEntity, 30);
                } 
                #endregion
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
        
        CheckIfEntityLeft(validEntitiesNearby);        
    }

    private void CheckIfEntityLeft(IEnumerable<Entity> validEntitiesNearby)
    {
        var missingEntities = currentlyHealedEntities.Except(validEntitiesNearby);
        foreach (var entity in missingEntities)
        {
            entity.healedBy = null;
        }

        currentlyHealedEntities.Clear();
        currentlyHealedEntities.AddRange(validEntitiesNearby);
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
