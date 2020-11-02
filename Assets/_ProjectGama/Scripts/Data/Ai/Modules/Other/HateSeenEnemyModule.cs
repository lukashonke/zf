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
        public float visibilityRange = 15f;

        public bool canHateStructures = false;
        public bool canHateTraps = false;

        public int firstAggressionAddPerTick = 1000;
        public int aggressionAddPerTick = 1;

        public bool breakRampageModule = true;

        //public bool onlyInFrontOfEnemy = false; // TODO program using CircleCast in front of character

        public HateSeenEnemyModule(float updateInterval, float visibilityRange) : base(updateInterval)
        {
            this.visibilityRange = visibilityRange;
        }

        public override void OnStart(Character character, BaseAi characterAi)
        {
        }

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
            var collliders = Physics2D.OverlapCircleAll(character.GetPosition(), visibilityRange);

            int visibleEnemies = 0;

            foreach (Collider2D colllider in collliders)
            {
                if (colllider.gameObject == null)
                {
                    continue;
                }

                Entity targetEntity = colllider.gameObject.GetEntity();

                if (targetEntity == null || targetEntity == character || !targetEntity.isAlive || !targetEntity.IsFogOfWarVisible() || character.IsFriendly(targetEntity) || targetEntity is Projectile)
                {
                    continue;
                }

                if ((!canHateStructures && targetEntity is Structure) || (!canHateTraps && targetEntity is Trap))
                {
                    continue;
                }

                if (!Utils.CanSee(targetEntity.GetPosition(), character.GetPosition()))
                {
                    continue;
                }

                visibleEnemies++;

                characterAi.AddAggression(targetEntity, aggressionAddPerTick, firstAggressionAddPerTick);

                if (breakRampageModule && character is Zombie zombie)
                {
                    zombie.ResetRampage();
                }
            }

            character.enemiesSeenCount = visibleEnemies;
        }
    }
}
