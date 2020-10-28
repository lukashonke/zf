using Assets.Scenes.Scripts.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scenes.Scripts.Mono.CanvasMessages
{
    public class SpentInfoMessage
    {
        public string message;
        public bool messagePositive;

        public GameResource resource;
        public int ammount;

        public float lifetime;

        public float deleteTime;

        public GameObject go;
        public Image image;
        public TextMeshProUGUI text;
    }
}