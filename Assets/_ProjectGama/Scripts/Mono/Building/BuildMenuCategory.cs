using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Building
{
    public class BuildMenuCategory
    {
        /// <summary>
        /// UI label of the category
        /// </summary>
        public string label;

        /// <summary>
        /// reference to the gameobject with button to open this category, found in the scene
        /// </summary>
        [NonSerialized] public GameObject mainButton;

        /// <summary>
        /// items available to be built in this category
        /// </summary>
        public List<BuildMenuItem> items;

        /// <summary>
        /// reference to the UI panel that contains items of this category, created by the map editor
        /// </summary>
        [NonSerialized] public GameObject buildPanel;

        public bool setsWarriorWaypointOnRightClick;
        public bool setsWorkerWaypointOnRightClick;
    }
}
