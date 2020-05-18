using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Interfaces;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using UnityEngine;

namespace Assets.Scenes.Scripts.Data.Ai.Modules
{
    public class FireInIntervalModule : AiModule
    {
        public FireInIntervalModule()
        {

        }

        public override void OnStart(Character character, BaseAi characterAi)
        {
            if (character is ICanFire)
            {
                character.StartCoroutine(Fire(character));
            }
            else
            {
                throw new Exception($"No ICanFire");
            }
        }

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
            
        }

        IEnumerator Fire(Character character)
        {
            while (character.isAlive)
            {
                yield return new WaitForSeconds(1f);
                ((ICanFire) character).Fire();
            }
        }

    }
}
