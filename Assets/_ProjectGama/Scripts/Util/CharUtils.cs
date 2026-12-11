using System;
using System.Collections.Generic;
using System.Linq;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Content;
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
        public static List<PurchasableOfferDef> GetAvailableUpgrades(Entity entity, List<PurchasableOfferDef> availableUpgrades)
        {
            var character = entity as Character;
            if (character == null || availableUpgrades == null) return availableUpgrades;

            var retValue = new List<PurchasableOfferDef>();

            foreach (PurchasableOfferDef upgrade in availableUpgrades)
            {
                bool canAdd = true;
                var purchasable = upgrade.Purchasable;

                foreach (var condId in purchasable.requiresPurchased)
                {
                    if (ContentDatabase.GetPurchasable(condId) is UpgradeDef sc)
                    {
                        if (sc.canBuyOnlyOneGlobally)
                        {
                            if (!Gamestatus.Instance.HasAppliedUpgradeId(condId))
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
                        if (!character.upgrades.Contains(condId))
                        {
                            canAdd = false;
                            break;
                        }
                    }
                }

                if (purchasable.disabledPurchases.Any(character.upgrades.Contains))
                {
                    canAdd = false;
                }

                // uz ma tenhle upgrade
                if (character.upgrades.Contains(upgrade.purchasable))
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
