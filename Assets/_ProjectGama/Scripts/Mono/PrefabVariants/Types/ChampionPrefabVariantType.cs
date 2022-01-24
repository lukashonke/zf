using System;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;
using FunkyCode;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Assets._ProjectGama.Scripts.Mono.PrefabVariants.Types
{
    [Serializable]
    public class ChampionPrefabVariantType : AbstractPrefabVariantType
    {
        public float hpMul = 2.0f;

        public float goldAwardMul = 2.0f;

        public Material materialToSet;

        public GameObject championLightPrefab;

        public override void ApplyOnStart(GameObject variantGo, GameObject child)
        {
            var entity = child.GetEntity();
            if (entity != null)
            {
                if (entity is Zombie z)
                {
                    z.maxHp = (int) (z.maxHp * hpMul);
                    z.hp = z.maxHp;

                    z.MinGoldReward = (int) (z.MinGoldReward * goldAwardMul);
                    z.MaxGoldReward = (int) (z.MaxGoldReward * goldAwardMul);

                    if (materialToSet != null)
                    {
                        z.spriteRenderer.material = materialToSet;
                        z.defaultMaterial = materialToSet;
                    }
                }

                if (championLightPrefab != null)
                {
                    Object.Instantiate(championLightPrefab, entity.GetPosition(), Quaternion.identity, entity.transform);
                }
            }
        }
    }
}