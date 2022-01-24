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
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Scriptable
{
    [CreateAssetMenu(fileName = "Visual Settings", menuName = "Gama/Configuration/Visual Settings")]
    public class VisualSettings : SerializedScriptableObject
    {
        public Dictionary<ShadowType, Vector3> shadowPosition = new Dictionary<ShadowType, Vector3>();

        public Dictionary<ShadowType, Color> shadowColor = new Dictionary<ShadowType, Color>();

        public Dictionary<int, Sprite> cropFieldSpritesByGrowStage = new Dictionary<int, Sprite>();

        public Dictionary<FruitBushType, Sprite> fruitBushSprite = new Dictionary<FruitBushType, Sprite>();

        public Dictionary<PrefabIds, Sprite> prefabIcons = new Dictionary<PrefabIds, Sprite>();

        public Dictionary<DamageOverlayType, List<Sprite>> damageOverlay = new Dictionary<DamageOverlayType, List<Sprite>>();

        public Dictionary<PrefabIds, PrefabVisualSettings> prefabVisualSettings = new Dictionary<PrefabIds, PrefabVisualSettings>();
        
        public Dictionary<EnvironmentState, EnvironmentStateVisualSettings> environmentStateSettings = new Dictionary<EnvironmentState, EnvironmentStateVisualSettings>();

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

    public class PrefabVisualSettings
    {
        [OdinSerialize]
        public Dictionary<string, Sprite> visuals = new Dictionary<string, Sprite>();

        [OdinSerialize]
        public Dictionary<string, bool> hideWeapon = new Dictionary<string, bool>();
        
        //TODO animation controller, propably
    }

    
    public class EnvironmentStateVisualSettings
    {
        public Color lightColor;
    }
}
