using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono
{
    /// <summary>
    /// zombies crawl outta this = main spawner of zombie at the moment.
    /// TODO make it MUCH better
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
                    o = Gamesystem.CreateObject(Gamesystem.References.zombieEnhancedPrefab, Utils.GenerateRandomPositionAround(GetPosition(), 0.4f, 0.05f), this.transform.rotation, true);
                }
                else //if(Utils.ChanceCheck(pos))
                {
                    o = Gamesystem.CreateObject(Gamesystem.References.zombiePrefab, Utils.GenerateRandomPositionAround(GetPosition(), 0.4f, 0.05f), this.transform.rotation, true);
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

        public override IEnumerable<ContextAction> GetContextMenuActions()
        {
            return base.GetContextMenuActions().Union(
                new List<ContextAction>()
                {
                    new ContextAction
                    {
                        Label = this.enabled ? "Disable" : "Enable",
                        Action = (e) =>
                        {
                            this.enabled = !this.enabled;
                        },
                        Icon = Gamesystem.References.enableDisableIcon
                    },
                    new ContextAction
                    {
                        Label = "Spawn 1",
                        Action = (e) =>
                        {
                            Spawn();
                        },
                        Icon = Gamesystem.References.genericIcon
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
                        Icon = Gamesystem.References.genericIcon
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
