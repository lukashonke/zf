using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Util
{
    public static class CharUtils
    {
        /// <summary>
        /// calculates chance check if attack was critical
        /// </summary>
        public static bool CalculateIsCriticalAttack(Entity entity, AttackType attackType)
        {
            if (entity is Character ownerCharacter)
            {
                var chance = ownerCharacter.GetCriticalHitChance(attackType);

                if (chance > 0)
                {
                    return Random.Range(0, 1000) < chance;
                }
            }

            return false;
        }

        /// <summary>
        /// return list of upgrades that are available for purchase for the entity at THIS moment
        /// </summary>
        public static List<Upgrade> GetAvailableUpgrades(Entity entity, List<Upgrade> availableUpgrades)
        {
            var character = entity as Character;
            if (character == null) return availableUpgrades;

            var retValue = new List<Upgrade>();

            foreach (Upgrade upgrade in availableUpgrades)
            {
                bool canAdd = true;

                var cond = upgrade.GetConditionUpgrades();
                if (cond != null)
                {
                    // nema jeden upgrade ktery uz musi mit - pred tim novym upgradem
                    if (cond.Any(cu => character.upgrades.All(u => u.GetType() != cu)))
                    {
                        canAdd = false;
                    }
                }

                // uz ma tenhle upgrade
                if (character.upgrades.Any(u => u.GetType() == upgrade.GetType()))
                {
                    canAdd = false;
                }

                if (canAdd)
                {
                    retValue.Add(upgrade);
                }
            }

            return retValue;
        }
    }
}
