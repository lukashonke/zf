using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets._ProjectGama.Scripts.Common
{
    public enum PointerSource
    {
        Mouse,
        Touch,
    }

    /// <summary>
    /// The pointer the game reads instead of the mouse actions: where it is, its three buttons, the modifier and the
    /// camera gestures. With the mouse every member forwards to the <see cref="GameInput"/> actions, so desktop input
    /// behaves exactly as those actions do. With touch, <c>TouchControls</c> turns gestures into the same clicks and
    /// drags (a tap is a click, a tap that orders selected units is a right click) and writes them here.
    /// The source is whichever device the player used last.
    /// </summary>
    // The buttons wrap GameInput's actions, which live for the whole editor session; Reset() clears the touch state at every play mode entry.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class GamePointer
    {
        public static PointerSource Source { get; private set; }

        public static readonly PointerButton Left = new PointerButton(GameInput.LeftButton);
        public static readonly PointerButton Right = new PointerButton(GameInput.RightButton);
        public static readonly PointerButton Middle = new PointerButton(GameInput.MiddleButton);

        private static Vector2 touchPosition;
        private static Vector2? touchHover;
        private static bool uiTouchHeld;
        private static Vector2 uiTouchPosition;
        private static int uiTouchEndFrame = -10;
        private static int cancelFrame = -1;
        private static int panFrame = -1;
        private static Vector2 panDelta;
        private static int zoomFrame = -1;
        private static float zoomRatio = 1f;
        private static Vector2 zoomCenter;

        /// <summary>The pointer in screen pixels: the mouse, or where the last touch on the map was.</summary>
        public static Vector3 Position => Source == PointerSource.Touch ? (Vector3) touchPosition : GameInput.MousePosition;

        /// <summary>
        /// Where the pointer hovers, in screen pixels: the mouse, or a finger held in a long press (and shortly after).
        /// Null when a touch player hovers nothing.
        /// </summary>
        public static Vector3? HoverPosition => Source == PointerSource.Touch ? (Vector3?) touchHover : GameInput.MousePosition;

        /// <summary>Touch only: a finger that started on the HUD is down (or was released this or the last frame).</summary>
        public static bool TouchOverUi => uiTouchHeld || Time.frameCount <= uiTouchEndFrame + 1;

        /// <summary>Touch only: a finger that started on the HUD is down; the HUD itself handles it, the map does not.</summary>
        public static bool UiTouchHeld => Source == PointerSource.Touch && uiTouchHeld;

        /// <summary>Screen position of the finger held on the HUD (<see cref="UiTouchHeld"/>), for HUD parts the game reads itself (minimap).</summary>
        public static Vector2 UiTouchPosition => uiTouchPosition;

        /// <summary>Held to add to the selection and to queue worker orders: the Modifier key, or the touch toolbar's Add toggle.</summary>
        public static bool ModifierHeld => GameInput.Modifier.IsPressed() || (Source == PointerSource.Touch && TouchModifier);

        /// <summary>The touch toolbar's Add toggle.</summary>
        public static bool TouchModifier { get; set; }

        /// <summary>Escape, or the touch toolbar's cancel.</summary>
        public static bool CancelWasPressedThisFrame() => GameInput.Cancel.WasPressedThisFrame() || cancelFrame == Time.frameCount;

        /// <summary>Touch only: how far the camera should follow the fingers this frame, in screen pixels.</summary>
        public static bool TryGetPan(out Vector2 delta)
        {
            delta = panDelta;
            return Source == PointerSource.Touch && panFrame == Time.frameCount;
        }

        /// <summary>Touch only: the pinch this frame; ratio is the old finger distance over the new one (below 1 zooms in).</summary>
        public static bool TryGetZoom(out float ratio, out Vector2 center)
        {
            ratio = zoomRatio;
            center = zoomCenter;
            return Source == PointerSource.Touch && zoomFrame == Time.frameCount;
        }

        /// <summary>
        /// Radius in world units to look for what the pointer is on. The mouse uses the given radius; a finger covers
        /// more, at least 3 mm of screen.
        /// </summary>
        public static float PickRadius(float mouseRadius)
        {
            if (Source != PointerSource.Touch || Camera.main == null) return mouseRadius;
            var pixels = 3f / 25.4f * ScreenDpi;
            return Mathf.Max(mouseRadius, pixels * 2f * Camera.main.orthographicSize / Screen.height);
        }

        /// <summary>Screen.dpi, or 160 when the platform does not report it (batch mode, some desktops).</summary>
        public static float ScreenDpi => Screen.dpi > 1f ? Screen.dpi : 160f;

        // Written by TouchControls.

        public static void SetSource(PointerSource source)
        {
            if (Source == source) return;
            Source = source;
            Left.ResetTouch();
            Right.ResetTouch();
            Middle.ResetTouch();
            touchHover = null;
            uiTouchHeld = false;
        }

        public static void SetTouchPosition(Vector2 screen) => touchPosition = screen;

        public static void SetTouchHover(Vector2? screen) => touchHover = screen;

        public static void SetUiTouch(bool held, Vector2 screen)
        {
            if (uiTouchHeld && !held) uiTouchEndFrame = Time.frameCount;
            uiTouchHeld = held;
            uiTouchPosition = screen;
        }

        public static void TouchCancel() => cancelFrame = Time.frameCount;

        public static void TouchPan(Vector2 delta)
        {
            if (panFrame != Time.frameCount) panDelta = Vector2.zero;
            panDelta += delta;
            panFrame = Time.frameCount;
        }

        public static void TouchZoom(float ratio, Vector2 center)
        {
            zoomRatio = ratio;
            zoomCenter = center;
            zoomFrame = Time.frameCount;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnPlayModeEntry() => Reset();

        /// <summary>Back to the mouse with no touch state, as at play mode entry and when a level starts.</summary>
        public static void Reset()
        {
            SetSource(PointerSource.Mouse);
            Left.ResetTouch();
            Right.ResetTouch();
            Middle.ResetTouch();
            touchHover = null;
            uiTouchHeld = false;
            TouchModifier = false;
            uiTouchEndFrame = -10;
            cancelFrame = panFrame = zoomFrame = -1;
        }
    }

    /// <summary>
    /// A pointer button with the InputAction methods the game uses. The mouse reads the action; touch reads the
    /// presses and releases TouchControls emits, each valid in the frame it was emitted.
    /// </summary>
    public sealed class PointerButton
    {
        private readonly InputAction action;
        private int touchPressFrame = -1;
        private int touchReleaseFrame = -1;
        private bool touchHeld;

        public PointerButton(InputAction action)
        {
            this.action = action;
        }

        private static bool Touch => GamePointer.Source == PointerSource.Touch;

        public bool WasPressedThisFrame() => Touch ? touchPressFrame == Time.frameCount : action.WasPressedThisFrame();

        public bool WasReleasedThisFrame() => Touch ? touchReleaseFrame == Time.frameCount : action.WasReleasedThisFrame();

        public bool IsPressed() => Touch ? touchHeld : action.IsPressed();

        /// <summary>Touch: the button goes down this frame.</summary>
        public void TouchPress()
        {
            touchPressFrame = Time.frameCount;
            touchHeld = true;
        }

        /// <summary>Touch: the button comes up this frame.</summary>
        public void TouchRelease()
        {
            touchReleaseFrame = Time.frameCount;
            touchHeld = false;
        }

        /// <summary>Touch: the button is no longer held, without a release the game would act on (an aborted drag).</summary>
        public void TouchDrop() => touchHeld = false;

        public bool TouchHeld => touchHeld;

        public void ResetTouch()
        {
            touchPressFrame = touchReleaseFrame = -1;
            touchHeld = false;
        }
    }
}
