using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;

namespace Assets._ProjectGama.Scripts.Scriptable
{
    [CreateAssetMenu(fileName = "Visual Settings", menuName = "Gama/Configuration/Visual Settings")]
    public class VisualSettings : ScriptableObject
    {
        [FormerlySerializedAs("shadowPositionNative")]
        public SerializableDictionary<ShadowType, Vector3> shadowPosition = new SerializableDictionary<ShadowType, Vector3>();

        [FormerlySerializedAs("shadowColorNative")]
        public SerializableDictionary<ShadowType, Color> shadowColor = new SerializableDictionary<ShadowType, Color>();

        [FormerlySerializedAs("cropFieldSpritesByGrowStageNative")]
        public SerializableDictionary<int, Sprite> cropFieldSpritesByGrowStage = new SerializableDictionary<int, Sprite>();

        [FormerlySerializedAs("fruitBushSpriteNative")]
        public SerializableDictionary<FruitBushType, Sprite> fruitBushSprite = new SerializableDictionary<FruitBushType, Sprite>();

        [FormerlySerializedAs("prefabIconsNative")]
        public SerializableDictionary<PrefabIds, Sprite> prefabIcons = new SerializableDictionary<PrefabIds, Sprite>();

        [FormerlySerializedAs("damageOverlayNative")]
        public SerializableDictionary<DamageOverlayType, List<Sprite>> damageOverlay = new SerializableDictionary<DamageOverlayType, List<Sprite>>();

        [FormerlySerializedAs("prefabVisualSettingsNative")]
        public SerializableDictionary<PrefabIds, PrefabVisualSettings> prefabVisualSettings = new SerializableDictionary<PrefabIds, PrefabVisualSettings>();
        
        [FormerlySerializedAs("environmentStateSettingsNative")]
        public SerializableDictionary<EnvironmentState, EnvironmentStateVisualSettings> environmentStateSettings = new SerializableDictionary<EnvironmentState, EnvironmentStateVisualSettings>();

        [FoldoutGroup("ResearchPanel")] public Color researchPurchasedColor;
        [FoldoutGroup("ResearchPanel")] public Color researchLockedColor;
        [FoldoutGroup("ResearchPanel")] public Color researchInProgressColor;
        [FoldoutGroup("ResearchPanel")] public Sprite researchLockIcon;
        
        [Button("Recalculate shadows")]
        public void UpdateShadows()
        {
            var obj = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
            foreach (GameObject o in obj)
            {
                foreach (var shadow in o.GetComponentsInChildren<DropShadow>())
                {
                    shadow.RecalculateShadow();
                }
            }
        }

        public Sprite GetPrefabIcon(PrefabIds id)
        {
            if (prefabIcons.ContainsKey(id))
            {
                return prefabIcons[id];
            }

            return null;
        }
    }

    public enum FruitBushType
    {
        Default,
        Harvested
    }

    public enum ShadowType
    {
        Wall,
        Structure,
        Entity,
        
        Preset1,
        Preset2,
        Preset3,
        Preset4,
        Preset5,

        Tree,
        Bush
    }

    public enum DamageOverlayType
    {
        Unknown,
        SquareWall
    }

    [Serializable]
    public class PrefabVisualSettings
    {
        [FormerlySerializedAs("visualsNative")]
        public SerializableDictionary<string, Sprite> visuals = new SerializableDictionary<string, Sprite>();

        [FormerlySerializedAs("hideWeaponNative")]
        public SerializableDictionary<string, bool> hideWeapon = new SerializableDictionary<string, bool>();
        
        //TODO animation controller, propably
    }

    [Serializable]
    public class EnvironmentStateVisualSettings
    {
        public Color lightColor;
    }
}
