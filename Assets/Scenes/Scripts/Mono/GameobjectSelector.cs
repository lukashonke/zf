using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Structures;
using Assets.Scenes.Scripts.Mono.Entities.Traps;

namespace Assets.Scenes.Scripts.Mono
{
    public class GameobjectSelector : MonoBehaviour
    {
        public static GameobjectSelector Instance;

        // key = prefab instance, value = prefab
        public Dictionary<GameObject, GameObject> prefabReferences = new Dictionary<GameObject, GameObject>();

        public List<Player> players = new List<Player>();
        public List<Zombie> zombies = new List<Zombie>();
        public List<Trap> traps = new List<Trap>();
        public List<Structure> structures = new List<Structure>();
        public List<Entity> genericObjects = new List<Entity>();

        public bool isSelectingZombies = false;

        [Tooltip("Canvas is set automatically if not set in the inspector")]
        public Canvas canvas;

        [Tooltip("The Image that will function as the selection box to select multiple objects at the same time. Without this you can only click to select.")]
        public Image selectionBox;

        [Tooltip("The key to add/remove parts of your selection")]
        public KeyCode copyKey = KeyCode.LeftControl;
     
        private Vector3 startScreenPos;
        private BoxCollider worldCollider;
        private RectTransform rt;
        private bool isSelecting;
     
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
        }
     
        public void Update()
        {
            if (Gamesystem.Instance.MouseOverUi())
            {
                return;
            }

            if (Gamesystem.Instance.MapEditor.IsEnabled())
            {
                return;
            }

            if (Input.GetMouseButtonDown(0))
            {
                Ray mouseToWorldRay = Camera.main.ScreenPointToRay(Input.mousePosition);
                RaycastHit hitInfo;
                //Shoots a ray into the 3D world starting at our mouseposition
                if (Physics.Raycast(mouseToWorldRay, out hitInfo))
                {
                    //We check if we clicked on an object with a Selectable component
                    Player s = hitInfo.collider.GetComponentInParent<Player>();
                    if (s != null)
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
     
                //Looping through all the selectables in our world (automatically added/removed through the Selectable OnEnable/OnDisable)
                foreach (Player selectable in GetSelectables())
                {
                    //If the screenPosition of the worldobject is within our selection bounds, we can add it to our selection
                    Vector3 screenPos = Camera.main.WorldToScreenPoint(selectable.transform.position);
                    screenPos.z = 0;
                    UpdateSelection(selectable, (b.Contains(screenPos)));
                }
            }
        }
     
        /// <summary>
        /// Add or remove a Selectable from our selection
        /// </summary>
        /// <param name="s"></param>
        /// <param name="value"></param>
        public void UpdateSelection(Player s, bool value)
        {
            if (!s.CanBeSelected()) return;

            if (s.IsSelected != value)
                   s.IsSelected = value;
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
    }
}
