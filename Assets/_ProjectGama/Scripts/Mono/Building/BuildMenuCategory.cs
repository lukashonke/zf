using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Building
{
    public class BuildMenuCategory
    {
        public string label;
        public GameObject mainButton;

        [Searchable][ListDrawerSettings(ShowIndexLabels = true, ListElementLabelName = "label")]
        public List<BuildMenuItem> items;
        public GameObject buildPanel;
    }
}
