using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Actions;
using Assets._ProjectGama.Scripts.Mono.Entities;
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
        /// <summary>
        /// player can drag-n-drop to select - he will select players (workers and soldiers)
        /// he can also single-click to select them
        /// or he can single-click to select any structure or trap or other object. Only one can be selected at time and not via drag-n-drop. such entity is assigned to this object.
        /// </summary>
        public Entity singleSelectedEntity;

        public GameObject ordersPanel;
        public GameObject orderItem;

        public bool isSelectingZombies = false;

        public Canvas canvas;
        public Image selectionBox;
        public KeyCode copyKey = KeyCode.LeftControl;
     
        private Vector3 startScreenPos;
        private RectTransform rt;
        private bool isSelecting;

        private Dictionary<Type, List<PlayerOrder>> actionsPerObjectType = new Dictionary<Type, List<PlayerOrder>>();
        private bool redrawSelected = false;
        private List<PlayerOrder> previousActions;

        private float nextSelectedUpdate;
        private float selectedUpdateInterval = .5f;

        private float lastClickTime = 0f;
        private Vector3 lastClickPos;
        private float doubleClickDuration = 0.4f;
        private float doubleClickMaxDistance = 0.4f;

        public void Awake()
        {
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

        private bool IsDragNDropSelecting()
        {
            var dist = Utils.Dist1(Utils.ScreenToWorldPos(startScreenPos), Utils.GetMousePosition());
            return dist > 0.2f;
        }

        private bool IsDoubleClick()
        {
            return Time.time - lastClickTime < doubleClickDuration && Vector3.Distance(lastClickPos, Utils.GetMousePosition()) < doubleClickMaxDistance;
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

            if (singleSelectedEntity != null)
            {
                singleSelectedEntity.UpdateWhilePlayerSelected();
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                ClearSelected();
            }

            bool doubleClick = false;

            if (Input.GetMouseButtonUp(0))
            {
                doubleClick = IsDoubleClick();

                lastClickTime = Time.time;
                lastClickPos = Utils.GetMousePosition();
                isSelecting = false;

                if (!IsDragNDropSelecting())
                {
                    var colliders = Physics2D.OverlapCircleAll(Camera.main.ScreenToWorldPoint(Input.mousePosition), 0.1f, ~(1 << Utils.TRIGGER_TRAP_LAYER));
                    if (colliders.Length > 0)
                    {
                        var hitInfo = colliders.First();
                        //We check if we clicked on an object with a Selectable component
                        Entity entity = hitInfo.GetEntity();
                        //ConstructionEntity cEntity = hitInfo.GetConstructionEntity();
                        if (entity != null)
                        {
                            if (doubleClick)
                            {
                                entity.OnPlayerDoubleClick();

                                if (entity is Player)
                                {
                                    IEnumerable<Player> toSelect = null;
                                    if (entity is Worker)
                                    {
                                        toSelect = GameobjectHolder.Instance.workers;
                                    }
                                    else if (entity is Soldier soldier)
                                    {
                                        toSelect = GameobjectHolder.Instance.soldiers.Where(s => ((Soldier)s).currentWeapon == soldier.currentWeapon);
                                    }

                                    if (toSelect != null)
                                    {
                                        bool anySelected = false;
                                        foreach (Player player in toSelect)
                                        {
                                            if (player == null || !player.isAlive) continue;
                                            
                                            var pos = player.GetPosition();
                                            var viewport = Camera.main.WorldToViewportPoint(pos);
                                            
                                            if (viewport.x >= 0 && viewport.x <= 1 && viewport.y >= 0 &&
                                                viewport.y <= 1)
                                            {
                                                UpdateSelection(player, true);
                                                anySelected = true;
                                            }
                                        }

                                        if (anySelected)
                                        {
                                            entity.PlayOnSelectedSound();
                                        }
                                    }

                                    return;
                                }
                            }

                            bool foundSelectable = false;
                            if (entity is Character character)
                            {
                                foreach (Character ch in GetSelectableCharacters())
                                {
                                    if (entity == ch)
                                    {
                                        foundSelectable = true;
                                        //While holding the copyKey, we can add and remove objects from our selection
                                        if (Input.GetKey(copyKey))
                                        {
                                            //Toggle the selection
                                            UpdateSelection(character, !entity.IsSelectedByPlayer);

                                            entity.PlayOnSelectedSound();
                                        }
                                        else
                                        {
                                            //If the copyKey was not held, we clear our current selection and select only this unit
                                            ClearSelected();
                                            UpdateSelection(character, true);

                                            entity.PlayOnSelectedSound();
                                        }

                                        break;
                                    }
                                }
                            }

                            if (!foundSelectable)
                            {
                                if (GetSelectedCharacters().Any())
                                {
                                    ClearSelected();
                                }

                                if (entity.CanBeSelectedByPlayer())
                                {
                                    if (singleSelectedEntity != null)
                                    {
                                        UpdateSelection(singleSelectedEntity, false);
                                        singleSelectedEntity = null;
                                    }

                                    singleSelectedEntity = entity;
                                    UpdateSelection(singleSelectedEntity, true);

                                    singleSelectedEntity.PlayOnSelectedSound();
                                }
                            }
                            else
                            {
                                if (singleSelectedEntity != null)
                                {
                                    UpdateSelection(singleSelectedEntity, false);
                                    singleSelectedEntity = null;
                                }
                            }

                            OnSelectionChange(GetSelectedCharacters());

                            //If we clicked on a Selectable, we don't want to enable our SelectionBox
                            return;
                        }
                    }
                    else
                    {
                        ClearSelected();

                        if (singleSelectedEntity != null)
                        {
                            UpdateSelection(singleSelectedEntity, false);
                            singleSelectedEntity = null;
                        }

                        OnSelectionChange(GetSelectedCharacters());
                    }
                }
            }
            else if (Input.GetMouseButtonDown(0)) // prepsat na ButtomUp - ButtomDown bude jen na drag n drop
            {
                //Storing these variables for the selectionBox
                startScreenPos = Input.mousePosition;
                isSelecting = true;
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

                if (IsDragNDropSelecting())
                {
                    var selected = new List<Character>();

                    Character toPlaySound = null;
                    var selectingCount = 0;

                    //Looping through all the selectables in our world (automatically added/removed through the Selectable OnEnable/OnDisable)
                    foreach (Character selectable in GetSelectableCharacters())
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

                    if (selectingCount > 0)
                    {
                        if (singleSelectedEntity != null)
                        {
                            UpdateSelection(singleSelectedEntity, false);
                            singleSelectedEntity = null;
                        }
                    }

                    if (toPlaySound != null && selectingCount == 1)
                    {
                        toPlaySound.PlayOnSelectedSound();
                    }

                    //TODO jen kdyz se zmeni vyber ?
                    OnSelectionChange(selected);
                }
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
                    OnSelectionChange(GetSelectedCharacters());
                    redrawSelected = false;
                }
            }
        }

        /// <summary>
        /// Add or remove a Selectable from our selection
        /// </summary>
        /// <param name="s"></param>
        /// <param name="value"></param>
        public void UpdateSelection(Entity s, bool value)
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
        public IEnumerable GetSelectableCharacters()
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
        public List<Character> GetSelectedCharacters()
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

        public Entity GetSingleSelectedEntity()
        {
            return singleSelectedEntity;
        }
     
        /// <summary>
        /// Clears the full selection
        /// </summary>
        public void ClearSelected()
        {
            GameobjectHolder.Instance.players.ForEach(x => x.IsSelectedByPlayer = false);

            if (singleSelectedEntity != null)
            {
                singleSelectedEntity.IsSelectedByPlayer = false;
                singleSelectedEntity = null;
            }
        }

        private void BuildActionPanel(Type t, List<PlayerOrder> actions)
        {
            foreach (PlayerOrder action in actions)
            {
                var actionUiItem = Instantiate(orderItem, ordersPanel.GetComponent<RectTransform>());
                action.buttonGameobject = actionUiItem;
                var text = actionUiItem.GetComponentInChildren<TextMeshProUGUI>();
                text.text = action.defaultLabel;
                action.text = text;

                var button = actionUiItem.GetComponent<Button>();
                button.onClick.AddListener(() =>
                {
                    MasterAudio.PlaySoundAndForget(Gamesystem.References.genericOrderSoundEffect);

                    action.onClick(this.GetSelectedCharacters(), action.value);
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
            var actions = new List<PlayerOrder>();

            foreach (var type in selected.GroupBy(b => b.GetType()))
            {
                var availableActions = actionsPerObjectType.Where(t => type.Key == t.Key || t.Key.IsSubclassOf(type.Key));
                foreach (KeyValuePair<Type, List<PlayerOrder>> a in availableActions)
                {
                    foreach (PlayerOrder action in a.Value)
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
                    foreach (PlayerOrder action in previousActions)
                    {
                        action.buttonGameobject.SetActive(false);
                    }
                }

                previousActions = actions;

                foreach (PlayerOrder action in actions)
                {
                    action.buttonGameobject.SetActive(true);
                }

                ordersPanel.SetActive(true);
            }
            else
            {
                if (previousActions != null)
                {
                    foreach (PlayerOrder action in previousActions)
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
