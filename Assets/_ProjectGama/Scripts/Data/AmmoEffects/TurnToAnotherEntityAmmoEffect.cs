using System;
using System.Collections;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters.Combat;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.AmmoEffects
{
    public class TurnToAnotherEntityAmmoEffect : BaseAmmoEffect
    {
        private readonly PrefabIds transformToType;
        private readonly float transformDelay;

        public TurnToAnotherEntityAmmoEffect(string uiAmmoTypeTitle, GameResource requiredResource, int requiredResourceAmount, BaseAmmoEffectClass effectClass, PrefabIds transformToType, float transformDelay) : base(uiAmmoTypeTitle, requiredResource, requiredResourceAmount, effectClass)
        {
            this.transformToType = transformToType;
            this.transformDelay = transformDelay;
        }

        public override string GetDefaultName()
        {
            return "TODO";
        }

        public override string GetDefaultDescription()
        {
            return "TODO";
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
            yield return new WaitForSeconds(transformDelay);

            if (target.isAlive)
            {
                Gamesystem.CreateObject(Gamesystem.Instance.GetPrefabById((int) transformToType), target.GetPosition(), target.transform.rotation, true);
                target.DeleteMe();
            }
        }
    }
}