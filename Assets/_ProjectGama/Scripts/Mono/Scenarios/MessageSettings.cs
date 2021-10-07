using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Scriptable;
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono.Scenarios
{
    public class MessageSettings : SerializedMonoBehaviour
    {
        [JsonProperty] [TabGroup("Messages")] [Title("Messages")]
        public List<Message> messages = new List<Message>();

        private List<Message> messagesCopy;

        public void Start()
        {
            messagesCopy = messages.OrderBy(m => m.showAfterSec).ToList();
        }

        private int index = 0;

        public void Update()
        {
            if (index >= messagesCopy.Count) return;
            
            if (messagesCopy[index].showAfterSec <= Time.time)
            {
                ShowMessage(messagesCopy[index]);
                index++;
            }
        }

        private void ShowMessage(Message message)
        {
            message.guid = Guid.NewGuid();
            
            switch (message.type)
            {
                case MessageType.ScreenMessage:
                    Gamesystem.Instance.GamespaceCanvas.AddSingleScreenMessage(Vector3.zero, message.text, message.showDuration, false, 0f, message.textColor);
                    break;
                case MessageType.Notification:
                    Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Generic, message.guid.ToString().GetHashCode(), message.title, message.text, message.showDuration, message.icon, false, null, message.notificationHeight, message.titleColor, message.textColor, message.bgColor, message.closable);
                    break;
                case MessageType.NotificationBuild:
                    Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Build, message.guid.ToString().GetHashCode(), message.title, message.text, message.showDuration, message.icon);
                    break;
                case MessageType.NotificationInfo:
                    Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Info, message.guid.ToString().GetHashCode(), message.title, message.text, message.showDuration, message.icon);
                    break;
                case MessageType.NotificationWarning:
                    Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Warning, message.guid.ToString().GetHashCode(), message.title, message.text, message.showDuration, message.icon);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }

    [Serializable]
    public class Message
    {
        [HideIf("type", MessageType.ScreenMessage)]
        public string title;
        
        [Multiline(3)]
        public string text;
        
        [MinValue(0)]
        public float showAfterSec;

        [MinValue(0)]
        public float showDuration;

        public MessageType type;
        
        [ShowIf("type", MessageType.Notification)]
        public Color titleColor = new Color(0.8392157f, 0.8392157f, 0.8392157f, 1f);

        public Color textColor = new Color(0.8392157f, 0.8392157f, 0.8392157f, 1f);

        [ShowIf("type", MessageType.Notification)]
        public Color bgColor = new Color(0.1415094f, 0.1415094f, 0.1415094f, 1f);

        [ShowIf("type", MessageType.Notification)]
        public float notificationHeight = 64f;

        [HideIf("type", MessageType.ScreenMessage)]
        public Sprite icon;

        [ShowIf("type", MessageType.Notification)]
        public bool closable;

        [HideInInspector] public Guid guid;
    }

    public enum MessageType
    {
        ScreenMessage,
        Notification,
        NotificationBuild,
        NotificationWarning,
        NotificationInfo,
    }
}
