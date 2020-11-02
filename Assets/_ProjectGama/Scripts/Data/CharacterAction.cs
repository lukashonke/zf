using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._ProjectGama.Scripts.Data
{
    public class CharacterAction
    {
        public string defaultLabel;
        public string shownLabel;
        public Sprite shownIcon;

        public GameObject buttonGameobject;
        public TextMeshProUGUI text;
        public Image image;

        public Action<List<Character>, int> onClick;
        public Func<Character, string> getText;

        public Func<Character, int> getValue;
        public Int32 value;

        public Sprite icon;
        public Func<Character, Sprite> iconFunc;
    }
}
