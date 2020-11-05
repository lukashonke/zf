using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Scriptable
{
    /// <summary>
    /// example scriptable object
    /// </summary>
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
