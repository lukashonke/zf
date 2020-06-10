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

        //TODO money, etc

        public List<Worker> FreeWorkers = new List<Worker>();

        void OnEnable()
        {
            Instance = this;
        }

        public void Start()
        {
            StartCoroutine(UpdateMoney());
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
