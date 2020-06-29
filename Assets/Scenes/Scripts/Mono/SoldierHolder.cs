using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono
{
    public class SoldierHolder : MonoBehaviour
    {
        public GameObject soldierHandgun;
        public GameObject soldierSmg;
        public GameObject soldierRifle;
        public GameObject soldierCrossbow;

        public enum SoldierWeapon
        {
            Handgun,
            Smg,
            Rifle,
            Crossbow
        }

        public void ApplyWeaponChange(Soldier soldier, SoldierWeapon weapon)
        { 
            var soldierData = soldier.GetComponent<Soldier>();
            GameObject target = null;

            switch (weapon)
            {
                case SoldierWeapon.Handgun:
                    target = soldierHandgun;
                    break;
                case SoldierWeapon.Rifle:
                    target = soldierRifle;
                    break;
                case SoldierWeapon.Smg:
                    target = soldierSmg;
                    break;
                case SoldierWeapon.Crossbow:
                    target = soldierCrossbow;
                    break;
            }

            soldier.GetComponent<Animator>().runtimeAnimatorController = target.GetComponent<Animator>().runtimeAnimatorController;
            soldier.GetComponent<SpriteRenderer>().sprite = target.GetComponent<SpriteRenderer>().sprite;

            var targetData = target.GetComponent<Soldier>();

            soldierData.totalAmmoCapacity = targetData.totalAmmoCapacity;
            soldierData.maxShootDistance = targetData.maxShootDistance;
            soldierData.maxAngleToShoot = targetData.maxAngleToShoot;
            /*soldierData.baseAccuracy = targetData.baseAccuracy;
            soldierData.baseCriticalRate = targetData.baseCriticalRate;
            soldierData.critRateGainPerDistUnitCloser = targetData.critRateGainPerDistUnitCloser;
            soldierData.accuracyGainPerDistUnitCloser = targetData.accuracyGainPerDistUnitCloser;*/
            soldierData.magazineCapacity = targetData.magazineCapacity;
            soldierData.shootInterval = targetData.shootInterval;
            soldierData.reloadDuration = targetData.reloadDuration;
            soldierData.dailyWage = targetData.dailyWage;
        }

        public int GetSoldierPrice(SoldierWeapon weapon)
        {
            GameObject soldier = null;

            switch (weapon)
            {
                case SoldierWeapon.Handgun:
                    soldier = soldierHandgun;
                    break;
                case SoldierWeapon.Rifle:
                    soldier = soldierRifle;
                    break;
                case SoldierWeapon.Smg:
                    soldier = soldierSmg;
                    break;
                case SoldierWeapon.Crossbow:
                    soldier = soldierCrossbow;
                    break;
            }

            var soldierData = soldier.GetComponent<Soldier>();
            return soldierData.hirePrice;
        }

        public int GetPriceDifference(SoldierWeapon weapon, SoldierWeapon targetWeapon)
        {
            return GetSoldierPrice(targetWeapon) - GetSoldierPrice(weapon);
        }
    }
}
