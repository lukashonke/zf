using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Data;
using Newtonsoft.Json;
using Sirenix.Utilities;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Assets._ProjectGama.Scripts.Mono
{
    public class NotificationSystem : MonoBehaviour
    {
        public GameObject notificationWarningTemplate;
        public GameObject notificationTipTemplate;
        public GameObject notificationBuildTemplate;

        [JsonProperty] // TODO save this
        public HashSet<int> shownNotificationIds = new HashSet<int>();

        public HashSet<Message> messages = new HashSet<Message>();

        public void Start()
        {
            notificationWarningTemplate.SetActive(false);
            notificationTipTemplate.SetActive(false);
            notificationBuildTemplate.SetActive(false);

            StartCoroutine(UpdateCoroutine());
        }

        private IEnumerator UpdateCoroutine()
        {
            var waiter = new WaitForSeconds(.5f);
            while (true)
            {
                UpdateMessages();

                yield return waiter;
            }
        }

        private void UpdateMessages()
        {
            bool deleteAny = false;
            foreach (Message message in messages)
            {
                if (message.until <= Time.time)
                {
                    Destroy(message.go);
                    deleteAny = true;
                    continue;
                }
                if (!message.created)
                {
                    GameObject go;

                    switch (message.type)
                    {
                        case MessageType.Warning:
                            go = Instantiate(notificationWarningTemplate, notificationWarningTemplate.transform.parent);
                            break;
                        case MessageType.Info:
                            go = Instantiate(notificationTipTemplate, notificationTipTemplate.transform.parent);
                            go.GetComponentInChildren<Button>().onClick.AddListener(() =>
                            {
                                message.until = 0;
                            });
                            break;
                        case MessageType.Build:
                            go = Instantiate(notificationBuildTemplate, notificationBuildTemplate.transform.parent);
                            go.GetComponentInChildren<Button>().onClick.AddListener(() =>
                            {
                                message.until = 0;
                                if (message.onAbort != null)
                                {
                                    message.onAbort();
                                }
                            });
                            break;
                        default:
                            throw new ArgumentOutOfRangeException();
                    }

                    go.SetActive(true);

                    UpdateTexts(go, message);

                    message.created = true;
                }
            }

            if (deleteAny)
            {
                messages = messages.Where(m => m.until > Time.time).ToHashSet();
            }
        }

        public void RemoveNotification(int id)
        {
            if (messages.Any(m => m.id == id))
            {
                foreach (var message in messages.Where(m => m.id == id))
                {
                    Destroy(message.go);
                }

                messages.RemoveWhere(m => m.id == id);
            }
        }

        private void UpdateTexts(GameObject go, Message message)
        {
            message.go = go;

            foreach (Transform child in go.transform)
            {
                if (child.gameObject.name == "Title")
                {
                    child.gameObject.GetComponent<TextMeshProUGUI>().text = message.title;
                }
                else if (child.gameObject.name == "Text")
                {
                    child.gameObject.GetComponent<TextMeshProUGUI>().text = message.content;
                }
                else if (child.gameObject.name == "Icon")
                {
                    child.gameObject.GetComponent<UnityEngine.UI.Image>().overrideSprite = message.image;
                }
            }

            foreach (TextMeshProUGUI pro in go.GetComponentsInChildren<TextMeshProUGUI>())
            {
                if (pro.gameObject.name == "Title")
                {
                    pro.text = message.title;
                }
                else if (pro.gameObject.name == "Text")
                {
                    pro.text = message.content;
                }
            }
        }

        public void AddNotification(MessageType type, int id, string title, string content, float lifetime, Sprite image, bool canRepeatNotification=false, Action onAbort=null)
        {
            if (shownNotificationIds.Contains(id) && !canRepeatNotification)
            {
                return;
            }

            shownNotificationIds.Add(id);

            var msg = new Message()
            {
                type = type,
                id = id,
                title = title,
                content = content,
                until = Time.time + lifetime,
                lifetime = lifetime,
                image = image,
                onAbort = onAbort
            };

            if (messages.Contains(msg))
            {
                var existing = messages.First(m => m.id == id);

                if (existing.title != title || existing.content != content || existing.image != image)
                {
                    UpdateTexts(existing.go, msg);
                    existing.until = msg.until;
                    return;
                }
                else
                {
                    existing.until = msg.until;
                    return;
                }
            }

            messages.Add(msg);

            UpdateMessages();
        }

        public class Message
        {
            public MessageType type;
            public int id;
            public string title;
            public string content;
            public Sprite image;

            public float lifetime;

            public float until;

            public bool created;
            public GameObject go;

            public Action onAbort;

            protected bool Equals(Message other)
            {
                return id == other.id;
            }

            public override bool Equals(object obj)
            {
                if (ReferenceEquals(null, obj)) return false;
                if (ReferenceEquals(this, obj)) return true;
                if (obj.GetType() != this.GetType()) return false;
                return Equals((Message) obj);
            }

            public override int GetHashCode()
            {
                return id;
            }
        }

        public enum MessageType
        {
            Warning,
            Info,
            Build
        }
    }
}
