using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Util;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Debug = UnityEngine.Debug;

namespace Assets.Scenes.Scripts.Mono
{
    /// <summary>
    /// GUI messages etc
    /// </summary>
    public class GamespaceCanvas : MonoBehaviour
    {
        public int spentInfoMaxObjects = 10;
        public float spentMessageInterval = 0.7f;
        public float spentInfoLifetime = 1.5f;
        public GameObject spentInfoGo;

        private int activeMessagesCount;
        private List<SpentInfoMessage> activeMessages = new List<SpentInfoMessage>();
        public Queue<SpentInfoMessage> spentInfoQueue = new Queue<SpentInfoMessage>();
        private float nextShowSpentMessage;

        public GameObject text;

        public GUIStyle style; // TODO different colors - different style objects

        public List<GamespaceCanvasMessage> messages = new List<GamespaceCanvasMessage>();

        public GameObject unitInfoPanelTemplate;
        public TextMeshProUGUI unitInfoPanelTitle;
        public TextMeshProUGUI unitInfoPanelText;

        public void Awake()
        {

        }

        public void Start()
        {
            spentInfoGo.SetActive(false);
            StartCoroutine(ObjectSelector());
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
            spentInfoQueue.Enqueue(new SpentInfoMessage()
            {
                ammount = ammount,
                resource = resource
            });
        }

        public void AddResourceMessage(string msg, bool msgPositive)
        {
            spentInfoQueue.Enqueue(new SpentInfoMessage()
            {
                message = msg,
                messagePositive = msgPositive
            });
        }

        private bool panelShown = false;
        private Entity panelShownForEntity = null;

        private void DisplayInfoPanel(Entity entity)
        {
            if (panelShownForEntity != entity && panelShown)
            {
                HideInfoPanel();
            }

            var title = entity.GetInfoPanelTitle();
            if (title == null)
            {
                return;
            }
            var description = entity.GetInfoPanelStatsDescription();

            unitInfoPanelTitle.text = title;
            unitInfoPanelText.text = description;

            if (panelShownForEntity != entity)
            {
                unitInfoPanelTemplate.SetActive(true);
                //unitInfoPanelTemplate.GetComponent<RectTransform>().position = Input.mousePosition;
            }
            unitInfoPanelTemplate.GetComponent<RectTransform>().position = Camera.main.WorldToScreenPoint(entity.GetPosition() + new Vector3(0, entity.transform.localScale.y / 2f, 0));

            panelShownForEntity = entity;
            panelShown = true;
        }

        private void HideInfoPanel()
        {
            unitInfoPanelTemplate.SetActive(false);
            panelShown = false;
            panelShownForEntity = null;
        }

        public IEnumerator ObjectSelector()
        {
            while (true)
            { 
                if (!panelShown)
                {
                    yield return new WaitForSeconds(0.5f);
                }
                else
                {
                    yield return 0;
                }

                if (!Gamesystem.Instance.MouseOverUi())
                {
                    var hitInfo = Utils.GetObjectsAtPosition(Camera.main.ScreenToWorldPoint(Input.mousePosition), .2f);
                    if (hitInfo.Any())
                    {
                        for (int i = 0; i < hitInfo.Length; i++)
                        {
                            var entity = hitInfo[i].gameObject.GetEntity();

                            if (entity != null && entity.GetInfoPanelTitle() != null)
                            {
                                DisplayInfoPanel(entity);
                                break;
                            }
                            else
                            {
                                HideInfoPanel();
                            }
                        }
                        
                    }
                    else
                    {
                        HideInfoPanel();
                    }
                }
            }
        }

        private void SpawnSpentInfo(SpentInfoMessage msg)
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

        private List<SpentInfoMessage> toRemoveList = new List<SpentInfoMessage>();

        protected void Update()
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

        protected void OnGUI()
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
        public float Start { get; set; }
        //public GameObject Object { get; set; }
    }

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
