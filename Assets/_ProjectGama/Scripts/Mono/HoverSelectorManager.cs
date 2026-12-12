using System.Collections;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Mono.UI;
using Assets._ProjectGama.Scripts.Util;
using TMPro;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono
{
    /// <summary>
    /// Handles mouse hovering over entities and showing hover info
    /// </summary>
    public class HoverSelectorManager : MonoBehaviour
    {
        public Entity currentlyHoverSelectedEntity;


        private bool unitInfoPanelShown = false;
        private Entity unitInfoPanelShownForEntity = null;

        public GameObject unitInfoPanelTemplate;
        public TextMeshProUGUI unitInfoPanelTitle;
        public TextMeshProUGUI unitInfoPanelText;

        private readonly WaitForSecondsRealtime hoverSelectorWait = new WaitForSecondsRealtime(.10f);
        private readonly WaitForSecondsRealtime objectSelectorWait = new WaitForSecondsRealtime(.5f);

        public void Start()
        {
            StartCoroutine(HoverSelector());
            StartCoroutine(ObjectSelector());
        }

        /// <summary>
        /// runs coroutine which updates mouse hovering over entities.
        /// for every mouse hovered entity, calls Entity.OnHoverSelected(true | false)
        /// </summary>
        private IEnumerator HoverSelector()
        {
            while (true)
            {
                if (!(GamePointer.HoverPosition is Vector3 hover))
                {
                    // A touch player hovers nothing outside a long press.
                    if (currentlyHoverSelectedEntity != null)
                    {
                        currentlyHoverSelectedEntity.OnMouseHovered(false);
                        currentlyHoverSelectedEntity = null;
                    }

                    yield return hoverSelectorWait;
                    continue;
                }

                var pos = Utils.ScreenToWorldPos(hover);
                var colliders = Physics2D.OverlapCircleAll(pos, 0.15f, ~(1 << Utils.TRIGGER_TRAP_LAYER));

                if (colliders.Length > 0)
                {
                    //Debug.Log(colliders.Length);
                    Entity entity = null;

                    foreach (var collider1 in colliders)
                    {
                        var e = collider1.gameObject.GetEntity();

                        if (!(e is Wall) && e != null && !(e is PathBaitTileTrap) && Utils.CheckPosOnSameTileAsMouse(e, pos))
                        {
                            entity = e;
                            break;
                        }
                    }

                    if (currentlyHoverSelectedEntity != entity)
                    {
                        if (currentlyHoverSelectedEntity != null)
                        {
                            currentlyHoverSelectedEntity.OnMouseHovered(false);
                        }

                        this.currentlyHoverSelectedEntity = entity;
                        currentlyHoverSelectedEntity?.OnMouseHovered(true);
                    }
                }
                else
                {
                    if (currentlyHoverSelectedEntity != null)
                    {
                        currentlyHoverSelectedEntity.OnMouseHovered(false);
                        this.currentlyHoverSelectedEntity = null;
                    }
                }

                yield return hoverSelectorWait;
            }
        }

        private Collider2D[] hoverSelectorBuffer = new Collider2D[2048];

        //TODO merge coroutines !

        /// <summary>
        /// TODO very likely this does the same thing as HoverSelector
        /// this method calls method DisplayInfoPanel and HideInfoPanel on mouse hovered objects
        /// </summary>
        public IEnumerator ObjectSelector()
        {
            while (true)
            { 
                if (!unitInfoPanelShown)
                {
                    yield return objectSelectorWait;
                }
                else
                {
                    yield return 0;
                }

                if (!(GamePointer.HoverPosition is Vector3 hover))
                {
                    HideInfoPanel();
                }
                else if (!Gamesystem.Instance.MouseOverUi())
                {
                    var mousePos = Utils.ScreenToWorldPos(hover);
                    var hitInfoCount = Utils.GetObjectsAtPosition(mousePos, hoverSelectorBuffer, .15f);
                    if (hitInfoCount > 0)
                    {
                        for (int i = 0; i < hitInfoCount; i++)
                        {
                            var entity = hoverSelectorBuffer[i].gameObject.GetEntity();

                            if (entity != null && !(entity is PathBaitTileTrap) && entity.GetEntityUiTitle() != null && Utils.CheckPosOnSameTileAsMouse(entity, mousePos))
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

        /// <summary>
        /// shows some text UI panel near the Entity with quick info about the Entity.
        /// there can be only one panel at a time.
        /// </summary>
        private void DisplayInfoPanel(Entity entity)
        {
            if (unitInfoPanelShownForEntity != entity && unitInfoPanelShown)
            {
                HideInfoPanel();
            }

            var title = entity.GetEntityUiTitle();
            if (title == null)
            {
                return;
            }
            var description = entity.GetUiStatsDescription();

            unitInfoPanelTitle.text = title;
            unitInfoPanelText.text = description;

            if (unitInfoPanelShownForEntity != entity)
            {
                unitInfoPanelTemplate.SetActive(true);
                //unitInfoPanelTemplate.GetComponent<RectTransform>().position = Input.mousePosition;
            }
            // The phone HUD shows it in its info slot (PhoneHudLayout), never under the finger.
            if (!UiProfile.IsPhone)
            {
                unitInfoPanelTemplate.GetComponent<RectTransform>().position = Camera.main.WorldToScreenPoint(entity.GetPosition() + new Vector3(0, entity.transform.localScale.y / 2f, 0));
            }

            unitInfoPanelShownForEntity = entity;
            unitInfoPanelShown = true;
        }

        /// <summary>
        /// hides panel shown by DisplayInfoPanel()
        /// </summary>
        private void HideInfoPanel()
        {
            unitInfoPanelTemplate.SetActive(false);
            unitInfoPanelShown = false;
            unitInfoPanelShownForEntity = null;
        }
    }
}
