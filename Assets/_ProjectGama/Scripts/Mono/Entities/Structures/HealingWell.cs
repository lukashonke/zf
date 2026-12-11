using _ProjectGama.Scripts.Data.Effects;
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

    // only for debug, harm fi.rst. set testWithHarming to true
    public bool testWithHarming = false;

    public BuffEffect buffEffect;

    // Odin migration twin: holds a native copy of the Odin field above until Odin is removed.
    [HideInInspector][SerializeReference] public BuffEffect buffEffectNative;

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
        var colliderCount = Physics2D.OverlapCircle(GetPosition(), visibilityRangeTiles, Utils.LegacyContactFilter(Utils.seeLayerMask), buffer);
        
        for (int i = 0; i < colliderCount; i++)
        {
            Collider2D colllider = buffer[i];

            if (colllider.gameObject == null)
            {
                continue;
            }

            var targetEntity = colllider.gameObject.GetEntity();

            if (targetEntity == null || targetEntity == this || !targetEntity.isAlive || !targetEntity.IsVisibleInFogOfWar())
            {
                continue;
            }

            //for now healing wells can't heal each other
            if (targetEntity is Zombie && targetEntity is HealingWell)
            {
                continue;
            }

            if (targetEntity.healthBar != null)
            {
                #region TestingPurposes
                // only for debug, harm first. set testWithHarming to true
                if (targetEntity.hp == targetEntity.maxHp && testWithHarming)
                {
                    targetEntity.hp = 30;
                    targetEntity.UpdateHealthBar();
                }
                #endregion

                targetEntity.GetEffects().AddEffect(targetEntity, buffEffect);
            }
        }
    }
}
