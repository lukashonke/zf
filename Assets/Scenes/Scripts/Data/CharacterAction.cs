using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using TMPro;
using UnityEditor.UIElements;
using UnityEngine;

namespace Assets.Scenes.Scripts.Data
{
    public class CharacterAction
    {
        public string defaultLabel;

        public string shownLabel;

        public GameObject buttonGameobject;

        public TextMeshProUGUI text;

        public Action<List<Character>, int> onClick;

        public Func<Character, string> getText;

        public Func<Character, int> getValue;
        public Int32 value;
    }
}
