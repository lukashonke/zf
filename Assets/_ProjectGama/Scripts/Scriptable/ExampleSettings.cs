using UnityEngine;

namespace Assets._ProjectGama.Scripts.Scriptable
{
    [CreateAssetMenu(fileName = "Example Settings", menuName = "Gama/Configuration/Example Settings")]
    public class ExampleSettings : ScriptableObject
    {
        public string testValue;

        public void TestMethod()
        {
            //called from ExampleSettingsEditor
        }
    }
}
