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
    /// <summary>
    /// handles Context Menu of entities (right click on entities)
    /// </summary>
    public class ContextMenuManager : MonoBehaviour
    {
        public bool enableContextMenus = true;
        public bool menuShown = false;
        public bool mouseInsideUi = false;

        public bool tooltipNeedsRebuild = false;

        private List<Entity> selectedEntitiesViaRightClick = new List<Entity>();
        private Entity entityInfoOpen;
        private Vector3 menuPosition;

        public void Start()
        {
        }

        public void Update()
        {
            if (tooltipNeedsRebuild) // ugly workaround for UI 
            {
                var go = Gamesystem.Instance.MapEditor.entityClickInfo;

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

        public void OnActionClicked()
        {
            menuShown = false;
        }
    }
}
