using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using UnityEngine;

namespace Assets.Scenes.Scripts.Data.Ai.Orchestrator
{
    public class ActivityOrchestrator : MonoBehaviour
    {
        private float nextUpdate;
        public float updateInterval = 0.1f;

        public ActivityOrchestrator()
        {

        }

        public void Update()
        {
            if (nextUpdate < Time.time)
            {
                nextUpdate = Time.time + updateInterval;

                RunWorkers();
            }
        }

        public void RunWorkers()
        {
            //TODO optimize
            var workers = GameobjectSelector.Instance.players.OfType<Worker>().ToList();

            foreach (Worker worker in workers)
            {
                
            }
        }

        public void OnActivityRelease()
        {

        }
    }
}
