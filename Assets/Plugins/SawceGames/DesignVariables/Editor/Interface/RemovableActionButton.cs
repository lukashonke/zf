using System;
using UnityEngine;

namespace SawceGames.DesignVariables.Interface
{
    public class RemovableActionButton
    {
        public Action ButtonAction { get; }

        public Action RemoveAction { get; }
        
        public GUIContent ButtonContent { get; }

        public RemovableActionButton(string title, string tooltip, Action action, Action removeAction = null) :
            this(new GUIContent(title, tooltip), action, removeAction) { }
        
        public RemovableActionButton(GUIContent title, Action action, Action removeAction = null)
        {
            ButtonContent = title;
            ButtonAction = action;
            RemoveAction = removeAction;
        }
    }
}