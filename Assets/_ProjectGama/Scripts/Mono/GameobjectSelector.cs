using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;
using DarkTonic.MasterAudio;
using Sirenix.Utilities;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._ProjectGama.Scripts.Mono
{
    /// <summary>
    /// Manages selection via Drag n drop and updates available orders (eg. Move, Stop, Guard,...) based on selection
    /// </summary>
    public class GameobjectSelector : MonoBehaviour
    {
        public static GameobjectSelector Instance;

        public GameObject ordersPanel;
        public GameObject orderItem;

        public bool isSelectingZombies = false;

        public Canvas canvas;
        public Image selectionBox;
        public KeyCode copyKey = KeyCode.LeftControl;
     
        private Vector3 startScreenPos;
        private RectTransform rt;
        private bool isSelecting;

        private Dictionary<Type, List<CharacterAction>> actionsPerObjectType = new Dictionary<Type, List<CharacterAction>>();
        private bool redrawSelected = false;
        private List<CharacterAction> previousActions;

        private float nextSelectedUpdate;
        private float selectedUpdateInterval = .5f;

        public void Awake()
        {
            Instance = this;

            if (canvas == null)
                canvas = FindObjectOfType<Canvas>();
     
            if (selectionBox != null)
            {
                //We need to reset anchors and pivot to ensure proper positioning
                rt = selectionBox.GetComponent<RectTransform>();
                rt.pivot = Vector2.one * .5f;
                rt.anchorMin = Vector2.one * .5f;
                rt.anchorMax = Vector2.one * .5f;
                selectionBox.gameObject.SetActive(false);
            }

            BuildActionPanel(typeof(Soldier), Soldier.GetActions());
            BuildActionPanel(typeof(Worker), Worker.GetActions());

            orderItem.SetActive(false);
            ordersPanel.SetActive(false);
        }

        public void Update()
        {
            if (Gamesystem.Instance.MouseOverUi() && !redrawSelected)
            {
                return;
            }

            if (Gamesystem.Instance.MapEditor.IsEnabled())
            {
                return;
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                ClearSelected();
            }

            if (Input.GetMouseButtonDown(0))
            {
                var colliders = Physics2D.OverlapCircleAll(Camera.main.ScreenToWorldPoint(Input.mousePosition), 0.1f, ~(1 << Utils.TRIGGER_TRAP_LAYER));
                if(colliders.Length > 0)
                {
                    var hitInfo = colliders.First();
                    //We check if we clicked on an object with a Selectable component
                    Character s = hitInfo.GetComponentInParent<Character>();
                    if (s != null)
                    {
                        foreach (Character ch in GetSelectables())
                        {
                            if (s == ch)
                            {
                                //While holding the copyKey, we can add and remove objects from our selection
                                if (Input.GetKey(copyKey))
                                {
                                    //Toggle the selection
                                    UpdateSelection(s, !s.IsSelectedByPlayer);

                                    s.PlayOnSelectedSound();
                                }
                                else
                                {
                                    //If the copyKey was not held, we clear our current selection and select only this unit
                                    ClearSelected();
                                    UpdateSelection(s, true);

                                    s.PlayOnSelectedSound();
                                }

                                break;
                            }
                        }

                        OnSelectionChange(GetSelected());
     
                        //If we clicked on a Selectable, we don't want to enable our SelectionBox
                        return;
                    }
                }
     
                if (selectionBox == null)
                    return;

                //Storing these variables for the selectionBox
                startScreenPos = Input.mousePosition;
                isSelecting = true;
            }
     
            //If we never set the selectionBox variable in the inspector, we are simply not able to drag the selectionBox to easily select multiple objects. 'Regular' selection should still work
            if (selectionBox == null)
                return;
     
            //We finished our selection box when the key is released
            if (Input.GetMouseButtonUp(0))
            {
                isSelecting = false;
            }
     
            selectionBox.gameObject.SetActive(isSelecting);
     
            if (isSelecting)
            {
                Bounds b = new Bounds();
                //The center of the bounds is inbetween startpos and current pos
                b.center = Vector3.Lerp(startScreenPos, Input.mousePosition, 0.5f);
                //We make the size absolute (negative bounds don't contain anything)
                b.size = new Vector3(Mathf.Abs(startScreenPos.x - Input.mousePosition.x),
                    Mathf.Abs(startScreenPos.y - Input.mousePosition.y),
                    0);
     
                //To display our selectionbox image in the same place as our bounds
                rt.position = b.center;
                rt.sizeDelta = canvas.transform.InverseTransformVector(b.size);

                var selected = new List<Character>();

                Character toPlaySound = null;
                var selectingCount = 0;
     
                //Looping through all the selectables in our world (automatically added/removed through the Selectable OnEnable/OnDisable)
                foreach (Character selectable in GetSelectables())
                {
                    //If the screenPosition of the worldobject is within our selection bounds, we can add it to our selection
                    Vector3 screenPos = Camera.main.WorldToScreenPoint(selectable.transform.position);
                    screenPos.z = 0;
                    var isSelected = (b.Contains(screenPos));
                    UpdateSelection(selectable, isSelected);

                    if (isSelected)
                    {
                        toPlaySound = selectable;
                        selectingCount++;
                        selected.Add(selectable);
                    }
                }

                if (toPlaySound != null && selectingCount == 1)
                {
                    toPlaySound.PlayOnSelectedSound();
                }

                //TODO jen kdyz se zmeni vyber ?
                OnSelectionChange(selected);
            }
            else
            {
                if (!redrawSelected)
                {
                    if (Time.time > nextSelectedUpdate)
                    {
                        nextSelectedUpdate = Time.time + selectedUpdateInterval;
                        redrawSelected = true;
                    }
                }

                if (redrawSelected)
                {
                    OnSelectionChange(GetSelected());
                    redrawSelected = false;
                }
            }
        }

        /// <summary>
        /// Add or remove a Selectable from our selection
        /// </summary>
        /// <param name="s"></param>
        /// <param name="value"></param>
        public void UpdateSelection(Character s, bool value)
        {
            if (!s.CanBeSelectedByPlayer()) return;

            if (s.IsSelectedByPlayer != value)
            {
                s.IsSelectedByPlayer = value;
            }
        }

        /// <summary>
        /// returns entities that can be selected
        /// </summary>
        public IEnumerable GetSelectables()
        {
            if (isSelectingZombies)
            {
                return GameobjectHolder.Instance.zombies;
            }
            else
            {
                return GameobjectHolder.Instance.players;
            }
        }
     
        /// <summary>
        /// Returns all Selectable objects with isSelected set to true
        /// </summary>
        public List<Character> GetSelected()
        {
            if (isSelectingZombies)
            {
                return new List<Character>(GameobjectHolder.Instance.zombies.Where(x => x.IsSelectedByPlayer));
            }
            else
            {
                return new List<Character>(GameobjectHolder.Instance.players.Where(x => x.IsSelectedByPlayer));
            }
        }
     
        /// <summary>
        /// Clears the full selection
        /// </summary>
        public void ClearSelected()
        {
            GameobjectHolder.Instance.players.ForEach(x => x.IsSelectedByPlayer = false);
        }

        private void BuildActionPanel(Type t, List<CharacterAction> actions)
        {
            foreach (CharacterAction action in actions)
            {
                var actionUiItem = Instantiate(orderItem, ordersPanel.GetComponent<RectTransform>());
                action.buttonGameobject = actionUiItem;
                var text = actionUiItem.GetComponentInChildren<TextMeshProUGUI>();
                text.text = action.defaultLabel;
                action.text = text;

                var button = actionUiItem.GetComponent<Button>();
                button.onClick.AddListener(() =>
                {
                    MasterAudio.PlaySoundAndForget(Gamesystem.Instance.genericOrderSoundEffect);

                    action.onClick(this.GetSelected(), action.value);
                    redrawSelected = true;
                });

                if (action.icon != null)
                {
                    var sprite = action.icon;

                    var image = actionUiItem.GetChildrenWithName("Icon").First().GetComponent<Image>();

                    image.overrideSprite = sprite;

                    action.image = image;
                }

                actionUiItem.SetActive(false);
            }

            actionsPerObjectType.Add(t, actions);
        }

        private void OnSelectionChange(List<Character> selected)
        {
            var actions = new List<CharacterAction>();

            foreach (var type in selected.GroupBy(b => b.GetType()))
            {
                var availableActions = actionsPerObjectType.Where(t => type.Key == t.Key || t.Key.IsSubclassOf(type.Key));
                foreach (KeyValuePair<Type, List<CharacterAction>> a in availableActions)
                {
                    foreach (CharacterAction action in a.Value)
                    {
                        var selectedChar = selected.First(t => t.GetType() == type.Key);

                        if (action.getLabelFunc != null)
                        {
                            string val = action.getLabelFunc(selectedChar);
                            if (selected.Where(t => t.GetType() == type.Key).All(s => action.getLabelFunc(s) == val))
                            {
                                action.shownLabel = val;
                            }
                            else
                            {
                                action.shownLabel = action.defaultLabel;
                            }
                        }
                        else
                        {
                            action.shownLabel = action.defaultLabel;
                        }

                        action.text.text = action.shownLabel;

                        if (action.iconFunc != null)
                        {
                            var icon = action.iconFunc(selectedChar);

                            if (selected.Where(t => t.GetType() == type.Key)
                                .All(s => action.iconFunc(s) == icon))
                            {
                                action.shownIcon = icon;
                            }
                            else
                            {
                                action.shownIcon = action.icon;
                            }

                            var sprite = action.shownIcon;
                            action.image.overrideSprite = sprite;
                        }


                        if (action.getValue != null)
                        {
                            int val = action.getValue(selectedChar);
                            if (selected.Where(t => t.GetType() == type.Key).All(s => action.getValue(s) == val))
                            {
                                action.value = val;
                            }
                            else
                            {
                                action.value = 0;
                            }
                        }
                        else
                        {
                            action.value = 0;
                        }

                        actions.Add(action);
                    }
                }
            }

            if (actions.Any())
            {
                if (previousActions != null)
                {
                    foreach (CharacterAction action in previousActions)
                    {
                        action.buttonGameobject.SetActive(false);
                    }
                }

                previousActions = actions;

                foreach (CharacterAction action in actions)
                {
                    action.buttonGameobject.SetActive(true);
                }

                ordersPanel.SetActive(true);
            }
            else
            {
                if (previousActions != null)
                {
                    foreach (CharacterAction action in previousActions)
                    {
                        action.buttonGameobject.SetActive(false);
                    }
                }

                previousActions = null;

                ordersPanel.SetActive(false);
            }
        }
    }
}
