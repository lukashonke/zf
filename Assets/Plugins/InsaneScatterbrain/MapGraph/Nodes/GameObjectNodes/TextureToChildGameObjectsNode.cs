using System;
using InsaneScatterbrain.ScriptGraph;
using InsaneScatterbrain.Threading;
using UnityEngine;
using Object = UnityEngine.Object;

namespace InsaneScatterbrain.MapGraph
{
    [ScriptNode("Texture To Child GameObjects", "GameObjects"), Serializable]
    public class TextureToChildGameObjectsNode : ProcessorNode
    {
        [InPort("Texture", typeof(TextureData), true), SerializeField] 
        private InPort textureIn = null;
        
        [InPort("Prefab Set", typeof(PrefabSet), true), SerializeField] 
        private InPort prefabSetIn = null;
        
        [InPort("Parent", typeof(GameObject), true), SerializeField] 
        private InPort parentIn = null;

        [InPort("Use XZ Plane", typeof(bool)), SerializeField]
        private InPort useXzPlaneIn = null;

        protected override void OnProcess()
        {
            var mapGraph = (MapGraphGraph) Graph;
            
            var parent = parentIn.Get<GameObject>();
            var useXzPlane = useXzPlaneIn.Get<bool>();
            var textureData = textureIn.Get<TextureData>();
            
            var prefabSet = prefabSetIn.Get<PrefabSet>();
            var prefabWidth = prefabSet.PrefabWidth;
            var prefabHeight = prefabSet.PrefabHeight;

            var colors = textureData.Colors;
            var width = textureData.Width;

            MainThread.Execute(() =>
            {
                // Remove any existing child game objects from the parent object.
                while (parent.transform.childCount > 0)
                {
                    var child = parent.transform.GetChild(0).gameObject;
                    Object.DestroyImmediate(child);
                }
                
                for (var i = 0; i < colors.Length; ++i)
                {
                    var color = colors[i];
                    if (color == new Color(0, 0, 0, 0)) continue;    // Empty space, skip it 
                
                    var prefabTypeName = mapGraph.NamedColorSet.GetName(color); 
                    if (prefabTypeName == null)
                    {
                        Debug.LogError($"Unknown color: {color}");
                    }
                
                    var x = i % width * prefabWidth;
                    var y = i / width * prefabHeight;

                    var position = useXzPlane ? new Vector3(x, 0, y) : new Vector3(x, y, 0);
                
                    var prefab = prefabSet.GetRandomObject(prefabTypeName, Rng);
                    var instance = Object.Instantiate(prefab, parent.transform);
                    instance.transform.position += position;
                }
            });
        }
        
        public TextureToChildGameObjectsNode(ScriptGraphGraph graph) : base(graph)
        {
        }
    }
}