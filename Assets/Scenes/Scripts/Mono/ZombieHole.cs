using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono.Building;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Util;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Scenes.Scripts.Mono
{
    /// <summary>
    /// zombies crawl outta this
    /// TODO make it better
    /// </summary>
    public class ZombieHole : Entity
    {
        public GameObject[] randomPathAim;

        public new bool enabled = true;

        public float zombieSpawnInterval;
        public float zombieSpawnIntervalRandomAdd;

        public int zombieChance = 20;
        public int numberToSpawn = 1;

        public override void Start()
        {
            base.Start();

            if (CanRegisterObject())
            {
                //StartCoroutine(Spawn());
            }
        }

        public IEnumerator SpawnContinously()
        {
            while (this.gameObject != null)
            {
                yield return new WaitForSeconds(zombieSpawnInterval + Random.Range(-zombieSpawnIntervalRandomAdd, zombieSpawnIntervalRandomAdd));

                if (enabled && Gamesystem.Instance.DayNightManager.isNight)
                {
                    Spawn();
                }
            }
        }

        public void Spawn(GameObject prefab)
        {
             var o = Gamesystem.CreateObject(prefab, Utils.GenerateRandomPositionAround(GetPosition(), 0.4f, 0.05f), this.transform.rotation, true);

             var zombie = o.GetEntity() as Zombie;
             if (zombie != null && this.randomPathAim != null && this.randomPathAim.Any())
             {
                 zombie.randomPathAim = this.randomPathAim[Random.Range(0, this.randomPathAim.Length)].transform.position;
             }
        }

        public void Spawn()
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

        public override IEnumerable<ContextAction> GetContextActions()
        {
            return base.GetContextActions().Union(
                new List<ContextAction>()
                {
                    new ContextAction
                    {
                        Label = this.enabled ? "Disable" : "Enable",
                        Action = (e) =>
                        {
                            this.enabled = !this.enabled;
                        },
                        IconPath = "Sprites/Icons/RotateLeft"
                    },
                    new ContextAction
                    {
                        Label = "Spawn 1",
                        Action = (e) =>
                        {
                            Spawn();
                        },
                        IconPath = "Sprites/Icons/RotateLeft"
                    },
                    new ContextAction
                    {
                        Label = "Spawn 5",
                        Action = (e) =>
                        {
                            Spawn();
                            Spawn();
                            Spawn();
                            Spawn();
                            Spawn();
                        },
                        IconPath = "Sprites/Icons/RotateLeft"
                    },

                });
        }

        public override void RegisterObject(GameObject prefab)
        {
            GameobjectHolder.Instance.AddGenericObject(this);
        }

        public override void UnregisterObject()
        {
            GameobjectHolder.Instance.RemoveGenericObject(this);
        }
    }
}
