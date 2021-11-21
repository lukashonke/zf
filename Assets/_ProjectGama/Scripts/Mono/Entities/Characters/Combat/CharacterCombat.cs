using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Data.Ai.Modules;
using Newtonsoft.Json;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Characters.Combat
{
    [JsonObject(MemberSerialization.OptIn)]
    public abstract class CharacterCombat
    {
        protected readonly Character character;
        
        public string combatName;
        
        protected List<AiModule> combatModules = new List<AiModule>();

        public CharacterCombat(Character character)
        {
            this.character = character;
        }

        public virtual void Start()
        {

        }

        public virtual void InitializeAiModules()
        {
            if (combatModules == null) combatModules = new List<AiModule>();
        }

        public virtual void Update()
        {

        }

        public virtual void FixedUpdate()
        {

        }

        public virtual void BeginMeleeAttack(GameObject target)
        {
        
        }

        public virtual bool CanBeginMeleeAttack(GameObject target)
        {
            return true;
        }

        public virtual void MeleeAttackAnimationHit()
        {

        }
        
        public virtual void OnAnimationEvent(Character.AnimationEvents eventId)
        {
            
        }

        public virtual void OnNotifiedCollisionEnter2D(NotifyParentAboutCollisions collision, Collision2D collision2D)
        {
            
        }

        public virtual void OnNotifiedCollisionExit2D(NotifyParentAboutCollisions collision, Collision2D collision2D)
        {
            
        }

        public virtual void OnNotifiedCollisionStay2D(NotifyParentAboutCollisions collision, Collision2D collision2D)
        {
            
        }

        public virtual void OnNotifiedTriggerEnter2D(NotifyParentAboutCollisions notifyParentAboutCollisions, Collider2D collision)
        {

        }

        public virtual void OnNotifiedTriggerExit2D(NotifyParentAboutCollisions notifyParentAboutCollisions, Collider2D collision)
        {

        }

        public virtual void OnNotifiedTriggerStay2D(NotifyParentAboutCollisions notifyParentAboutCollisions, Collider2D collision)
        {

        }

        public virtual bool HasMeleeAttack()
        {
            return false;
        }

        public virtual bool HasAutoShootAttack()
        {
            return false;
        }

        public virtual bool HasMeleeAttackAnimation()
        {
            return true;
        }

        public virtual bool CombatHandlesMeleeAttackState()
        {
            return false;
        }

        public abstract bool IsWithinAttackRange(float attackTargetDistance, bool useDist2 = false);
        
        public virtual void SetAutoShootTarget(Func<GameObject> target)
        {
        }

        public virtual void StartReloading()
        {
        }

        public string GetCombatName()
        {
            return combatName;
        }
        
        public List<AiModule> GetCombatModules()
        {
            return combatModules;
        }
    }
}
