using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono.Entities.Traps
{
    public class ZombieBait : Character
    {
        //TODO udelat zombie bait, pak uzavrit kupu zombiku a otestovat jak se bude chovat rampage

        public float baitSendInterval = 5f;
        public int aggroGenerated = 10;

        public bool generateHate = true;

        public override void Start()
        {
            base.Start();

            StartCoroutine(SignalAggression());
        }

        private IEnumerator SignalAggression()
        {
            yield return new WaitForSeconds(1f);

            while (isAlive)
            {
                foreach (Zombie zombie in Gamesystem.Instance.GameobjectSelector.zombies)
                {
                    if (zombie.isAlive)
                    {
                        zombie.AddAggression(this, aggroGenerated, aggroGenerated, aggroGenerated);
                    }
                }

                yield return new WaitForSeconds(baitSendInterval);
            }
        }

        public override void Update()
        {
            base.Update();
        }

        public override void DrawContextMenuActions()
        {
            base.DrawContextMenuActions();

            if (GUILayout.Button(this.generateHate ? "Disable" : "Enable"))
            {
                this.generateHate = !this.generateHate;
                OnContextMenuAction();
            }
        }
    }
}
