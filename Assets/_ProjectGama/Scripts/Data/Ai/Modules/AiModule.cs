using System;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Random = Unity.Mathematics.Random;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules
{
    /// <summary>
    /// Low-level modules to specify basic Entity AI, such as 'seeing enemies nearby', 'fleeing when enemy is too close', 'attacking if enemy is too close', etc.
    /// They run in a very short fixed interval (eg. every 0.25ms).
    /// Opposed to Activities, these are suited for simple ALWAYS running tasks that define main behaviour of the enemy.
    /// </summary>
    public abstract class AiModule
    {
        public bool isPaused;

        public float nextRunTime;
        
        /// <summary>
        /// how often is Update() method called for this module
        /// </summary>
        public float updateInterval;

        protected AiModule(float updateInterval)
        {
            this.updateInterval = updateInterval;

            this.nextRunTime = UnityEngine.Random.Range(0, updateInterval);

            this.isPaused = false;
        }

        /// <summary>
        /// if true, OnUpdate() method can run
        /// </summary>
        public virtual bool CanUpdate(Character character)
        {
            return character.isAlive;
        }

        /// <summary>
        /// run module update. Happens 2-4 times / second, depends on 'updateInterval'
        /// </summary>
        public virtual void OnUpdate(Character character)
        {

        }

        public void RunUpdateNow(Character character)
        {
            OnUpdate(character);
        }

        /// <summary>
        /// called from player's Start()
        /// </summary>
        public virtual void OnStart(Character character)
        {

        }

        /// <summary>
        /// called when character attacks an entity
        /// </summary>
        public virtual void OnAttack(Character character, Entity target, int damage)
        {

        }

        public virtual void OnAttackTargetDied(Character character, Entity attackTarget)
        {

        }

        /// <summary>
        /// called when character kills an entity
        /// </summary>
        public virtual void OnKill(Character character, Entity target)
        {

        }

        /// <summary>
        /// called when character reaches its move target
        /// </summary>
        /// <param name="character"></param>
        public virtual void OnDestinationReached(Character character)
        {

        }

        public void SetPaused(bool b)
        {
            isPaused = b;
        }

        public virtual bool HasFixedDuration() => false;
    }
}
