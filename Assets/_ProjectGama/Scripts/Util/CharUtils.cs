using System;
using System.Collections.Generic;
using System.Linq;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Scriptable;
using Assets._ProjectGama.Scripts.Scriptable.Upgrade;
using Random = UnityEngine.Random;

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
        public static List<PurchasableWrapper> GetAvailableUpgrades(Entity entity, List<PurchasableWrapper> availableUpgrades)
        {
            var character = entity as Character;
            if (character == null || availableUpgrades == null) return availableUpgrades;

            var retValue = new List<PurchasableWrapper>();

            foreach (PurchasableWrapper upgrade in availableUpgrades)
            {
                bool canAdd = true;

                var conditionList = upgrade.purchasable.requiresPurchased;
                if (conditionList != null)
                {
                    foreach (var cond in conditionList)
                    {
                        if (cond is ScriptableUpgrade sc)
                        {
                            if (sc.canBuyOnlyOneGlobally)
                            {
                                if (!Gamestatus.Instance.HasAppliedUpgradeId(sc))
                                {
                                    canAdd = false;
                                    break;
                                }
                            }
                            else
                            {
                                //TODO support?
                            }
                        }
                        else
                        {
                            if (!character.upgrades.Contains(cond))
                            {
                                canAdd = false;
                                break;
                            }
                            /*if (!cond.Any(cu => character.upgrades.All(u => u.Key != cu)))
                            {
                                anyCanAdd = true;
                            }*/
                        }
                    }
                }

                var disjunctive = upgrade.purchasable.disabledPurchases;
                if (disjunctive != null)
                {
                    foreach (var disj in disjunctive)
                    {
                        if (character.upgrades.Any(u => u == disj))
                        {
                            canAdd = false;
                        }
                    }
                }

                // uz ma tenhle upgrade
                if (character.upgrades.Any(u => u == upgrade.purchasable))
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
