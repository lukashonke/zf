using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono.CanvasMessages;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Util;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Debug = UnityEngine.Debug;

namespace Assets.Scenes.Scripts.Mono
{
    /// <summary>
    /// handles dynamic GUI messages, images, etc.
    /// </summary>
    public class GamespaceCanvas : MonoBehaviour
    {
        public int spentInfoMaxObjects = 10;
        public float spentMessageInterval = 0.7f;
        public float spentInfoLifetime = 1.5f;
        public GameObject spentInfoGo;

        private int activeMessagesCount;
        private List<ResourceInfoMessage> activeMessages = new List<ResourceInfoMessage>();
        public Queue<ResourceInfoMessage> spentInfoQueue = new Queue<ResourceInfoMessage>();
        private float nextShowSpentMessage;

        public GameObject text;

        public GUIStyle style; // TODO different colors - different style objects

        public List<GamespaceCanvasMessage> messages = new List<GamespaceCanvasMessage>();

        private List<ResourceInfoMessage> toRemoveList = new List<ResourceInfoMessage>();

        public void Awake()
        {

        }

        public void Start()
        {
            spentInfoGo.SetActive(false);
        }

        public void Update()
        {
            if (spentInfoQueue.Count > 0 && activeMessagesCount <= spentInfoMaxObjects && nextShowSpentMessage < Time.time)
            {
                var item = spentInfoQueue.Dequeue();

                nextShowSpentMessage = Time.time + spentMessageInterval;

                SpawnSpentInfo(item);
            }

            foreach (var kp in activeMessages)
            {
                var delta = kp.deleteTime - Time.time;

                if (delta < 0)
                {
                    toRemoveList.Add(kp);
                    Destroy(kp.go);
                    activeMessagesCount--;
                    nextShowSpentMessage = 0;
                }
                else
                {
                    kp.image.color = new Color(kp.image.color.r, kp.image.color.g, kp.image.color.b, delta);
                    kp.text.color = new Color(kp.text.color.r, kp.text.color.g, kp.text.color.b, delta);
                    (kp.go.transform as RectTransform).localPosition += new Vector3(0, -Time.deltaTime * 80 * delta, 0);
                }
            }
        }

        public void OnGUI()
        {
            if (this.toRemoveList.Any())
            {
                foreach (var message in this.toRemoveList)
                {
                    activeMessages.Remove(message);
                }
                toRemoveList.Clear();
            }

            if (messages.Count == 0) return;

            List<GamespaceCanvasMessage> toRemove = new List<GamespaceCanvasMessage>();

            foreach (GamespaceCanvasMessage message in messages)
            {
                if (IsExpired(message))
                {
                    toRemove.Add(message);
                }
                else if (message.Start > Time.time)
                {
                    continue;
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

        public void AddMessage(Vector3 loc, string msg, float lifetime, bool floatUp=true, float startTime=0f)
        {
            messages.Add(new GamespaceCanvasMessage
            {
                Lifetime = lifetime,
                Location = loc,
                Message = msg,
                Created = Time.time + startTime,
                FloatUp = floatUp,
                Start = Time.time + startTime
            });
        }

        public void AddSpentResource(GameResource resource, int ammount)
        {
            spentInfoQueue.Enqueue(new ResourceInfoMessage()
            {
                ammount = ammount,
                resource = resource
            });
        }

        public void AddResourceMessage(string msg, bool msgPositive)
        {
            spentInfoQueue.Enqueue(new ResourceInfoMessage()
            {
                message = msg,
                messagePositive = msgPositive
            });
        }

        private void SpawnSpentInfo(ResourceInfoMessage msg)
        {
            var go = Instantiate(spentInfoGo, spentInfoGo.transform.parent);
            var image = go.GetChildrenComponent<Image>()[0];

            msg.deleteTime = Time.time + spentInfoLifetime;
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

                image.sprite = Utils.LoadResource<Sprite>(msg.resource.GetResourceIconPath());
            }

            msg.image = image;
            msg.go = go;
            msg.text = text;

            go.SetActive(true);

            activeMessages.Add(msg);
            activeMessagesCount++;
        }

        private bool IsExpired(GamespaceCanvasMessage msg)
        {
            return msg.Created + msg.Lifetime < Time.time;
        }
    }
}
