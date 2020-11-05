using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Mono.Storages;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono.Scenarios
{
    public interface IScenario
    {
        bool IsFinished();

        bool CanSkipToDay();

        void OnNight();

        void OnCommand(string s);
    }

    /// <summary>
    /// represents very basic scenario - eg. what happens in the world over time
    /// </summary>
    [Obsolete("needs rework to be editable from ingame not hardcoded")]
    public class Scenario : MonoBehaviour, IScenario
    {
        public Dictionary<int, List<ZombieToSpawn>> allZombies = new Dictionary<int, List<ZombieToSpawn>>();

        protected int waveIndex = -1; // first wave index = 0

        public ZombieHole spawner1;
        public ZombieHole spawner2;
        public ZombieHole spawner3;

        private ZombieToSpawn Infected(int count, int hole, float delay, int chance=100)
        {
            return new ZombieToSpawn()
            {
                count = count,
                type = ZombieSubClass.Infected,
                holeIndex = hole,
                delaySec = delay,
                isIgnored = !Utils.ChanceCheck(chance, 100)
            };
        }

        public void Awake()
        {
            allZombies.Add(0, new List<ZombieToSpawn>()
            {
                Infected(1, 1, Random.Range(5f, 10f)),
                Infected(1, 2, Random.Range(5f, 10f)),
            });

            allZombies.Add(1, new List<ZombieToSpawn>()
            {
                Infected(1, 0, Random.Range(5f, 10f)),
                Infected(1, 1, Random.Range(5f, 10f)),
                Infected(1, 2, Random.Range(5f, 10f)),

                Infected(1, 0, Random.Range(15, 20)),
                Infected(1, 1, Random.Range(15, 20)),
                Infected(1, 2, Random.Range(15, 20)),

                Infected(1, 0, Random.Range(25, 30)),
                Infected(1, 1, Random.Range(25, 30)),
                Infected(1, 2, Random.Range(25, 30)),

                Infected(1, 0, Random.Range(35, 40)),
                Infected(1, 1, Random.Range(35, 40)),
                Infected(1, 2, Random.Range(35, 40)),
            });

            allZombies.Add(2, new List<ZombieToSpawn>()
            {
                Infected(3, 0, Random.Range(5f, 10f)),
                Infected(3, 1, Random.Range(5f, 10f)),
                Infected(3, 2, Random.Range(5f, 10f)),

                Infected(Random.Range(1, 3), 0, Random.Range(15, 20)),
                Infected(Random.Range(1, 2), 1, Random.Range(15, 20)),
                Infected(Random.Range(1, 2), 2, Random.Range(15, 20)),

                Infected(Random.Range(1, 3), 0, Random.Range(25, 30)),
                Infected(Random.Range(1, 3), 1, Random.Range(25, 30)),
                Infected(Random.Range(1, 3), 2, Random.Range(25, 30)),

                Infected(1, 0, Random.Range(35, 40)),
                Infected(1, 1, Random.Range(35, 40)),
                Infected(1, 2, Random.Range(35, 40)),
            });
        }

        public void Start()
        {
            Gamesystem.Instance.currentScenario = this;

            Gamesystem.Instance.Status.incomes.Add(new Incomes
            {
                name = "Government grant",
                money = 2400
            });

            StartCoroutine(LevelCoroutine());
        }

        private float currentTime;

        public void OnNight()
        {
            currentTime = 0;
            waveIndex++;
        }

        public void OnCommand(string s)
        {
            switch (s.ToLower())
            {
                case "reset":
                {
                    waveIndex = 0;
                    currentTime = 0;
                    ResetWave();
                    return;
                }
            }

            if (s.StartsWith("wave"))
            {
                int index = int.Parse(s.Split(' ')[1]);

                waveIndex = index;
                currentTime = 0;

                ResetWave();
            }
        }

        private void ResetWave()
        {
            foreach (KeyValuePair<int, List<ZombieToSpawn>> kp in allZombies)
            {
                foreach (ZombieToSpawn spawn in kp.Value)
                {
                    spawn.wasSpawned = kp.Key < waveIndex;
                }
            }
        }

        private void Spawn(ZombieToSpawn s)
        {
            for (int i = 0; i < s.count; i++)
            {
                GetZombieHole(s.holeIndex).Spawn(ZombieToSpawn.GetPrefab(s.type));
            }

            s.wasSpawned = true;
        }

        private IEnumerator LevelCoroutine()
        {
            while (!isFinished)
            {
                while (!Gamesystem.Instance.DayNightManager.isNight)
                {
                    yield return new WaitForSeconds(1f);
                }

                currentTime += 1;

                if (allZombies.TryGetValue(waveIndex, out var zombies))
                {
                    //List<ZombieToSpawn> spawned = new List<ZombieToSpawn>();
                    foreach (ZombieToSpawn toSpawn in zombies)
                    {
                        if (!toSpawn.isIgnored && !toSpawn.wasSpawned && toSpawn.delaySec <= currentTime)
                        {
                            Spawn(toSpawn);
                            //spawned.Add(toSpawn);
                        }
                    }

                    if (zombies.All(z => z.wasSpawned || z.isIgnored)) // no more left to spawn
                    {
                        canSkipToDay = true;
                    }
                }
                else
                {
                    isFinished = true;
                }

                yield return new WaitForSeconds(1f);
            }
        }

        private IEnumerator WaitForNextDay()
        {
            while (true)
            {
                /*if (Gamesystem.Instance.MapEditor.CanSkipToDay())
                {
                    Gamesystem.Instance.MapEditor.SkipToDay();
                    break;
                }*/

                if (!Gamesystem.Instance.DayNightManager.isNight)
                {
                    yield return new WaitForSeconds(1f);
                    break;
                }

                yield return new WaitForSeconds(1f);
            }
        }

        public ZombieHole GetZombieHole(int index)
        {
            switch (index)
            {
                case 0: return spawner1;
                case 1: return spawner2;
                case 2: return spawner3;
            }

            return null;
        }

        private bool isFinished = false;
        private bool canSkipToDay = false;

        public bool IsFinished()
        {
            return isFinished;
        }

        public bool CanSkipToDay()
        {
            return canSkipToDay;
        }
    }
}
