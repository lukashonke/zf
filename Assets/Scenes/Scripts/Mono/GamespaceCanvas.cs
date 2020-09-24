using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Util;
using TMPro;
using UnityEngine;
using Debug = UnityEngine.Debug;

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

        public GameObject unitInfoPanelTemplate;
        public TextMeshProUGUI unitInfoPanelTitle;
        public TextMeshProUGUI unitInfoPanelText;

        public void Awake()
        {

        }

        public void Start()
        {
            StartCoroutine(ObjectSelector());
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
