using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono.Building
{
    public class BuildMenuCategory
    {
        public string label;
        public GameObject mainButton;
        public List<BuildMenuItem> items;
        public GameObject buildPanel;
    }
}
