using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using _ProjectGama.Scripts.Common.Aiming;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Interfaces;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;
using ParadoxNotion.Design;
using Shapes;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Skills
{
    [CreateAssetMenu(fileName = "NEW SKILL", menuName = "Gama/Skills/" + nameof(AreaEffectSkill))]
    public class AreaEffectSkill : Skill
    {
        public AreaTargetType areaType;

        public GameObject hitEffectPrefab;
        public float hitEffectLifetime;
        
        public GameObject castEffectPrefab;
        public float castEffectLifetime;

        //TODO new level = new skill and replace previous skill, define that in UI?
        
        public List<Effect> effects;

        [AssetsOnly][Sirenix.OdinInspector.ShowIf("areaType", AreaTargetType.Polygon)]
        public GameObject aimingHelperPrefab;

        [Sirenix.OdinInspector.ShowIf("areaType", AreaTargetType.Circle)]
        public float circleRadius;
        
        [EnumToggleButtons]
        public SkillTargetFilter targetFilter;

        public bool requiresAiming;

        public bool rotateTowardsTarget = true;

        public bool canAffectSelf;

        public bool affectOnlyDirectLineOfSight = true;
        
        [Sirenix.OdinInspector.ShowIf("requiresAiming")]
        public PlayerAiming aiming;

        public GameObject prefabToSpawnOnTargets;

        public float prefabToSpawnOnTargetsLifetime;

        public override TriggerResult Trigger(EntitySkill entitySkillData, Entity entity, TriggerType triggerType, SkillTriggerData skillTriggerData)
        {
            if (triggerType != TriggerType.ClickOnSkill) return TriggerResult.None;

            if (entity is Character character)
            {
                if (requiresAiming && aiming != null)
                {
                    Vector2[] polygonAimingPoints = null;
                    if (aiming is PolygonAiming)
                    {
                        polygonAimingPoints = aimingHelperPrefab.GetComponent<PolygonCollider2D>().points;
                    }
                    
                    entity.StartAiming(aiming, (result) =>
                    {
                        if (result == AimingCallbackType.Confirm)
                        {
                            entity.StartCoroutine(CastCoroutine(character, character.aimingState.position, entitySkillData));
                        }
                    }, polygonAimingPoints);
                
                    return TriggerResult.StartedAiming;
                }
                else
                {
                    entity.StartCoroutine(CastCoroutine(character, null, entitySkillData));
                }
            }

            return TriggerResult.Trigered;
        }
        
        private IEnumerator CastCoroutine(Character character, Vector3? aimPosition, EntitySkill entitySkillData)
        {
            character.SetIsCastingSkill(true, this, castDuration);
            
            entitySkillData.SetTriggerResult(TriggerResult.Trigered);
            
            Quaternion rotation = character.transform.rotation;

            ColliderHelper helper = null;
            GameObject aimingPrefab = null;
            
            if (areaType == AreaTargetType.Polygon)
            {
                if (rotateTowardsTarget && requiresAiming && aiming != null && aimPosition.HasValue)
                {
                    character.SetRotationTarget(aimPosition);
                }

                if (aimPosition.HasValue)
                {
                    rotation = Utils.LookRotation(character.GetPosition(), aimPosition.Value);
                }

                aimingPrefab = Instantiate(aimingHelperPrefab, character.GetPosition(), rotation);
                helper = aimingPrefab.GetComponent<ColliderHelper>();
            }
            
            if (castEffectPrefab != null && castEffectLifetime > 0)
            {
                var effect = Instantiate(castEffectPrefab, character.GetPosition(), rotation);
                Destroy(effect, castEffectLifetime);
            }

            yield return new WaitForSeconds(castDuration);

            if (hitEffectPrefab != null && hitEffectLifetime > 0)
            {
                var effect = Instantiate(hitEffectPrefab, character.GetPosition(), rotation);
                Destroy(effect, hitEffectLifetime);
            }
            
            var buffer = new Collider2D[1024];
            int results = 0;
            
            if (areaType == AreaTargetType.Polygon)
            {
                if (rotateTowardsTarget && requiresAiming && aiming != null)
                {
                    character.SetRotationTarget(null);
                }
                
                results = helper.GetOverlappingColliders(buffer, new ContactFilter2D());
                
                Destroy(aimingPrefab);
            }
            else if (areaType == AreaTargetType.Circle)
            {
                results = Utils.GetObjectsAtPosition(character.GetPosition(), buffer, circleRadius);
            }

            const int processTargetsPerFrame = 10;
            int currentTargets = 0;
            
            for (int i = 0; i < results; i++)
            {
                var target = buffer[i];
                
                var entity = target.GetEntity();
                if (entity != null)
                {
                    if (IsTargeted(entity, targetFilter, character))
                    {
                        if (entity == character && !canAffectSelf)
                        {
                            continue;
                        }

                        if (affectOnlyDirectLineOfSight && !Utils.CanSee(character.GetPosition(), entity.GetPosition()))
                        {
                            continue;
                        }
                        
                        foreach (var effect in effects)
                        {
                            if (Utils.ChanceCheck(effect.chance, 1000))
                            {
                                entity.GetEffects().AddEffect(entity, effect, effect.CreateStackId(character.GetEntityId()), character);
                            }
                        }

                        if (prefabToSpawnOnTargets != null)
                        {
                            var effect = Instantiate(prefabToSpawnOnTargets, entity.GetPosition(), Quaternion.identity, entity.transform);
                            if (prefabToSpawnOnTargetsLifetime > 0)
                            {
                                Object.Destroy(effect, prefabToSpawnOnTargetsLifetime);
                            }
                        }
                        
                        entity.Message("Affected!");
                    }
                }

                if (++currentTargets >= processTargetsPerFrame)
                {
                    currentTargets = 0;
                    yield return null;
                }
            }
            
            character.SetIsCastingSkill(false);
        }

        public override bool CanTrigger(EntitySkill entitySkill, Entity entity, SkillTriggerData skillTriggerData)
        {
            return CanCastActiveSkill(entity);
        }

        public override EntitySkill CreateEntitySkill(Entity owner)
        {
            return new AreaEffectSkillEntityData();
        }
    }

    public enum AreaTargetType
    {
        Polygon,
        Circle
    }
    
    public class AreaEffectSkillEntityData : EntitySkill
    {
    }
}