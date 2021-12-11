using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data.Ai.Modules.Other;
using Assets._ProjectGama.Scripts.Data.Ai.Modules.Soldiers;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Util;
using PathologicalGames;
using UnityEngine;
using Tree = Assets._ProjectGama.Scripts.Mono.Entities.Environment.Tree;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Characters.Combat
{
    /// <summary>
    /// combat which doesnt use physical weapons, but automatically deals damage after character melee animation finishes
    /// </summary>
    public class GenericMeleeCombat : CharacterCombat
    {
        private GameObject meleeAttackTarget;

        private bool meleeAttacking = false;

        private float nextUpdateStatusbar;
        private float updateStatusbarInterval = 0.1f;

        public GenericMeleeCombat(Character character) : base(character)
        {
        }

        public override void InitializeAiModules()
        {
            base.InitializeAiModules();

            var attackClosestModule = new AttackClosestModule(0.1f, true, () => true, true, character is Player);
            combatModules.Add(attackClosestModule);
            character.Ai.Modules.Add(attackClosestModule);

            var meleeAttackModule = new SoldierMeleeAttackModule(.05f);
            combatModules.Add(meleeAttackModule);
            character.Ai.Modules.Add(meleeAttackModule);
        }

        public override void BeginMeleeAttack(GameObject target)
        {
            base.BeginMeleeAttack(target);

            this.character.PlaySound(this.character.meleeStartSoundEffect);

            meleeAttackTarget = target;

            meleeAttacking = true;

            if (character.meleeAttackBar != null)
            {
                character.meleeAttackBar.show = true;
                character.meleeAttackBar.value = 0;
                character.meleeAttackBar.maxValue = (int)(character.meleeAttackHitDuration * 1000);
                character.statusbar.Recalculate(character.meleeAttackBar);
            }
        }

        public override void Update()
        {
            base.Update();

            if (meleeAttacking)
            {
                if (character.meleeAttackBar != null)
                {
                    if (character.meleeAttackBar.shown)
                    {
                        character.meleeAttackBar.value += (int)(Time.deltaTime * 1000);

                        if (nextUpdateStatusbar < Time.time)
                        {
                            character.statusbar.Recalculate(character.meleeAttackBar);
                            this.nextUpdateStatusbar = Time.time + updateStatusbarInterval;
                        }
                    }
                    
                    
                }
            }
        }

        public override bool IsWithinAttackRange(float attackTargetDistance, bool useDist2=false)
        {
            if (useDist2)
            {
                return attackTargetDistance <= character.meleeDistance * character.meleeDistance;
            }
            
            return attackTargetDistance <= character.meleeDistance;
        }

        public override void MeleeAttackAnimationHit()
        {
            base.MeleeAttackAnimationHit();

            meleeAttacking = false;

            if (character.meleeAttackBar != null)
            {
                character.meleeAttackBar.show = false;
                character.statusbar.Recalculate(character.meleeAttackBar);
            }

            if (character.isCurrentlyMeleeAttacking && meleeAttackTarget != null && character.isAlive)
            {
                var targetEntity = meleeAttackTarget.GetEntity();
                if (targetEntity != null)
                {
                    var dist = Utils.Dist2(character.GetPosition(), targetEntity.GetBoundsPosition(character.GetPosition()));

                    int damage = character.meleeDamage + Random.Range(-character.meleeDamageRandomAdd, character.meleeDamageRandomAdd);

                    if (IsWithinAttackRange(dist, true))
                    {
                        if (!Utils.CalculateAttackMiss(targetEntity, character, character.attackType))
                        {
                            var isCritical = character.CalculateCritical(null, ref damage, character.attackType, targetEntity);

                            Utils.CalculateFinalDamage(ref damage, isCritical, character.attackType, targetEntity, character);

                            targetEntity.ReceiveDamage(damage, character, isCritical, targetEntity.GetPosition(), character.attackType);

                            var ammoEffect = character.selectedAmmoEffect;
                        
                            ammoEffect?.OnMeleeHit(character, targetEntity, isCritical);

                            var spawned = PoolManager.Pools[Pools.Effects].Spawn(Gamesystem.References.hitEffect, targetEntity.physicsCollider.ClosestPoint(character.GetPosition()), Utils.RandomRotation());
                            PoolManager.Pools[Pools.Effects].Despawn(spawned, 1f);

                            if (character is Worker worker && worker.harvestTarget == targetEntity)
                            {
                                worker.OnHarvestHit(targetEntity);

                                if (targetEntity is Tree tree)
                                {
                                    targetEntity.PlaySound(tree.treeMeleeHitEffect);
                                    character.EmitSound(tree.harvestSoundEmited);
                                }
                            }
                            else
                            {
                                targetEntity.PlaySound(character.GetMeleeHitEntitySound(targetEntity, isCritical));
                            }
                        }
                        else
                        {
                            targetEntity.Message("Miss!");
                        }
                    }

                    character.OnAttack(targetEntity, damage);
                }
            }
        }

        public override bool HasMeleeAttack()
        {
            return true;
        }
    }
}
