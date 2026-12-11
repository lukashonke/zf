using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono;
using UnityEngine;
using UnityEngine.Serialization;

namespace Assets._ProjectGama.Scripts.Scriptable
{
    [CreateAssetMenu(fileName = "Name Settings", menuName = "Gama/Configuration/Name Settings")]
    public class NameSettings : ScriptableObject
    {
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

        [ContextMenu("Refresh")]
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
        public Sprite preview;
        
        public PrefabIds prefabId;

        public string name;

        [FormerlySerializedAs("description")] 
        [Multiline(2)]
        public string shortDescription;

        [Multiline(3)]
        public string additionalDescription;
    }
}
