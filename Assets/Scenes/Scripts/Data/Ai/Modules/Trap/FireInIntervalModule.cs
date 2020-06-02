using System;
using System.Collections;
using Assets.Scenes.Scripts.Interfaces;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using UnityEngine;

namespace Assets.Scenes.Scripts.Data.Ai.Modules.Trap
{
    public class FireInIntervalModule : AiModule
    {
        public FireInIntervalModule(ref float updateInterval) : base(ref updateInterval)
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
                yield return new WaitForSeconds(updateInterval);

                if (((ICanFire) character).CanFire(Vector3.zero))
                {
                    ((ICanFire) character).Fire(Vector3.zero);
                }
            }
        }
    }
}
