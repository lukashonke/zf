using System.Collections.Generic;
using _ProjectGama.Scripts.Common;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets._ProjectGama.Scripts.Common
{
    /// <summary>
    /// Every input binding of the game, in one Input System action map. Game code reads these actions instead of the
    /// devices: WasPressedThisFrame() is the old GetKeyDown, IsPressed() GetKey, WasReleasedThisFrame() GetKeyUp.
    /// Defined in code rather than an .inputactions asset so the bindings are plain, reviewable C# that compiles with
    /// the code reading them. Mouse buttons are named by button, not meaning: each tool decides what a click does.
    /// The UI (InputSystemUIInputModule) uses the Input System's default UI actions.
    /// </summary>
    // The actions live for the whole editor session; Enable() switches them on at every play mode entry.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class GameInput
    {
        private static readonly InputActionMap Map = new InputActionMap("Game");

        public static readonly InputAction Point = Value("Point", "<Mouse>/position");
        /// <summary>Mouse movement since the last frame, in pixels.</summary>
        public static readonly InputAction PointerDelta = Value("PointerDelta", "<Mouse>/delta");
        public static readonly InputAction Scroll = Value("Scroll", "<Mouse>/scroll/y");

        public static readonly InputAction LeftButton = Button("LeftButton", "<Mouse>/leftButton");
        public static readonly InputAction RightButton = Button("RightButton", "<Mouse>/rightButton");
        public static readonly InputAction MiddleButton = Button("MiddleButton", "<Mouse>/middleButton");

        public static readonly InputAction Cancel = Button("Cancel", "<Keyboard>/escape");
        public static readonly InputAction Pause = Button("Pause", "<Keyboard>/space");
        public static readonly InputAction SlowDown = Button("SlowDown", "<Keyboard>/numpadMinus");
        public static readonly InputAction SpeedUp = Button("SpeedUp", "<Keyboard>/numpadPlus");
        public static readonly InputAction DestroyTool = Button("DestroyTool", "<Keyboard>/delete");
        public static readonly InputAction RotatePlaceholder = Button("RotatePlaceholder", "<Keyboard>/r");
        public static readonly InputAction StopUnits = Button("StopUnits", "<Keyboard>/s");
        public static readonly InputAction HoldPosition = Button("HoldPosition", "<Keyboard>/h");
        /// <summary>Held to add to the selection, to save a unit group (with a group key) and to change a worker order.</summary>
        public static readonly InputAction Modifier = Button("Modifier", "<Keyboard>/leftCtrl");

        public static readonly InputAction CameraLeft = Button("CameraLeft", "<Keyboard>/leftArrow");
        public static readonly InputAction CameraRight = Button("CameraRight", "<Keyboard>/rightArrow");
        public static readonly InputAction CameraUp = Button("CameraUp", "<Keyboard>/upArrow");
        public static readonly InputAction CameraDown = Button("CameraDown", "<Keyboard>/downArrow");

        /// <summary>Unit groups 1 to 9: select the group, or save the selection into it while Modifier is held.</summary>
        public static readonly InputAction[] Groups =
        {
            Button("Group1", "<Keyboard>/1"), Button("Group2", "<Keyboard>/2"), Button("Group3", "<Keyboard>/3"),
            Button("Group4", "<Keyboard>/4"), Button("Group5", "<Keyboard>/5"), Button("Group6", "<Keyboard>/6"),
            Button("Group7", "<Keyboard>/7"), Button("Group8", "<Keyboard>/8"), Button("Group9", "<Keyboard>/9"),
        };

        /// <summary>The skill and action hotkeys of selected units, one action per <see cref="Hotkeys"/> value.</summary>
        public static readonly IReadOnlyDictionary<Hotkeys, InputAction> Hotkey = new Dictionary<Hotkeys, InputAction>
        {
            { Hotkeys.Q, Button("HotkeyQ", "<Keyboard>/q") },
            { Hotkeys.W, Button("HotkeyW", "<Keyboard>/w") },
            { Hotkeys.E, Button("HotkeyE", "<Keyboard>/e") },
            { Hotkeys.R, Button("HotkeyR", "<Keyboard>/r") },
            { Hotkeys.T, Button("HotkeyT", "<Keyboard>/t") },
            { Hotkeys.Key1, Button("Hotkey1", "<Keyboard>/1") },
            { Hotkeys.Key2, Button("Hotkey2", "<Keyboard>/2") },
            { Hotkeys.Key3, Button("Hotkey3", "<Keyboard>/3") },
            { Hotkeys.Key4, Button("Hotkey4", "<Keyboard>/4") },
            { Hotkeys.Key5, Button("Hotkey5", "<Keyboard>/5") },
            { Hotkeys.Key6, Button("Hotkey6", "<Keyboard>/6") },
            { Hotkeys.Key7, Button("Hotkey7", "<Keyboard>/7") },
            { Hotkeys.Key8, Button("Hotkey8", "<Keyboard>/8") },
            { Hotkeys.Key9, Button("Hotkey9", "<Keyboard>/9") },
            { Hotkeys.Key0, Button("Hotkey0", "<Keyboard>/0") },
        };

        /// <summary>The mouse position in screen pixels (the old Input.mousePosition).</summary>
        public static Vector3 MousePosition => Point.ReadValue<Vector2>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Enable() => Map.Enable();

        private static InputAction Button(string name, string binding) => Map.AddAction(name, InputActionType.Button, binding);

        private static InputAction Value(string name, string binding) => Map.AddAction(name, InputActionType.Value, binding);
    }
}
