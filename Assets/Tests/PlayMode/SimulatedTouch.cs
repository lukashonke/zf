using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

/// <summary>
/// A virtual touchscreen for tests, fed through the Input System as a phone's screen would be, so the game's own
/// touch handling (TouchControls, and the UI input module for the HUD) sees real touches. While it exists, the other
/// touchscreens are disabled and the game takes input without window focus. Every step queues the new touch state
/// and waits a frame; gestures that end wait one more frame, in which a tap's click is released.
/// </summary>
public sealed class SimulatedTouch : IDisposable
{
    public Touchscreen Touchscreen { get; }

    int nextTouchId = 1;
    readonly List<InputDevice> disabledDevices = new List<InputDevice>();
    readonly InputSettings.BackgroundBehavior backgroundBehavior;
#if UNITY_EDITOR
    readonly InputSettings.EditorInputBehaviorInPlayMode editorBehavior;
#endif

    public SimulatedTouch()
    {
        var settings = InputSystem.settings;
        backgroundBehavior = settings.backgroundBehavior;
        settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
#if UNITY_EDITOR
        editorBehavior = settings.editorInputBehaviorInPlayMode;
        settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
#endif

        foreach (var device in InputSystem.devices.Where(d => d is Touchscreen && d.enabled).ToList())
        {
            InputSystem.DisableDevice(device);
            disabledDevices.Add(device);
        }

        Touchscreen = InputSystem.AddDevice<Touchscreen>("TestTouchscreen");
    }

    public void Dispose()
    {
        InputSystem.RemoveDevice(Touchscreen);
        foreach (var device in disabledDevices.Where(d => d.added))
        {
            InputSystem.EnableDevice(device);
        }

        InputSystem.settings.backgroundBehavior = backgroundBehavior;
#if UNITY_EDITOR
        InputSystem.settings.editorInputBehaviorInPlayMode = editorBehavior;
#endif
    }

    /// <summary>Screen centre of a HUD element (screen space overlay canvas), in pixels.</summary>
    public static Vector2 ScreenCenter(RectTransform rect) => rect.TransformPoint(rect.rect.center);

    /// <summary>Puts a finger down; returns its touch id. Queued only: the game sees it in the next frame.</summary>
    public int Down(Vector2 screen)
    {
        var id = nextTouchId++;
        Queue(id, TouchPhase.Began, screen);
        return id;
    }

    public void Move(int id, Vector2 screen) => Queue(id, TouchPhase.Moved, screen);

    public void Up(int id, Vector2 screen) => Queue(id, TouchPhase.Ended, screen);

    void Queue(int id, TouchPhase phase, Vector2 screen) =>
        InputSystem.QueueStateEvent(Touchscreen, new TouchState { touchId = id, phase = phase, position = screen });

    /// <summary>A finger touches the point and lifts a frame later.</summary>
    public IEnumerator Tap(Vector2 screen)
    {
        var id = Down(screen);
        yield return null;
        Up(id, screen);
        yield return null;
        yield return null;
    }

    /// <summary>Holds a finger still for the given real seconds (long press is 0.45 s, measured in real time), then lifts it.</summary>
    public IEnumerator LongPress(Vector2 screen, float realSeconds = 0.8f)
    {
        var id = Down(screen);
        yield return null;
        yield return new WaitForSecondsRealtime(realSeconds);
        Up(id, screen);
        yield return null;
        yield return null;
    }

    /// <summary>
    /// A finger goes down at one point, optionally stays still for real seconds (to make the drag a long-press drag),
    /// moves to the other over a few frames and lifts there.
    /// </summary>
    public IEnumerator Drag(Vector2 from, Vector2 to, float holdFirstRealSeconds = 0f, int steps = 6)
    {
        var id = Down(from);
        yield return null;
        if (holdFirstRealSeconds > 0f)
        {
            yield return new WaitForSecondsRealtime(holdFirstRealSeconds);
        }

        for (var i = 1; i <= steps; i++)
        {
            Move(id, Vector2.Lerp(from, to, (float) i / steps));
            yield return null;
        }

        Up(id, to);
        yield return null;
        yield return null;
    }

    /// <summary>
    /// Two fingers, a frame apart as real fingers land, either side of the point, move together by the offset and lift.
    /// </summary>
    public IEnumerator TwoFingerPan(Vector2 from, Vector2 offset, int steps = 6)
    {
        var spread = new Vector2(60, 0);
        var a = Down(from - spread);
        yield return null;
        var b = Down(from + spread);
        yield return null;
        for (var i = 1; i <= steps; i++)
        {
            var delta = offset * i / steps;
            Move(a, from - spread + delta);
            Move(b, from + spread + delta);
            yield return null;
        }

        Up(a, from - spread + offset);
        Up(b, from + spread + offset);
        yield return null;
        yield return null;
    }

    /// <summary>Two fingers, either side of the centre, move from one distance apart to the other (both lift at the end).</summary>
    public IEnumerator Pinch(Vector2 center, float fromDistance, float toDistance, int steps = 6)
    {
        var half = Vector2.right / 2f;
        var a = Down(center - half * fromDistance);
        var b = Down(center + half * fromDistance);
        yield return null;
        for (var i = 1; i <= steps; i++)
        {
            var distance = Mathf.Lerp(fromDistance, toDistance, (float) i / steps);
            Move(a, center - half * distance);
            Move(b, center + half * distance);
            yield return null;
        }

        Up(a, center - half * toDistance);
        Up(b, center + half * toDistance);
        yield return null;
        yield return null;
    }
}
