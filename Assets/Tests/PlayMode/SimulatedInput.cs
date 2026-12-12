using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

/// <summary>
/// A virtual mouse and keyboard for tests, fed through the Input System as if a player used them, so the game's
/// own input code (GameInput actions, the UI input module) handles them. While it exists, the real pointers and
/// keyboards are disabled and the game takes input without window focus (batch mode has no focused game view).
/// Every step queues the new device state and waits one frame, in which the game sees it.
/// </summary>
public sealed class SimulatedInput : IDisposable
{
    public Mouse Mouse { get; }
    public Keyboard Keyboard { get; }

    MouseState mouse;
    readonly HashSet<Key> keys = new HashSet<Key>();
    readonly List<InputDevice> disabledDevices = new List<InputDevice>();
    readonly InputSettings.BackgroundBehavior backgroundBehavior;
#if UNITY_EDITOR
    readonly InputSettings.EditorInputBehaviorInPlayMode editorBehavior;
#endif

    public SimulatedInput()
    {
        var settings = InputSystem.settings;
        backgroundBehavior = settings.backgroundBehavior;
        settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
#if UNITY_EDITOR
        editorBehavior = settings.editorInputBehaviorInPlayMode;
        settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
#endif

        foreach (var device in InputSystem.devices.Where(d => (d is Pointer || d is Keyboard) && d.enabled).ToList())
        {
            InputSystem.DisableDevice(device);
            disabledDevices.Add(device);
        }

        Mouse = InputSystem.AddDevice<Mouse>("TestMouse");
        Keyboard = InputSystem.AddDevice<Keyboard>("TestKeyboard");
    }

    public void Dispose()
    {
        InputSystem.RemoveDevice(Mouse);
        InputSystem.RemoveDevice(Keyboard);
        foreach (var device in disabledDevices.Where(d => d.added))
        {
            InputSystem.EnableDevice(device);
        }

        InputSystem.settings.backgroundBehavior = backgroundBehavior;
#if UNITY_EDITOR
        InputSystem.settings.editorInputBehaviorInPlayMode = editorBehavior;
#endif
    }

    /// <summary>Where the world position is on the screen, in pixels.</summary>
    public static Vector2 ScreenPoint(Vector3 world) => Camera.main.WorldToScreenPoint(world);

    public IEnumerator MoveMouse(Vector2 screen)
    {
        mouse.delta = screen - mouse.position;
        mouse.position = screen;
        InputSystem.QueueStateEvent(Mouse, mouse);
        yield return null;
        mouse.delta = Vector2.zero;
    }

    public IEnumerator Press(MouseButton button)
    {
        mouse = mouse.WithButton(button, true);
        InputSystem.QueueStateEvent(Mouse, mouse);
        yield return null;
    }

    public IEnumerator Release(MouseButton button)
    {
        mouse = mouse.WithButton(button, false);
        InputSystem.QueueStateEvent(Mouse, mouse);
        yield return null;
    }

    /// <summary>Moves the mouse to the point, presses the button and releases it a frame later.</summary>
    public IEnumerator Click(Vector2 screen, MouseButton button = MouseButton.Left)
    {
        yield return MoveMouse(screen);
        yield return Press(button);
        yield return Release(button);
    }

    /// <summary>Presses the button at one point, moves to the other over a few frames and releases it there.</summary>
    public IEnumerator Drag(Vector2 from, Vector2 to, MouseButton button = MouseButton.Left, int steps = 5)
    {
        yield return MoveMouse(from);
        yield return Press(button);
        for (var i = 1; i <= steps; i++)
        {
            yield return MoveMouse(Vector2.Lerp(from, to, (float) i / steps));
        }

        yield return Release(button);
    }

    /// <summary>Presses the key and releases it a frame later.</summary>
    public IEnumerator PressKey(Key key) => HoldKey(key, 0f);

    /// <summary>Holds the key down for at least the given simulated seconds (one frame at least), then releases it.</summary>
    public IEnumerator HoldKey(Key key, float simulatedSeconds)
    {
        keys.Add(key);
        InputSystem.QueueStateEvent(Keyboard, new KeyboardState(keys.ToArray()));
        var end = Time.time + simulatedSeconds;
        do
        {
            yield return null;
        } while (Time.time < end);

        keys.Remove(key);
        InputSystem.QueueStateEvent(Keyboard, new KeyboardState(keys.ToArray()));
        yield return null;
    }
}
