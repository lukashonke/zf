using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.SceneManagement;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace Assets._ProjectGama.Scripts.Mono.TouchInput
{
    /// <summary>
    /// Turns touch gestures into the pointer the game reads (<see cref="GamePointer"/>), so the game's mouse code
    /// handles them: a tap is a click (a right click when it orders the selected units), one finger pans, two fingers
    /// pan and pinch zoom, a long press shows what is under the finger and a long press then drag selects a box (or
    /// lays out a formation for selected units). In build mode one finger moves the ghost or draws, and the touch
    /// toolbar (<see cref="TouchToolbar"/>) confirms. Touches that start on the HUD belong to the HUD.
    /// Added to the level's System root when a level loads; does nothing until the player touches the screen.
    /// </summary>
    [DefaultExecutionOrder(-2000)]
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class TouchControls : MonoBehaviour
    {
        public const float LongPressSeconds = 0.45f;
        /// <summary>How long the long press info stays after the finger lifts.</summary>
        private const float HoverLingerSeconds = 1.5f;
        /// <summary>A finger that moves less than this (millimetres) is still a tap or a long press.</summary>
        private const float SlopMillimetres = 2.5f;

        public enum Mode
        {
            Default,
            Aim,
            TrapTrigger,
            BuildGhost,
            BuildDrag,
        }

        private enum Gesture
        {
            None,
            Ui,
            Undecided,
            Pan,
            LongPress,
            DragSelect,
            Ghost,
            BuildDragUndecided,
            BuildDrag,
            TriggerPaint,
            Aim,
            TwoFinger,
        }

        public static TouchControls Instance { get; private set; }

        /// <summary>Toolbar's Erase toggle: build-mode clicks and drags use the right button, which removes.</summary>
        public bool EraseMode { get; set; }

        /// <summary>Toolbar's Target button: the next tap on the map is a right click (trap target, rally point).</summary>
        public bool CommandArmed { get; set; }

        /// <summary>A line or area drag is drawn and waits for Build or Cancel.</summary>
        public bool BuildDragPending { get; private set; }

        public Mode CurrentMode { get; private set; }

        private Gesture gesture;
        private int primaryId;
        private Vector2 start;
        private Vector2 last;
        private float startTime;
        private bool aimMoved;
        private PointerButton dragButton;
        private PointerButton releaseButton;
        private int releaseFrame;
        private float hoverUntil = -1;
        private int twoFingerCount;
        private Vector2 previousCenter;
        private float previousDistance;
        private readonly Queue<Action> queued = new Queue<Action>();
        private readonly List<RaycastResult> uiHits = new List<RaycastResult>();
        private readonly List<Character> selected = new List<Character>();
        private readonly Collider2D[] pickHits = new Collider2D[32];
        private PointerEventData uiPointer;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
            Attach();
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode) => Attach();

        private static void Attach()
        {
            var gamesystem = Gamesystem.Instance;
            if (gamesystem == null || !gamesystem.gameObject.scene.isLoaded) return;
            var root = gamesystem.transform.root.gameObject;
            if (root.GetComponent<TouchControls>() == null)
            {
                root.AddComponent<TouchControls>();
            }
        }

        private void Awake()
        {
            Instance = this;
            GamePointer.Reset();
            gameObject.AddComponent<TouchToolbar>();
        }

        private void OnEnable() => EnhancedTouchSupport.Enable();

        private void OnDisable() => EnhancedTouchSupport.Disable();

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            GamePointer.Reset();
        }

        private float SlopPixels => Mathf.Max(6f, SlopMillimetres / 25.4f * GamePointer.ScreenDpi);

        private void Update()
        {
            var touches = Touch.activeTouches;
            if (touches.Count > 0)
            {
                GamePointer.SetSource(PointerSource.Touch);
            }
            else if (GamePointer.Source == PointerSource.Touch && MouseUsed())
            {
                EndTouchState();
                GamePointer.SetSource(PointerSource.Mouse);
            }

            if (GamePointer.Source != PointerSource.Touch) return;

            if (releaseButton != null && Time.frameCount >= releaseFrame)
            {
                releaseButton.TouchRelease();
                releaseButton = null;
            }

            if (hoverUntil >= 0 && Time.unscaledTime > hoverUntil)
            {
                hoverUntil = -1;
                GamePointer.SetTouchHover(null);
            }

            UpdateMode();

            // Toolbar actions run once the finger that pressed the button is off the HUD, one per frame.
            if (queued.Count > 0 && gesture == Gesture.None && releaseButton == null && !GamePointer.TouchOverUi)
            {
                queued.Dequeue()();
            }

            foreach (var touch in touches)
            {
                if (touch.phase == TouchPhase.Began) OnBegan(touch);
            }

            UpdateGesture(touches);

            foreach (var touch in touches)
            {
                if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled) OnEnded(touch, touches);
            }
        }

        private static bool MouseUsed()
        {
            var mouse = Mouse.current;
            if (mouse == null || !mouse.enabled) return false;
            return mouse.delta.ReadValue().sqrMagnitude > 0f || mouse.scroll.ReadValue().sqrMagnitude > 0f ||
                   mouse.leftButton.isPressed || mouse.rightButton.isPressed || mouse.middleButton.isPressed;
        }

        private void UpdateMode()
        {
            var mode = ComputeMode();
            if (mode == CurrentMode) return;

            if (BuildDragPending && mode != Mode.BuildDrag)
            {
                BuildDragPending = false;
                dragButton?.TouchDrop();
            }

            if (mode == Mode.BuildGhost || mode == Mode.Aim)
            {
                // Start the ghost or the aim in the middle of the view, where the player sees it.
                GamePointer.SetTouchPosition(new Vector2(Screen.width / 2f, Screen.height / 2f));
            }

            if (mode == Mode.Default || CurrentMode == Mode.Default)
            {
                EraseMode = false;
            }

            CommandArmed = false;
            CurrentMode = mode;
        }

        private Mode ComputeMode()
        {
            var gamesystem = Gamesystem.Instance;
            if (gamesystem == null || gamesystem.MapEditor == null || gamesystem.GameobjectSelector == null) return Mode.Default;

            gamesystem.GameobjectSelector.CollectSelectedCharacters(selected);
            foreach (var character in selected)
            {
                if (character != null && character.IsAiming) return Mode.Aim;
            }

            var editor = gamesystem.MapEditor;
            if (editor.isChangingTrigger) return Mode.TrapTrigger;

            var item = editor.activeBuildingItem;
            if (item == null) return Mode.Default;
            if (item.action == BuildAction.DeleteStructure) return Mode.BuildDrag;
            if (item.action == BuildAction.DeleteLiving) return Mode.BuildGhost;

            switch (item.entity)
            {
                case RoomDefineEntity _:
                case PassageBuildEntity _:
                case TileBuildEntity _:
                    return Mode.BuildDrag;
                case TiledBuildEntity _:
                    return item.tool == BuildTool.Single ? Mode.BuildGhost : Mode.BuildDrag;
                default:
                    return Mode.BuildGhost;
            }
        }

        private void OnBegan(Touch touch)
        {
            var pos = touch.screenPosition;

            if (gesture == Gesture.None)
            {
                if (IsOverUi(pos))
                {
                    gesture = Gesture.Ui;
                    primaryId = touch.touchId;
                    GamePointer.SetUiTouch(true, pos);
                    return;
                }

                primaryId = touch.touchId;
                start = last = pos;
                startTime = Time.unscaledTime;
                aimMoved = false;
                hoverUntil = -1;
                GamePointer.SetTouchHover(null);

                switch (CurrentMode)
                {
                    case Mode.Aim:
                        gesture = Gesture.Aim;
                        GamePointer.SetTouchPosition(pos);
                        break;
                    case Mode.TrapTrigger:
                        gesture = Gesture.TriggerPaint;
                        PressDragButton(pos);
                        break;
                    case Mode.BuildDrag:
                        // Nothing is drawn until the finger moves or lifts: a second finger first makes this a pan or
                        // pinch, which keeps a drawn line waiting for Build.
                        gesture = Gesture.BuildDragUndecided;
                        break;
                    case Mode.BuildGhost:
                        gesture = Gesture.Ghost;
                        GamePointer.SetTouchPosition(pos);
                        break;
                    default:
                        gesture = Gesture.Undecided;
                        break;
                }
            }
            else if (gesture != Gesture.Ui && gesture != Gesture.TwoFinger)
            {
                EnterTwoFinger();
            }
        }

        private void PressDragButton(Vector2 pos)
        {
            GamePointer.SetTouchPosition(pos);
            dragButton = EraseMode ? GamePointer.Right : GamePointer.Left;
            dragButton.TouchPress();
        }

        private void EnterTwoFinger()
        {
            switch (gesture)
            {
                case Gesture.DragSelect:
                    dragButton.TouchRelease();
                    break;
                case Gesture.BuildDrag:
                case Gesture.TriggerPaint:
                    dragButton.TouchDrop();
                    Gamesystem.Instance.MapEditor.AbortDrag();
                    break;
            }

            hoverUntil = -1;
            GamePointer.SetTouchHover(null);
            gesture = Gesture.TwoFinger;
            twoFingerCount = 0;
        }

        private void UpdateGesture(ReadOnlyArray<Touch> touches)
        {
            if (gesture == Gesture.TwoFinger)
            {
                UpdateTwoFinger(touches);
                return;
            }

            if (gesture == Gesture.None) return;

            Touch? primary = null;
            foreach (var touch in touches)
            {
                if (touch.touchId == primaryId)
                {
                    primary = touch;
                    break;
                }
            }

            if (primary == null) return;
            var pos = primary.Value.screenPosition;
            var moved = (pos - start).magnitude > SlopPixels;

            switch (gesture)
            {
                case Gesture.Ui:
                    GamePointer.SetUiTouch(true, pos);
                    break;
                case Gesture.Undecided:
                    if (moved)
                    {
                        gesture = Gesture.Pan;
                        GamePointer.TouchPan(pos - start);
                    }
                    else if (Time.unscaledTime - startTime >= LongPressSeconds)
                    {
                        gesture = Gesture.LongPress;
                        GamePointer.SetTouchHover(pos);
                    }

                    break;
                case Gesture.Pan:
                    GamePointer.TouchPan(pos - last);
                    break;
                case Gesture.LongPress:
                    if (moved)
                    {
                        StartDragSelect();
                    }
                    else
                    {
                        GamePointer.SetTouchHover(pos);
                    }

                    break;
                case Gesture.DragSelect:
                case Gesture.Ghost:
                case Gesture.BuildDrag:
                case Gesture.TriggerPaint:
                    GamePointer.SetTouchPosition(pos);
                    break;
                case Gesture.Aim:
                    aimMoved |= moved;
                    GamePointer.SetTouchPosition(pos);
                    break;
                case Gesture.BuildDragUndecided:
                    if (moved) StartBuildDrag();
                    break;
            }

            last = pos;
        }

        /// <summary>A one-finger build drag commits: it replaces a drawn drag still waiting for Build.</summary>
        private void StartBuildDrag()
        {
            if (BuildDragPending) AbortPendingDrag();
            gesture = Gesture.BuildDrag;
            PressDragButton(start);
        }

        /// <summary>Box select from where the long press started; with units selected, a formation line for them.</summary>
        private void StartDragSelect()
        {
            GamePointer.SetTouchHover(null);
            gesture = Gesture.DragSelect;
            dragButton = SelectedCharacterCount() > 0 ? GamePointer.Right : GamePointer.Left;
            GamePointer.SetTouchPosition(start);
            dragButton.TouchPress();
        }

        private void UpdateTwoFinger(ReadOnlyArray<Touch> touches)
        {
            Vector2 a = default, b = default;
            var count = 0;
            foreach (var touch in touches)
            {
                if (!touch.isInProgress) continue;
                if (count == 0) a = touch.screenPosition;
                else if (count == 1) b = touch.screenPosition;
                count++;
            }

            count = Mathf.Min(count, 2);
            if (count == 0) return;

            var center = count == 2 ? (a + b) / 2f : a;
            var distance = count == 2 ? Vector2.Distance(a, b) : 0f;

            // When a finger comes or goes the centre jumps; start measuring again instead of moving the camera.
            if (count == twoFingerCount)
            {
                GamePointer.TouchPan(center - previousCenter);
                if (count == 2 && distance > 1f && previousDistance > 1f)
                {
                    GamePointer.TouchZoom(previousDistance / distance, center);
                }
            }

            twoFingerCount = count;
            previousCenter = center;
            previousDistance = distance;
        }

        private void OnEnded(Touch touch, ReadOnlyArray<Touch> touches)
        {
            if (gesture == Gesture.TwoFinger)
            {
                foreach (var other in touches)
                {
                    if (other.isInProgress) return;
                }

                gesture = Gesture.None;
                return;
            }

            if (gesture == Gesture.None || touch.touchId != primaryId) return;

            var pos = touch.screenPosition;
            switch (gesture)
            {
                case Gesture.Ui:
                    GamePointer.SetUiTouch(false, pos);
                    break;
                case Gesture.Undecided:
                    Tap(pos);
                    break;
                case Gesture.LongPress:
                    hoverUntil = Time.unscaledTime + HoverLingerSeconds;
                    break;
                case Gesture.DragSelect:
                case Gesture.TriggerPaint:
                    GamePointer.SetTouchPosition(pos);
                    dragButton.TouchRelease();
                    break;
                case Gesture.BuildDragUndecided:
                    // A tap draws a one-tile drag.
                    StartBuildDrag();
                    BuildDragPending = true;
                    break;
                case Gesture.BuildDrag:
                    GamePointer.SetTouchPosition(pos);
                    BuildDragPending = true;
                    break;
                case Gesture.Aim:
                    if (!aimMoved)
                    {
                        GamePointer.SetTouchPosition(pos);
                        Click(GamePointer.Left);
                    }

                    break;
            }

            gesture = Gesture.None;
        }

        private void Tap(Vector2 pos)
        {
            GamePointer.SetTouchPosition(pos);
            var command = CommandArmed || (SelectedCharacterCount() > 0 && !IsOnSelectableUnit(pos));
            CommandArmed = false;
            Click(command ? GamePointer.Right : GamePointer.Left);
        }

        /// <summary>Presses the button now and releases it next frame, as a mouse click does.</summary>
        private void Click(PointerButton button)
        {
            if (releaseButton != null) releaseButton.TouchRelease();
            button.TouchPress();
            releaseButton = button;
            releaseFrame = Time.frameCount + 1;
        }

        private int SelectedCharacterCount()
        {
            var gamesystem = Gamesystem.Instance;
            if (gamesystem == null || gamesystem.GameobjectSelector == null) return 0;
            gamesystem.GameobjectSelector.CollectSelectedCharacters(selected);
            return selected.Count;
        }

        /// <summary>The tap is on a unit the player can select (it selects it instead of ordering the selected ones there).</summary>
        private bool IsOnSelectableUnit(Vector2 screen)
        {
            var selector = Gamesystem.Instance.GameobjectSelector;
            var world = Utils.ScreenToWorldPos(screen);
            var count = Physics2D.OverlapCircle(world, GamePointer.PickRadius(0.1f), Utils.LegacyContactFilter(~(1 << Utils.TRIGGER_TRAP_LAYER)), pickHits);
            for (var i = 0; i < count; i++)
            {
                var entity = pickHits[i].gameObject.GetEntity();
                if (entity == null) continue;
                foreach (var selectable in selector.GetSelectableCharacters())
                {
                    if (ReferenceEquals(selectable, entity)) return true;
                }
            }

            return false;
        }

        private bool IsOverUi(Vector2 screen)
        {
            var eventSystem = EventSystem.current;
            if (eventSystem == null) return false;
            if (uiPointer == null || uiPointer.currentInputModule != eventSystem.currentInputModule) uiPointer = new PointerEventData(eventSystem);
            uiPointer.position = screen;
            uiHits.Clear();
            eventSystem.RaycastAll(uiPointer, uiHits);
            return uiHits.Count > 0;
        }

        private void AbortPendingDrag()
        {
            BuildDragPending = false;
            dragButton?.TouchDrop();
            Gamesystem.Instance.MapEditor.AbortDrag();
        }

        private void EndTouchState()
        {
            if (BuildDragPending) AbortPendingDrag();
            gesture = Gesture.None;
            releaseButton = null;
            hoverUntil = -1;
            queued.Clear();
        }

        // Touch toolbar actions. Clicks are queued: they run after the finger is off the toolbar.

        /// <summary>Build the ghost or the drawn drag, fire the aimed skill, or finish painting trap triggers.</summary>
        public void Confirm()
        {
            switch (CurrentMode)
            {
                case Mode.BuildGhost:
                    queued.Enqueue(() => Click(EraseMode ? GamePointer.Right : GamePointer.Left));
                    break;
                case Mode.BuildDrag:
                    if (!BuildDragPending) return;
                    queued.Enqueue(() =>
                    {
                        if (!BuildDragPending) return;
                        BuildDragPending = false;
                        dragButton.TouchRelease();
                    });
                    break;
                case Mode.Aim:
                    queued.Enqueue(() => Click(GamePointer.Left));
                    break;
                case Mode.TrapTrigger:
                    Gamesystem.Instance.MapEditor.ConfirmTrapTrigger();
                    break;
            }
        }

        /// <summary>Drop the drawn drag, stop aiming, or leave the build tool.</summary>
        public void Cancel()
        {
            switch (CurrentMode)
            {
                case Mode.Aim:
                    foreach (var character in Gamesystem.Instance.GameobjectSelector.GetSelectedCharacters())
                    {
                        if (character.IsAiming) character.StopAiming();
                    }

                    break;
                case Mode.BuildDrag when BuildDragPending:
                    AbortPendingDrag();
                    break;
                default:
                    queued.Enqueue(GamePointer.TouchCancel);
                    break;
            }
        }

        /// <summary>Clear the selection, as Escape does.</summary>
        public void Deselect()
        {
            GamePointer.TouchModifier = false;
            queued.Enqueue(GamePointer.TouchCancel);
        }

        public void Rotate() => Gamesystem.Instance.MapEditor.RotatePlaceholder();
    }
}
