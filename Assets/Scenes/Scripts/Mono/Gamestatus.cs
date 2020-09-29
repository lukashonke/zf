using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Util;
using TMPro;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono
{
    public enum ZombieStatus
    {
        Normal,
        //TODO
    }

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
        public Dictionary<GameResource, bool> resourceAutobuy = new Dictionary<GameResource, bool>();

        public Dictionary<GameResource, int> priceFor1ForBuying = new Dictionary<GameResource, int>();

        public TextMeshProUGUI moneyText;
        public TextMeshProUGUI balanceText;
        public TextMeshProUGUI zombieStatusText;

        public int zombieStatus;

        public List<Worker> FreeWorkers = new List<Worker>();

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
        }

        public void InitializeReferences()
        {
            resourceObjects.Clear();

            var resourcesGo = Gamesystem.Instance.MapEditor.resourcesPanelContent;
            foreach (KeyValuePair<GameResource, int> kp in resources)
            {
                resourceObjects.Add(kp.Key, resourcesGo.GetChildrenWithName($"Resource_{kp.Key.ToString()}")[0].gameObject);
            }
        }

        public void Start()
        {
            InitializeReferences();

            StartCoroutine(UpdateStatusTexts());
        }

        public bool Buy(int price, bool force=false, GameResource resource=GameResource.Money)
        {
            if (force || HasResource(price))
            {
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
                AddResource(income.money, GameResource.Money);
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

        public void AddResource(int money, GameResource resource=GameResource.Money, bool updateResources=true)
        {
            resources[resource] += money;
            if (updateResources)
            {
                UpdateCurrentResources(false);
                Gamesystem.Instance.GamespaceCanvas.AddSpentResource(resource, money);
            }

        }

        public void RemoveResource(int money, GameResource resource=GameResource.Money, bool updateResources=true)
        {
            resources[resource] -= money;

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
                RemoveResource(maxRounds, ammo, false);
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
            var price = ammount * GetBuyForMoneyRatio(resource.ToString());

            if (HasResource(price, GameResource.Money))
            {
                Buy(price, false, GameResource.Money);

                AddResource(ammount, resource, true);
            }
        }

        public void RefreshTrapWorkers()
        {
            if (FreeWorkers.Any())
            {
                foreach (Worker freeWorker in FreeWorkers)
                {
                    freeWorker.RefreshWork();
                }
            }
        }
    }
}
