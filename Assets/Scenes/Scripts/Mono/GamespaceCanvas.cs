using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono
{
    /// <summary>
    /// GUI messages etc
    /// </summary>
    public class GamespaceCanvas : MonoBehaviour
    {
        public GameObject text;

        public GUIStyle style; // TODO different colors - different style objects

        public List<GamespaceCanvasMessage> messages = new List<GamespaceCanvasMessage>();

        public void Start()
        {

        }

        public void AddMessage(Vector3 loc, string msg, float lifetime, bool floatUp=true)
        {
            messages.Add(new GamespaceCanvasMessage
            {
                Lifetime = lifetime,
                Location = loc,
                Message = msg,
                Created = Time.time,
                FloatUp = floatUp
            });
        }

        protected void OnGUI()
        {
            if (messages.Count == 0) return;

            List<GamespaceCanvasMessage> toRemove = new List<GamespaceCanvasMessage>();

            foreach (GamespaceCanvasMessage message in messages)
            {
                if (IsExpired(message))
                {
                    toRemove.Add(message);
                }
                else
                {
                    var position = Camera.main.WorldToScreenPoint(message.Location);

                    var maxMove = message.FloatUp ? 100f : 0f;

                    var lived = (Time.time - message.Created) / message.Lifetime;

                    position += Vector3.up * lived * maxMove;

                    var textSize = GUI.skin.label.CalcSize(new GUIContent(message.Message));
                    var rect = new Rect(position.x, Screen.height - position.y, textSize.x, textSize.y);

                    //TODO add fading
                    //var style = new GUIStyle();
                    //style.normal.textColor = new Color(style.normal.textColor.r, style.normal.textColor.g, style.normal.textColor.b, 256 - (256 * lived));
                    //Debug.Log(256 - (256 * lived));

                    GUI.Label(rect, message.Message, style);
                }
            }

            foreach (var msg in toRemove)
            {
                messages.Remove(msg);
            }
        }

        private bool IsExpired(GamespaceCanvasMessage msg)
        {
            return msg.Created + msg.Lifetime < Time.time;
        }
    }

    public class GamespaceCanvasMessage
    {
        public Vector3 Location { get; set; }
        public string Message { get; set; }
        public float Lifetime { get; set; }

        public bool FloatUp { get; set; } = true;

        public float Created { get; set; }
        //public GameObject Object { get; set; }
    }
}
