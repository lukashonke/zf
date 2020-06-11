using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using UnityEngine;

namespace Assets.Scenes.Scripts.Data
{
    public class CharacterAction
    {
        public string label;

        public GameObject buttonGameobject;

        public Action<List<Character>> onClick;
    }
}
