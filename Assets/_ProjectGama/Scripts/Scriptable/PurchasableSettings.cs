using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _ProjectGama.Scripts.Common;
using _ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Scriptable.Upgrade;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using UnityEngine;
using UnityEngine.Serialization;

namespace Assets._ProjectGama.Scripts.Scriptable
{
    [CreateAssetMenu(fileName = "Purchasable Settings", menuName = "Gama/Configuration/Purchasable Settings")]
    public class PurchasableSettings : SerializedScriptableObject
    {
        [Title("Purchasable Settings per Prefab")]
        [InlineButton("RefreshSettings", "Refresh")]
        [TableList(IsReadOnly = true, AlwaysExpanded = true)]
        public List<PrefabSettings> settingsData = new List<PrefabSettings>();
        
        
        [HideInInspector]private Dictionary<PrefabIds, PrefabSettings> settings = new Dictionary<PrefabIds, PrefabSettings>();

        public void Initialize()
        {
            settings = settingsData.ToDictionary(c => c.prefabId, c => c);
        }

        public PrefabSettings GetSettings(PrefabIds id)
        {
            if(settings.Count == 0) Initialize();
            
            if (settings.ContainsKey(id)) return settings[id];
            return null;
        }

        private void RefreshSettings()
        {
            foreach (PrefabIds g in Enum.GetValues(typeof(PrefabIds)))
            {
                var prefab = Gamesystem.Instance.GetPrefabById((int)g);
                if (prefab != null && prefab.GetEntity() is Entity entity && (entity is Player || entity is Structure || entity is Trap))
                {
                    if (settingsData.All(c => c.prefabId != g))
                    {
                        var settings = new PrefabSettings()
                        {
                            prefabId = g,
                            preview = Gamesystem.Instance.visualSettings.GetPrefabIcon(g)
                        };
                    
                        settingsData.Add(settings);
                    }
                }
            }
        }

        [Button("Remove All"), GUIColor(1, 0, 0)]
        public void Remove()
        {
            settingsData.Clear();
        }

        public Dictionary<PrefabIds, PrefabSettings> CopyCosts()
        {
            return (Dictionary<PrefabIds, PrefabSettings>) SerializationUtility.CreateCopy(settings);
        }
    }

    [Serializable]
    public class PrefabSettings
    {
        [PreviewField(ObjectFieldAlignment.Left)]
        [TableColumnWidth(80, Resizable = false)]
        [ReadOnly]
        public Sprite preview;
        
        [TableColumnWidth(180, Resizable = false)]
        [ReadOnly]
        public PrefabIds prefabId;
        
        [TableList(AlwaysExpanded = true)]
        public List<PurchasableWrapper> purchasables;
    }
    
    [Serializable]
    public class PurchasableWrapper
    {
        [TableColumnWidth(150, Resizable = false)]
        [Tooltip("Index (position) in the player grid where this skill will be.")]
        [ValueDropdown("actionGridValue")]
        [HideIf("@HideSlot()")]
        public int slot;

        private static IEnumerable actionGridValue = new ValueDropdownList<int>()
        {
            {"0 (top left)", 0},
            {"1", 1},
            {"2", 2},
            {"3 (top right)", 3},
            {"4", 4},
            {"5", 5},
            {"6", 6},
            {"7", 7},
            {"8 (bottom left)", 8},
            {"9", 9},
            {"10", 10},
            {"11 (buttom right)", 11},
        };
        
        [TableList(AlwaysExpanded = true)]
        [HideIf("@HideCosts()")]
        public List<ItemCost> buyCosts;

        [TableColumnWidth(200, Resizable = false)]
        [HideIf("@HideCosts()")]
        public float buyDuration;

        [TableColumnWidth(250, Resizable = false)]
        public Purchasable purchasable;

        bool HideCosts()
        {
            if (purchasable is PurchasableBuild)
            {
                return true;
            }

            return false;
        }
        
        bool HideSlot()
        {
            if (purchasable is ScriptableEntityUpgrade)
            {
                return true;
            }

            return false;
        }
    }
}
