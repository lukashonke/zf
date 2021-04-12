using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace SawceGames.DesignVariables.Interface
{
    public class ButtonTab
    {
        private readonly List<RemovableActionButton> buttons = new List<RemovableActionButton>();
        private readonly Action repaintAction;
        private Vector2 scrollVector;

        private readonly GUIStyle noMarginPaddingStyle;
        private readonly GUIStyle arrowButtonStyle;
        private readonly GUIStyle buttonStyle;
        private readonly GUIStyle removeButtonStyle;
        private readonly GUIStyle barStyle;
        private readonly GUIStyle buttonBoxStyle;

        private readonly GUIContent removeButtonIcon;

        public Vector2 ScrollMovement { get; set; } = new Vector2(2f, 0);
        
        private Rect cachedVisibleTabRect;
        private Rect cachedContentTabRect;
        
        private Rect lastVisibleTabRect;
        private Rect lastContentTabRect;
        private bool readRects;
        
        public ButtonTab(Action repaintAction, 
            GUIStyle barStyle=null, GUIStyle buttonStyle=null, GUIStyle removeButtonStyle=null,
            GUIStyle buttonBoxStyle=null, GUIStyle arrowButtonStyle=null, GUIContent removeButtonIcon=null) : this(new List<RemovableActionButton>(), 
            repaintAction, barStyle, buttonStyle, removeButtonStyle, buttonBoxStyle, arrowButtonStyle, removeButtonIcon) { }
        
        public ButtonTab(IEnumerable<RemovableActionButton> buttons, Action repaintAction, 
            GUIStyle barStyle=null, GUIStyle buttonStyle=null, GUIStyle removeButtonStyle=null, GUIStyle buttonBoxStyle=null, GUIStyle arrowButtonStyle=null, GUIContent removeButtonIcon=null)
        {
            this.buttons.Clear();
            this.buttons.AddRange(buttons);
            this.repaintAction = repaintAction;
            
            this.barStyle = barStyle ?? new GUIStyle(GUI.skin.box);
            this.removeButtonStyle = removeButtonStyle ?? new GUIStyle(GUI.skin.button);
            this.buttonStyle = buttonStyle ?? new GUIStyle(GUI.skin.button)
            {
                stretchHeight = true
            };
            
            this.arrowButtonStyle = arrowButtonStyle ?? new GUIStyle(GUI.skin.button)
            {
                margin = new RectOffset(0,0,0,0),
                padding = new RectOffset(0,0,0,0),
                stretchHeight = true
            };

            noMarginPaddingStyle = new GUIStyle
            {
                margin = new RectOffset(0,0,0,0),
                padding = new RectOffset(0,0,0,0),
                stretchWidth = false
            };
 
            this.buttonBoxStyle = buttonBoxStyle ?? noMarginPaddingStyle;
            
            this.removeButtonIcon = removeButtonIcon ?? EditorGUIUtility.IconContent(EditorGUIUtility.isProSkin ? "winbtn_win_close" : "d_winbtn_win_close");
        }

        public void Draw()
        {
            if (!buttons.Any())
            {
                return;
            }
            
            using (new GUILayout.HorizontalScope(barStyle))
            {
                if (scrollVector.x > 0)
                {
                    if (GUILayout.RepeatButton(EditorGUIUtility.IconContent("tab_prev"), arrowButtonStyle,
                        GUILayout.ExpandWidth(false)))
                    {
                        scrollVector -= ScrollMovement;
                        repaintAction();
                    }
                }

                scrollVector = GUILayout.BeginScrollView(scrollVector, false, false,
                    GUIStyle.none, GUIStyle.none, noMarginPaddingStyle);

                using (new GUILayout.HorizontalScope(noMarginPaddingStyle))
                {
                    for (var index = buttons.Count - 1; index >= 0; index--)
                    {
                        using (new GUILayout.HorizontalScope(buttonBoxStyle))
                        {
                            RemovableActionButton button = buttons[index];
                            if (GUILayout.Button(button.ButtonContent, buttonStyle, GUILayout.ExpandWidth(false)))
                            {
                                button.ButtonAction?.Invoke();
                            }
                            
                            if (button.RemoveAction != null)
                            {
                                if (GUILayout.Button(removeButtonIcon,
                                    removeButtonStyle,
                                    GUILayout.ExpandWidth(false)))
                                {
                                    button.RemoveAction();
                                }
                            }
                        }
                    }
                }
                
                //This ridiculous fix is to solves the fact that unity calls on gui to calculate stuff and handle input
                //and then it calls to repaint. If the repaint results in a different layout that on the other events
                //the ui breaks. To solve the code caches the rect change and then applies in the next call if it changed.
                //This causes the next layout event to calculate with the correct rect and the respective repaint to use
                //the same rect.
                if (Event.current.type == EventType.Repaint)
                {
                    cachedContentTabRect = GUILayoutUtility.GetLastRect();
                }else if (Math.Abs(cachedContentTabRect.width - lastContentTabRect.width) > float.Epsilon)
                {
                    lastContentTabRect = new Rect(cachedContentTabRect);
                }
                
                GUILayout.EndScrollView();

                if (Event.current.type == EventType.Repaint)
                {
                    cachedVisibleTabRect = GUILayoutUtility.GetLastRect();
                }else if (Math.Abs(cachedVisibleTabRect.width - lastVisibleTabRect.width) > float.Epsilon)
                {
                    lastVisibleTabRect = new Rect(cachedVisibleTabRect);
                }

                if (lastContentTabRect.width > lastVisibleTabRect.width)
                {
                    if (GUILayout.RepeatButton(EditorGUIUtility.IconContent("tab_next"), arrowButtonStyle,
                        GUILayout.ExpandWidth(false)))
                    {
                        repaintAction();
                        scrollVector += ScrollMovement;
                    }
                }
            }
        }
        
        public void AddButton(RemovableActionButton button)
        {
            buttons.Add(button);
        }
        
        public void RemoveButton(RemovableActionButton button)
        {
            buttons.Remove(button);
        }
        
        public void ClearButtons()
        {
            buttons.Clear();
        }
    }
}