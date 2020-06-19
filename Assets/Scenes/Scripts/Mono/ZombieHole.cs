using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Util;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Scenes.Scripts.Mono
{
    public class ZombieHole : Entity
    {
        public GameObject[] randomPathAim;

        public bool enabled = true;

        public float zombieSpawnInterval;
        public float zombieSpawnIntervalRandomAdd;

        public int zombieChance = 20;
        public int numberToSpawn = 1;

        public void Start()
        {
            if (CanRegisterObject())
            {
                StartCoroutine(Spawn());
            }
        }

        public IEnumerator Spawn()
        {
            while (this.gameObject != null)
            {
                yield return new WaitForSeconds(zombieSpawnInterval + Random.Range(-zombieSpawnIntervalRandomAdd, zombieSpawnIntervalRandomAdd));

                if (enabled && Gamesystem.Instance.MapEditor.isNight)
                {
                    SpawnZombie();
                }
            }
        }

        public void SpawnZombie()
        {
            for (int i = 0; i < numberToSpawn; i++)
            {
                GameObject o;
                if (Utils.ChanceCheck(zombieChance, 100))
                {
                    o = Gamesystem.CreateObject(Gamesystem.Instance.zombiePrefab, Utils.GenerateRandomPositionAround(GetPosition(), 0.4f, 0.05f), this.transform.rotation, true);
                }
                else //if(Utils.ChanceCheck(pos))
                {
                    o = Gamesystem.CreateObject(Gamesystem.Instance.possessedPrefab, Utils.GenerateRandomPositionAround(GetPosition(), 0.4f, 0.05f), this.transform.rotation, true);
                }

                if (o != null)
                {
                    var zombie = o.GetEntity() as Zombie;
                    if (zombie != null && this.randomPathAim != null && this.randomPathAim.Any())
                    {
                        zombie.randomPathAim = this.randomPathAim[Random.Range(0, this.randomPathAim.Length)].transform.position;
                    }
                }
            }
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

        public override void RegisterObject(GameObject prefab)
        {
            GameobjectSelector.Instance.AddGenericObject(this);
        }

        public override void UnregisterObject()
        {
            GameobjectSelector.Instance.RemoveGenericObject(this);
        }
    }
}
