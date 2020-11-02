using Assets._ProjectGama.Scripts.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._ProjectGama.Scripts.Mono.CanvasMessages
{
    /// <summary>
    /// onscreen info that a resource was spent or received
    /// </summary>
    public class ResourceInfoMessage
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