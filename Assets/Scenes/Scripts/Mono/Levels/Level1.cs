using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono.Levels
{
    public class Level1 : MonoBehaviour, ILevel
    {
        public ZombieHole spawner1;
        public ZombieHole spawner2;
        public ZombieHole spawner3;

        public void Start()
        {
            Gamesystem.Instance.currentLevel = this;

            StartCoroutine(LevelCoroutine());
        }

        private IEnumerator LevelCoroutine()
        { 
            var infected = Gamesystem.Instance.infectedPrefab;
            while (!isFinished)
            {
                while (!Gamesystem.Instance.MapEditor.isNight)
                {
                    yield return new WaitForSeconds(1f);
                }

                switch (Gamesystem.Instance.MapEditor.nightIndex)
                {
                    case 1:

                        spawner1.Spawn(infected);
                        spawner1.Spawn(infected);

                        yield return new WaitForSeconds(5);

                        spawner2.Spawn(infected);
                        spawner2.Spawn(infected);

                        yield return StartCoroutine(WaitForNextDay());
                        break;
                    case 2:
                    {
                        spawner1.Spawn(infected);
                        spawner1.Spawn(infected);
                        spawner1.Spawn(infected);

                        yield return new WaitForSeconds(5);

                        spawner2.Spawn(infected);
                        spawner2.Spawn(infected);
                        spawner2.Spawn(infected);

                        isFinished = true;

                        yield return StartCoroutine(WaitForNextDay());

                        break;
                    }
                }
            }
        }


        private IEnumerator WaitForNextDay()
        {
            while (true)
            {
                if (Gamesystem.Instance.MapEditor.CanSkipToDay())
                {
                    Gamesystem.Instance.MapEditor.SkipToDay();
                    break;
                }

                if (!Gamesystem.Instance.MapEditor.isNight)
                {
                    break;
                }

                yield return new WaitForSeconds(1f);
            }
        }

        private bool isFinished = false;

        public bool IsFinished()
        {
            return true;
        }
    }
}
