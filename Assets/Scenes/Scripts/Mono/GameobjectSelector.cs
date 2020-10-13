using System;
using System.CodeDom;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;
using Assets.Scenes.Scripts.Data;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Item;
using Assets.Scenes.Scripts.Mono.Entities.Structures;
using Assets.Scenes.Scripts.Mono.Entities.Traps;
using Assets.Scenes.Scripts.Mono.Rooms;
using Assets.Scenes.Scripts.Util;
using TMPro;
using Random = UnityEngine.Random;

namespace Assets.Scenes.Scripts.Mono
{
    public class GameobjectSelector : MonoBehaviour
    {
        public static GameobjectSelector Instance;

        // key = prefab instance, value = prefab
        public Dictionary<long, Entity> references = new Dictionary<long, Entity>();

        public List<Player> players = new List<Player>();
        public List<Zombie> zombies = new List<Zombie>();
        public List<Trap> traps = new List<Trap>();
        public Dictionary<Type, List<Structure>> structures = new Dictionary<Type, List<Structure>>();
        public List<StorageBox> storages = new List<StorageBox>();
        public Dictionary<Type, List<Entity>> genericObjects = new Dictionary<Type, List<Entity>>();
        public List<Room> rooms = new List<Room>();
        public Dictionary<Vector3Int, int> customFloors = new Dictionary<Vector3Int, int>();

        public GameObject ordersPanel;
        public GameObject orderItem;

        public bool isSelectingZombies = false;

        public Canvas canvas;
        public Image selectionBox;
        public KeyCode copyKey = KeyCode.LeftControl;
     
        private Vector3 startScreenPos;
        private BoxCollider worldCollider;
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

            BuildPanel(typeof(Soldier), Soldier.GetActions());
            BuildPanel(typeof(Worker), Worker.GetActions());

            orderItem.SetActive(false);
            ordersPanel.SetActive(false);
        }

        public Entity GetRandomPlayer()
        {
            var alivePlayers = players.Where(p => p.isAlive).ToArray();

            return alivePlayers[Random.Range(0, alivePlayers.Count())];
        }

        private void BuildPanel(Type t, List<CharacterAction> actions)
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
                    action.onClick(this.GetSelected(), action.value);
                    redrawSelected = true;
                });

                if (action.iconPath != null)
                {
                    var sprite = Resources.Load<Sprite>(action.iconPath);

                    var image = actionUiItem.GetChildrenWithName("Icon").First().GetComponent<Image>();

                    image.overrideSprite = sprite;

                    action.image = image;
                }

                actionUiItem.SetActive(false);
            }

            actionsPerObjectType.Add(t, actions);
        }

        private void OnSelected(List<Character> selected)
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

                        if (action.getText != null)
                        {
                            string val = action.getText(selectedChar);
                            if (selected.Where(t => t.GetType() == type.Key).All(s => action.getText(s) == val))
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

                        if (action.iconPathFunc != null)
                        {
                            var iconPath = action.iconPathFunc(selectedChar);

                            if (selected.Where(t => t.GetType() == type.Key)
                                .All(s => action.iconPathFunc(s) == iconPath))
                            {
                                action.shownIconPath = iconPath;
                            }
                            else
                            {
                                action.shownIconPath = action.iconPath;
                            }

                            var sprite = Resources.Load<Sprite>(action.shownIconPath);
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
     
        public void Update()
        {
            /*var cellPos = Gamesystem.Instance.StructuresTilemap.WorldToCell(Utils.GetMousePosition());
            //var tilePos = Gamesystem.Instance.StructuresTilemap.CellToWorld(cellPos);
            Utils.GetObjectsAtSquare(cellPos, 1f, 1f);

            Debug.DrawLine(cellPos, Utils.GetMousePosition(), Color.blue, 2f);*/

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
                                    UpdateSelection(s, !s.IsSelected);
                                }
                                else
                                {
                                    //If the copyKey was not held, we clear our current selection and select only this unit
                                    ClearSelected();
                                    UpdateSelection(s, true);
                                }

                                break;
                            }
                        }

                        OnSelected(GetSelected());
     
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
     
                //Looping through all the selectables in our world (automatically added/removed through the Selectable OnEnable/OnDisable)
                foreach (Character selectable in GetSelectables())
                {
                    //If the screenPosition of the worldobject is within our selection bounds, we can add it to our selection
                    Vector3 screenPos = Camera.main.WorldToScreenPoint(selectable.transform.position);
                    screenPos.z = 0;
                    var isSelected = (b.Contains(screenPos));
                    UpdateSelection(selectable, isSelected);

                    if(isSelected) selected.Add(selectable);
                }

                //TODO jen kdyz se zmeni vyber ?
                OnSelected(selected);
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
                    OnSelected(GetSelected());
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
            if (!s.CanBeSelected()) return;

            if (s.IsSelected != value)
            {
                s.IsSelected = value;
            }
        }

        public IEnumerable GetSelectables()
        {
            if (isSelectingZombies)
            {
                return zombies;
            }
            else
            {
                return players;
            }
        }
     
        /// <summary>
        /// Returns all Selectable objects with isSelected set to true
        /// </summary>
        /// <returns></returns>
        public List<Character> GetSelected()
        {
            if (isSelectingZombies)
            {
                return new List<Character>(zombies.Where(x => x.IsSelected));
            }
            else
            {
                return new List<Character>(players.Where(x => x.IsSelected));
            }
        }
     
        /// <summary>
        /// Clears the full selection
        /// </summary>
        public void ClearSelected()
        {
            players.ForEach(x => x.IsSelected = false);
        }

        public void AddStructure(Structure s)
        {
            if (!structures.ContainsKey(s.GetType()))
            {
                structures.Add(s.GetType(), new List<Structure>());
            }

            structures[s.GetType()].Add(s);
        }

        public void RemoveStructure(Structure s)
        {
            if (!structures.ContainsKey(s.GetType()))
            {
                structures.Add(s.GetType(), new List<Structure>());
            }

            structures[s.GetType()].Remove(s);
        }

        public void AddGenericObject(Entity s)
        {
            if (!genericObjects.ContainsKey(s.GetType()))
            {
                genericObjects.Add(s.GetType(), new List<Entity>());
            }

            genericObjects[s.GetType()].Add(s);
        }

        public void RemoveGenericObject(Entity s)
        {
            if (!genericObjects.ContainsKey(s.GetType()))
            {
                genericObjects.Add(s.GetType(), new List<Entity>());
            }

            genericObjects[s.GetType()].Remove(s);
        }
    }
}
