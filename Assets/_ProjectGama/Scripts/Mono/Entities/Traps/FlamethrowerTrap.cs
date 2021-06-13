using System.Collections;
using System.Collections.Generic;
using System.Text;
using _ProjectGama.Scripts.Common;
using _ProjectGama.Scripts.Mono.ContinuousDamageEffect;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common.Attributes;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;
using Utils = Assets._ProjectGama.Scripts.Util.Utils;

public class FlamethrowerTrap : ShootingTrap
{
    public float throwerWeight = 45f;
    private ParticleSystem fireEffect;

    [UpgradableReference]
    public GameObject burningEffectPrefab;

    // Start is called before the first frame update
    public override void Awake()
    {
        base.Awake();
        fireEffect = this.GetFireEffect();
    }

    // Update is called once per frame
    public override void Update()
    {
        base.Update();
        if (IsTriggered && CanFire(Vector3.zero))
        {
            fireEffect.Play(true);
            
            if (!isFiring)
            {
                isFiring = true; // to jen pro jistotu, aby se ti ta Coroutine nezapla hodnekrat
                StartCoroutine(this.FireFire()); // ? 
            }
        }
    }

    public float attackDistance = 2.5f;

    public override bool CanFire(Vector3 target)
    {
        var baseValue = base.CanFire(target);
        return baseValue && !isFiring;
    }
    
    public override bool HasResourcesToReload(bool createNotification)
    {
        return true;
    }

    public ParticleSystem GetFireEffect()
    {
        var effects = this.GetComponentsInChildren<ParticleSystem>();
        ParticleSystem fireEffect = new ParticleSystem();
        foreach (var ef in effects)
        {
            if (ef.name == "Flame_5")
            {
                fireEffect = ef;
            }
        }

        return fireEffect;
    }

    public float FireDuration = 10f;
    private bool isFiring = false;
    private static WaitForSeconds waiter = new WaitForSeconds(.2f);

    public IEnumerator FireFire()
    {
        float currentFireDuration = 0;
        ammo--;
        while (currentFireDuration < this.FireDuration)
        {
            this.Fire(Vector3.zero);
            currentFireDuration += .5f;
            yield return waiter;
        }

        ammo--;
        if (ammo < ammoConsumedOnShot)
        {
            fireEffect.Stop(true);
            SetUnloaded();
        }
        
        isFiring = false;
    }

    [FormerlySerializedAs("DamagePerTime")] [JsonProperty][FoldoutGroup("Trap")]
    public int BurningDamagePerTime = 4;

    [JsonProperty] [FoldoutGroup("Trap")] public float BurningDuration = 15f;
    
    private void StartBurning(Entity target)
    {
        if (target.ActiveContinuousDamageEffectTypes == null)
        {
            target.ActiveContinuousDamageEffectTypes = new HashSet<ContinuousDamageType>();
        }
        else if (target.ActiveContinuousDamageEffectTypes.Contains(ContinuousDamageType.Burning))
        {
            return;
        }
        
        var go = Instantiate(burningEffectPrefab, target.GetPosition(), Quaternion.identity, target.gameObject.transform);
        var burningDamage = go.GetComponent<BurningDamage>();
        
        burningDamage.Entity = target;
        burningDamage.DamagePerTime = this.BurningDamagePerTime;
        burningDamage.DamageDuration = this.BurningDuration;
        burningDamage.StartCoroutine(burningDamage.CreateEffectWithDamage());
    }
    
    public override bool NeedsToBuyAmmo()
    {
        return false;
    }

    public float raycastAngle = 2.5f;
    private RaycastHit2D[] buffer = new RaycastHit2D[1024];

    public override void Fire(Vector3 target)
    {
        //RaycastAndDamage(transform.position, GetForwardVector(0));
        //RaycastAndDamage(transform.position, GetForwardVector(-raycastAngle));
        //RaycastAndDamage(transform.position, GetForwardVector(+raycastAngle));

        SquarecastAndDamage(transform.position, GetForwardVector());
    }

    public int fireDamage = 10;

    private void SquarecastAndDamage(Vector3 position, Vector3 direction)
    {
        var hits = Physics2D.BoxCastNonAlloc(position, new Vector2(.8f, .8f), 0, direction, buffer, attackDistance, layerMask: Utils.seeLayerMask);

        for (int i = 0; i < hits; i++)
        {
            var hit = buffer[i];

            if (hit.collider != null)
            {
                Debug.DrawLine(position, hit.collider.transform.position, Color.red, 0.2f);

                var entity = hit.transform.gameObject.GetEntity();
                if (entity != null && entity.CanBurn())
                {
                    if (entity is Wall wall)
                    {
                        if (parentEntityEntity != null && parentEntityEntity is Wall parentWall)
                        {
                            if (wall == parentWall || parentWall.neighbourWalls.Contains(wall))
                            {
                                continue;
                            }
                        }
                    }

                    if (entity.isAlive)
                    {
                        var finalDamage = fireDamage;
                        Utils.CalculateFinalDamage(ref finalDamage, false, this.attackType, entity, this);
                        entity.ReceiveDamage(finalDamage, this, false, transform.position, this.attackType);
                        this.StartBurning(entity);
                    }
                }
            }
        }
    }

    private void RaycastAndDamage(Vector3 position, Vector3 direction)
    {
        var hits = Physics2D.RaycastNonAlloc(transform.position, direction * attackDistance, buffer, attackDistance, layerMask: Utils.seeLayerMask);
        
        for (int i = 0; i < hits; i++)
        {
            var hit = buffer[i];

            if (hit.collider != null)
            {
                Debug.DrawLine(position + new Vector3(.2f, .2f, 0), hit.collider.transform.position, Color.blue, 0.2f);

                /*var entity = hit.transform.gameObject.GetEntity();
                if (entity != null && entity.CanBurn())
                {
                    if (entity is Wall wall)
                    {
                        if (parentEntityEntity != null && parentEntityEntity is Wall parentWall)
                        {
                            if (wall == parentWall || parentWall.neighbourWalls.Contains(wall))
                            {
                                continue;
                            }
                        }
                    }

                    if (entity.isAlive)
                    {
                        var finalDamage = fireDamage;
                        Utils.CalculateFinalDamage(ref finalDamage, false, this.attackType, entity, this);
                        entity.ReceiveDamage(finalDamage, this, false, transform.position, this.attackType);
                        this.StartBurning(entity);
                    }
                }*/
            }
        }
    }

    public override string GetEntityUiTitle()
    {
        return $"Flamethrower Trap";
    }

    public override string GetUiBriefDescription()
    {
        return $"Trap that grilles monsters and wooden stuff."; 
    }

    public override string GetUiStatsDescription()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"HP: {hp} / {maxHp}");
        sb.AppendLine($"Ammo: {ammo} / {maxAmmo}");
        return sb.ToString();
    }

    public override GameResource GetDefaultAmmoType() => GameResource.Explosium;
}
