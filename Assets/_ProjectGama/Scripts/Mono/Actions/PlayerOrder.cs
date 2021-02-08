using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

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
        /// <summary>
        /// default label for this action/order
        /// </summary>
        public string defaultLabel;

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
        public Func<Character, Sprite> iconFunc;

        /// <summary>
        /// function to return a label for this order from a character
        /// </summary>
        public Func<Character, string> getLabelFunc;

        /// <summary>
        /// function to do something when this order is trigered by player on a selection of Characters.
        /// Second parameter - int - is the 'value' from getValue func
        /// </summary>
        public Action<List<Character>, int> onClick;

        /// <summary>
        /// get 'value' of the order. Used to keep state and is passed to 'onClick' method.
        /// </summary>
        public Func<Character, int> getValue;

        /// <summary>
        /// current order value
        /// </summary>
        public Int32 value;

        /// <summary>
        /// default icon for this order
        /// </summary>
        public Sprite icon;

        /// <summary>
        /// reference to the UI button gameobject
        /// </summary>
        public GameObject buttonGameobject;

        /// <summary>
        /// reference to UI text object
        /// </summary>
        public TextMeshProUGUI text;

        /// <summary>
        /// reference to UI image object
        /// </summary>
        public Image image;
    }
}
