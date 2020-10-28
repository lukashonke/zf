using System.Linq;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono.Obsolete
{
    public class MeshRenderLayer : MonoBehaviour
    {
        public MeshRenderer renderer;
        public string layerName;

        void OnEnable()
        {
            Debug.Log("active");
            SetSortingLayer();
        }

        private void SetSortingLayer()
        {
            if (renderer == null)
            {
                renderer = GetComponent<MeshRenderer>();
            }

            if (renderer != null)
            {
                var layers = SortingLayer.layers;
                renderer.sortingLayerID = layers.First(t => t.name == layerName).id;
                renderer.sortingOrder = 0;
            }
        }

        private void OnValidate()
        {
            SetSortingLayer();
        }
    }
}
