using UnityEditor;
using UnityEngine;

namespace _ProjectGama.Scripts.Editor.PrefabSpawners
{
    [InitializeOnLoad]
    public class MouseHelper : UnityEditor.Editor
    {
        static Vector2 _position;

        public static Vector2 Position
        {
            get { return _position; }
        }

        static MouseHelper()
        {
            SceneView.duringSceneGui += UpdateView;
        }

        static void UpdateView(SceneView sceneView)
        {
            if (Event.current != null)
            {
                _position = new Vector2(Event.current.mousePosition.x + sceneView.position.x, Event.current.mousePosition.y + sceneView.position.y);
            }
        }
    }
}