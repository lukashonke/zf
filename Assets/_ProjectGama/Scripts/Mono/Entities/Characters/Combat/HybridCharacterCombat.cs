using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Data.Ai.Modules;
using Newtonsoft.Json;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Characters.Combat
{
    [JsonObject(MemberSerialization.OptIn)]
    public class HybridCharacterCombat : CharacterCombat
    {
        public readonly List<CharacterCombat> combats;
        public CharacterCombat activeCombat;

        public HybridCharacterCombat(Character character, List<CharacterCombat> combats) : base(character)
        {
            this.combats = combats;
        }

        public void SetActiveCombat(CharacterCombat newCombat)
        {
            if (newCombat != activeCombat)
            {
                if (activeCombat != null)
                {
                    foreach (AiModule module in activeCombat.GetCombatModules())
                    {
                        module.SetPaused(true);
                    }
                }
                
                activeCombat = newCombat;

                if (activeCombat != null)
                {
                    foreach (AiModule module in activeCombat.GetCombatModules())
                    {
                        module.SetPaused(false);
                    }
                }
                
                character.OnSetCombat(newCombat, newCombat.GetCombatName());
            }
        }
        
        public override void InitializeAiModules()
        {
            base.InitializeAiModules();

            foreach (CharacterCombat combat in combats)
            {
                combat.InitializeAiModules();
                
                // pause
                foreach (AiModule module in combat.GetCombatModules())
                {
                    module.SetPaused(true);
                }
            }

            SetActiveCombat(combats[0]);
        }

        public override void Start()
        {
            activeCombat.Start();
        }

        public override void Update()
        {
            activeCombat.Update();
        }

        public override void FixedUpdate()
        {
            activeCombat.FixedUpdate();
        }

        public override void BeginMeleeAttack(GameObject target)
        {
            activeCombat.BeginMeleeAttack(target);
        }

        public override bool CanBeginMeleeAttack(GameObject target)
        {
            return activeCombat.CanBeginMeleeAttack(target);;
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
            activeCombat.MeleeAttackAnimationHit();
        }
        
        public override void OnAnimationEvent(Character.AnimationEvents eventId)
        {
            activeCombat.OnAnimationEvent(eventId);
        }

        public override void OnNotifiedCollisionEnter2D(NotifyParentAboutCollisions collision, Collision2D collision2D)
        {
            activeCombat.OnNotifiedCollisionEnter2D(collision, collision2D);
        }

        public override void OnNotifiedCollisionExit2D(NotifyParentAboutCollisions collision, Collision2D collision2D)
        {
            activeCombat.OnNotifiedCollisionExit2D(collision, collision2D);
        }

        public override void OnNotifiedCollisionStay2D(NotifyParentAboutCollisions collision, Collision2D collision2D)
        {
            activeCombat.OnNotifiedCollisionStay2D(collision, collision2D);
        }

        public override void OnNotifiedTriggerEnter2D(NotifyParentAboutCollisions notifyParentAboutCollisions, Collider2D collision)
        {
            activeCombat.OnNotifiedTriggerEnter2D(notifyParentAboutCollisions, collision);
        }

        public override void OnNotifiedTriggerExit2D(NotifyParentAboutCollisions notifyParentAboutCollisions, Collider2D collision)
        {
            activeCombat.OnNotifiedTriggerExit2D(notifyParentAboutCollisions, collision);
        }

        public override void OnNotifiedTriggerStay2D(NotifyParentAboutCollisions notifyParentAboutCollisions, Collider2D collision)
        {
            activeCombat.OnNotifiedTriggerStay2D(notifyParentAboutCollisions, collision);
        }

        public override bool HasMeleeAttack()
        {
            return activeCombat.HasMeleeAttack();;
        }

        public override bool HasAutoShootAttack()
        {
            return activeCombat.HasAutoShootAttack();;
        }

        public override bool HasMeleeAttackAnimation()
        {
            return activeCombat.HasMeleeAttackAnimation();;
        }

        public override bool CombatHandlesMeleeAttackState()
        {
            return activeCombat.CombatHandlesMeleeAttackState();;
        }
        
        public override void SetAutoShootTarget(Func<GameObject> target)
        {
            activeCombat.SetAutoShootTarget(target);
        }

        public override void StartReloading()
        {
            activeCombat.StartReloading();
        }
    }
}