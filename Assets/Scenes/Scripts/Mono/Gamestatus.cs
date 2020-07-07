using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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

        public int money;

        public TextMeshProUGUI moneyText;
        public TextMeshProUGUI balanceText;
        public TextMeshProUGUI zombieStatusText;

        public int zombieStatus;

        public List<Worker> FreeWorkers = new List<Worker>();

        public List<Incomes> incomes = new List<Incomes>();


        void OnEnable()
        {
            Instance = this;
        }

        public void Start()
        {
            incomes.Add(new Incomes
            {
                name = "Government grant",
                money = 2000
            });

            StartCoroutine(UpdateStatusTexts());
        }

        public bool Buy(int price, bool force=false)
        {
            if (force || CanBuy(price))
            {
                this.money -= price;
                return true;
            }

            return false;
        }

        public void OnDay()
        {
            foreach (var income in incomes)
            {
                AddMoney(income.money);
            }
        }

        public bool CanBuy(int price)
        {
            if (this.money >= price)
            {
                return true;
            }

            return false;
        }

        public void AddMoney(int money)
        {
            this.money += money;
        }

        public int BuyRounds(int pricePerRound, int maxRounds, out int price)
        {
            price = maxRounds * pricePerRound;
            int roundsToBuy;

            if (money >= price)
            {
                roundsToBuy = maxRounds;
            }
            else
            {
                roundsToBuy = money / pricePerRound;
            }

            price = roundsToBuy * pricePerRound;

            this.money -= price;

            return roundsToBuy;
        }

        public IEnumerator UpdateStatusTexts()
        {
            while (true)
            {
                moneyText.text = $"Cash {Utils.FormatMoney(money)}$";

                int balance = 0;

                balance += incomes.Select(i => i.money).Sum();
                balance -= Gamesystem.Instance.GameobjectSelector.players.Select(p => p.dailyWage).Sum();

                balanceText.text = $"Balance {(balance > 0 ? "+" : "")}{Utils.FormatMoney(balance)}$/day";
                zombieStatusText.text = $"Unknown zombie status";

                yield return new WaitForSeconds(.5f);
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
