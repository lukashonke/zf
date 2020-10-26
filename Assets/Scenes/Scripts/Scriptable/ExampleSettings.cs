using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;

namespace Assets.Scenes.Scripts.Scriptable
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
