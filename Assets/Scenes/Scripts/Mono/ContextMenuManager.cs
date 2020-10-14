using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Structures;
using Assets.Scenes.Scripts.Mono.Entities.Traps;
using Assets.Scenes.Scripts.Util;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Scenes.Scripts.Mono
{
    public class ContextMenuManager : MonoBehaviour
    {
        public bool enableContextMenus = true;
        public bool menuShown = false;
        public bool mouseInsideUi = false;

        public Rect tooltipRect;

        private List<Entity> selectedEntitiesViaRightClick = new List<Entity>();
        private Entity hoverSelected;

        private Entity entityInfoOpen;

        private Vector3 menuPosition;

        public bool tooltipNeedsRebuild = false;

        public void Start()
        {
            StartCoroutine(HoverSelector());
        }

        public void CloseOpenObjectContextMenu()
        {
            if (menuShown)
            {
                var go = Gamesystem.Instance.MapEditor.entityClickInfo;
                go.SetActive(false);

                if (this.entityInfoOpen != null)
                {
                    this.entityInfoOpen.OnEntityInfoOpen(false);
                }

                this.entityInfoOpen = null;
            }
        }

        public void Update()
        {
            if (tooltipNeedsRebuild) // ugly workaround for UI bug in unity where layout is not refreshed after adding new items to it
            {
                var go = Gamesystem.Instance.MapEditor.entityClickInfo;

                /*var panelGo = go.GetChildByNameRecursively("ItemUpgradesPanel");

                var layout = panelGo.GetComponent<VerticalLayoutGroup>();
                layout.enabled = false;
    
                var fitter = panelGo.GetComponent<ContentSizeFitter>();

                fitter.enabled = false;
                Canvas.ForceUpdateCanvases();
                layout.SetLayoutVertical();
                fitter.enabled = true;

                layout.enabled = true;*/

                tooltipNeedsRebuild = false;
                go.SetActive(true);
            }

            if (Gamesystem.Instance.MapEditor.entityClickInfo.IsActive())
            {
                var rect = Gamesystem.Instance.MapEditor.entityClickInfo.GetComponent<RectTransform>();

                rect.position = Camera.main.WorldToScreenPoint(menuPosition);
            }

            if (!enableContextMenus) return;

            bool noUIcontrolsInUse = EventSystem.current?.currentSelectedGameObject == null;
            if (!noUIcontrolsInUse || Time.timeScale == 0f) return;

            if (Gamesystem.Instance.MapEditor.IsEnabled()) return;

            if (Input.GetMouseButtonDown(1))
            {
                var pos = Utils.GetMousePosition();

                selectedEntitiesViaRightClick.Clear();

                var colliders = Physics2D.OverlapCircleAll(pos, 0.1f);

                foreach (Collider2D collider1 in colliders)
                {
                    var entity = collider1.gameObject.GetEntity();
                    if (entity != null && entity.GetInfoPanelTitle() != null)
                    {
                        selectedEntitiesViaRightClick.Add(entity);
                    }
                }

                if (selectedEntitiesViaRightClick.Any())
                {
                    var selectedCount = Gamesystem.Instance.GameobjectSelector.GetSelected().Count;
                    if (selectedCount == 0 || (selectedCount == 1 && Gamesystem.Instance.GameobjectSelector.GetSelected()[0] == selectedEntitiesViaRightClick[0]))
                    {
                        menuPosition = pos;

                        menuShown = true;

                        var infoTabGo = Gamesystem.Instance.MapEditor.entityClickInfo;

                        var entity = selectedEntitiesViaRightClick[0];

                        // draw first entity info
                        entity.FillEntityInfoTab(infoTabGo);

                        this.entityInfoOpen = entity;

                        this.tooltipNeedsRebuild = true;

                        entity.OnEntityInfoOpen(true);

                        var rect = infoTabGo.GetComponent<RectTransform>();

                        rect.position = Camera.main.WorldToScreenPoint(pos);

                        //infoTabGo.SetActive(true);
                    }
                }
            }

            if (menuShown && Input.GetMouseButtonDown(0))
            {
                if (!Gamesystem.Instance.MouseOverUi()) // TODo filter this rect only
                {
                    CloseOpenObjectContextMenu();
                }
            }

            /*if (menuShown && selectedEntities.Any())
            {
                tooltipRect = new Rect(menuPosition.x, Screen.height - menuPosition.y, 300, 400);

                GUILayout.BeginArea(tooltipRect, GUI.skin.box);
                GUILayout.BeginScrollView(Vector2.zero, GUI.skin.box);

                if (GUILayout.Button("Close"))
                {
                    menuShown = false;
                }

                GUILayout.Label("Commands");

                foreach (var entity in selectedEntities)
                {
                    try
                    {
                        entity.DrawContextMenuActions();
                    }
                    catch (Exception e)
                    {
                        // ignore
                    }
                }

                GUILayout.EndScrollView();
                GUILayout.EndArea();

                var pos = Event.current.mousePosition;

                if (tooltipRect.Contains(pos))
                {
                    mouseInsideUi = true;
                }
                else
                {
                    mouseInsideUi = false;
                }
                //GUILayout.EndScrollView();
            }*/

            /*if(Input.GetMouseButtonDown(0) && !mouseInsideUi)
            {
                selectedEntities.Clear();

                menuShown = false;
            }*/
        }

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

                        if (!(e is WoodenWall))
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

        public void OnActionClicked()
        {
            menuShown = false;
        }
    }

    public class ContextAction
    {
        public string Label;
        public Action<Entity> Action;

        public bool closeInfoWindowAfterClick;

        public string IconPath;
    }
}
