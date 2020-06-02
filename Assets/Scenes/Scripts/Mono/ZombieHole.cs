using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Util;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Scenes.Scripts.Mono
{
    public class ZombieHole : Entity
    {
        public GameObject zombieToSpawn;

        public bool enabled = true;

        public float zombieSpawnInterval;
        public float zombieSpawnIntervalRandomAdd;

        public void Start()
        {
            StartCoroutine(Spawn());
        }

        public IEnumerator Spawn()
        {
            while (enabled && this.gameObject != null)
            {
                yield return new WaitForSeconds(zombieSpawnInterval + Random.Range(-zombieSpawnIntervalRandomAdd, zombieSpawnIntervalRandomAdd));

                if (enabled)
                {
                    SpawnZombie();
                }
            }
        }

        public void SpawnZombie()
        {
            Instantiate(zombieToSpawn, Utils.GenerateRandomPositionAround(GetPosition(), 0.75f, 0.05f), this.transform.rotation);
        }

        public void Update()
        {

        }

        public override void DrawContextMenuActions()
        {
            base.DrawContextMenuActions();

            if (GUILayout.Button(this.enabled ? "Disable" : "Enable"))
            {
                this.enabled = !this.enabled;
                OnContextMenuAction();
            }

            if (GUILayout.Button("Spawn 1"))
            {
                SpawnZombie();
                OnContextMenuAction();
            }

            if (GUILayout.Button("Spawn 3"))
            {
                SpawnZombie();
                SpawnZombie();
                SpawnZombie();
                OnContextMenuAction();
            }

            if (GUILayout.Button("Spawn 6"))
            {
                SpawnZombie();
                SpawnZombie();
                SpawnZombie();
                SpawnZombie();
                SpawnZombie();
                SpawnZombie();
                OnContextMenuAction();
            }
        }
    }
}
