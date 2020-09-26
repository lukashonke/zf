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
            }

            AddResource(10000, GameResource.Money);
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
            if (force || CanBuy(price))
            {
                resources[resource] -= price;
                return true;
            }

            return false;
        }

        public void OnDay()
        {
            foreach (var income in incomes)
            {
                AddResource(income.money);
            }
        }

        public bool CanBuy(int price, GameResource resource=GameResource.Money)
        {
            if (resources[resource] >= price)
            {
                return true;
            }

            return false;
        }

        public void AddResource(int money, GameResource resource=GameResource.Money)
        {
            resources[resource] += money;
        }

        public void RemoveResource(int money, GameResource resource=GameResource.Money)
        {
            resources[resource] -= money;
        }

        public int BuyRounds(int pricePerRound, int maxRounds, out int price, GameResource resource=GameResource.Money)
        {
            price = maxRounds * pricePerRound;
            int roundsToBuy;

            if (resources[resource] >= price)
            {
                roundsToBuy = maxRounds;
            }
            else
            {
                roundsToBuy = resources[resource] / pricePerRound;
            }

            price = roundsToBuy * pricePerRound;

            this.resources[resource] -= price;

            return roundsToBuy;
        }

        public IEnumerator UpdateStatusTexts()
        {
            while (true)
            {
                moneyText.text = $"{Utils.FormatMoney(resources[GameResource.Money])}$";

                foreach (var kp in resources)
                {
                    foreach (Transform child in resourceObjects[kp.Key].transform)
                    {
                        if (child.gameObject.name == "Value")
                        {
                            child.gameObject.GetComponent<TextMeshProUGUI>().text = kp.Value.ToString();
                        }
                        else if (child.gameObject.name == "Ratio")
                        {
                            child.gameObject.GetComponent<TextMeshProUGUI>().text = $"buy 1 {kp.Key.ToString()} for 99$";
                            //TODO buy ratio
                        }
                    }
                }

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

            return 10;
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

        private void BuyResourceForMoney(int ammount, GameResource resource)
        {
            var price = ammount * GetBuyForMoneyRatio(resource.ToString());

            if (CanBuy(price, GameResource.Money))
            {
                Buy(price, false, GameResource.Money);

                AddResource(ammount, resource);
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
