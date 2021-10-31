using System;
using System.Collections.Generic;
using InsaneScatterbrain.ScriptGraph;
using InsaneScatterbrain.Threading;
using UnityEngine;
using Object = UnityEngine.Object;

namespace InsaneScatterbrain.MapGraph
{
    /// <summary>
    /// Generates the GameObjects from the prefab set, based on the texture.
    /// </summary>
    [ScriptNode("Texture To GameObjects", "GameObjects"), Serializable]
    public class TextureToGameObjectsNode : ProcessorNode
    {
        [InPort("Texture", typeof(TextureData), true), SerializeField] 
        private InPort textureIn = null;
        
        [InPort("Prefab Set", typeof(PrefabSet), true), SerializeField] 
        private InPort prefabSetIn = null;
        
        
        [OutPort("GameObjects", typeof(GameObject[])), SerializeReference] 
        private OutPort gameObjectsOut = null;

        /// <inheritdoc cref="ProcessorNode.OnProcess"/>
        protected override void OnProcess()
        {
            var mapGraph = (MapGraphGraph) Graph;

            var textureData = textureIn.Get<TextureData>();
            var prefabSet = prefabSetIn.Get<PrefabSet>();
            var prefabWidth = prefabSet.PrefabWidth;
            var prefabHeight = prefabSet.PrefabHeight;

            var colors = textureData.Colors;
            var width = textureData.Width;
            
            var gameObjects = new List<GameObject>();
            
            MainThread.Execute(() =>
            {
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

                    var prefab = prefabSet.GetRandomObject(prefabTypeName, Rng);
                    var instance = Object.Instantiate(prefab, 
                        new Vector3(x, y, 0) + prefab.transform.position, 
                        prefab.transform.rotation);
                
                    instance.name = prefab.name;
                    ScriptGraphComponents.RegisterTemporaryObject(instance);

                    gameObjects.Add(instance);
                }
            });

            gameObjectsOut.Set(() => gameObjects.ToArray());
        }
        
        public TextureToGameObjectsNode(ScriptGraphGraph graph) : base(graph)
        {
        }
    }
}