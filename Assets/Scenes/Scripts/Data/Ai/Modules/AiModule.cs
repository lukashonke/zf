using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using UnityEngine;

namespace Assets.Scenes.Scripts.Data.Ai.Modules
{
    /// <summary>
    /// Low-level modules to specify Entity AI, such as 'seeing enemies neaerby', 'fleeing when enemy is too close', 'attacking if enemy is too close', etc.
    /// They run in a very short fixed interval (eg. every 0.25ms).
    /// Opposed to Activities, these are suited for simple always running tasks that define main behaviour of the enemy.
    /// </summary>
    public abstract class AiModule
    {
        //public float lastUpdate;
        public float updateInterval;

        protected AiModule(float updateInterval)
        {
            this.updateInterval = updateInterval;
        }

        public virtual bool CanUpdate(Character character, BaseAi characterAi)
        {
            return character.isAlive;
        }

        public virtual void OnStart(Character character, BaseAi characterAi)
        {

        }

        public virtual void Activate(Character character, BaseAi characterAi, bool activated)
        {
            // some modules can be specifically activated
        }

        public virtual void OnAttack(Character character, BaseAi characterAi, Entity target, int damage)
        {

        }

        public virtual void OnKill(Character character, BaseAi characterAi, Entity target)
        {

        }

        public virtual void OnDestinationReached(Character character)
        {

        }

        public virtual void OnUpdate(Character character, BaseAi characterAi)
        {

        }
    }
}
