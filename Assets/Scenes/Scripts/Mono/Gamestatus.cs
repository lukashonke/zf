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
    public class Gamestatus : MonoBehaviour
    {
        public static Gamestatus Instance;

        public int money;

        public TextMeshProUGUI moneyText;

        public List<Worker> FreeWorkers = new List<Worker>();

        void OnEnable()
        {
            Instance = this;
        }

        public void Start()
        {
            StartCoroutine(UpdateMoney());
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

        public IEnumerator UpdateMoney()
        {
            while (true)
            {
                moneyText.text = $"Cash: {Utils.FormatMoney(money)} $";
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
