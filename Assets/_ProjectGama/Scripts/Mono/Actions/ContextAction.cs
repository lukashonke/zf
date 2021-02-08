using System;
using Assets._ProjectGama.Scripts.Mono.Entities;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Actions
{
    /// <summary>
    /// returns action that can be done on an Entity.
    /// Used from right-clicking entities and clicking at the context action button. 
    /// </summary>
    public class ContextAction
    {
        /// <summary>
        /// UI label for the action
        /// </summary>
        public string Label;

        /// <summary>
        /// what happens if this action is clicked
        /// </summary>
        public Action<Entity> Action;

        /// <summary>
        /// true to close context menu after this context action was selected
        /// </summary>
        public bool closeInfoWindowAfterClick;

        /// <summary>
        /// UI icon of this context action
        /// </summary>
        public Sprite Icon;
    }


    public enum ContextActionPlacement
    {
        Secondary
    }
}