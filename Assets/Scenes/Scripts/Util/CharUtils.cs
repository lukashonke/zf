using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Projectiles;
using UnityEngine;

namespace Assets.Scenes.Scripts.Util
{
    public static class CharUtils
    {
        public static bool CalculateIsCritical(Entity entity, AttackType attackType)
        {
            if (entity is Character ownerCharacter)
            {
                var chance = attackType == AttackType.Melee
                    ? ownerCharacter.meleeCriticalHitChance
                    : ownerCharacter.primaryCriticalHitChance;

                if (chance > 0)
                {
                    return Random.Range(0, 1000) < chance;
                }
            }

            return false;
        }
    }
}
