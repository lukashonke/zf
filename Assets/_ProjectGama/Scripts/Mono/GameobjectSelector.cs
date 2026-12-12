using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using _ProjectGama.Scripts.Mono.Entities.Structures.Buildings;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Content;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Actions;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Scriptable;
using Assets._ProjectGama.Scripts.Util;
using DarkTonic.MasterAudio;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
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

        public List<Entity> selectedEntities;

        public bool isSelectingZombies = false;

        public Canvas canvas;
        public Image selectionBox;
     
        private Vector3 startScreenPos;
        private RectTransform rt;
        private bool isSelecting;

        private List<UnitActionPlaceholder> actionPlaceholders;
        private Dictionary<Type, List<PlayerOrder>> actionsPerObjectType = new Dictionary<Type, List<PlayerOrder>>();
        private Dictionary<PrefabIds, List<PlayerOrder>> actionsPerPrefab = new Dictionary<PrefabIds, List<PlayerOrder>>();
        private bool redrawSelected = false;
        private List<PlayerOrder> previousActions;

        private float nextSelectedUpdate;
        private float selectedUpdateInterval = .5f;

        private float lastClickTime = 0f;
        private Vector3 lastClickPos;
        private float doubleClickDuration = 0.4f;
        private float doubleClickMaxDistance = 0.4f;

        public class UnitActionPlaceholder
        {
            public GameObject buttonGameobject;
            public GameObject lockGameobject;
            public Button button;
            public Image icon;
            
            public GameObject tooltip;
            public TextMeshProUGUI tooltipTitle;
            public TextMeshProUGUI tooltipDescription;
            public TextMeshProUGUI time;
            public Image overlay;
            
            public GameObject buyTooltip;
        }

        public void Awake()
        {
            if (canvas == null)
                canvas = FindAnyObjectByType<Canvas>();
     
            if (selectionBox != null)
            {
                //We need to reset anchors and pivot to ensure proper positioning
                rt = selectionBox.GetComponent<RectTransform>();
                rt.pivot = Vector2.one * .5f;
                rt.anchorMin = Vector2.one * .5f;
                rt.anchorMax = Vector2.one * .5f;
                selectionBox.gameObject.SetActive(false);
            }

            actionPlaceholders = new List<UnitActionPlaceholder>();

            foreach (Transform order in Gamesystem.Instance.MapEditor.ordersPanel.transform)
            {
                if(order.name == "TopView") continue;
                
                var button = order.gameObject.GetComponent<Button>();
                var icon = order.Find("Icon").GetComponent<Image>();

                var progress = order.Find("Progress");
                var time = progress.GetComponentInChildren<TextMeshProUGUI>();
                var overlayImage = progress.GetComponent<Image>();
                
                var lockGo = order.Find("Lock").gameObject;
                
                var tooltip = Instantiate(Gamesystem.Instance.MapEditor.orderTooltip, Vector3.zero, Quaternion.identity, order);
                var buyTooltip = Instantiate(Gamesystem.Instance.MapEditor.orderBuyTooltip, Vector3.zero, Quaternion.identity, order);
                
                tooltip.transform.localPosition = Vector3.zero;
                buyTooltip.transform.localPosition = Vector3.zero;

                tooltip.transform.SetParent(Gamesystem.Instance.MapEditor.topViewObject.transform, true);
                tooltip.transform.position = order.transform.position;
                
                tooltip.SetActive(false);
                buyTooltip.SetActive(false);
                
                var tooltipTitle = tooltip.transform.Find("Text").gameObject.GetComponent<TextMeshProUGUI>();
                var tooltipDescription = tooltip.transform.Find("Description").gameObject.GetComponent<TextMeshProUGUI>();
                
                //var tooltipDescription = tooltip.transform.Find("Description").gameObject.GetComponent<TextMeshProUGUI>();

                var item = new UnitActionPlaceholder()
                {
                    buttonGameobject = order.gameObject,
                    button = button,
                    icon = icon,
                    tooltip = tooltip,
                    tooltipTitle = tooltipTitle,
                    buyTooltip = buyTooltip,
                    tooltipDescription = tooltipDescription,
                    overlay = overlayImage,
                    time = time,
                    lockGameobject = lockGo
                };
                
                order.gameObject.SetActive(false);
                
                actionPlaceholders.Add(item);
            }

            //actionPlaceholders.Reverse();
            
            Gamesystem.Instance.buildingSettings.LoadMenu();

            BuildActionPanel(typeof(Player), Player.GetActions());
            BuildActionPanel(typeof(Soldier), Soldier.GetActions());
            BuildActionPanel(typeof(Worker), Worker.GetActions());
            BuildActionPanel(typeof(Structure), Structure.GetActions());
            BuildActionPanel(typeof(Trap), Trap.GetActions());

            foreach (var prefabSettings in ContentDatabase.PurchasableSettings.Values)
            {
                if (prefabSettings.purchasables.Any())
                {
                    BuildActionPanel(prefabSettings.prefabId, OrderBuilder.BuildOrders(prefabSettings.prefabId));
                }
            }

            Gamesystem.Instance.MapEditor.orderItem.SetActive(false);
            Gamesystem.Instance.MapEditor.ordersPanel.SetActive(false);

            StartCoroutine(RedrawSelectionCoroutine());
        }

        private bool IsDragNDropSelecting()
        {
            var dist = Utils.Dist1(Utils.ScreenToWorldPos(startScreenPos), Utils.GetMousePosition());
            return dist > 0.2f;
        }

        private bool IsDoubleClick()
        {
            return Time.unscaledTime - lastClickTime < doubleClickDuration && Vector3.Distance(lastClickPos, Utils.GetMousePosition()) < doubleClickMaxDistance;
        }

        private int GetSelectPriority(Collider2D collider)
        {
            var entity = collider.gameObject.GetEntity();
            if (entity is Player) return 100;
            if (entity is Trap) return 50;
            return 0;
        }

        public void Tick()
        {
            if (Gamesystem.Instance.MouseOverUi() && !redrawSelected && !isSelecting)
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

            if (GamePointer.CancelWasPressedThisFrame())
            {
                ClearSelected();
            }

            bool doubleClick = false;

            if (GamePointer.Left.WasReleasedThisFrame())
            {
                doubleClick = IsDoubleClick();

                lastClickTime = Time.unscaledTime;
                lastClickPos = Utils.GetMousePosition();
                isSelecting = false;

                if (!IsDragNDropSelecting())
                {
                    var colliders = Physics2D.OverlapCircleAll(Camera.main.ScreenToWorldPoint(GamePointer.Position), GamePointer.PickRadius(0.1f), ~(1 << Utils.TRIGGER_TRAP_LAYER));
                    if (colliders.Length > 0)
                    {
                        var ordered = colliders.OrderByDescending(GetSelectPriority);
                        if (GamePointer.Source == PointerSource.Touch)
                        {
                            // A finger covers several things: of equally important ones take the nearest.
                            var tapped = (Vector2) Utils.GetMousePosition();
                            ordered = ordered.ThenBy(c => Vector2.Distance(c.ClosestPoint(tapped), tapped));
                        }
                        var hitInfo = ordered.First();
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
                                        toSelect = GameobjectHolder.Instance.soldiers.Where(s => ((Soldier)s).soldierType == soldier.soldierType);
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
                                        //While holding the Modifier key, we can add and remove objects from our selection
                                        if (GamePointer.ModifierHeld)
                                        {
                                            //Toggle the selection
                                            UpdateSelection(character, !entity.IsSelectedByPlayer);

                                            entity.PlayOnSelectedSound();
                                        }
                                        else
                                        {
                                            //If the Modifier key was not held, we clear our current selection and select only this unit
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

                            OnSelectionChange(GetSelectedEntities());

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

                        OnSelectionChange(GetSelectedEntities());
                    }
                }
            }
            else if (GamePointer.Left.WasPressedThisFrame()) // prepsat na ButtomUp - ButtomDown bude jen na drag n drop
            {
                //Storing these variables for the selectionBox
                startScreenPos = GamePointer.Position;
                isSelecting = true;
            }
     
            selectionBox.gameObject.SetActive(isSelecting);
     
            if (isSelecting)
            {
                Bounds b = new Bounds();
                //The center of the bounds is inbetween startpos and current pos
                b.center = Vector3.Lerp(startScreenPos, GamePointer.Position, 0.5f);
                //We make the size absolute (negative bounds don't contain anything)
                b.size = new Vector3(Mathf.Abs(startScreenPos.x - GamePointer.Position.x),
                    Mathf.Abs(startScreenPos.y - GamePointer.Position.y),
                    0);
     
                //To display our selectionbox image in the same place as our bounds
                rt.position = b.center;
                rt.sizeDelta = canvas.transform.InverseTransformVector(b.size);

                if (IsDragNDropSelecting())
                {
                    var selected = new List<Entity>();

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
                    if (Time.unscaledTime > nextSelectedUpdate)
                    {
                        nextSelectedUpdate = Time.unscaledTime + selectedUpdateInterval;
                        redrawSelected = true;
                    }
                }

                if (redrawSelected)
                {
                    OnSelectionChange(GetSelectedEntities(), false);
                    redrawSelected = false;
                }
            }
        }
        
        public void QuickSelect(List<Character> toSelect)
        {
            ClearSelected();
            
            if (toSelect == null || !toSelect.Any() || toSelect.All(ch => ch == null))
            {
                // do nothing?
            }
            else
            {
                foreach (Character character in toSelect)
                {
                    if (character == null || !character.isAlive) continue;

                    UpdateSelection(character, true);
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

                if (value)
                {
                    Gamesystem.Instance.GameobjectSelector.selectedEntities.Add(s);
                }
                else
                {
                    Gamesystem.Instance.GameobjectSelector.selectedEntities.Remove(s);
                }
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
        
        /// <summary>GetSelectedCharacters into the caller's list, without allocating (for code that asks every frame).</summary>
        public void CollectSelectedCharacters(List<Character> into)
        {
            into.Clear();
            var holder = GameobjectHolder.Instance;
            if (isSelectingZombies)
            {
                foreach (var zombie in holder.zombies)
                {
                    if (zombie.IsSelectedByPlayer) into.Add(zombie);
                }

                return;
            }

            foreach (var soldier in holder.soldiers)
            {
                if (soldier.IsSelectedByPlayer) into.Add(soldier);
            }

            foreach (var worker in holder.workers)
            {
                if (worker.IsSelectedByPlayer && !holder.soldiers.Contains(worker)) into.Add(worker);
            }
        }

        public List<Entity> GetSelectedEntities()
        {
            return selectedEntities;
        }
        
        public void SelectSingleEntity(Entity entity)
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

            OnSelectionChange(null);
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
            foreach (var x in GameobjectHolder.Instance.players) x.IsSelectedByPlayer = false;

            if (singleSelectedEntity != null)
            {
                singleSelectedEntity.IsSelectedByPlayer = false;
                singleSelectedEntity = null;
            }
            
            selectedEntities.Clear();

            //OnSelectionChanged(false);
            
            OnSelectionChange(GetSelectedEntities());
        }

        public void OnSelectionChanged(bool anySelected)
        {
            if (anySelected)
            {
                Gamesystem.Instance.MapEditor.unitSelectorPanel.SetActive(true);
                Gamesystem.Instance.MapEditor.buildCategoriesContainer.SetActive(false);
            }
            else
            {
                Gamesystem.Instance.MapEditor.unitSelectorPanel.SetActive(false);
                Gamesystem.Instance.MapEditor.buildCategoriesContainer.SetActive(true);
                
                Gamesystem.Instance.ContextMenuManager.CloseOpenObjectContextMenu();
            }
        }

        private void BuildActionPanel(Type t, List<PlayerOrder> actions)
        {
            foreach (PlayerOrder action in actions)
            {
                var actionPlaceholder = actionPlaceholders[action.preferedSlotIndex];

                action.actionPlaceholder = actionPlaceholder;
            }

            actionsPerObjectType.Add(t, actions);
        }
        
        private void BuildActionPanel(PrefabIds prefabId, List<PlayerOrder> actions)
        {
            foreach (PlayerOrder action in actions)
            {
                var actionPlaceholder = actionPlaceholders[action.preferedSlotIndex];

                action.actionPlaceholder = actionPlaceholder;
            }

            actionsPerPrefab.Add(prefabId, actions);
        }
        
        public List<long> lastSelectionChangeCharacters = new List<long>();

        private bool DidSelectionChange(List<Entity> selected)
        {
            bool anyChange = false;

            if (lastSelectionChangeCharacters.Count != selected.Count)
            {
                anyChange = true;
            }
            else
            {
                for (int i = 0; i < selected.Count; i++)
                {
                    if (selected[i].GetEntityId() != lastSelectionChangeCharacters[i])
                    {
                        anyChange = true;
                        break;
                    }
                }
            }

            if (!anyChange) return false;
            
            lastSelectionChangeCharacters.Clear();
            lastSelectionChangeCharacters.AddRange(selected.Select(s => s.GetEntityId()));

            return true;
        }

        private void OnSelectionChange(List<Entity> selected, bool openContextMenu=true, bool force=false, bool disableGridItems = true)
        {
            if (GetSingleSelectedEntity() != null)
            {
                var singleSelectedEntity = GetSingleSelectedEntity();
                var singleSelectedEntityRepresentant = singleSelectedEntity.parentCompositeStructure != null
                    ? singleSelectedEntity.parentCompositeStructure
                    : singleSelectedEntity;

                var selection = new List<Entity>() {singleSelectedEntityRepresentant};

                if (force || DidSelectionChange(selection))
                {
                    if (openContextMenu)
                    {
                        Gamesystem.Instance.ContextMenuManager.OpenContextMenu(singleSelectedEntityRepresentant, false);
                    }
                
                    OnSelectionChanged(true);
                    OnSelectionChangeCharacters(selection, disableGridItems);
                }
            }
            else
            {
                if (force || DidSelectionChange(selected))
                {
                    if (openContextMenu && selected.Count == 1)
                    {
                        Gamesystem.Instance.ContextMenuManager.OpenContextMenu(selected[0], false);    
                    }
                
                    OnSelectionChanged(selected.Count > 0);
                    OnSelectionChangeCharacters(selected, disableGridItems);
                }
            }

            Gamesystem.Instance.MapEditor.RefreshSpawnWaypointVisibility();
        }

        /*public void ScheduleRefresh(PlayerSkillOrder action, float duration, float refreshInterval)
        {
            //StartCoroutine(RefreshSkillOrderCoroutine(action, duration, refreshInterval));
        }*/
        
        /*private IEnumerator RefreshSkillOrderCoroutine(PlayerSkillOrder action, float duration, float refreshInterval)
        {
            var waiter = new WaitForSeconds(refreshInterval);
            
            while (duration > 0)
            {
                duration -= refreshInterval;

                if (action.Refresh())
                {
                    yield break;
                }

                yield return waiter;
            }

            action.Refresh();
        }*/

        /*private bool RefreshOrder(PlayerOrder action)
        {
            List<Entity> selected = null;
            
            if (GetSingleSelectedEntity() != null)
            {
                var singleSelectedEntity = GetSingleSelectedEntity();
                var singleSelectedEntityRepresentant = singleSelectedEntity.parentCompositeStructure != null
                    ? singleSelectedEntity.parentCompositeStructure
                    : singleSelectedEntity; 
                
                selected = new List<Entity>(1) {singleSelectedEntityRepresentant};
            }
            else
            {
                selected = GetSelectedEntities();
            }

            if (selected != null && selected.Count > 0)
            {
                return action.Refresh(selected);
            }

            return false;
        }*/

        private bool DrawAction(List<Entity> selected, PlayerOrder action, Type type)
        {
            if (!action.IsVisible(selected))
            {
                return false;
            }
            
            var selectedChar = selected.First(t => t.GetType() == type);

            if (action.getLabelFunc != null)
            {
                string val = action.getLabelFunc(selectedChar);
                if (selected.Where(t => t.GetType() == type).All(s => action.getLabelFunc(s) == val))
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

            action.actionPlaceholder.tooltipTitle.text = action.shownLabel;
            
            if (action is PlayerBuyOrder bo)
            {
                action.actionPlaceholder.tooltipDescription.text = bo.menuItem.description;
            }
            else
            {
                action.actionPlaceholder.tooltipDescription.text = action.defaultDescription;    
            }
            
            //action.text.text = action.shownLabel;

            if (action.iconFunc != null)
            {
                var icon = action.iconFunc(selectedChar);

                if (selected.Where(t => t.GetType() == type)
                    .All(s => action.iconFunc(s) == icon))
                {
                    action.shownIcon = icon;
                }
                else
                {
                    action.shownIcon = action.icon;
                }

                var sprite = action.shownIcon;
                action.actionPlaceholder.icon.overrideSprite = sprite;
            }
            else if (action.icon != null)
            {
                action.actionPlaceholder.icon.overrideSprite = action.icon;
            }

            if (action.getValue != null)
            {
                int val = action.getValue(selectedChar);
                if (selected.Where(t => t.GetType() == type).All(s => action.getValue(s) == val))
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
            
            var button = action.actionPlaceholder.button;

            button.interactable = action.IsClickable(selected);
            
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() =>
            {
                MasterAudio.PlaySoundAndForget(Gamesystem.References.genericOrderSoundEffect);

                action.OnSelect(selected, action.value);
                
                foreach (Entity entity in selected)
                {
                    entity.FillContextMenuInfoPanel(Gamesystem.Instance.MapEditor.entityClickInfoCache);
                }
                
                redrawSelected = true;
            });
            
            var trigger = action.actionPlaceholder.buttonGameobject.GetComponent<EventTrigger>();
            trigger.triggers.Clear();
            
            EventTrigger.Entry entry = new EventTrigger.Entry();
            entry.eventID = EventTriggerType.PointerEnter;
            entry.callback.AddListener((eventData) =>
            {
                 action.OnPointerEnter();
            } );
            trigger.triggers.Add(entry);

            entry = new EventTrigger.Entry();
            entry.eventID = EventTriggerType.PointerExit;
            entry.callback.AddListener((eventData) =>
            {
                action.OnPointerExit();
            } );
            trigger.triggers.Add(entry);

            return true;
        }
        
        private WaitForSecondsRealtime redrawSelectionWaiter = new WaitForSecondsRealtime(.5f);

        private IEnumerator RedrawSelectionCoroutine()
        {
            while (true)
            {
                yield return redrawSelectionWaiter;
                RedrawSelection(false);
            }
        }
        
        public void RedrawSelection(bool disableGridItems = true)
        {
            OnSelectionChange(GetSelectedEntities(), false, true, disableGridItems);
        }

        private void OnSelectionChangeCharacters(List<Entity> selected, bool disableGridItem = true)
        {
            var actions = new List<PlayerOrder>();
            
            if (selected.Count == 1 && selected[0] is Player player)
            {
                var skillActions = player.skillActions;

                if (skillActions != null)
                {
                    foreach (PlayerOrder action in skillActions)
                    {
                        var actionPlaceholder = actionPlaceholders[action.preferedSlotIndex];
                        action.actionPlaceholder = actionPlaceholder;
                    
                        DrawAction(selected, action, player.GetType());
                        actions.Add(action);
                    }
                }
            }

            foreach (var type in selected.GroupBy(b => b.GetType()))
            {
                var availableActions = actionsPerObjectType.Where(t => type.Key == t.Key || type.Key.IsSubclassOf(t.Key));
                
                foreach (KeyValuePair<Type, List<PlayerOrder>> a in availableActions)
                {
                    foreach (PlayerOrder action in a.Value)
                    {
                        if (DrawAction(selected, action, type.Key))
                        {
                            actions.Add(action);
                        }
                        else
                        {
                            action.Deactivate();
                        }
                    }
                }
            }

            if (selected.Any())
            {
                var firstSelectedPrefab = selected[0].prefabId;

                if (selected.All(s => s.prefabId == firstSelectedPrefab))
                {
                    if (actionsPerPrefab.TryGetValue(firstSelectedPrefab, out var newActions))
                    {
                        foreach (var action in newActions)
                        {
                            if (DrawAction(selected, action, selected[0].GetType()))
                            {
                                actions.Add(action);
                            }
                            else
                            {
                                action.Deactivate();
                            }
                        }
                    }
                }
            }

            if (actions.Any())
            {
                bool disable = true;
                if (previousActions != null && previousActions.SequenceEqual(actions))
                {
                    disable = false;
                }

                if (disable)
                {
                    if (previousActions != null)
                    {
                        foreach (PlayerOrder action in previousActions)
                        {
                            action.Deactivate();
                        }
                    }

                    previousActions = actions;

                    /*foreach (PlayerOrder action in actions)
                    {
                        action.Activate();
                    }*/
                }
                
                foreach (PlayerOrder action in actions)
                {
                    action.Activate();
                }

                Gamesystem.Instance.MapEditor.ordersPanel.SetActive(true);
            }
            else
            {
                if (previousActions != null)
                {
                    foreach (PlayerOrder action in previousActions)
                    {
                        action.Deactivate();
                    }
                }

                previousActions = null;

                Gamesystem.Instance.MapEditor.ordersPanel.SetActive(false);
            }
        }
    }
}
