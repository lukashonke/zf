using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.CanvasMessages
{
    /// <summary>
    /// generic onscreen message
    /// </summary>
    public class GamespaceCanvasMessage
    {
        public Vector3 Location { get; set; }
        
        public GamespaceCanvasMessageType MessageType { get; set; }
        
        public string Message { get; set; }
        public float Lifetime { get; set; }

        public bool FloatUp { get; set; } = true;

        public float Created { get; set; }
        public float Start { get; set; }
        
        public Color TextColor { get; set; }
        
        //public GameObject Object { get; set; }
    }

    public enum GamespaceCanvasMessageType
    {
        GamespaceMessage,
        
        // central screen message, can only be one active at a time
        SingleScreenMessage
    }
}