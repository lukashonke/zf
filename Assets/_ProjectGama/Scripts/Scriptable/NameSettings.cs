using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using UnityEngine;
using UnityEngine.Serialization;

namespace Assets._ProjectGama.Scripts.Scriptable
{
    [CreateAssetMenu(fileName = "Name Settings", menuName = "Gama/Configuration/Name Settings")]
    public class NameSettings : SerializedScriptableObject
    {
        [Title("UI texts")]
        [InlineButton("Refresh", "Refresh")]
        [TableList(IsReadOnly = true)]
        public List<ItemNames> nameData = new List<ItemNames>();
        
        [HideInInspector]private Dictionary<PrefabIds, ItemNames> names = new Dictionary<PrefabIds, ItemNames>();

        public void Initialize()
        {
            names = nameData.ToDictionary(c => c.prefabId, c => c);
        }

        public ItemNames GetNameData(PrefabIds id)
        {
            if(names.Count == 0) Initialize();
            
            if (names.ContainsKey(id)) return names[id];
            return null;
        }

        private void Refresh()
        {
            foreach (PrefabIds id in Enum.GetValues(typeof(PrefabIds)))
            {
                if (nameData.All(p => p.prefabId != id))
                {
                    nameData.Add(new ItemNames()
                    {
                        prefabId = id,
                        preview = Gamesystem.Instance.visualSettings.GetPrefabIcon(id),
                        name = "TODO",
                        shortDescription = "TODO"
                    });
                }
            }

            nameData = nameData.OrderByDescending(p => p.prefabId.GetPrefabIdType()).ToList();
        }
    }

    [Serializable]
    public class ItemNames
    {
        [PreviewField(ObjectFieldAlignment.Left)]
        [TableColumnWidth(80, Resizable = false)]
        [ReadOnly]
        public Sprite preview;
        
        [ReadOnly]
        [TableColumnWidth(180, Resizable = false)]
        [VerticalGroup("Prefab")]
        public PrefabIds prefabId;

        [TableColumnWidth(180, Resizable = false)]
        [VerticalGroup("Prefab")]
        public string name;

        [FormerlySerializedAs("description")] 
        [Multiline(2)]
        public string shortDescription;

        [Multiline(3)]
        public string additionalDescription;
    }
}
