using System.Collections.Generic;
using Sirenix.OdinInspector;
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
        /// reference to the gameobject with button to open this categor
        /// </summary>
        public GameObject mainButton;

        /// <summary>
        /// items available to be built in this category
        /// </summary>
        [Searchable][ListDrawerSettings(ShowIndexLabels = true, ListElementLabelName = "label")]
        public List<BuildMenuItem> items;

        /// <summary>
        /// reference to the UI panel that contains items of this category
        /// </summary>
        public GameObject buildPanel;

        public bool setsWarriorWaypointOnRightClick;
        public bool setsWorkerWaypointOnRightClick;
    }
}
