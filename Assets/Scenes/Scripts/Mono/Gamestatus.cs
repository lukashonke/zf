using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono
{
    public class Gamestatus : MonoBehaviour
    {
        public static Gamestatus Instance;

        //TODO money, etc

        public List<Worker> FreeWorkers = new List<Worker>();

        void Awake()
        {
            Instance = this;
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
