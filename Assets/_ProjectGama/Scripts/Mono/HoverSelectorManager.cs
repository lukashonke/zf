using System.Collections;
using System.Linq;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Util;
using TMPro;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono
{
    /// <summary>
    /// Handles hovering over entities and showing hover info
    /// </summary>
    public class HoverSelectorManager : MonoBehaviour
    {
        public Entity hoverSelected;

        private bool panelShown = false;
        private Entity panelShownForEntity = null;

        public GameObject unitInfoPanelTemplate;
        public TextMeshProUGUI unitInfoPanelTitle;
        public TextMeshProUGUI unitInfoPanelText;

        public void Start()
        {
            StartCoroutine(HoverSelector());
            StartCoroutine(ObjectSelector());
        }

        /// <summary>
        /// runs coroutine which updates mouse hovering over entities
        /// </summary>
        private IEnumerator HoverSelector()
        {
            while (true)
            {
                var pos = Utils.GetMousePosition();
                var colliders = Physics2D.OverlapCircleAll(pos, 0.1f, ~(1 << Utils.TRIGGER_TRAP_LAYER));

                if (colliders.Length > 0)
                {
                    Entity entity = null;

                    foreach (var collider1 in colliders)
                    {
                        var e = collider1.gameObject.GetEntity();

                        if (!(e is Wall))
                        {
                            entity = e;
                            break;
                        }
                    }

                    if (hoverSelected != entity)
                    {
                        if (hoverSelected != null)
                        {
                            hoverSelected.OnHoverSelected(false);
                        }

                        this.hoverSelected = entity;
                        hoverSelected?.OnHoverSelected(true);
                    }
                }
                else
                {
                    if (hoverSelected != null)
                    {
                        hoverSelected.OnHoverSelected(false);
                        this.hoverSelected = null;
                    }
                }

                yield return new WaitForSeconds(.10f);
            }
        }

        //TODO merge coroutines !

        /// <summary>
        /// TODO very likely this does the same thing as HoverSelector
        /// only calls different methods and triggers displaying info UI near the entity
        /// </summary>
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
    }
}
