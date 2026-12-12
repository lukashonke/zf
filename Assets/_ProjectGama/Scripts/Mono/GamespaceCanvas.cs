using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.CanvasMessages;
using Assets._ProjectGama.Scripts.Mono.UI;
using Assets._ProjectGama.Scripts.Util;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._ProjectGama.Scripts.Mono
{
    /// <summary>
    /// handles dynamic GUI messages, images, etc.
    /// </summary>
    public class GamespaceCanvas : MonoBehaviour
    {
        public int resourceInfoMaxObjects = 5;
        public float resourceInfoInterval = 0.25f;
        public float resourceInfoLifetime = 1.5f;
        
        public GameObject resourceInfoGo;
        public GameObject screenMessageGo;

        private int activeMessagesCount;
        private List<ResourceInfoMessage> activeResourceInfoMessages = new List<ResourceInfoMessage>();
        public Queue<ResourceInfoMessage> resourceInfoQueue = new Queue<ResourceInfoMessage>();
        private float nextShowResourceInfoTime;
        private List<ResourceInfoMessage> toRemoveList = new List<ResourceInfoMessage>();

        public GUIStyle style; // TODO different colors - different style objects
        public List<GamespaceCanvasMessage> messages = new List<GamespaceCanvasMessage>();

        private TextMeshProUGUI screenMessageText;

        public void Awake()
        {
            screenMessageGo = this.transform.Find("ScreenNotification").gameObject;
            screenMessageText = screenMessageGo.GetComponentInChildren<TextMeshProUGUI>();
        }

        public void Start()
        {
            resourceInfoGo.SetActive(false);
            screenMessageGo.SetActive(false);
        }

        public void Update()
        {
            if (resourceInfoQueue.Count > 0 && activeMessagesCount <= resourceInfoMaxObjects && nextShowResourceInfoTime < Time.unscaledTime)
            {
                var item = resourceInfoQueue.Dequeue();

                nextShowResourceInfoTime = Time.unscaledTime + resourceInfoInterval;

                SpawnSpentInfo(item);
            }

            foreach (var kp in activeResourceInfoMessages)
            {
                var delta = kp.deleteTime - Time.unscaledTime;

                if (delta < 0)
                {
                    toRemoveList.Add(kp);
                    Destroy(kp.go);
                    activeMessagesCount--;
                    nextShowResourceInfoTime = 0;
                }
                else
                {
                    kp.image.color = new Color(kp.image.color.r, kp.image.color.g, kp.image.color.b, delta);
                    kp.text.color = new Color(kp.text.color.r, kp.text.color.g, kp.text.color.b, delta);
                    (kp.go.transform as RectTransform).localPosition += new Vector3(0, -Time.unscaledDeltaTime * 80 * delta, 0);
                }
            }
        }

        public void OnGUI()
        {
            if (this.toRemoveList.Any())
            {
                foreach (var message in this.toRemoveList)
                {
                    activeResourceInfoMessages.Remove(message);
                }
                toRemoveList.Clear();
            }

            if (messages.Count == 0) return;

            // The phone profile scales IMGUI text like the canvases; positions below are divided back into GUI units.
            var guiScale = UiProfile.Scale;
            var previousMatrix = GUI.matrix;
            GUI.matrix = Matrix4x4.Scale(new Vector3(guiScale, guiScale, 1));

            List<GamespaceCanvasMessage> toRemove = new List<GamespaceCanvasMessage>();

            foreach (GamespaceCanvasMessage message in messages)
            {
                if (IsExpired(message))
                {
                    toRemove.Add(message);
                }
                else if (message.Start > Time.unscaledTime)
                {
                    continue;
                }
                else 
                {
                    if (message.MessageType == GamespaceCanvasMessageType.SingleScreenMessage)
                    {
                        ToggleScreenMessage(true, message.Message, message.TextColor);
                    }
                    else
                    {
                        var position = Camera.main.WorldToScreenPoint(message.Location);

                        var maxMove = message.FloatUp ? 100f : 0f;

                        var lived = (Time.unscaledTime - message.Created) / message.Lifetime;

                        position += Vector3.up * lived * maxMove;

                        var textSize = GUI.skin.label.CalcSize(new GUIContent(message.Message));
                        var rect = new Rect(position.x / guiScale, (Screen.height - position.y) / guiScale, textSize.x, textSize.y);

                        //TODO add fading
                        //var style = new GUIStyle();
                        //style.normal.textColor = new Color(style.normal.textColor.r, style.normal.textColor.g, style.normal.textColor.b, 256 - (256 * lived));
                        //Debug.Log(256 - (256 * lived));

                        GUI.Label(rect, message.Message, style);
                    }
                }
            }

            foreach (var msg in toRemove)
            {
                messages.Remove(msg);
                
                if (msg.MessageType == GamespaceCanvasMessageType.SingleScreenMessage)
                {
                    ToggleScreenMessage(false);
                }
            }

            GUI.matrix = previousMatrix;
        }

        /// <summary>
        /// displays UI message on the specific world position
        /// </summary>
        /// <param name="position"></param>
        /// <param name="msg">text to display</param>
        /// <param name="lifetime">how long will message be there</param>
        /// <param name="floatUp">message will float up after creation</param>
        /// <param name="startTime">0 or Time value when the message will be displayed</param>
        public void AddMessage(Vector3 position, string msg, float lifetime, bool floatUp=true, float startTime=0f)
        {
            messages.Add(new GamespaceCanvasMessage
            {
                Lifetime = lifetime,
                Location = position,
                Message = msg,
                Created = Time.unscaledTime + startTime,
                FloatUp = floatUp,
                Start = Time.unscaledTime + startTime,
                MessageType = GamespaceCanvasMessageType.GamespaceMessage,
            });
        }
        
        public void AddSingleScreenMessage(Vector3 position, string msg, float lifetime, bool floatUp=false, float startTime=0f, Color textColor=default)
        {
            messages.Add(new GamespaceCanvasMessage
            {
                Lifetime = lifetime,
                Location = position,
                Message = msg,
                Created = Time.unscaledTime + startTime,
                FloatUp = floatUp,
                Start = Time.unscaledTime + startTime,
                MessageType = GamespaceCanvasMessageType.SingleScreenMessage,
                TextColor = textColor
            });
        }
        
        private void ToggleScreenMessage(bool toggle, string message="", Color color=default)
        {
            screenMessageGo.SetActive(toggle);
            if (toggle)
            {
                screenMessageText.text = message;
                screenMessageText.color = color;
            }
        }

        /// <summary>
        /// display UI info about resources change (received resources or spent resources)
        /// </summary>
        public void AddResourceInfoMessage(GameResource resource, int ammount)
        {
            resourceInfoQueue.Enqueue(new ResourceInfoMessage()
            {
                ammount = ammount,
                resource = resource
            });
        }

        /// <summary>
        /// display UI info about resources change (generic info like 'Not enought resources')
        /// </summary>
        /// <param name="message">text to display</param>
        /// <param name="msgPositive">if true, message is green. Otherwise message is red.</param>
        public void AddResourceMessage(string message, bool msgPositive)
        {
            resourceInfoQueue.Enqueue(new ResourceInfoMessage()
            {
                message = message,
                messagePositive = msgPositive
            });
        }

        private void SpawnSpentInfo(ResourceInfoMessage msg)
        {
            var go = Instantiate(resourceInfoGo, resourceInfoGo.transform.parent);
            var image = go.GetChildrenComponent<Image>()[0];

            msg.deleteTime = Time.unscaledTime + resourceInfoLifetime;
            var text = go.GetChildrenComponent<TextMeshProUGUI>()[0];

            if (msg.message != null)
            {
                text.text = msg.message;
                image.gameObject.SetActive(false);

                if (msg.messagePositive)
                {
                    text.color = new Color(0, 1, 0, 0.8f);
                }
                else
                {
                    text.color = new Color(1, 0, 0, 0.8f);
                }
            }
            else
            {
                if (msg.ammount > 0)
                {
                    text.text = $"+{msg.ammount} {msg.resource.GetResourceUiName().ToLower()}";
                    text.color = new Color(0, 1, 0, 0.8f);
                }
                else
                {
                    text.text = $"{msg.ammount} {msg.resource.GetResourceUiName().ToLower()}";
                    text.color = new Color(1, 0, 0, 0.8f);
                }

                image.sprite = msg.resource.GetResourceIcon();
            }

            msg.image = image;
            msg.go = go;
            msg.text = text;

            go.SetActive(true);

            activeResourceInfoMessages.Add(msg);
            activeMessagesCount++;
        }

        private bool IsExpired(GamespaceCanvasMessage msg)
        {
            return msg.Created + msg.Lifetime < Time.unscaledTime;
        }
    }
}
