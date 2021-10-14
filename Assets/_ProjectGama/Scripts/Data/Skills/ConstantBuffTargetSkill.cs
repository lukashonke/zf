using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Interfaces;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Util;
using Pathfinding;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Skills
{
    [CreateAssetMenu(fileName = "NEW SKILL", menuName = "Gama/Skills/" + nameof(ConstantBuffTargetSkill))]
    public class ConstantBuffTargetSkill : Skill
    {
        public float minDistance = 2;

        public List<Effect> effects;

        public GameObject boostLaserEffect;

        [EnumToggleButtons]
        public SkillTargetFilter targetFilter;
        
        public override EntitySkill CreateEntitySkill(Entity owner)
        {
            return new ConstantBuffTargetSkillEntityData();
        }

        public override void Initialize(Entity owner)
        {
            if (owner is Character character)
            {
                character.PlayerMoveTargetChange += CharacterOnPlayerMoveTargetChange;
            }
        }

        private void CharacterOnPlayerMoveTargetChange(Entity entity)
        {
            entity.StartCoroutine(Target(entity, null));
        }

        public override TriggerResult Trigger(EntitySkill entitySkillData, Entity entity, TriggerType triggerType, SkillTriggerData skillTriggerData)
        {
            entity.StartCoroutine(Target(entity, skillTriggerData.target));

            return TriggerResult.Trigered;
        }

        public override bool CanTrigger(EntitySkill entitySkill, Entity entity, SkillTriggerData skillTriggerData)
        {
            if (entity is Character ch && ch.IsCastingSkill()) return false;

            if (skillTriggerData.target == null || !skillTriggerData.target.isAlive) return false;
            
            return IsTargeted(skillTriggerData.target, targetFilter);
        }
        
        public IEnumerator Target(Entity entity, Entity target)
        {
            var data = GetEntityData<ConstantBuffTargetSkillEntityData>(entity);

            if (entity is Character character)
            {
                data.currentTarget = target;
                
                Debug.Log("Changed target to " + target);
            
                if (target != null)
                {
                    var dist = Utils.Dist1(entity.GetPosition(), target.GetBoundsPosition(entity.GetPosition()));

                    if (dist > MinDist())
                    {
                        yield return MoveCloser(character, target);
                    }
                    else
                    {
                        yield return BuffTarget(character, target);
                    }
                }
                else
                {
                    if (character.GetCurrentCastingSkill() == this)
                    {
                        character.SetIsCastingSkill(false);
                        ToggleBuff(false, character, target);
                        
                        //TODO what happens if he dies
                    }
                }
            }
        }

        private static WaitForSeconds waiter = new WaitForSeconds(0.25f);
        
        private IEnumerator BuffTarget(Character character, Entity target)
        {
            character.SetIsCastingSkill(true, this);
            
            var data = GetEntityData<ConstantBuffTargetSkillEntityData>(character);

            while (data.currentTarget == target && data.currentTarget != null && Utils.Dist1(character.GetPosition(), target.GetBoundsPosition(character.GetPosition())) <= minDistance && character.isAlive && target.isAlive)
            {
                ToggleBuff(true, character, target);

                yield return waiter;
            }

            ToggleBuff(false, character, target);
            
            if (character.isAlive)
            {
                yield return Target(character, null);
            }
        }

        private void ToggleBuff(bool enable, Character character, Entity target)
        {
            if (target == null)
            {
                return;
            }
            
            var data = GetEntityData<ConstantBuffTargetSkillEntityData>(character);
            
            if (enable)
            {
                foreach (var effect in effects)
                {
                    if (Utils.ChanceCheck(effect.chance, 1000))
                    {
                        target.GetEffects().AddEffect(target, effect, effect.CreateStackId(character.GetEntityId()), character);
                    }
                }
                
                var muzzle = character.GetPosition();
                if (character is Soldier soldier)
                {
                    muzzle = soldier.muzzle.transform.position;
                }

                if (data.laser == null)
                {
                    var laserGo = Instantiate(boostLaserEffect.gameObject, muzzle, character.transform.rotation);
                    var laser = laserGo.GetComponent<ILaser>();
                    
                    data.laser = laser;
                    data.laserGo = laserGo;
                }
                
                data.laser.Target = target.gameObject;
                data.laser.TargetPos = target.GetPosition();
                
                character.SetRotationTarget(target.GetPosition());
            }
            else
            {
                foreach (var effect in effects)
                {
                    target.GetEffects().RemoveEffect(effect.CreateStackId(character.GetEntityId()));
                }

                if (data.laser != null)
                {
                    data.laser.DisablePrepare();
                    Destroy(data.laserGo, 0.1f);

                    data.laser = null;
                    data.laserGo = null;
                }
            }
        }

        private float MinDist()
        {
            return minDistance;
            //return (float) (Math.Sqrt((minDistance * minDistance) + (minDistance * minDistance)) + 0.8f);
        }

        private IEnumerator MoveCloser(Character character, Entity target)
        {
            var data = GetEntityData<ConstantBuffTargetSkillEntityData>(character);

            HashSet<Vector3> allTiles = new HashSet<Vector3>();
            
            var tiles = target.GetMultipleTilePositions();

            if (tiles == null)
            {
                var tile = target.GetTilePosition(Gamesystem.Instance.StructuresTilemap);
                
                var surrounding = TilemapUtils.GetSurroundingWalkableTiles(tile, BuildDirectionType.All8Directions, 2);
                foreach (var surroundingTile in surrounding)
                {
                    allTiles.Add(TilemapUtils.TileCenter(surroundingTile, Gamesystem.Instance.StructuresTilemap));
                }
            }
            else
            {
                foreach (var tile in tiles)
                {
                    var surrounding = TilemapUtils.GetSurroundingWalkableTiles(tile, BuildDirectionType.All8Directions, 2);
                    foreach (var surroundingTile in surrounding)
                    {
                        allTiles.Add(TilemapUtils.TileCenter(surroundingTile, Gamesystem.Instance.StructuresTilemap));
                    }
                }
            }
            
            // get tiles v okruhu 2 tile distance

            Vector3? goToTarget = null;

            var allTilesArray = allTiles.ToArray();
            
            yield return character.StartCoroutine(Utils.FindTargetWithShortestPath(character, character.GetPosition(), allTilesArray, (index) =>
            {
                if (index > -1)
                {
                    goToTarget = allTilesArray[index];
                }
                else
                {
                    goToTarget = null;
                }
            }));

            if (goToTarget.HasValue)
            {
                character.SetMoveTarget(() => goToTarget.Value, true);

                while (data.currentTarget == target && data.currentTarget != null && character.isAlive && target.isAlive)
                {
                    var charPos = character.GetPosition();
                    var dist = Utils.Dist1(charPos, target.GetBoundsPosition(charPos));

                    if (dist > MinDist())
                    {
                        yield return waiter;
                    }
                    else
                    {
                        yield return Target(character, target);
                    }
                }
            }
        }
    }

    public class ConstantBuffTargetSkillEntityData : EntitySkill
    {
        public Entity currentTarget;

        public GameObject laserGo;
        public ILaser laser;
    }
}