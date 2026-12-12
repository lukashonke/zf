using System;
using System.Collections;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters.Combat;
using UnityEngine;
using Assets._ProjectGama.Scripts.Common.Attributes;

namespace Assets._ProjectGama.Scripts.Data.AmmoEffects
{
    [Serializable]
    public class TurnToAnotherEntityAmmoEffect : BaseAmmoEffect
    {
        [PrefabId] public string transformToType;
        public float transformDelay;

        public override string GetDefaultName()
        {
            return null;
        }

        public override string GetDefaultDescription()
        {
            return null;
        }

        public override void OnMeleeHit(Entity sourceEntity, Entity targetEntity, bool isCritical)
        {
            base.OnMeleeHit(sourceEntity, targetEntity, isCritical);

            if (targetEntity is Character character)
            {
                if (character.transformationCoroutineRunning) return;

                character.transformationCoroutineRunning = true;
                
                Gamesystem.Instance.TextManager.Add("Infected!", character.GetPosition(), TextManagerKeys.keyDebuff);

                character.StartCoroutine(TransformCoroutine(character));
            }
        }

        private IEnumerator TransformCoroutine(Character target)
        {
            var waiter = new WaitForSeconds(0.5f);

            float toWait = transformDelay;

            bool transformed = false;

            while (toWait > 0)
            {
                yield return waiter;
                toWait -= 0.5f;

                if (target == null)
                {
                    break;
                }
                
                if (!target.isAlive)
                {
                    Gamesystem.CreateObject(Gamesystem.Instance.GetPrefabById(transformToType), target.GetPosition(), target.transform.rotation, true);
                    target.DeleteMe();
                    transformed = true;
                }
            }

            if (!transformed && target != null)
            {
                Gamesystem.CreateObject(Gamesystem.Instance.GetPrefabById(transformToType), target.GetPosition(), target.transform.rotation, true);

                if (target.isAlive)
                {
                    target.ReceiveDamage(target.hp * 10, null, true, target.GetPosition(), AttackType.Default);
                }
                
                target.DeleteMe();
            }
        }
    }
}