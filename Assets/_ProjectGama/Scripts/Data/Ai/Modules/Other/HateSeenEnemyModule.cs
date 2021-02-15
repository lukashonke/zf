using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Other
{
    /// <summary>
    /// if sees an enemy, add him to the Hated list
    /// </summary>
    public class HateSeenEnemyModule : AiModule
    {
        /// <summary>
        /// how far this entity can see enemies to hate them
        /// </summary>
        public float visibilityRange;

        /// <summary>
        /// structures seen are also added to the aggression list. Means zombie might attack structures.
        /// </summary>
        public bool canHateStructures = false;

        /// <summary>
        /// traps seen are also added to the aggression list. Means zombie might attack traps.
        /// </summary>
        public bool canHateTraps = false;

        /// <summary>
        /// ammount of aggression to be added to the enemy which was just spoted for the first time
        /// </summary>
        public int firstAggressionAddPerTick = 1000;

        /// <summary>
        /// ammount of aggression to add per already visible enemies. Runs in every Update() loop (about 2-4 times / sec)
        /// </summary>
        public int aggressionAddPerTick = 1;

        /// <summary>
        /// if true and this is a zombie, if this zombie is in zombie rampage, zombie rampage will stop once he sees an enemy
        /// </summary>
        public bool breakRampageModule = true;

        //public bool onlyInFrontOfEnemy = false; // TODO program using CircleCast in front of character

        public HateSeenEnemyModule(float updateInterval, float visibilityRange) : base(updateInterval)
        {
            this.visibilityRange = visibilityRange;
        }

        public override void OnStart(Character character)
        {
        }

        private Collider2D[] buffer = new Collider2D[4096];

        /*public override bool CanUpdate(Character character)
        {
            if (!base.CanUpdate(character)) return false;

            return character.IsVisibleInFogOfWar();
        }*/

        public override void OnUpdate(Character character)
        {
            var collidersCount = Physics2D.OverlapCircleNonAlloc(character.GetPosition(), visibilityRange, buffer, Utils.seeLayerMask);
            
            int visibleEnemies = 0;

            for (int i = 0; i < collidersCount; i++)
            {
                Collider2D colllider = buffer[i];

                if (colllider.gameObject == null)
                {
                    continue;
                }

                Entity targetEntity = colllider.gameObject.GetEntity();

                if (targetEntity == null || targetEntity == character || !targetEntity.isAlive || !targetEntity.IsVisibleInFogOfWar() || character.IsFriendly(targetEntity) || targetEntity is Projectile)
                {
                    continue;
                }

                if ((targetEntity is Structure stru && !canHateStructures && !stru.CanBeAttacked()) || (targetEntity is Trap trap && !canHateTraps && !trap.CanBeAttacked()))
                {
                    continue;
                }

                if (!Utils.CanSee(targetEntity.GetPosition(), character.GetPosition(), !character.canSeeThroughDoor, colllider.gameObject))
                {
                    //TODO past zde nevidi pres zed asi
                    continue;
                }

                visibleEnemies++;

                character.Ai.AddAggression(targetEntity, aggressionAddPerTick, firstAggressionAddPerTick);

                if (breakRampageModule && character is Zombie zombie)
                {
                    zombie.ResetRampage();
                }
            }

            character.enemiesSeenCount = visibleEnemies;
        }
    }
}
