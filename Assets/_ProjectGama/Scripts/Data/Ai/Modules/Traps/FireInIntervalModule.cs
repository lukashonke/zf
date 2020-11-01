using System;
using System.Collections;
using Assets._ProjectGama.Scripts.Interfaces;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Traps
{
    /// <summary>
    /// fire trap in fixed interval
    /// </summary>
    public class FireInIntervalModule : AiModule
    {
        public FireInIntervalModule(float updateInterval) : base(updateInterval)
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
