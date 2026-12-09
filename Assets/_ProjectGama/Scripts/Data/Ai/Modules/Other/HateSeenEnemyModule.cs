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

        private readonly int hateVisibilityLayer;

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
        public int firstAggressionAddPerTick = 20;

        /// <summary>
        /// ammount of aggression to add per already visible enemies. Runs in every Update() loop (about 2-4 times / sec)
        /// </summary>
        public int aggressionAddPerTick = 1;

        /// <summary>
        /// if true and this is a zombie, if this zombie is in zombie rampage, zombie rampage will stop once he sees an enemy
        /// </summary>
        public bool breakRampageModule = true;

        //public bool onlyInFrontOfEnemy = false; // TODO program using CircleCast in front of character

        public HateSeenEnemyModule(float updateInterval, float visibilityRange, int hateVisibilityLayer) : base(updateInterval)
        {
            this.visibilityRange = visibilityRange;
            this.hateVisibilityLayer = hateVisibilityLayer;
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
            //TODO zoptimalizovat - udelat nejspis nejakou centralni databazi pozic, aby se nemusela volal Physics2D
            var collidersCount = Utils.GetObjectsAtPosition(character.GetPosition(), buffer, visibilityRange, hateVisibilityLayer);
            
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

                if (character.hasColliderWithWallsDisabled)
                {
                    if (!CanSeeWithoutSurroundingWalls(character, targetEntity.GetPosition()))
                    {
                        continue;
                    }
                }
                else
                {
                    if (!Utils.CanSee(targetEntity.GetPosition(), character.GetPosition(), !character.canSeeThroughDoor, colllider.gameObject))
                    {
                        continue;
                    }
                }

                visibleEnemies++;
                
                targetEntity.OnSeenByEnemy(character);

                character.Ai.AddAggression(targetEntity, aggressionAddPerTick, firstAggressionAddPerTick);

                if (breakRampageModule && character is Zombie zombie)
                {
                    zombie.ResetRampage();
                }
            }

            character.enemiesSeenCount = visibleEnemies;
        }
        
        RaycastHit2D[] hitsResult = new RaycastHit2D[500];

        private bool CanSeeWithoutSurroundingWalls(Character character, Vector3 target)
        {
            Physics2D.queriesHitTriggers = false;

            var hits = Physics2D.Linecast(character.GetPosition(), target, Utils.LegacyContactFilter(1 << Utils.UNWALKABLE_LAYER | 1 << Utils.DOOR_LAYER), hitsResult);

            for (int i = 0; i < hits; i++)
            {
                var hit = hitsResult[i];
                if (hit.collider != null && (hit.collider.gameObject == character.gameObject || hit.collider.gameObject == character.parentEntity))
                {
                    continue;
                }
                var hitEntity = hit.collider.gameObject.GetEntityIncludeParent();

                if (hitEntity is Trap || hitEntity is StationaryTrap || character.structureStandingOn == hitEntity)
                {
                    continue;
                }

                if (character.structureStandingOn != null && hitEntity is Wall hitWall)
                {
                    if (character.structureStandingOn is Wall wall && wall.isAlive)
                    {
                        // TODO vzit jen zdi kolmy k targetu
                        if (hitEntity != null && (wall.neighbourWalls?.Contains(hitWall) ?? false))
                        {
                            continue;
                        }
                    }
                }

                return false;
            }

            Physics2D.queriesHitTriggers = true;

            return true;
        }
    }
}
