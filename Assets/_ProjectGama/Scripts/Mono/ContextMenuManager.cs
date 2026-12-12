using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Util;
using DarkTonic.MasterAudio;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Assets._ProjectGama.Scripts.Common;

namespace Assets._ProjectGama.Scripts.Mono
{
    /// <summary>
    /// handles Context Menu of entities (right click on entities)
    /// </summary>
    public class ContextMenuManager : MonoBehaviour
    {
        public bool enableContextMenus = true;
        public bool menuShown = false;
        public bool mouseInsideUi = false;

        /// <summary>
        /// required ugly workaround for bugs in Unity, where UI layout is not recalculated sometimes if change happens in the same frame
        /// </summary>
        public bool tooltipNeedsRebuild = false;

        private List<Entity> selectedEntitiesViaRightClick = new List<Entity>();
        private Entity entityInfoOpen;

        /// <summary>The entity whose context menu is open, or null.</summary>
        public Entity OpenEntity => menuShown ? entityInfoOpen : null;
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

                //LayoutRebuilder.ForceRebuildLayoutImmediate(go.GetComponent<RectTransform>());
            }

            if (!enableContextMenus) return;

            bool noUIcontrolsInUse = EventSystem.current?.currentSelectedGameObject == null;
            if (!noUIcontrolsInUse || Time.timeScale == 0f) return;

            if (Gamesystem.Instance.MapEditor.IsEnabled()) return;

            // A click on a HUD panel that is no button must not open the menu of what lies under the panel.
            if (GamePointer.Left.WasPressedThisFrame() && !Gamesystem.Instance.MouseOverUi())
            {
                var pos = Utils.GetMousePosition();

                selectedEntitiesViaRightClick.Clear();

                var colliders = Physics2D.OverlapCircleAll(pos, GamePointer.PickRadius(0.1f));

                foreach (Collider2D collider1 in colliders)
                {
                    var entity = collider1.gameObject.GetEntity();
                    if (entity != null && entity.GetEntityUiTitle() != null)
                    {
                        selectedEntitiesViaRightClick.Add(entity);
                    }
                }

                if (GamePointer.Source == PointerSource.Touch)
                {
                    selectedEntitiesViaRightClick.Sort((a, b) => Vector2.Distance(a.GetPosition(), pos).CompareTo(Vector2.Distance(b.GetPosition(), pos)));
                }

                if (selectedEntitiesViaRightClick.Any())
                {
                    var selectedCount = Gamesystem.Instance.GameobjectSelector.GetSelectedCharacters().Count;
                    if (selectedCount == 0 || (selectedCount == 1 && Gamesystem.Instance.GameobjectSelector.GetSelectedCharacters()[0] == selectedEntitiesViaRightClick[0]))
                    {
                        var entity = selectedEntitiesViaRightClick[0];

                        OpenContextMenu(entity, true);

                        //rect.position = Camera.main.WorldToScreenPoint(entity.GetPosition());

                        //infoTabGo.SetActive(true);
                    }
                }
            }

            /*if (menuShown && GamePointer.Left.WasPressedThisFrame())
            {
                if (!Gamesystem.Instance.MouseOverUi()) // TODo filter this rect only
                {
                    CloseOpenObjectContextMenu();
                }
            }*/
        }

        public void OpenContextMenu(Entity entity, bool setAsSelected)
        {
            CloseOpenObjectContextMenu();
                
            menuShown = true;

            var infoTabGo = Gamesystem.Instance.MapEditor.entityClickInfoCache;
                        
            menuPosition = entity.GetPosition();

            // draw first entity info
            entity.FillContextMenuInfoPanel(infoTabGo);

            if (setAsSelected)
            {
                Gamesystem.Instance.GameobjectSelector.SelectSingleEntity(entity);
            }

            MasterAudio.PlaySoundAndForget(Gamesystem.References.contextMenuOpenSoundEffect);

            this.entityInfoOpen = entity;

            this.tooltipNeedsRebuild = true;

            entity.OnEntityContextMenuOpen(true);
        }

        public void CloseOpenObjectContextMenu()
        {
            if (menuShown)
            {
                var go = Gamesystem.Instance.MapEditor.entityClickInfo;
                go.SetActive(false);

                if (this.entityInfoOpen != null)
                {
                    this.entityInfoOpen.OnEntityContextMenuOpen(false);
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
