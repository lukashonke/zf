using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.UI
{
    public class ResearchUIManager : MonoBehaviour
    {
        [Button]
        public void AddItem()
        {
            var newGo = Instantiate(Gamesystem.Instance.MapEditor.researchItemPrefab, this.transform);
            newGo.name = "ResearchItem";
        }
    }
}