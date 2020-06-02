using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Traps;
using Assets.Scenes.Scripts.Util;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Scenes.Scripts.Mono
{
    public class ContextMenuManager : MonoBehaviour
    {
        public bool enableContextMenus = true;
        public bool menuShown = false;
        public bool mouseInsideUi = false;

        public Rect tooltipRect;

        private List<Entity> selectedEntities = new List<Entity>();
        private Vector3 menuPosition;

        public void OnGUI()
        {
            if (!enableContextMenus || Gamesystem.Instance.GameobjectSelector.GetSelected().Count > 0) return;

            bool noUIcontrolsInUse = EventSystem.current.currentSelectedGameObject == null;
            if (!noUIcontrolsInUse || Time.timeScale == 0f) return;

            if (Input.GetMouseButtonDown(1))
            {
                var pos = Utils.GetMousePosition();

                selectedEntities.Clear();

                var colliders = Physics2D.OverlapCircleAll(pos, 0.1f);

                foreach (Collider2D collider1 in colliders)
                {
                    var entity = collider1.gameObject.GetEntity();
                    if (entity != null)
                    {
                        selectedEntities.Add(entity);
                    }
                }

                menuPosition = Camera.main.WorldToScreenPoint(pos);

                menuShown = true;
            }

            if (menuShown && selectedEntities.Any())
            {
                tooltipRect = new Rect(menuPosition.x, Screen.height - menuPosition.y, 128, 300);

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
            }

            /*if(Input.GetMouseButtonDown(0) && !mouseInsideUi)
            {
                selectedEntities.Clear();

                menuShown = false;
            }*/
        }

        public void OnActionClicked()
        {
            menuShown = false;
        }
    }
}
