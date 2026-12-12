using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Object = System.Object;

namespace Assets._ProjectGama.Scripts.Mono.Actions
{
    /// <summary>
    /// represents an action/order that can be given to a Soldier/Worker by player.
    /// Eg.: Guard, Stop, etc.
    ///
    /// Each order exists ONCE in the game and is represented by ONE static gameobject (performance reasons).
    /// When no soldier/player who can do this order is selected, this order will be hidden in UI. 
    ///
    /// See current usage for more ideas.
    /// </summary>
    public class PlayerOrder
    {
        public int preferedSlotIndex;
        
        /// <summary>
        /// default label for this action/order
        /// </summary>
        public string defaultLabel;

        public string defaultDescription;

        /// <summary>
        /// currently shown label of order on UI (Order can have multiple labels per state - like 'Guard' / 'Stop Guarding')
        /// </summary>
        public string shownLabel;

        /// <summary>
        /// currently shown icon on UI (Order can have multiple icons per state - like Guard / Stop Guarding has a different icon)
        /// </summary>
        public Sprite shownIcon;
        
        /// <summary>
        /// function to return a sprite for this order from a character
        /// </summary>
        public Func<Entity, Sprite> iconFunc;

        /// <summary>
        /// function to return a label for this order from a character
        /// </summary>
        public Func<Entity, string> getLabelFunc;

        /// <summary>
        /// function to do something when this order is trigered by player on a selection of Characters.
        /// Second parameter - int - is the 'value' from getValue func
        /// </summary>
        public Action<List<Entity>, int> onClick;

        /// <summary>
        /// get 'value' of the order. Used to keep state and is passed to 'onClick' method.
        /// </summary>
        public Func<Entity, int> getValue;

        /// <summary>
        /// current order value
        /// </summary>
        public Int32 value;

        /// <summary>
        /// default icon for this order
        /// </summary>
        public Sprite icon;

        public bool isBeingDisplayed;

        public GameobjectSelector.UnitActionPlaceholder actionPlaceholder;

        public virtual void OnSelect(List<Entity> selectedEntities, int value)
        {
            onClick(selectedEntities.Where(s =>
            {
                if (s is Player player)
                {
                    return player.CanBeControlledByPlayer();
                }

                return true;
            }).ToList(), value);
        }

        public virtual void OnPointerEnter()
        {
            actionPlaceholder.tooltip.SetActive(true);
        }

        public virtual void OnPointerExit()
        {
            actionPlaceholder.tooltip.SetActive(false);
        }

        public virtual void Activate()
        {
            actionPlaceholder.buttonGameobject.SetActive(true);
            // The selection is redrawn every half second; an order already shown keeps the tooltip the pointer (or a
            // finger holding it) opened.
            if (!isBeingDisplayed) actionPlaceholder.tooltip.SetActive(false);
            actionPlaceholder.time.enabled = false;
            isBeingDisplayed = true;

            OnActivated();

            /*if (!(this is PlayerBuyOrder))
            {
                actionPlaceholder.lockGameobject.SetActive(false);
                actionPlaceholder.button.enabled = true;
            }*/
        }

        public virtual void OnActivated()
        {
        }

        public virtual void Deactivate()
        {
            actionPlaceholder.buttonGameobject.SetActive(false);
            actionPlaceholder.tooltip.SetActive(false);
            actionPlaceholder.time.enabled = false;
            isBeingDisplayed = false;
            
            /*if (!(this is PlayerBuyOrder))
            {
                actionPlaceholder.lockGameobject.SetActive(false);
                actionPlaceholder.button.enabled = true;
            } */       
        }

        public virtual bool IsVisible(List<Entity> selectedEntities)
        {
            return true;
        }

        public virtual bool IsClickable(List<Entity> selectedEntities)
        {
            return true;
        }
    }
}
