using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono
{
    public class MeshRenderLayer : MonoBehaviour
    {
        public MeshRenderer renderer;
        public string layerName;

        void OnEnable()
        {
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
