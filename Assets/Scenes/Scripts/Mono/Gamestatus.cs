using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Levels;
using Assets.Scenes.Scripts.Util;
using TMPro;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono
{
    //TODO munici do skladiste.. ale asi jako zasobniky

    public class Incomes
    {
        public string name;
        public int money;
    }

    public class Gamestatus : MonoBehaviour
    {
        public static Gamestatus Instance;

        public Dictionary<GameResource, int> resources = new Dictionary<GameResource, int>();
        public Dictionary<GameResource, GameObject> resourceObjects = new Dictionary<GameResource, GameObject>();
        public Dictionary<ZombieType, GameObject> zombieStorageObjects = new Dictionary<ZombieType, GameObject>();
        public Dictionary<GameResource, bool> resourceAutobuy = new Dictionary<GameResource, bool>();
        public Dictionary<GameResource, int> priceFor1ForBuying = new Dictionary<GameResource, int>();

        public Dictionary<(ZombieType, ZombieCorpseDamage), int> storedZombies = new Dictionary<(ZombieType, ZombieCorpseDamage), int>();

        public TextMeshProUGUI moneyText;
        public TextMeshProUGUI balanceText;
        public TextMeshProUGUI zombieStatusText;

        public int zombieStatus;

        public List<Worker> freeWorkers = new List<Worker>();
        public List<Incomes> incomes = new List<Incomes>();

        void OnEnable()
        {
            Instance = this;

            foreach (GameResource o in Enum.GetValues(typeof(GameResource)))
            {
                resources.Add(o, 0);
                priceFor1ForBuying.Add(o, 1);
                resourceAutobuy.Add(o, true);
            }

            AddResource(10000, GameResource.Money, false);

            priceFor1ForBuying[GameResource.Wood] = 5;
            priceFor1ForBuying[GameResource.Stone] = 10;

            priceFor1ForBuying[GameResource.Arrow] = 1;
            priceFor1ForBuying[GameResource.PistolAmmo] = 2;
            priceFor1ForBuying[GameResource.RifleAmmo] = 4;
            priceFor1ForBuying[GameResource.ShotgunAmmo] = 3;

            //TODO ODBLOKOVAT
            /*foreach (ZombieType zombieType in Enum.GetValues(typeof(ZombieType)))
            {
                foreach (ZombieCorpseDamage zombieCorpseDamage in Enum.GetValues(typeof(ZombieCorpseDamage)))
                {
                    storedZombies.Add((zombieType, zombieCorpseDamage), 0);
                }
            }*/
        }

        public void InitializeReferences()
        {
            resourceObjects.Clear();

            var resourcesGo = Gamesystem.Instance.MapEditor.resourcesPanelContent;
            foreach (KeyValuePair<GameResource, int> kp in resources)
            {
                resourceObjects.Add(kp.Key, resourcesGo.GetChildrenWithName($"Resource_{kp.Key.ToString()}")[0].gameObject);
            }

            zombieStorageObjects.Clear();

            var zombieStorageGo = Gamesystem.Instance.MapEditor.zombieStoragePanelContent;
            foreach (var kp in storedZombies)
            {
                zombieStorageObjects.Add(kp.Key.Item1, zombieStorageGo.GetChildrenWithName($"Zombie_{kp.Key.Item1.ToString()}")[0].gameObject);
            }
        }

        public void Start()
        {
            InitializeReferences();

            StartCoroutine(UpdateStatusTexts());
        }

        private void RemoveFromStorageBoxes(int price, GameResource resource)
        {
            if (resource == GameResource.Money) return;

            int toRemove = price;
            foreach (var storage in GameobjectSelector.Instance.storages)
            {
                toRemove -= storage.RemoveResourceFromStorage(resource, price);
                if (toRemove <= 0) break;
            }
        }

        /// <summary>
        /// returns how much was NOT added
        /// </summary>
        private int AddResourceToStorage(int ammount, GameResource resource)
        {
            if (resource == GameResource.Money) return 0;

            int toAdd = ammount;
            foreach (var storage in GameobjectSelector.Instance.storages)
            {
                toAdd -= storage.AddResourceToStorage(resource, ammount);
                if (toAdd <= 0) break;
            }

            return toAdd;
        }

        public bool Buy(int price, bool force=false, GameResource resource=GameResource.Money)
        {
            if (force || HasResource(price))
            {
                RemoveFromStorageBoxes(price, resource);

                resources[resource] -= price;
                UpdateCurrentResources(false);

                Gamesystem.Instance.GamespaceCanvas.AddSpentResource(resource, -price);
                return true;
            }

            return false;
        }

        public void OnDay()
        {
            foreach (var income in incomes)
            {
                AddResource(income.money, GameResource.Money, false, true);
            }
            UpdateCurrentResources(false);
        }

        public bool HasResource(int ammount, GameResource resource=GameResource.Money)
        {
            if (resources[resource] >= ammount)
            {
                return true;
            }

            return false;
        }

        public void AddResource(int money, GameResource resource=GameResource.Money, bool updateResources=true, bool addToStorageBoxes=false)
        {
            var toAdd = money;
            if (addToStorageBoxes)
            {
                var notAdded = AddResourceToStorage(money, resource);
                toAdd = money - notAdded;
            }

            resources[resource] += toAdd;
            if (updateResources)
            {
                UpdateCurrentResources(false);
                Gamesystem.Instance.GamespaceCanvas.AddSpentResource(resource, toAdd);
            }
        }

        public void AddZombieCorpse(ZombieType typ, ZombieCorpseDamage dmg, int count)
        {
            storedZombies[(typ, dmg)] += count;

            UpdateCurrentResources(false);
        }

        public bool HasZombieCorpse(ZombieType typ, ZombieCorpseDamage dmg, int count)
        {
            return storedZombies[(typ, dmg)] >= count;
        }

        public void RemoveZombieCorpse(ZombieType typ, ZombieCorpseDamage dmg, int count)
        {
            storedZombies[(typ, dmg)] -= count;

            UpdateCurrentResources(false);
        }

        public void RemoveResource(int money, GameResource resource=GameResource.Money, bool updateResources=true, bool removeFromStorageBoxes=false)
        {
            resources[resource] -= money;

            if (removeFromStorageBoxes)
            {
                RemoveFromStorageBoxes(money, resource);
            }

            if (updateResources)
            {
                UpdateCurrentResources(false);
                Gamesystem.Instance.GamespaceCanvas.AddSpentResource(resource, -money);
            }
        }

        public int BuyAmmo(GameResource ammo, int maxRounds, out int price, GameResource buyWith=GameResource.Money)
        {
            var stocked = resources[ammo];

            if (stocked >= maxRounds)
            {
                RemoveResource(maxRounds, ammo, false, true);
                price = 0;
                return maxRounds;
            }
            else if(resourceAutobuy[ammo])
            {
                var toBuy = maxRounds - stocked;

                var pricePerRound = priceFor1ForBuying[ammo];

                price = toBuy * pricePerRound;

                int roundsBought;

                if (resources[buyWith] >= price)
                {
                    roundsBought = toBuy;
                }
                else
                {
                    roundsBought = resources[buyWith] / pricePerRound;
                }

                price = roundsBought * pricePerRound;
                this.resources[buyWith] -= price;

                RemoveFromStorageBoxes(price, buyWith);

                Gamesystem.Instance.GamespaceCanvas.AddSpentResource(buyWith, -price);

                return toBuy;
            }

            price = 0;
            return 0;
        }

        private void UpdateCurrentResources(bool updateRatios)
        {
            moneyText.text = $"{Utils.FormatMoney(resources[GameResource.Money])}$";

            foreach (var kp in resources)
            {
                foreach (Transform child in resourceObjects[kp.Key].transform)
                {
                    if (child.gameObject.name == "Value")
                    {
                        if (kp.Key == GameResource.Money)
                        {
                            child.gameObject.GetComponent<TextMeshProUGUI>().text = kp.Value.ToString() + $"$";
                        }
                        else
                        {
                            child.gameObject.GetComponent<TextMeshProUGUI>().text = kp.Value.ToString();
                        }
                    }
                    else if (updateRatios && child.gameObject.name == "Ratio")
                    {
                        child.gameObject.GetComponent<TextMeshProUGUI>().text = $"buy 10 for {(priceFor1ForBuying[kp.Key]*10)}";
                    }
                }
            }

            /*foreach (var kp in storedZombies) // TODO ODBLOKOVAT
            {
                foreach (Transform child in zombieStorageObjects[kp.Key.Item1].transform)
                {
                    //TODO nastavit hodnoty
                }
            }*/
        }

        public IEnumerator UpdateStatusTexts()
        {
            UpdateCurrentResources(true);
            while (true)
            {
                UpdateCurrentResources(false);

                /*int balance = 0;

                balance += incomes.Select(i => i.money).Sum();
                balance -= Gamesystem.Instance.GameobjectSelector.players.Select(p => p.dailyWage).Sum();

                balanceText.text = $"{(balance > 0 ? "+" : "")}{Utils.FormatMoney(balance)}$/day";
                zombieStatusText.text = $"Unknown zombie status";*/

                yield return new WaitForSeconds(.5f);
            }
        }

        public int GetBuyForMoneyRatio(string resource)
        {
            Enum.TryParse(resource, out GameResource val);

            return priceFor1ForBuying[val];
        }

        public void Buy10ResourceForMoney(string resource)
        {
            Enum.TryParse(resource, out GameResource val);

            BuyResourceForMoney(10, val);
        }

        public void Buy100ResourceForMoney(string resource)
        {
            Enum.TryParse(resource, out GameResource val);

            BuyResourceForMoney(100, val);
        }

        public void OnPistolAmmoAutobuy(bool b) => OnAutobuy(b, GameResource.PistolAmmo);
        public void OnRifleAmmoAutobuy(bool b) => OnAutobuy(b, GameResource.RifleAmmo);
        public void OnShotgunAmmoAutobuy(bool b) => OnAutobuy(b, GameResource.ShotgunAmmo);
        public void OnArrowAutobuy(bool b) => OnAutobuy(b, GameResource.Arrow);

        private void OnAutobuy(bool b, GameResource resource)
        {
            resourceAutobuy[resource] = b;
        }

        private void BuyResourceForMoney(int ammount, GameResource resource)
        {
            // first add to storage boxes if capacity allows
            var notAdded = AddResourceToStorage(ammount, resource);
            ammount -= notAdded;

            var price = ammount * GetBuyForMoneyRatio(resource.ToString());
            if (HasResource(price, GameResource.Money))
            {
                Buy(price, false, GameResource.Money);

                AddResource(ammount, resource, true);
            }
        }

        public void RefreshTrapWorkers()
        {
            if (freeWorkers.Any())
            {
                foreach (Worker freeWorker in freeWorkers)
                {
                    freeWorker.RefreshWork();
                }
            }
        }
    }
}
